#!/usr/bin/env python3
"""记录小程序发布迭代历史（按项目分文件）。

在每次 publish_mini_program + createTemplate 完成后调用，
将本次发布信息追加记录到项目根目录 release/ 下、按项目区分的历史文件：
- release/json/<项目名>.jsonl : 机器可读，每行一条 JSON 记录
- release/<项目名>.md         : 人类可读的 Markdown 表格

一个项目一组文件，互不干扰。

用法（非交互，全部参数通过命令行传入）:
    python3 record_release.py \
        --project "新天地V2" \
        --mall-id 12799 \
        --submodule-tag std2.79.0 \
        --version DZ.2.79.XTD.543 \
        --description "员工券样式调整" \
        --environment production \
        --config-id 46 \
        --template-status success

所有路径基于脚本自身位置推算，不写死绝对路径。
跨平台：仅使用 Python 标准库。
"""
import argparse
import json
import re
import sys
from datetime import datetime
from pathlib import Path

SCRIPT_DIR = Path(__file__).parent.resolve()
SKILL_DIR = SCRIPT_DIR.parent


def find_repo_root(start):
    """从脚本位置向上查找 git 仓库根目录（含 .git 的目录）。"""
    cur = start
    while cur != cur.parent:
        if (cur / ".git").exists():
            return cur
        cur = cur.parent
    return start


REPO_ROOT = find_repo_root(SCRIPT_DIR)
RELEASE_DIR = REPO_ROOT / "release"
JSON_DIR = RELEASE_DIR / "json"


def slugify(name):
    """把项目名转成安全的文件名，保留中文，替换文件系统非法字符。"""
    cleaned = re.sub(r'[\\/:*?"<>|\s]+', "_", name.strip())
    return cleaned or "unknown"


def md_header(project):
    return (
        "# 小程序发布迭代记录 - {p}\n\n"
        "> 由 release-history-tracker skill 自动维护，请勿手动编辑表格。\n\n"
        "| 序号 | 时间 | 项目 | mallId | submoduleTag | version | 描述 | 环境 | configId | 模板 |\n"
        "| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |\n"
    ).format(p=project)


def load_records(jsonl_file):
    records = []
    if jsonl_file.exists():
        for line in jsonl_file.read_text(encoding="utf-8").splitlines():
            line = line.strip()
            if not line:
                continue
            try:
                records.append(json.loads(line))
            except json.JSONDecodeError:
                continue
    return records


def rebuild_markdown(md_file, project, records):
    rows = []
    for idx, r in enumerate(records, start=1):
        rows.append(
            "| {i} | {t} | {p} | {m} | {tag} | {v} | {d} | {e} | {c} | {ts} |".format(
                i=idx,
                t=r.get("timestamp", ""),
                p=r.get("project", ""),
                m=r.get("mallId", ""),
                tag=r.get("submoduleTag", ""),
                v=r.get("version", ""),
                d=r.get("description", ""),
                e=r.get("environment", ""),
                c=r.get("configId", ""),
                ts=r.get("templateStatus", ""),
            )
        )
    content = md_header(project) + "\n".join(rows) + "\n"
    md_file.write_text(content, encoding="utf-8")


def main():
    parser = argparse.ArgumentParser(description="记录小程序发布迭代历史（按项目分文件）")
    parser.add_argument("--project", required=True, help="项目名称")
    parser.add_argument("--mall-id", required=True, help="商场ID")
    parser.add_argument("--submodule-tag", required=True, help="子模块tag")
    parser.add_argument("--version", required=True, help="发布版本号")
    parser.add_argument("--description", default="", help="版本描述")
    parser.add_argument("--environment", default="production", help="环境")
    parser.add_argument("--config-id", default="", help="createTemplate 的 configId")
    parser.add_argument(
        "--template-status",
        default="",
        help="createTemplate 结果，如 success / failed / skipped",
    )
    args = parser.parse_args()

    RELEASE_DIR.mkdir(parents=True, exist_ok=True)
    JSON_DIR.mkdir(parents=True, exist_ok=True)
    slug = slugify(args.project)
    jsonl_file = JSON_DIR / "{}.jsonl".format(slug)
    md_file = RELEASE_DIR / "{}.md".format(slug)

    record = {
        "timestamp": datetime.now().strftime("%Y-%m-%d %H:%M:%S"),
        "project": args.project,
        "mallId": args.mall_id,
        "submoduleTag": args.submodule_tag,
        "version": args.version,
        "description": args.description,
        "environment": args.environment,
        "configId": args.config_id,
        "templateStatus": args.template_status,
    }

    with jsonl_file.open("a", encoding="utf-8") as f:
        f.write(json.dumps(record, ensure_ascii=False) + "\n")

    rebuild_markdown(md_file, args.project, load_records(jsonl_file))

    print("已记录发布：{p} {v} ({e})".format(
        p=record["project"], v=record["version"], e=record["environment"]))
    print("JSONL: {}".format(jsonl_file))
    print("Markdown: {}".format(md_file))
    return 0


if __name__ == "__main__":
    sys.exit(main())