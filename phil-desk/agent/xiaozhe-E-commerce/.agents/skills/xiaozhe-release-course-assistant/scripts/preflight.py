#!/usr/bin/env python3
"""Run learner environment preflight checks for a XiaoZhe public code root."""

from __future__ import annotations

import argparse
import platform
import re
import shutil
import socket
import subprocess
from pathlib import Path

from check_release_root import agent_versions_root, frontend_root, missing_paths, optional_missing_paths


PLACEHOLDER_VALUES = {
    "",
    "你的模型平台 Key",
    "your-api-key",
    "your_key_here",
    "CHANGE_ME",
    "sk-xxx",
}


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root", nargs="?", default=".", type=Path, help="Public code root.")
    return parser.parse_args()


def run_command(command: list[str]) -> tuple[bool, str]:
    try:
        result = subprocess.run(command, text=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=8)
    except FileNotFoundError:
        return False, "command not found"
    except subprocess.TimeoutExpired:
        return False, "timeout"
    output = result.stdout.strip().splitlines()
    return result.returncode == 0, output[0] if output else ""


def find_python_command() -> tuple[list[str] | None, str]:
    candidates = (
        (["python3.13"], "python3.13"),
        (["py", "-3.13"], "py -3.13"),
        (["python3"], "python3"),
        (["python"], "python"),
    )
    for command, label in candidates:
        executable = shutil.which(command[0])
        if executable:
            return [executable, *command[1:]], label
    return None, ""


def venv_python(root: Path) -> Path:
    if platform.system() == "Windows":
        return root / ".venv" / "Scripts" / "python.exe"
    return root / ".venv" / "bin" / "python"


def parse_version(text: str) -> tuple[int, ...] | None:
    match = re.search(r"(\d+)\.(\d+)(?:\.(\d+))?", text)
    if not match:
        return None
    return tuple(int(part) for part in match.groups(default="0"))


def port_open(port: int) -> bool:
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as sock:
        sock.settimeout(0.3)
        return sock.connect_ex(("127.0.0.1", port)) == 0


def read_env_value(path: Path, key: str) -> str | None:
    if not path.exists():
        return None
    for line in path.read_text(encoding="utf-8", errors="ignore").splitlines():
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        name, sep, value = line.partition("=")
        if sep and name.strip() == key:
            return value.strip().strip("\"'")
    return None


def add(result: list[tuple[str, str, str]], status: str, item: str, detail: str) -> None:
    result.append((status, item, detail))


def main() -> int:
    args = parse_args()
    root = args.root.expanduser().resolve()
    results: list[tuple[str, str, str]] = []

    missing = missing_paths(root)
    if missing:
        add(results, "FAIL", "course code root", "缺少 " + ", ".join(missing) + "；请提供云效/Codeup 课程代码仓根目录。")
    else:
        add(results, "OK", "course code root", f"{root} (云效/Codeup 代码仓)")
        optional_missing = optional_missing_paths(root)
        if optional_missing:
            add(
                results,
                "INFO",
                "course markdown",
                "未随包提供 " + ", ".join(optional_missing) + "；课程导读使用小哲课程助手内置精炼课程地图。",
            )
        if not (root / "docs" / "运行手册.md").exists():
            add(
                results,
                "INFO",
                "runbook",
                "未随公版代码仓提供 docs/运行手册.md；运行指导由小哲课程助手和外部运行手册提供。",
            )

    ok, out = run_command(["docker", "--version"])
    add(results, "OK" if ok else "FAIL", "Docker", out if ok else "未找到 Docker；请安装并启动 Docker Desktop 或 Docker Engine。")

    ok, out = run_command(["docker", "compose", "version"])
    add(results, "OK" if ok else "FAIL", "Docker Compose", out if ok else "Docker Compose 不可用；请确认 Docker Compose plugin 已安装。")

    python_cmd, python_label = find_python_command()
    python_version_ok = False
    if python_cmd:
        ok, out = run_command([*python_cmd, "--version"])
        version = parse_version(out)
        if ok and version and version >= (3, 13, 0):
            python_version_ok = True
            add(results, "OK", "Python", f"{out} ({python_label})")
        else:
            add(results, "FAIL", "Python", f"{out or python_label}；需要 Python 3.13+。")
    else:
        add(results, "FAIL", "Python", "未找到 python；请安装 Python 3.13+。")

    venv_py = venv_python(root)
    if venv_py.exists():
        ok, out = run_command([str(venv_py), "--version"])
        version = parse_version(out)
        if ok and version and version >= (3, 13, 0):
            add(results, "OK", "Python virtualenv", f"{venv_py.relative_to(root)} ({out})")
        else:
            add(results, "FAIL", "Python virtualenv", f"{venv_py.relative_to(root)} 可用性异常；建议删除后重新创建 .venv。")
    elif python_version_ok:
        add(results, "FAIL", "Python virtualenv", "缺少 .venv；请先在课程代码仓根目录创建虚拟环境并安装 requirements.txt。")
    else:
        add(results, "FAIL", "Python virtualenv", "缺少 .venv；需要先安装 Python 3.13+，再创建虚拟环境。")

    ok, out = run_command(["node", "--version"])
    node_version = parse_version(out)
    if ok and node_version and (node_version >= (22, 12, 0) or node_version >= (20, 19, 0) and node_version[0] == 20):
        add(results, "OK", "Node.js", out)
    else:
        add(results, "FAIL", "Node.js", f"{out or '未找到 node'}；调试后台需要 Node.js 20.19+ 或 22.12+。")

    ok, out = run_command(["npm", "--version"])
    add(results, "OK" if ok else "FAIL", "npm", out if ok else "未找到 npm；请安装 Node.js/npm。")

    add(
        results,
        "OK",
        "Java/Maven requirement",
        "release 启动不要求宿主机 Java/Maven；电商后端由 Docker Compose 在容器内构建并运行。",
    )

    for port, label in [(8081, "电商后端"), (8000, "Agent 后端"), (5173, "调试后台")]:
        if port_open(port):
            add(results, "WARN", f"端口 {port}", f"{label} 端口已有监听；如果要重启或换课，先确认是不是旧进程。")
        else:
            add(results, "OK", f"端口 {port}", "当前空闲。")

    versions_root = agent_versions_root(root)
    course_env = versions_root / "course.env"
    course_env_example = versions_root / "course.env.example"
    if not course_env.exists():
        add(results, "FAIL", "course.env", f"缺少 {course_env.relative_to(root)}；从 {course_env_example.relative_to(root)} 复制后填写 AGENT_OPENAI_API_KEY。")
    else:
        key = read_env_value(course_env, "AGENT_OPENAI_API_KEY")
        key_lower = key.lower() if key is not None else ""
        if key in PLACEHOLDER_VALUES or key is None or "你的" in key or "placeholder" in key_lower or key_lower.startswith("sk-test"):
            add(results, "FAIL", "AGENT_OPENAI_API_KEY", "course.env 里的 Key 仍是占位；请填写真实模型平台 Key。")
        else:
            add(results, "OK", "AGENT_OPENAI_API_KEY", "已填写，注意不要截图或分享。")

    frontend_package = frontend_root(root) / "package.json"
    add(
        results,
        "OK" if frontend_package.exists() else "FAIL",
        "frontend package",
        str(frontend_package.relative_to(root)) if frontend_package.exists() else "缺少 frontend/package.json；课程代码仓不完整。",
    )

    print("# 小哲电商课程代码仓环境预检")
    exit_code = 0
    for status, item, detail in results:
        print(f"- [{status}] {item}: {detail}")
        if status == "FAIL":
            exit_code = 1
    failed_items = {item for status, item, _detail in results if status == "FAIL"}
    if exit_code == 0:
        print("\n[OK] 预检没有发现阻塞项。")
    else:
        print("\n[FIX] 先处理 FAIL 项，再启动课程服务。WARN 项通常是提醒你确认是否已有旧服务。")
        if "AGENT_OPENAI_API_KEY" in failed_items or "course.env" in failed_items:
            print("[FIX] 模型 Key 缺失时，不要自动切到离线模式；请先指导用户完成真实 Key 配置：")
            print("      1. 到用户选择的 OpenAI-compatible 模型平台获取 API Key。")
            print(f"      2. 如果缺少 course.env，先复制：cp {course_env_example.relative_to(root)} {course_env.relative_to(root)}")
            print(f"      3. 编辑 {course_env.relative_to(root)}，把 AGENT_OPENAI_API_KEY 替换为真实 Key。")
            print("      4. 不要把 Key 粘贴到聊天、截图、Git 提交或公开日志里。")
            print("      5. 重新运行本预检，通过后再启动 Agent。")
            print("[FIX] 只有用户明确要求离线/无模型/禁用 LLM 时，才可用 AGENT_COURSE_DISABLE_LLM=1 启动。")
        if "Python virtualenv" in failed_items:
            print("[FIX] 课程 Python 运行优先使用仓库内虚拟环境，不直接使用系统 Python 跑后端。")
            if platform.system() == "Windows":
                print("      1. 在课程代码仓根目录执行：py -3.13 -m venv .venv")
                print("      2. 安装依赖：.venv\\Scripts\\python -m pip install -r requirements.txt")
            else:
                base_python = python_label if python_version_ok and python_label else "python3.13"
                print(f"      1. 在课程代码仓根目录执行：{base_python} -m venv .venv")
                print("      2. 安装依赖：.venv/bin/python -m pip install -r requirements.txt")
            print("      3. 之后启动各课 Agent 时使用 .venv 里的 python。")
        launcher = "py -3.13" if platform.system() == "Windows" else "python3"
        print("[FIX] 如果 FAIL 项是 Docker/Python/Node/npm 等基础环境缺失，先运行：")
        print(f"      {launcher} scripts/install_prereqs.py --dry-run")
        print(f"      确认计划无误并征得用户同意后，才可运行：{launcher} scripts/install_prereqs.py --yes")
        print("[FIX] macOS 使用 Homebrew 计划；Windows 使用 winget 计划；Linux 输出发行版相关手动步骤。")
        print("[FIX] 宿主机 Java/Maven 不是 release 启动必需项；只有做源码级本地验证时才单独检查或安装。")
    return exit_code


if __name__ == "__main__":
    raise SystemExit(main())
