"""命令行生成 bcrypt 密码哈希。用法：uv run python -m scripts.gen_password_hash <明文>"""
import sys
from core.security import hash_password


def main() -> None:
    if len(sys.argv) < 2:
        print("用法: python -m scripts.gen_password_hash <明文密码>", file=sys.stderr)
        sys.exit(1)
    print(hash_password(sys.argv[1]))


if __name__ == "__main__":
    main()
