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
    if any(not isinstance(s, str) or s.count("/") != 1 or not all(s.split("/")) for s in results):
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


def rank_label(row, key="top20", limit=20):
    if row.get("error") or row.get("incomplete") or row.get(key) is None:
        return "?"
    return rank(row[key], limit) or "-"


def stability(later, log):
    base = later["afterEnglish"] + later["extraAfter"]
    if log["repository"] != TARGET:
        raise ValueError("wrong repository")
    checks = log["observations"]
    if not checks or len(set(c["label"] for c in checks)) != len(checks):
        raise ValueError("missing or duplicate checkpoint")
    print("\nTime series, connector order")
    print("query", "before log", *(c["label"] for c in checks), sep="\t")
    series = [base]
    previous = None
    probe_spec = [(r["name"], r["query"], r["per_page"]) for r in checks[0]["probes"]]
    for sample in checks:
        probes = sample["probes"]
        if [(r["name"], r["query"], r["per_page"]) for r in probes] != probe_spec:
            raise ValueError("probe or page size changed")
        stamps = [sample["started_utc"]] + [r["utc"] for r in sample["rows"] + probes]
        times = [datetime.strptime(t, "%Y-%m-%d %H:%M:%S UTC") for t in stamps]
        if times != sorted(times) or (previous and times[0] <= previous):
            raise ValueError("observations out of order")
        previous = times[-1]
        rows = sample["rows"]
        if [r["query"] for r in rows] != [r["query"] for r in base]:
            raise ValueError("unaligned checkpoint")
        series.append(rows)
    for column in zip(*series):
        print(column[0]["query"], *(rank_label(r) for r in column), sep="\t")
    for i, name in [(0, "original"), (8, "extra")]:
        for k in [5, 20]:
            fractions = []
            for rows in series:
                valid = [rank_label(r) for r in rows[i:i+8] if rank_label(r) != "?"]
                hits = sum(isinstance(n, int) and n <= k for n in valid)
                fractions.append(f"{hits}/{len(valid)}")
            print(name, f"hits@{k}", *fractions, sep="\t")
    print("Additional probes, outside the fixed tables")
    for check in checks:
        for probe in check["probes"]:
            value = rank_label(probe, "results", probe["per_page"])
            print(check["label"], probe["name"], probe["per_page"], value, sep="\t")


def rest_report(later, log):
    print("\nAnonymous REST, reported separately")
    for phase in ("earlyOriginal", "original", "extra", "retry"):
        rows = log[phase]["results"]
        expected = later["afterEnglish"] if phase in ("earlyOriginal", "original") else later["extraAfter"]
        if phase == "retry":
            expected = [r for r in log["extra"]["results"] if rank_label(r) == "?"]
        if [r["query"] for r in rows] != [r["query"] for r in expected]:
            raise ValueError("REST query mismatch")
        labels = [rank_label(row) for row in rows]
        for row, label in zip(rows, labels):
            if label != "?" and row["rank"] != (None if label == "-" else label):
                raise ValueError("REST rank mismatch")
        print(phase, *labels, sep="\t")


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
        stability(later, read("stability.json"))
        rest_report(later, read("rest.json"))
    else:
        snapshot = collect(base["before"] if args.live == "original" else later["extraBefore"])
        print(json.dumps(snapshot, indent=2, ensure_ascii=True))
        sys.exit(0 if snapshot["complete"] else 1)
