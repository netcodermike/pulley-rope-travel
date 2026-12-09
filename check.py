from pathlib import Path
from tempfile import TemporaryDirectory
import json
import subprocess
import sys

root = Path(__file__).resolve().parent
spec = json.loads((root / "check.json").read_text(encoding="utf-8"))
command = [sys.executable if item == "{python}" else item for item in spec["command"]]
result = subprocess.run([*command, "sample.json"], cwd=root, check=True, capture_output=True, text=True)
report = json.loads(result.stdout)
assert all(report[key] == value for key, value in spec["expected"].items()), report
invalid = subprocess.run([*command, "check.json"], cwd=root, capture_output=True, text=True)
assert invalid.returncode == 2 and invalid.stderr, "Malformed input was accepted"

def run_case(values, *, error=None):
    with TemporaryDirectory() as directory:
        path = Path(directory) / "case.json"
        path.write_text(json.dumps(values), encoding="utf-8")
        result = subprocess.run([*command, str(path)], cwd=root, capture_output=True, text=True, timeout=30)
    if error is not None:
        assert result.returncode == 2 and error in result.stderr, result
        return None
    assert result.returncode == 0, result
    return json.loads(result.stdout)

directory = subprocess.run([*command, "."], cwd=root, capture_output=True, text=True, timeout=30)
assert directory.returncode == 2 and directory.stderr and "Unhandled exception" not in directory.stderr, directory

case = {"loadNewtons": 1e-28, "supportingSegments": 3, "efficiency": 1, "liftMeters": 10**27}
report = run_case(case)
assert report["inputJoules"] == report["outputJoules"] == 0.1, report
report = run_case(dict(case, efficiency=1e-28, liftMeters=0.1))
assert report["pullNewtons"] == 0.333333 and report["inputJoules"] == 0.1, report
report = run_case({"loadNewtons": 100, "supportingSegments": 4, "efficiency": 0.5, "liftMeters": 2, "ropeBudgetMeters": 6})
assert report["inputJoules"] == 400 and report["maximumLiftMeters"] == 1.5, report
assert not report["ropeBudgetSufficient"], report
run_case(dict(case, ropeBudgetMeters=-1), error="nonnegative")

print("Sample, invalid input, and regression checks passed.")
