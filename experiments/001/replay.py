"""Audit saved rankings offline, or make a separate public GitHub REST observation."""
import argparse
from datetime import datetime, timezone
import json
from pathlib import Path
import sys
import time
from urllib.error import HTTPError, URLError
from urllib.parse import urlencode
from urllib.request import Request, urlopen

HERE = Path(__file__).resolve().parent
TARGET = "AskindLab/DualGray"


def read(name):
    return json.loads((HERE / name).read_text(encoding="utf-8-sig"))


def rank(results, limit):
    if not isinstance(results, list) or len(results) > limit:
        raise ValueError("missing or oversized result list")
    if any(not isinstance(s, str) or s.count("/") != 1 for s in results):
        raise ValueError("expected owner/repo")
    names = [s.casefold() for s in results]
    if len(names) != len(set(names)):
        raise ValueError("duplicate repo")
    return names.index(TARGET.casefold()) + 1 if TARGET.casefold() in names else None


def compare(title, stages):
    queries = [r["query"] for r in next(iter(stages.values()))]
    if len(set(queries)) != 8 or len(queries) != 8:
        raise ValueError("expected eight unique queries")
    print("\n" + title)
    print("query\t" + "\t".join(stages))
    columns = []
    for stage, rows in stages.items():
        if [r["query"] for r in rows] != queries:
            raise ValueError("queries changed in " + stage)
        if any(r.get("error") or r.get("incomplete") for r in rows):
            raise ValueError("incomplete snapshot in " + stage)
        columns.append([rank(r["top20"], 20) for r in rows])
    for q, ranks in zip(queries, zip(*columns)):
        print(q, *(r or "-" for r in ranks), sep="\t")
    for k in (1, 5, 10, 20):
        print("hits@%d" % k, *(sum(r is not None and r <= k for r in col)
                              for col in columns), sep="\t")


def audit(base, later):
    if any(d["repository"] != TARGET for d in (base, later)):
        raise ValueError("wrong repository")
    compare("Original queries", {
        "before": base["before"], "v1.1": base["afterReadme"],
        "about+topics": base["afterMetadata"], "repeat": later["repeat"],
        "new about": later["afterEnglish"]})
    compare("Additional queries", {
        "repeat": later["extraBefore"], "new about": later["extraAfter"]})
    print("\nDepth check")
    depth = read("depth.json")
    queries = sorted(set(r["query"] for r in depth))
    if len(queries) != 2:
        raise ValueError("expected two depth probes")
    for query in queries:
        rows = sorted((r for r in depth if r["query"] == query),
                      key=lambda r: r["per_page"])
        if [r["per_page"] for r in rows] != [5, 10, 20]:
            raise ValueError("depth mismatch")
        for r in rows:
            n = r["per_page"]
            if r["results"] != rows[-1]["results"][:n]:
                raise ValueError("prefixes differ")
            print(query, n, rank(r["results"], n) or "-", sep="\t")
    for first, second in (("repeat", "afterEnglish"), ("extraBefore", "extraAfter")):
        def others(row):
            return [x for x in row["top20"] if x.casefold() != TARGET.casefold()]
        same = sum(others(a) == others(b) for a, b in zip(later[first], later[second]))
        print("identical lists excluding target", first, second, same, "/ 8")


def get_results(query):
    url = "https://api.github.com/search/repositories?" + urlencode({"q": query, "per_page": 20})
    req = Request(url, headers={"Accept": "application/vnd.github+json",
                                "User-Agent": "DualGray-discovery-study"})
    with urlopen(req, timeout=20) as response:
        data = json.load(response)
    if data["incomplete_results"]:
        raise ValueError("incomplete_results")
    return [repo["full_name"] for repo in data["items"]]


def collect(rows, fetch=get_results, delay=time.sleep):
    results = []
    for row in rows:
        if results:
            delay(7)
        q = row["query"]
        result = {"query": q, "utc": datetime.now(timezone.utc).isoformat()}
        try:
            names = fetch(q)
            result.update(rank=rank(names, 20), top20=names)
        except (HTTPError, URLError, OSError, ValueError, KeyError, TypeError) as exc:
            # Missing observations are never counted as misses. Stop on a rate limit.
            if isinstance(exc, HTTPError):
                exc.close()
            result.update(error=type(exc).__name__, status=getattr(exc, "code", None))
        results.append(result)
        if result.get("status") in (403, 429):
            break
    return {"repository": TARGET, "source": "public REST, default order, per_page=20",
            "planned": len(rows), "results": results,
            "complete": len(results) == len(rows) and not any("error" in r for r in results)}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--live", choices=["original", "extra"],
                        help="contact GitHub REST and emit a new snapshot to stdout")
    args = parser.parse_args()
    base, later = read("searches.json"), read("followup.json")
    if not args.live:
        audit(base, later)
    else:
        snapshot = collect(base["before"] if args.live == "original" else later["extraBefore"])
        print(json.dumps(snapshot, indent=2, ensure_ascii=True))
        sys.exit(0 if snapshot["complete"] else 1)
