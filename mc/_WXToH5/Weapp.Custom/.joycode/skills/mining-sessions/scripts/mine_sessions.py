#!/usr/bin/env python3
"""
mining-sessions: 扫描 pi / Claude Code / JC 历史会话，挖掘纠正/报错/重复犯错模式。
用法见 .joycode/skills/mining-sessions/SKILL.md
"""

import argparse
import glob
import json
import os
import re
import sys
from collections import Counter, defaultdict
from datetime import datetime, timedelta, timezone
from pathlib import Path

# ============================================================
# 配置
# ============================================================

HOME = Path.home()

# 三个 agent 的会话目录
SESSION_DIRS = {
    "pi": HOME / ".pi" / "agent" / "sessions",
    "claude": HOME / ".claude" / "projects",
    "jc": HOME / ".joycode" / "transcripts",
}

# 纠正信号词（中英文）
CORRECTION_SIGNALS = [
    # 中文
    "不对", "不是这样", "应该是", "错了", "别这样", "不要这样",
    "又犯了", "上次说过", "之前说过", "不是说", "不是让你",
    "回滚", "撤销", "revert", "不对吧", "搞错了",
    "缺少", "漏了", "忘了", "没加", "没写",
    # 英文
    "no, ", "wrong", "should be", "not like that", "don't",
    "incorrect", "missing", "forgot to",
]

# 构建报错信号（按优先级，避免大小写重复）
BUILD_ERROR_SIGNALS = [
    "eslint", "Error: ", "TypeError", "SyntaxError",
    "exit 1", "✖",
    "wxa audit", "audit failed",
]

# 需要提取上下文的窗口大小（纠正前后多少条消息）
CONTEXT_WINDOW = 3

# ============================================================
# 会话解析器（适配三种格式）
# ============================================================

def parse_pi_session(filepath):
    """解析 pi 会话 JSONL。格式: {"type":"message","message":{"role":"user","content":[{"type":"text","text":"..."}]}}"""
    messages = []
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if not line:
                    continue
                try:
                    obj = json.loads(line)
                except json.JSONDecodeError:
                    continue
                if obj.get("type") != "message":
                    continue
                msg = obj.get("message", {})
                role = msg.get("role", "")
                content = msg.get("content", "")
                text = extract_text(content)
                if not text:
                    continue
                messages.append({
                    "role": role,
                    "text": text,
                    "timestamp": obj.get("timestamp", ""),
                })
    except Exception as e:
        pass
    return messages


def parse_claude_session(filepath):
    """解析 Claude Code 会话 JSONL。格式: {"type":"user","message":{"role":"user","content":"..."}}"""
    messages = []
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if not line:
                    continue
                try:
                    obj = json.loads(line)
                except json.JSONDecodeError:
                    continue
                msg_type = obj.get("type", "")
                if msg_type not in ("user", "assistant"):
                    continue
                msg = obj.get("message", {})
                role = msg.get("role", msg_type)
                content = msg.get("content", "")
                text = extract_text(content)
                if not text:
                    continue
                messages.append({
                    "role": role,
                    "text": text,
                    "timestamp": obj.get("timestamp", ""),
                    "cwd": obj.get("cwd", ""),
                })
    except Exception as e:
        pass
    return messages


def parse_jc_session(filepath):
    """解析 JC 会话 JSONL。格式: {"type":"message","role":"user","content":[{"type":"input_text","text":"..."}]}"""
    messages = []
    try:
        with open(filepath, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if not line:
                    continue
                try:
                    obj = json.loads(line)
                except json.JSONDecodeError:
                    continue
                if obj.get("type") != "message":
                    continue
                role = obj.get("role", "")
                content = obj.get("content", [])
                text = extract_text(content)
                if not text:
                    continue
                messages.append({
                    "role": role,
                    "text": text,
                    "timestamp": "",
                })
    except Exception as e:
        pass
    return messages


def extract_text(content):
    """从 content 字段提取纯文本，适配字符串和数组两种格式。"""
    if isinstance(content, str):
        return content.strip()
    if isinstance(content, list):
        parts = []
        for item in content:
            if isinstance(item, dict):
                text = item.get("text", "") or item.get("input_text", "") or ""
                if text:
                    parts.append(text)
            elif isinstance(item, str):
                parts.append(item)
        return " ".join(parts).strip()
    return ""


# ============================================================
# 信号检测
# ============================================================

def detect_corrections(messages):
    """检测用户纠正消息，返回纠正点列表。"""
    corrections = []
    for i, msg in enumerate(messages):
        if msg["role"] != "user":
            continue
        text = msg["text"]
        # 跳过命令和环境上下文
        if text.startswith("/") or text.startswith("<environment_context"):
            continue
        # 检测纠正信号
        matched_signals = []
        for signal in CORRECTION_SIGNALS:
            if signal.lower() in text.lower():
                matched_signals.append(signal)
        if not matched_signals:
            continue
        # 提取上下文（前 N 条消息 + 本条）
        start = max(0, i - CONTEXT_WINDOW)
        context_before = [m for m in messages[start:i] if m["role"] in ("user", "assistant")]
        corrections.append({
            "index": i,
            "signals": matched_signals,
            "text": text[:500],  # 截断
            "context_before": [m["text"][:300] for m in context_before[-2:]],
        })
    return corrections


def detect_build_errors(messages):
    """检测构建报错（主要在 assistant 的工具输出中）。
    去重：信号统一转小写比较，避免 failed/Failed 重复。
    """
    errors = []
    seen_signals = set()
    for i, msg in enumerate(messages):
        text_lower = msg["text"].lower()
        matched = []
        for s in BUILD_ERROR_SIGNALS:
            if s.lower() in text_lower:
                matched.append(s)
        if not matched:
            continue
        # 排除正常的成功消息
        if any(skip in text_lower for skip in ["no errors", "0 errors", "passed", "success", "✓", "done"]):
            continue
        # 只保留真正含 error/fail/exit 1 的
        has_real_error = any(
            kw in text_lower
            for kw in ["error", "fail", "exit 1", "✖", "eslint"]
            for s in matched
            if kw in s.lower()
        )
        if not has_real_error:
            continue
        errors.append({
            "index": i,
            "signals": matched,
            "text": msg["text"][:400],
            "role": msg["role"],
        })
    return errors


# ============================================================
# 会话发现
# ============================================================

def find_sessions(agent, project_filter, days):
    """发现指定 agent 的会话文件，按项目和时间过滤。"""
    session_dir = SESSION_DIRS.get(agent)
    if not session_dir or not session_dir.exists():
        return []

    cutoff = datetime.now(timezone.utc) - timedelta(days=days)
    sessions = []

    for filepath in session_dir.rglob("*.jsonl"):
        # 项目过滤
        path_str = str(filepath)
        if project_filter.lower() not in path_str.lower():
            # 对于 pi，cwd 在会话内容里，后面再过滤
            pass

        # 时间过滤（用文件修改时间）
        try:
            mtime = datetime.fromtimestamp(filepath.stat().st_mtime, tz=timezone.utc)
            if mtime < cutoff:
                continue
        except Exception:
            continue

        sessions.append(filepath)

    return sessions


def session_matches_project(messages, project_filter):
    """检查会话内容是否涉及目标项目（通过 cwd 或内容关键词）。"""
    project_lower = project_filter.lower()
    for msg in messages[:10]:  # 只看前 10 条
        if "cwd" in msg:
            if project_lower in msg["cwd"].lower():
                return True
        # JC 的环境上下文里有 cwd
        if project_lower in msg["text"][:500].lower():
            return True
    return False


# ============================================================
# 主挖掘逻辑
# ============================================================

def mine_sessions(agents, project_filter, days):
    """挖掘所有指定 agent 的会话。"""
    all_corrections = []
    all_errors = []
    stats = {
        "total_sessions": 0,
        "scanned_sessions": 0,
        "by_agent": defaultdict(lambda: {"sessions": 0, "corrections": 0, "errors": 0}),
        "signal_frequency": Counter(),
        "repeated_patterns": defaultdict(list),
    }

    for agent in agents:
        session_files = find_sessions(agent, project_filter, days)
        parser = {
            "pi": parse_pi_session,
            "claude": parse_claude_session,
            "jc": parse_jc_session,
        }[agent]

        for filepath in session_files:
            stats["total_sessions"] += 1
            messages = parser(filepath)
            if not messages:
                continue

            # 项目过滤
            if not session_matches_project(messages, project_filter):
                continue

            stats["scanned_sessions"] += 1
            stats["by_agent"][agent]["sessions"] += 1

            # 检测纠正
            corrections = detect_corrections(messages)
            for c in corrections:
                c["agent"] = agent
                c["session_file"] = filepath.name
                all_corrections.append(c)
                stats["by_agent"][agent]["corrections"] += 1
                for s in c["signals"]:
                    stats["signal_frequency"][s] += 1
                    stats["repeated_patterns"][s].append({
                        "agent": agent,
                        "session": filepath.name,
                        "text": c["text"][:200],
                    })

            # 检测报错
            errors = detect_build_errors(messages)
            for e in errors:
                e["agent"] = agent
                e["session_file"] = filepath.name
                all_errors.append(e)
                stats["by_agent"][agent]["errors"] += 1

    return all_corrections, all_errors, stats


# ============================================================
# 候选学习卡生成
# ============================================================

def generate_candidate_cards(corrections, errors, stats):
    """从高频纠正和报错生成候选学习卡。"""
    cards = []

    # 高频纠正信号 → 候选卡
    for signal, count in stats["signal_frequency"].most_common():
        if count < 2:  # 只看出现 2 次以上的
            continue
        instances = stats["repeated_patterns"][signal][:5]  # 取前 5 个实例
        card = {
            "trigger": "repeated_mistake" if count >= 3 else "user_correction",
            "signal": signal,
            "frequency": count,
            "confidence": "high" if count >= 3 else "medium",
            "instances": instances,
            "proposed_target": "rules/ or memory/ (需 consolidate-knowledge 判断)",
            "note": f"信号 '{signal}' 在 {count} 次会话中出现，建议检查是否 rules 有缺口",
        }
        cards.append(card)

    # 构建报错 → 候选卡（信号统一小写去重）
    error_counter = Counter()
    for e in errors:
        for s in e["signals"]:
            # 统一 key，避免大小写重复
            key = s.lower().strip()
            error_counter[key] += 1
    for signal, count in error_counter.most_common(10):
        if count < 2:
            continue
        card = {
            "trigger": "build_failure",
            "signal": signal,
            "frequency": count,
            "confidence": "medium",
            "proposed_target": "rules/ (构建相关通常归 rules)",
            "note": f"构建报错信号 '{signal}' 出现 {count} 次",
        }
        cards.append(card)

    return cards


# ============================================================
# 输出
# ============================================================

def print_summary(corrections, errors, stats, cards):
    """输出摘要报告。"""
    print("=" * 70)
    print("  会话挖掘报告 — Agent 自进化")
    print("=" * 70)
    print()

    print("📊 扫描概况")
    print(f"  总会话文件: {stats['total_sessions']}")
    print(f"  项目相关会话: {stats['scanned_sessions']}")
    print(f"  检测到纠正: {len(corrections)}")
    print(f"  检测到报错: {len(errors)}")
    print()

    print("📋 按 Agent 分布")
    for agent, data in stats["by_agent"].items():
        if data["sessions"] > 0:
            print(f"  {agent:10s}  会话 {data['sessions']:3d}  纠正 {data['corrections']:3d}  报错 {data['errors']:3d}")
    print()

    print("🔥 高频纠正信号（出现 2+ 次）")
    if not stats["signal_frequency"]:
        print("  （未检测到高频纠正信号）")
    for signal, count in stats["signal_frequency"].most_common(20):
        if count < 2:
            break
        bar = "█" * min(count, 30)
        print(f"  {signal:20s} {count:3d} 次  {bar}")
    print()

    print("📝 候选学习卡（共 {} 条）".format(len(cards)))
    print("-" * 70)
    for i, card in enumerate(cards, 1):
        print(f"\n  [{i}] trigger: {card['trigger']}  |  confidence: {card['confidence']}")
        print(f"      信号: {card['signal']}  |  频次: {card['frequency']}")
        print(f"      归属: {card['proposed_target']}")
        print(f"      说明: {card['note']}")
        if "instances" in card and card["instances"]:
            print(f"      实例:")
            for inst in card["instances"][:3]:
                text = inst["text"].replace("\n", " ")[:120]
                print(f"        [{inst['agent']}] {text}")
    print()
    print("-" * 70)
    print()
    print("💡 建议下一步:")
    print("  1. 人工审核上述候选学习卡")
    print("  2. 运行 /skill:consolidate-knowledge 合并有价值的条目")
    print("  3. 高频信号说明 rules 可能有缺口，优先补 rules")
    print()


def print_cards(cards):
    """仅输出候选学习卡。"""
    for i, card in enumerate(cards, 1):
        print(f"--- 候选卡 {i} ---")
        print(f"trigger: {card['trigger']}")
        print(f"signal: {card['signal']}")
        print(f"frequency: {card['frequency']}")
        print(f"confidence: {card['confidence']}")
        print(f"proposed_target: {card['proposed_target']}")
        print(f"note: {card['note']}")
        if "instances" in card:
            for inst in card["instances"][:3]:
                text = inst["text"].replace("\n", " ")[:150]
                print(f"  instance [{inst['agent']}]: {text}")
        print()


def output_json(corrections, errors, stats, cards):
    """输出 JSON。"""
    output = {
        "summary": {
            "total_sessions": stats["total_sessions"],
            "scanned_sessions": stats["scanned_sessions"],
            "total_corrections": len(corrections),
            "total_errors": len(errors),
            "by_agent": {k: dict(v) for k, v in stats["by_agent"].items()},
        },
        "signal_frequency": dict(stats["signal_frequency"].most_common(30)),
        "candidate_cards": cards,
    }
    print(json.dumps(output, ensure_ascii=False, indent=2))


def write_pending(cards):
    """把候选学习卡写入 pending/ 目录。"""
    pending_dir = Path(".joycode/memory/pending")
    pending_dir.mkdir(parents=True, exist_ok=True)
    today = datetime.now().strftime("%Y-%m-%d")
    written = []
    for i, card in enumerate(cards, 1):
        filename = f"{today}-mined-{card['signal'].replace(' ', '-')}-{i}.md"
        filepath = pending_dir / filename
        # 避免重复
        if filepath.exists():
            continue
        content = f"""---
timestamp: {datetime.now().isoformat()}
trigger: {card['trigger']}
confidence: {card['confidence']}
status: pending
agent: mined
source: mining-sessions
---

# 挖掘发现：{card['signal']}（频次 {card['frequency']}）

## 上下文

通过 mining-sessions 脚本扫描历史会话自动发现。

## 错误模式

信号 "{card['signal']}" 在 {card['frequency']} 次会话中出现。
{card['note']}

## 实例

"""
        if "instances" in card:
            for inst in card["instances"][:5]:
                text = inst["text"].replace("\n", " ")[:200]
                content += f"- [{inst['agent']}] {inst['session']}: {text}\n"
        content += f"""
## 归属判断

proposed_target: {card['proposed_target']}
reasoning: 高频出现说明 rules/memory 可能有缺口，需 consolidate-knowledge 判断具体归属

## 备注

此卡由 mining-sessions 脚本自动生成，需人工审核确认。
"""
        filepath.write_text(content, encoding='utf-8')
        written.append(str(filepath))
    return written


# ============================================================
# 主入口
# ============================================================

def main():
    parser = argparse.ArgumentParser(
        description="挖掘 pi / Claude Code / JC 历史会话中的纠正和报错模式"
    )
    parser.add_argument("--days", type=int, default=30, help="扫描近 N 天的会话（默认 30）")
    parser.add_argument("--agent", choices=["pi", "claude", "jc", "all"], default="all", help="选择 agent（默认 all）")
    parser.add_argument("--output", choices=["summary", "cards", "json"], default="summary", help="输出格式")
    parser.add_argument("--project", default="weapp", help="项目关键词过滤（默认 weapp）")
    parser.add_argument("--write-pending", action="store_true", help="把候选卡写入 pending/ 目录")
    parser.add_argument("--verbose", action="store_true", help="详细输出")

    args = parser.parse_args()

    agents = ["pi", "claude", "jc"] if args.agent == "all" else [args.agent]

    if args.verbose:
        print(f"扫描 agent: {agents}", file=sys.stderr)
        print(f"项目过滤: {args.project}", file=sys.stderr)
        print(f"天数: {args.days}", file=sys.stderr)

    print("🔍 正在扫描会话...", file=sys.stderr)
    corrections, errors, stats = mine_sessions(agents, args.project, args.days)

    if args.verbose:
        print(f"扫描完成: {stats['scanned_sessions']} 个会话", file=sys.stderr)

    cards = generate_candidate_cards(corrections, errors, stats)

    if args.output == "summary":
        print_summary(corrections, errors, stats, cards)
    elif args.output == "cards":
        print_cards(cards)
    elif args.output == "json":
        output_json(corrections, errors, stats, cards)

    if args.write_pending and cards:
        written = write_pending(cards)
        if written:
            print(f"\n✅ 已写入 {len(written)} 张候选卡到 pending/:")
            for w in written:
                print(f"  {w}")
        else:
            print("\n（无新候选卡需写入）")


if __name__ == "__main__":
    main()
