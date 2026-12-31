#!/usr/bin/env python3
"""模板组件被改动后，扫描 frontend/src 中引用该模板的文件，回灌给 Claude。"""

import json
import re
import sys
from pathlib import Path
from typing import List, Optional

ROOT = Path(__file__).resolve().parents[2]
SRC_ROOT = ROOT / "frontend" / "src"
UI_DIR = SRC_ROOT / "components" / "ui"


def parse_template_name(file_path: str) -> Optional[str]:
    """从文件路径提取模板名（去扩展名），仅处理 ui/ 下的 .tsx/.ts 文件。"""
    p = Path(file_path)
    if p.suffix not in (".tsx", ".ts"):
        return None
    try:
        p.relative_to(UI_DIR)
    except ValueError:
        return None
    return p.stem


def find_referencers(template_name: str) -> List[str]:
    """扫描 frontend/src 下所有 .tsx/.ts，匹配 `ui/<template_name>` 引用。"""
    pattern = re.compile(rf"ui/{re.escape(template_name)}(['\"\s])")
    refs: List[str] = []
    self_path = (UI_DIR / f"{template_name}.tsx").resolve()
    for path in SRC_ROOT.rglob("*"):
        if path.suffix not in (".tsx", ".ts"):
            continue
        if path.resolve() == self_path:
            continue
        try:
            text = path.read_text(encoding="utf-8")
        except (OSError, UnicodeDecodeError):
            continue
        if pattern.search(text):
            refs.append(str(path.relative_to(ROOT)))
    return refs


def main() -> None:
    payload = json.load(sys.stdin)
    file_path = payload.get("tool_input", {}).get("file_path") or payload.get(
        "tool_response", {}
    ).get("filePath", "")
    if not file_path:
        return

    name = parse_template_name(file_path)
    if name is None:
        return

    refs = find_referencers(name)
    if not refs:
        return

    listing = "\n".join(f"- {r}" for r in refs)
    message = (
        f"模板文件 frontend/src/components/ui/{name}.tsx 刚被修改。"
        f"以下 {len(refs)} 个文件引用了它，请检查是否需要同步更新：\n{listing}"
    )
    print(json.dumps({
        "hookSpecificOutput": {
            "hookEventName": "PostToolUse",
            "additionalContext": message,
        }
    }))


if __name__ == "__main__":
    main()
