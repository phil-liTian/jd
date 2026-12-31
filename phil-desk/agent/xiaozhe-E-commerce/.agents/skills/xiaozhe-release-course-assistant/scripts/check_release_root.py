#!/usr/bin/env python3
"""Validate a XiaoZhe ecommerce course public code root."""

from __future__ import annotations

import argparse
from pathlib import Path


PUBLIC_CODE_REQUIRED_PATHS = [
    "agent-course-versions",
    "frontend/package.json",
    "ecommerce-backend",
    "requirements.txt",
    "docker-compose.infra.yml",
]

OPTIONAL_COURSE_PATHS = [
    "courses/story",
    "courses/basic",
]


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", nargs="?", default=".", type=Path, help="Public code root.")
    parser.add_argument(
        "--search-up",
        action="store_true",
        help="Search parent directories for a valid public code root.",
    )
    return parser.parse_args()


def missing_paths(root: Path) -> list[str]:
    return [relative for relative in PUBLIC_CODE_REQUIRED_PATHS if not (root / relative).exists()]


def release_layout(root: Path) -> str | None:
    if not [relative for relative in PUBLIC_CODE_REQUIRED_PATHS if not (root / relative).exists()]:
        return "public-code"
    return None


def agent_versions_root(root: Path) -> Path:
    return root / "agent-course-versions"


def frontend_root(root: Path) -> Path:
    return root / "frontend"


def optional_missing_paths(root: Path) -> list[str]:
    return [relative for relative in OPTIONAL_COURSE_PATHS if not (root / relative).exists()]


def candidate_roots(start: Path) -> list[Path]:
    resolved = start.expanduser().resolve()
    if resolved.is_file():
        resolved = resolved.parent
    return [resolved, *resolved.parents]


def main() -> int:
    args = parse_args()
    roots = candidate_roots(args.root) if args.search_up else [args.root.expanduser().resolve()]

    for root in roots:
        missing = missing_paths(root)
        if not missing:
            layout = release_layout(root) or "unknown"
            print(f"[OK] course_code_root={root}")
            print("[OK] 包结构为 release-public-latest/云效代码仓形态，包含 agent-course-versions、frontend、ecommerce-backend、requirements.txt 和 compose 文件。")
            optional_missing = optional_missing_paths(root)
            if optional_missing:
                print("[INFO] 未随公版代码仓提供完整课程正文: " + ", ".join(optional_missing))
                print("[INFO] 课程导读请使用 skill 内置 references/course_compact_map.md。")
            if not (root / "docs" / "运行手册.md").exists():
                print("[INFO] 未随公版代码仓提供 docs/运行手册.md；运行指导由小哲课程助手和外部运行手册提供。")
            return 0

    checked = roots[0]
    missing = missing_paths(checked)
    print(f"[ERROR] 不是合格的小哲电商云效课程代码仓根目录: {checked}")
    print("[ERROR] 缺少:")
    for item in missing:
        print(f"  - {item}")
    print("[FIX] 请提供云效代码仓根目录 release-public-latest（包含 agent-course-versions、frontend、ecommerce-backend、requirements.txt、docker-compose.infra.yml）。")
    return 2


if __name__ == "__main__":
    raise SystemExit(main())
