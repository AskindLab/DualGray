"""Offline checks for the search audit. Run with python experiments/001/test_replay.py."""
import contextlib
import io
import unittest
from urllib.error import HTTPError

import replay


class AuditTests(unittest.TestCase):
    def test_ranks(self):
        self.assertIsNone(replay.rank([], 20))
        self.assertEqual(replay.rank(["a/b", replay.TARGET.lower()], 20), 2)
        for bad in (None, ["x"], ["a/b", "A/B"], ["a/b"] * 21):
            with self.assertRaises(ValueError):
                replay.rank(bad, 20)

    def test_rate_limit_is_not_a_miss(self):
        def limited(query):
            raise HTTPError("https://api.github.com/", 403, "limit", {}, None)
        data = replay.collect([{"query": "a"}, {"query": "b"}], limited)
        self.assertFalse(data["complete"])
        self.assertEqual(len(data["results"]), 1)
        self.assertNotIn("rank", data["results"][0])

    def test_incomplete_not_scored(self):
        def partial(query):
            raise ValueError("incomplete")
        data = replay.collect([{"query": "sample"}], partial)
        self.assertFalse(data["complete"])
        self.assertNotIn("rank", data["results"][0])

    def test_order(self):
        data = replay.collect([{"query": "a"}, {"query": "b"}],
                              lambda q: [] if q == "a" else [replay.TARGET],
                              delay=lambda t: None)
        self.assertTrue(data["complete"])
        self.assertEqual([r["rank"] for r in data["results"]], [None, 1])

    def test_logged_tables(self):
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            replay.audit(replay.read("searches.json"), replay.read("followup.json"))
        lines = output.getvalue().splitlines()
        self.assertIn("hits@20\t1\t2\t5\t5\t5", lines)
        self.assertIn("hits@20\t3\t5", lines)
        self.assertIn("hits@5\t2\t4", lines)
        for n, expected in [(5, "-"), (10, "8"), (20, "8")]:
            self.assertEqual(sum(s.endswith("\t%d\t%s" % (n, expected))
                                 for s in lines if "per-monitor" in s and "invert colors" in s), 2)

    def test_query_alignment(self):
        base = replay.read("searches.json")
        base["before"].reverse()
        with self.assertRaises(ValueError), contextlib.redirect_stdout(io.StringIO()):
            replay.audit(base, replay.read("followup.json"))


    def test_errors_are_missing_and_empty_is_a_miss(self):
        self.assertEqual(replay.rank_label({"top20": None, "error": "timeout"}), "?")
        self.assertEqual(replay.rank_label({"top20": []}), "-")
        self.assertEqual(replay.rank_label({"top20": [replay.TARGET], "incomplete": True}), "?")

    def test_history(self):
        log = replay.read("stability.json")
        followup = replay.read("followup.json")
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            replay.stability(followup, log)
            replay.rest_report(followup, replay.read("rest.json"))
        self.assertIn("1h\textra7\t50\t24", out.getvalue())
        self.assertIn("17h24\tC\t10\t10", out.getvalue())
        self.assertIn("retry\t-", out.getvalue())
        self.assertIn("24h\tC\t10\t10", out.getvalue())
        self.assertIn("24h\tD\t25\t2", out.getvalue())
        self.assertIn("24h\textra7\t50\t23", out.getvalue())
        self.assertIn("extra\thits@5\t4/8\t5/8\t5/8", out.getvalue())

    def test_incomplete_observation_excluded_from_denominator(self):
        log = replay.read("stability.json")
        log["observations"][0]["rows"][0]["error"] = "unavailable"
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            replay.stability(replay.read("followup.json"), log)
        self.assertIn("original\thits@20\t5/8\t4/7", out.getvalue())

    def test_history_order_and_queries(self):
        for change in ["timestamp", "query", "limit"]:
            log = replay.read("stability.json")
            last = log["observations"][-1]
            if change == "timestamp":
                last["started_utc"] = log["observations"][0]["started_utc"]
            if change == "query":
                last["rows"][0]["query"] = "different"
            if change == "limit":
                last["probes"][0]["per_page"] += 1
            with self.assertRaises(ValueError), contextlib.redirect_stdout(io.StringIO()):
                replay.stability(replay.read("followup.json"), log)

    def test_retry_is_not_substituted_for_original(self):
        log = replay.read("rest.json")
        log["retry"]["results"][0]["query"] = "other"
        with self.assertRaises(ValueError), contextlib.redirect_stdout(io.StringIO()):
            replay.rest_report(replay.read("followup.json"), log)

if __name__ == "__main__":
    unittest.main()
