#!/usr/bin/env python3
"""
knowledge-health: 检查 .joycode/ 知识库健康度。
用法见 .joycode/skills/knowledge-health/SKILL.md
"""

import argparse
import json
import os
import re
import sys
from collections import defaultdict
from pathlib import Path

# ============================================================
# 配置
# ============================================================

JOYCODE_DIR = Path(".joycode")
MEMORY_DIR = JOYCODE_DIR / "memory"
RULES_DIR = JOYCODE_DIR / "rules"
SKILLS_DIR = JOYCODE_DIR / "skills"
PENDING_DIR = MEMORY_DIR / "pending"

# ============================================================
# 检查器
# ============================================================

def check_index_drift():
    """检查 MEMORY.md / rules/README.md 索引与实际文件是否一致。"""
    issues = []

    # Memory 索引
    memory_index = MEMORY_DIR / "MEMORY.md"
    if memory_index.exists():
        index_content = memory_index.read_text(encoding='utf-8')
        # 提取索引中引用的文件名（跳过相对路径如 ../rules/README.md）
        referenced = set()
        for m in re.findall(r'\[.*?\]\(([^)]+)\)', index_content):
            if not m.startswith('.') and not m.startswith('/') and m.endswith('.md'):
                referenced.add(m)
        # 实际文件（排除 README、pending 目录）
        actual = set()
        for f in MEMORY_DIR.glob("*.md"):
            if f.name != "MEMORY.md":
                actual.add(f.name)

        orphan_files = actual - referenced - {"MEMORY.md"}
        ghost_refs = referenced - actual

        for f in orphan_files:
            issues.append({
                "severity": "medium",
                "scope": "memory",
                "type": "orphan_file",
                "message": f"memory/{f} 存在但 MEMORY.md 索引未收录",
                "fix": f"在 MEMORY.md 添加 [{f}] 条目，或确认是否应删除",
            })
        for ref in ghost_refs:
            issues.append({
                "severity": "high",
                "scope": "memory",
                "type": "ghost_reference",
                "message": f"MEMORY.md 引用了 {ref} 但文件不存在",
                "fix": f"从 MEMORY.md 删除对 {ref} 的引用，或创建该文件",
            })

    # Rules 索引
    rules_index = RULES_DIR / "README.md"
    if rules_index.exists():
        index_content = rules_index.read_text(encoding='utf-8')
        referenced = set(re.findall(r'`([^`]+\.md)`', index_content))
        actual = set()
        for f in RULES_DIR.glob("*.md"):
            if f.name != "README.md":
                actual.add(f.name)

        orphan_files = actual - referenced - {"README.md"}
        ghost_refs = referenced - actual

        for f in orphan_files:
            issues.append({
                "severity": "medium",
                "scope": "rules",
                "type": "orphan_file",
                "message": f"rules/{f} 存在但 README.md 索引未收录",
                "fix": f"在 rules/README.md 添加 [{f}] 条目",
            })
        for ref in ghost_refs:
            issues.append({
                "severity": "high",
                "scope": "rules",
                "type": "ghost_reference",
                "message": f"rules/README.md 引用了 {ref} 但文件不存在",
                "fix": f"从 rules/README.md 删除对 {ref} 的引用",
            })

    return issues


def check_pending_backlog():
    """检查 pending/ 队列积压。"""
    issues = []
    if not PENDING_DIR.exists():
        return issues

    pending_files = [f for f in PENDING_DIR.glob("*.md") if f.name != "README.md"]
    archived_count = len(list((PENDING_DIR / "archived").glob("*.md"))) if (PENDING_DIR / "archived").exists() else 0

    if len(pending_files) >= 10:
        issues.append({
            "severity": "medium",
            "scope": "pending",
            "type": "backlog",
            "message": f"pending/ 积压 {len(pending_files)} 张待审学习卡（已归档 {archived_count}）",
            "fix": "运行 /skill:consolidate-knowledge 批量审核合并",
        })
    elif len(pending_files) >= 3:
        issues.append({
            "severity": "low",
            "scope": "pending",
            "type": "backlog",
            "message": f"pending/ 有 {len(pending_files)} 张待审学习卡",
            "fix": "建议近期运行 /skill:consolidate-knowledge 审核",
        })

    return issues


def check_memory_staleness():
    """检查 memory 条目是否引用了已不存在的组件/路径。"""
    issues = []

    # 常见组件路径模式
    path_patterns = [
        r'(custom/[^\s/]+/extra/components/[^\s/]+)',
        r'(extra/components/[^\s/]+)',
        r'(custom/[^\s/]+/[^\\\s]+\.js)',
        r'(custom/[^\s/]+/[^\\\s]+\.wxml)',
    ]

    for md_file in MEMORY_DIR.glob("*.md"):
        if md_file.name in ("MEMORY.md",):
            continue
        content = md_file.read_text(encoding='utf-8')
        for pattern in path_patterns:
            matches = re.findall(pattern, content)
            for match in matches:
                path = match.split('(')[0].split('`')[0].strip()
                if not path.startswith('custom/') and not path.startswith('extra/'):
                    continue
                # 检查路径是否存在
                full_path = Path(path)
                if not full_path.exists():
                    # 可能是相对于项目根目录
                    if path.startswith('custom/'):
                        if not Path(path).exists():
                            issues.append({
                                "severity": "medium",
                                "scope": "memory",
                                "type": "stale_reference",
                                "message": f"{md_file.name} 引用路径 {path} 可能已不存在",
                                "fix": f"检查 {path} 是否仍有效，更新或标记为历史参考",
                            })

    # 去重
    seen = set()
    unique_issues = []
    for issue in issues:
        key = issue["message"]
        if key not in seen:
            seen.add(key)
            unique_issues.append(issue)

    return unique_issues


def check_rules_overlap():
    """检查 rules 之间是否有内容重叠。"""
    issues = []
    rules_files = [f for f in RULES_DIR.glob("*.md") if f.name != "README.md" and f.name != "CODING_RULES.md"]

    # 提取每个 rule 的关键词
    rule_keywords = {}
    for rf in rules_files:
        content = rf.read_text(encoding='utf-8').lower()
        # 提取核心关键词
        keywords = set()
        for kw in ["image", "mc-image", "naming", "驼峰", "kebab", "dataset", "data-",
                    "css", "scss", "flex", "gap", "wxml", "text", "template",
                    "js", "import", "esm", "组件", "拆分", "if", "嵌套"]:
            if kw in content:
                keywords.add(kw)
        rule_keywords[rf.name] = keywords

    # 检查重叠
    checked = set()
    for name1, kw1 in rule_keywords.items():
        for name2, kw2 in rule_keywords.items():
            if name1 >= name2:
                continue
            pair = (name1, name2)
            if pair in checked:
                continue
            checked.add(pair)
            overlap = kw1 & kw2
            if len(overlap) >= 3:  # 3 个以上共同关键词才算重叠
                issues.append({
                    "severity": "low",
                    "scope": "rules",
                    "type": "overlap",
                    "message": f"rules/{name1} 和 rules/{name2} 有较多共同关键词: {', '.join(overlap)}",
                    "fix": "检查是否需要合并或明确边界",
                })

    return issues


def check_skill_coverage():
    """检查 skill 覆盖常见任务类型的情况。"""
    issues = []
    if not SKILLS_DIR.exists():
        return issues

    # 常见任务类型与对应 skill
    expected_skills = {
        "创建组件": ["create-custom-component", "config-driven-component"],
        "创建页面": ["create-page"],
        "创建项目": ["create-project"],
        "发布": ["publish-miniprogram", "release-history-tracker"],
        "设计稿转代码": ["figma-to-component", "relay-to-component", "zero-ui-to-code"],
        "查日志": ["query-trace-logs"],
        "复用功能": ["feature-reuse"],
        "自进化": ["capture-learning", "reflect", "consolidate-knowledge", "mining-sessions", "knowledge-health"],
    }

    existing_skills = set()
    for d in SKILLS_DIR.iterdir():
        if d.is_dir() and (d / "SKILL.md").exists():
            existing_skills.add(d.name)

    for task_type, expected in expected_skills.items():
        missing = [s for s in expected if s not in existing_skills]
        if missing:
            issues.append({
                "severity": "low",
                "scope": "skills",
                "type": "coverage_gap",
                "message": f"任务类型 '{task_type}' 缺少 skill: {', '.join(missing)}",
                "fix": f"创建缺失的 skill 或确认是否已通过其他方式覆盖",
            })

    return issues


def check_memory_rules_boundary():
    """检查 memory 和 rules 之间的边界是否清晰。"""
    issues = []

    # rules 应该是普适约束，memory 是特定上下文
    # 简单启发：如果 memory 文件名包含 "规范"/"规则"/"rule" 可能放错了
    for mf in MEMORY_DIR.glob("*.md"):
        if mf.name == "MEMORY.md":
            continue
        if any(kw in mf.name.lower() for kw in ["规范", "规则", "rule", "coding"]):
            issues.append({
                "severity": "medium",
                "scope": "memory",
                "type": "boundary_violation",
                "message": f"memory/{mf.name} 名称暗示可能是普适规则，应考虑移到 rules/",
                "fix": f"检查 {mf.name} 内容，普适约束移到 rules/，特定上下文保留在 memory/",
            })

    return issues


# ============================================================
# 主逻辑
# ============================================================

def run_health_check(scopes):
    """运行健康检查。"""
    all_issues = []

    checkers = {
        "index": check_index_drift,
        "pending": check_pending_backlog,
        "memory": lambda: check_memory_staleness() + check_memory_rules_boundary(),
        "rules": check_rules_overlap,
        "skills": check_skill_coverage,
    }

    if "all" in scopes:
        scopes = list(checkers.keys())

    for scope in scopes:
        if scope in checkers:
            issues = checkers[scope]()
            all_issues.extend(issues)

    return all_issues


def print_report(issues):
    """输出人类可读报告。"""
    print("=" * 70)
    print("  知识库健康检查报告")
    print("=" * 70)
    print()

    if not issues:
        print("✅ 知识库健康度良好，未发现问题。")
        print()
        return

    # 按严重度分组
    by_severity = defaultdict(list)
    for issue in issues:
        by_severity[issue["severity"]].append(issue)

    severity_order = [("high", "🔴 高优先级"), ("medium", "🟡 中优先级"), ("low", "🟢 低优先级")]

    for sev, label in severity_order:
        items = by_severity.get(sev, [])
        if not items:
            continue
        print(f"{label}（{len(items)} 条）")
        print("-" * 50)
        for i, issue in enumerate(items, 1):
            print(f"  [{i}] {issue['type']}")
            print(f"      问题: {issue['message']}")
            print(f"      修复: {issue['fix']}")
            print()
        print()

    # 统计
    print("=" * 70)
    print(f"  总计: {len(issues)} 个问题")
    print(f"  🔴 {len(by_severity.get('high', []))}  |  🟡 {len(by_severity.get('medium', []))}  |  🟢 {len(by_severity.get('low', []))}")
    print()

    if any(i["severity"] == "high" for i in issues):
        print("⚠️ 有高优先级问题，建议优先处理。")
    elif any(i["severity"] == "medium" for i in issues):
        print("📝 有中优先级问题，建议近期处理。")
    else:
        print("✨ 只有低优先级问题，可择机处理。")
    print()


def output_json(issues):
    """输出 JSON。"""
    print(json.dumps(issues, ensure_ascii=False, indent=2))


def fix_issues(issues):
    """自动修复可安全修复的问题（仅索引漂移）。"""
    fixed = []
    for issue in issues:
        if issue["type"] == "orphan_file" and issue["scope"] in ("memory", "rules"):
            # 安全的自动修复：只提示，不自动改（因为需要人工判断内容）
            pass
    return fixed


def main():
    parser = argparse.ArgumentParser(description="检查 .joycode/ 知识库健康度")
    parser.add_argument("--scope", default="all",
                        choices=["all", "memory", "rules", "pending", "index", "skills"],
                        help="检查范围")
    parser.add_argument("--output", default="report", choices=["report", "json"], help="输出格式")
    parser.add_argument("--fix", action="store_true", help="自动修复安全项（暂未实现，仅提示）")

    args = parser.parse_args()

    scopes = [args.scope] if args.scope != "all" else ["all"]
    issues = run_health_check(scopes)

    if args.output == "json":
        output_json(issues)
    else:
        print_report(issues)

    if args.fix:
        fixed = fix_issues(issues)
        if fixed:
            print(f"已自动修复 {len(fixed)} 项")
        else:
            print("（暂无可自动修复的项目，请手动处理）")


if __name__ == "__main__":
    main()
