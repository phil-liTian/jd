#!/usr/bin/env python3
"""解析 Outlook for Mac 导出的 .olm 存档文件，输出邮件 JSON。

.olm 是 zip 容器，内含：
- 旧版格式：message_XXXXX.eml（RFC 822）
- 新版格式：message_XXXXX.xml（Outlook XML，邮件内容在 <OPFMessageCopyBody> 标签里）

依赖仅 Python 标准库。
"""
import argparse
import email
import email.policy
import email.utils
import email.header
import html
import json
import os
import re
import sys
import xml.etree.ElementTree as ET
import zipfile
import tarfile
from datetime import datetime, timedelta, timezone


def decode_header_value(raw):
    if raw is None:
        return ""
    try:
        parts = email.header.decode_header(raw)
        out = []
        for text, enc in parts:
            if isinstance(text, bytes):
                try:
                    out.append(text.decode(enc or "utf-8", errors="replace"))
                except (LookupError, TypeError):
                    out.append(text.decode("utf-8", errors="replace"))
            else:
                out.append(text)
        return "".join(out)
    except Exception:
        return str(raw)


def strip_html(html_str):
    """极简去标签：去掉 <script/style> 块 + 所有标签 + 折叠空白。"""
    html_str = re.sub(r"<(script|style)[^>]*>.*?</\1>", "", html_str, flags=re.S | re.I)
    html_str = re.sub(r"<[^>]+>", "", html_str)
    html_str = html.unescape(html_str)
    html_str = re.sub(r"\s+", " ", html_str)
    return html_str.strip()


def decode_part(part):
    payload = part.get_payload(decode=True)
    if payload is None:
        return ""
    charset = part.get_content_charset() or "utf-8"
    try:
        return payload.decode(charset, errors="replace")
    except (LookupError, TypeError):
        return payload.decode("utf-8", errors="replace")


def get_body_from_eml(msg):
    """从 email.message.Message 提取纯文本正文。"""
    if msg.is_multipart():
        text_part = None
        html_part = None
        for part in msg.walk():
            ctype = part.get_content_type()
            disp = part.get_content_disposition()
            if disp == "attachment":
                continue
            if ctype == "text/plain" and text_part is None:
                text_part = part
            elif ctype == "text/html" and html_part is None:
                html_part = part
        if text_part is not None:
            return decode_part(text_part)
        if html_part is not None:
            return strip_html(decode_part(html_part))
        return ""
    else:
        body = decode_part(msg)
        if msg.get_content_type() == "text/html":
            return strip_html(body)
        return body


def parse_eml(eml_bytes):
    msg = email.message_from_bytes(eml_bytes, policy=email.policy.default)
    subject = decode_header_value(msg.get("Subject"))
    from_raw = decode_header_value(msg.get("From"))
    to_raw = decode_header_value(msg.get("To"))
    date_raw = msg.get("Date")
    received = None
    if date_raw:
        try:
            dt = email.utils.parsedate_to_datetime(date_raw)
            received = dt.astimezone(timezone.utc).isoformat() if dt else None
        except Exception:
            received = None
    body = get_body_from_eml(msg)
    return {
        "subject": subject,
        "from": from_raw,
        "to": to_raw,
        "received": received,
        "date_raw": date_raw,
        "body_preview": body[:300],
        "body": body,
    }


# Outlook XML 命名空间
OPF_NS = "{http://schemas.microsoft.com/office/outlook/15/thread/email}"
ROOT_NS = "{http://www.microsoft.com/office/outlook/thread/format}'"


def parse_opf_xml(xml_bytes):
    """解析新版 Outlook XML 邮件格式。"""
    try:
        root = ET.fromstring(xml_bytes)
    except ET.ParseError as e:
        raise ValueError(f"XML 解析失败: {e}")

    # 容错：尝试带命名空间和不带命名空间两种
    def find_text(tag):
        for elem in root.iter():
            local = elem.tag.split("}")[-1]
            if local == tag:
                return elem.text or ""
        return ""

    subject = find_text("OPFMessageCopySubject")
    if not subject:
        subject = find_text("Subject")
    from_raw = find_text("OPFMessageCopySenderAddress")
    if not from_raw:
        from_raw = find_text("Sender")
    to_raw = find_text("OPFMessageCopyToAddresses") or find_text("To")
    cc_raw = find_text("OPFMessageCopyCcAddresses") or ""

    date_raw = find_text("OPFMessageCopySentTime") or find_text("SentTime")
    if not date_raw:
        date_raw = find_text("ExchangeServerLastModifiedTime")
    received = None
    if date_raw:
        try:
            dt = datetime.fromisoformat(date_raw.replace("Z", "+00:00"))
            received = dt.astimezone(timezone.utc).isoformat()
        except Exception:
            received = None

    body_html = find_text("OPFMessageCopyBody")
    if body_html:
        body_html = html.unescape(body_html)
        body = strip_html(body_html)
    else:
        body = find_text("Body") or ""

    return {
        "subject": subject,
        "from": from_raw,
        "to": to_raw,
        "cc": cc_raw,
        "received": received,
        "date_raw": date_raw,
        "body_preview": body[:300],
        "body": body,
    }


def iter_messages_from_olm(path):
    """流式遍历 .olm 中所有邮件文件（.eml 或 message_*.xml）。"""
    with open(path, "rb") as f:
        magic = f.read(4)
    if magic[:4] == b"PK\x03\x04":
        container = "zip"
    elif magic[:2] == b"\x1f\x8b":
        container = "tar"
    else:
        try:
            with tarfile.open(path, "r:*") as _:
                container = "tar"
        except Exception:
            container = "zip"

    if container == "zip":
        with zipfile.ZipFile(path, "r") as zf:
            for name in zf.namelist():
                lower = name.lower()
                if lower.endswith(".eml"):
                    with zf.open(name) as ef:
                        yield name, "eml", ef.read()
                elif lower.endswith(".xml") and "message_" in lower:
                    with zf.open(name) as ef:
                        yield name, "xml", ef.read()
    else:
        with tarfile.open(path, "r:*") as tar:
            for member in tar:
                if not member.isfile():
                    continue
                name = member.name
                lower = name.lower()
                if lower.endswith(".eml"):
                    f = tar.extractfile(member)
                    if f:
                        yield name, "eml", f.read()
                elif lower.endswith(".xml") and "message_" in lower:
                    f = tar.extractfile(member)
                    if f:
                        yield name, "xml", f.read()


def get_quarter_range(quarter_arg, now=None):
    """根据 --quarter 参数计算季度的 [start, end) 时间范围。

    quarter_arg 格式：
    - "current"：当前季度（从季度起点到 now）
    - "prev"：上一个完整季度
    - "Q1"/"Q2"/"Q3"/"Q4"：当年的指定季度（未结束则到 now，已结束则到季度末）
    - "2026Q3"：指定年份和季度
    - "last"：最近一个已完成季度
    """
    if now is None:
        now = datetime.now(timezone.utc)
    now = now.astimezone(timezone.utc)

    def quarter_start(year, q):
        month = (q - 1) * 3 + 1
        return datetime(year, month, 1, tzinfo=timezone.utc)

    def quarter_end(year, q):
        start = quarter_start(year, q)
        if q == 4:
            return datetime(year + 1, 1, 1, tzinfo=timezone.utc)
        return datetime(year, q * 3 + 1, 1, tzinfo=timezone.utc)

    arg = quarter_arg.strip().lower()

    if arg in ("current", "curr", "now"):
        q = (now.month - 1) // 3 + 1
        start = quarter_start(now.year, q)
        end = now
    elif arg in ("prev", "previous", "last"):
        q = (now.month - 1) // 3 + 1
        if q == 1:
            prev_year, prev_q = now.year - 1, 4
        else:
            prev_year, prev_q = now.year, q - 1
        start = quarter_start(prev_year, prev_q)
        end = quarter_end(prev_year, prev_q)
    else:
        m = re.match(r"^(?:(\d{4})?)q?([1-4])$", arg)
        if m:
            year = int(m.group(1)) if m.group(1) else now.year
            q = int(m.group(2))
            start = quarter_start(year, q)
            qend = quarter_end(year, q)
            end = min(qend, now) if qend > now else qend
        else:
            raise ValueError(f"无效的 quarter 参数: {quarter_arg}")

    return start, end


def main():
    ap = argparse.ArgumentParser(description="解析 Outlook for Mac .olm 存档")
    ap.add_argument("olm_path", help=".olm 文件路径")
    ap.add_argument("--days", type=int, default=30, help="只取最近 N 天邮件（0 表示全部，默认 30）")
    ap.add_argument("--quarter", default="", help="按季度过滤：current/prev/Q1-Q4/2026Q3。设置后忽略 --days")
    ap.add_argument("--top", type=int, default=50, help="最多输出条数")
    ap.add_argument("--folder", default="", help="文件夹关键字过滤（路径包含即保留）")
    ap.add_argument("--preview-only", action="store_true", help="只输出 body_preview，不含完整正文")
    ap.add_argument("--all-folders", action="store_true", help="包含所有文件夹（默认只取已发送邮件）")
    ap.add_argument("--include-deleted", action="store_true", help="包含已删除邮件（默认排除）")
    ap.add_argument("--include-junk", action="store_true", help="包含垃圾邮件（默认排除）")
    args = ap.parse_args()

    if not os.path.isfile(args.olm_path):
        print(f"[FAIL] 文件不存在: {args.olm_path}", file=sys.stderr)
        sys.exit(1)

    start = None
    end = None
    if args.quarter:
        try:
            start, end = get_quarter_range(args.quarter)
        except ValueError as e:
            print(f"[FAIL] {e}", file=sys.stderr)
            sys.exit(1)
        cutoff = start
        upper_bound = end
    else:
        cutoff = datetime.now(timezone.utc) - timedelta(days=args.days) if args.days > 0 else None
        upper_bound = None

    messages = []
    total = 0
    skipped_by_date = 0
    skipped_by_folder = 0
    skipped_by_filter = 0
    parse_errors = 0

    for name, kind, data in iter_messages_from_olm(args.olm_path):
        total += 1
        lower_name = name.lower()

        if args.all_folders:
            # 显式要求全部文件夹：仅排除已删除/垃圾（除非另行打开）
            if (not args.include_deleted and ("已删除" in name or "deleted" in lower_name)):
                skipped_by_filter += 1
                continue
            if not args.include_junk and ("垃圾" in name or "junk" in lower_name):
                skipped_by_filter += 1
                continue
            if args.folder and args.folder.lower() not in lower_name:
                skipped_by_folder += 1
                continue
        else:
            # 默认：只取已发送邮件/发件箱
            if not ("已发送" in name or "发件箱" in name or "sent" in lower_name or "outbox" in lower_name):
                skipped_by_folder += 1
                continue

        try:
            if kind == "eml":
                m = parse_eml(data)
            else:
                m = parse_opf_xml(data)
        except Exception as e:
            parse_errors += 1
            print(f"[WARN] 解析失败 {name}: {e}", file=sys.stderr)
            continue

        if cutoff and m["received"]:
            try:
                dt = datetime.fromisoformat(m["received"].replace("Z", "+00:00"))
                if dt < cutoff:
                    skipped_by_date += 1
                    continue
                if upper_bound and dt > upper_bound:
                    skipped_by_date += 1
                    continue
            except Exception:
                pass

        m["source_path"] = name
        m["format"] = kind
        if args.preview_only:
            m.pop("body", None)
        messages.append(m)

    messages.sort(key=lambda x: x.get("received") or "", reverse=True)
    if args.top > 0 and len(messages) > args.top:
        messages = messages[:args.top]

    filter_info = {
        "days": args.days,
        "top": args.top,
        "folder": args.folder or None,
        "preview_only": args.preview_only,
        "all_folders": args.all_folders,
        "include_deleted": args.include_deleted,
        "include_junk": args.include_junk,
    }
    if args.quarter:
        filter_info["quarter"] = args.quarter
        filter_info["quarter_start"] = start.isoformat() if start else None
        filter_info["quarter_end"] = end.isoformat() if end else None

    output = {
        "source_file": args.olm_path,
        "fetched_at": datetime.now(timezone.utc).isoformat(),
        "total_messages_in_archive": total,
        "filtered_out_by_folder": skipped_by_folder,
        "filtered_out_by_filter": skipped_by_filter,
        "filtered_out_by_date": skipped_by_date,
        "parse_errors": parse_errors,
        "returned_count": len(messages),
        "filter": filter_info,
        "messages": messages,
    }
    json.dump(output, sys.stdout, ensure_ascii=False, indent=2)
    print()


if __name__ == "__main__":
    main()
