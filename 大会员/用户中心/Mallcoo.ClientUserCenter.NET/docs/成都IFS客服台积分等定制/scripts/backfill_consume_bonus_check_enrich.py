# -*- coding: utf-8 -*-
"""一次性：核查记录冗余回填 + 补建索引（测试库 SP_UserCenter）。

对齐 ConsumeBonusCheckSub.EnrichFromSourceAsync：
  TradeID → Consume.RefID → Cs(IncNo) / Pos(ID)
  照片 ← Consume.ConsumePhotoList
  补录时间/人 ← 业务表 CreateTime/Approver（失败回退 CBH）
  模板 ← ShopReceiptTemplate 当前有效快照
"""
from __future__ import annotations

import sys
from datetime import datetime

from pymongo import ASCENDING, DESCENDING, MongoClient

URI = (
    "mongodb://mallcooroot:9AyNvBwnDj@master-t.usercenter.mongo:29003/"
    "?authSource=admin"
)
DB_NAME = "SP_UserCenter"

# ConsBonusOrigin
ORIGIN_CS = 3  # CRMRecord
ORIGIN_POS = 4  # PhotoBonus
STATUS_NORMAL = 1


def ensure_indexes(db) -> None:
    col = db["ConsumeBonusCheckRecord"]
    existing = {i["name"] for i in col.list_indexes()}
    name = "ix_mallid_status_recordcreatetime"
    if name not in existing:
        col.create_index(
            [("MallID", ASCENDING), ("CheckStatus", ASCENDING), ("RecordCreateTime", DESCENDING)],
            name=name,
            background=True,
        )
        print(f"[index] created {name}")
    else:
        print(f"[index] exists {name}")

    cs = db["CsTicketBonus"]
    cs_existing = {i["name"] for i in cs.list_indexes()}
    cs_name = "ix_mallid_csticketbonusincno"
    if cs_name not in cs_existing:
        cs.create_index(
            [("MallID", ASCENDING), ("CsTicketBonusIncNo", ASCENDING)],
            name=cs_name,
            background=True,
        )
        print(f"[index] created CsTicketBonus.{cs_name}")
    else:
        print(f"[index] exists CsTicketBonus.{cs_name}")


def enrich_one(db, rec: dict) -> dict:
    """返回 $set 字段；无变更返回空 dict。"""
    sets = {}
    mall_id = rec.get("MallID")
    trade_id = rec.get("TradeID")
    origin = rec.get("ConsBonusOrigin")
    cbh_id = rec.get("ConsBonusHistoryID")

    consume = None
    if trade_id:
        consume = db["Consume"].find_one({"MallID": mall_id, "TradeID": trade_id})

    if consume:
        photos = consume.get("ConsumePhotoList") or []
        if photos:
            sets["TicketPhotoList"] = photos
        ref = consume.get("RefID")
        if ref:
            sets["SourceRefID"] = str(ref)

        if origin == ORIGIN_CS and ref:
            try:
                inc = int(ref)
            except (TypeError, ValueError):
                inc = 0
            if inc > 0:
                cs = db["CsTicketBonus"].find_one(
                    {"MallID": mall_id, "CsTicketBonusIncNo": inc}
                )
                if cs:
                    sets["SourceTicketID"] = cs.get("_id")
                    if cs.get("CreateTime") is not None:
                        sets["RecordCreateTime"] = cs["CreateTime"]
                    approver = (cs.get("Approver") or "").strip()
                    if approver:
                        sets["RecordUser"] = approver
                    sets["IsMallReceiptSnapshot"] = bool(cs.get("IsMallReceiptSnapshot"))
        elif origin == ORIGIN_POS and ref:
            try:
                pos_id = int(ref)
            except (TypeError, ValueError):
                pos_id = 0
            if pos_id > 0:
                pos = db["PosTicketBonus"].find_one({"_id": pos_id})
                if pos:
                    sets["SourceTicketID"] = pos.get("_id")
                    if pos.get("CreateTime") is not None:
                        sets["RecordCreateTime"] = pos["CreateTime"]
                    approver = (pos.get("Approver") or "").strip()
                    if approver:
                        sets["RecordUser"] = approver
                    sets["IsMallReceiptSnapshot"] = bool(pos.get("IsMallReceiptSnapshot"))

    # 回退 CBH 补录时间/人（仅当业务表未写出）
    if "RecordCreateTime" not in sets or "RecordUser" not in sets:
        cbh = db["ConsBonusHistory"].find_one({"_id": cbh_id}) if cbh_id else None
        if cbh:
            if "RecordCreateTime" not in sets and cbh.get("CreateTime") is not None:
                sets["RecordCreateTime"] = cbh["CreateTime"]
            if "RecordUser" not in sets:
                creator = (cbh.get("Creator") or "").strip()
                if creator:
                    sets["RecordUser"] = creator

    shop_id = rec.get("ShopID")
    if shop_id:
        tpl = db["ShopReceiptTemplate"].find_one(
            {"MallID": mall_id, "ShopID": shop_id, "Status": STATUS_NORMAL}
        )
        if tpl:
            if tpl.get("InnerTemplatePhoto"):
                sets["InnerTemplatePhoto"] = tpl["InnerTemplatePhoto"]
            if tpl.get("InnerRemark") is not None:
                sets["InnerRemark"] = tpl.get("InnerRemark") or ""

    if sets:
        sets["UpdateTime"] = datetime.now()
    return sets


def backfill(db) -> None:
    col = db["ConsumeBonusCheckRecord"]
    total = col.count_documents({})
    print(f"[backfill] total records={total}")
    updated = 0
    skipped = 0
    for rec in col.find({}):
        sets = enrich_one(db, rec)
        if not sets:
            skipped += 1
            continue
        col.update_one({"_id": rec["_id"]}, {"$set": sets})
        updated += 1
        if updated % 50 == 0:
            print(f"[backfill] updated={updated} ...")
    print(f"[backfill] done updated={updated} skipped={skipped}")


def main() -> int:
    print(f"connect {URI.split('@')[-1]}")
    client = MongoClient(URI, serverSelectionTimeoutMS=15000)
    db = client[DB_NAME]
    client.admin.command("ping")
    print(f"ok db={DB_NAME}")
    ensure_indexes(db)
    backfill(db)
    return 0


if __name__ == "__main__":
    sys.exit(main())
