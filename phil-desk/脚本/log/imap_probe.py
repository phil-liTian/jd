#!/usr/bin/env python3
"""IMAP 探针：验证京东企业邮箱能否用 IMAP+密码登录。"""
import imaplib
import getpass
import sys

HOST = "outlook.office365.com"
PORT = 993

def main():
    email = input("邮箱: ").strip()
    if not email:
        print("邮箱不能为空"); sys.exit(1)
    pwd = getpass.getpass("密码或应用专用密码（输入不可见）: ")
    if not pwd:
        print("密码不能为空"); sys.exit(1)

    print(f"\n连接 {HOST}:{PORT} ...")
    try:
        M = imaplib.IMAP4_SSL(HOST, PORT)
    except Exception as e:
        print(f"[FAIL] 无法建立连接: {e}"); sys.exit(2)

    print("连接成功，尝试 LOGIN ...")
    try:
        typ, data = M.login(email, pwd)
    except imaplib.IMAP4.error as e:
        print(f"[FAIL] 登录被拒绝: {e}")
        print("\n=> 基本认证被禁用，需要走 Graph API + OAuth 路线。")
        M.logout(); sys.exit(3)
    except Exception as e:
        print(f"[FAIL] 登录异常: {e}"); M.logout(); sys.exit(4)

    print(f"[OK] 登录成功: {typ} {data}")
    try:
        typ, data = M.select("INBOX", readonly=True)
        print(f"INBOX 选择: {typ}，邮件数: {data[0].decode() if data else '?'}")
        typ, data = M.search(None, "ALL")
        ids = data[0].split()
        print(f"收件箱共 {len(ids)} 封邮件")
        if ids:
            latest = ids[-1]
            typ, msg = M.fetch(latest, "(BODY[HEADER.FIELDS (FROM SUBJECT DATE)])")
            print(f"最新一封头部:\n{msg[0][1].decode(errors='replace') if msg else '?'}")
    except Exception as e:
        print(f"[WARN] 读邮件失败（但登录已成功）: {e}")
    finally:
        M.logout()

if __name__ == "__main__":
    main()
