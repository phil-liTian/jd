#!/usr/bin/env python3
"""
新增/编辑积分换礼脚本
调用 mallcoo 后台 UpdateGift 接口
"""

import argparse
import json
import sys
import urllib.request
import urllib.error


def build_payload(args):
    """构建请求 JSON body"""
    # VoucherCoupons 列表（用券时填充）
    voucher_coupons = []
    if args.card_voucher_id:
        voucher_coupons = [
            {
                "FixedDateEnd": "0001-01-01T00:00:00",
                "IsFixedDate": False,
                "TypeName": "优惠券",
                "RuleNo": args.rule_no or "",
                "Name": args.voucher_name or "",
                "Count": args.voucher_count,
                "LockCount": args.lock_count,
                "StoreCount": args.store_count,
                "StoreOverCount": args.store_over_count,
                "Verification": args.verification or "商家",
                "JoinShopStr": args.join_shop_str or "",
                "IsPwdForVerify": args.is_pwd_for_verify or "否",
                "YXQ": args.yxq or "",
                "StatuName": args.statu_name or "审核成功",
                "ID": args.card_voucher_id,  # 券ID，必须用户提供
                "PlatformType": 1,
            }
        ]

    payload = {
        "ID": args.id,
        "MallID": args.mall_id,
        "MallName": "",
        "GiftType": args.gift_type,
        "GiftTypeName": args.gift_type_name or "Mallcoo CRM礼品",
        "ItemNo": "",
        "Name": args.name,
        "CrmGiftName": "",
        "Photo": args.photo or "",
        "IsHaveThumbnail": False,
        "Thumbnail": "",
        "IsHaveHomeThumbnail": False,
        "HomeThumbnail": "",
        "Content": args.content or "",
        "Bonus": args.bonus,
        "StockCount": args.stock_count,
        "ThirdStockCount": None,
        "CouponCount": 0,
        "ExchangedCount": 0,
        "MaxChangeCount": args.max_change_count,
        "Status": 1,
        "StatusExt": 1,
        "GiftCategoryID": args.gift_category_id,
        "GiftCategoryName": args.gift_category_name or "",
        "OrderRank": args.order_rank,
        "IsNeedCard": False,
        "MallCardTypeList": [],
        "MallCardTypeIDList": [],
        "IsNeedVIPCard": False,
        "OnlineTime": args.online_time,
        "OfflineTime": args.offline_time,
        "CardVoucherRuleID": 0,
        "CardVoucherRealID": "",
        "VoucherCoupon": None,
        "ExchangeStartTime": args.exchange_start_time,
        "ExchangeEndTime": args.exchange_end_time,
        "IsMPGift": False,
        "IsMPGiftUseNow": False,
        "IsOnlyMPGift": False,
        "MPPrice": 0,
        "ExchangeDesc": args.exchange_desc or "<p><br></p>",
        "IsAdvancedRestriction": False,
        "AdvancedRestriction": 0,
        "WeekRestriction": 0,
        "Remark": "",
        "IsNotShowInGiftList": False,
        "PayType": args.pay_type,
        "PayTypeName": "全积分支付",
        "PayMoney": 0,
        "CouponType": None,
        "IsShowTakePlace": False,
        "TakePlace": "",
        "IsNeedConfirmTakePlace": False,
        "ExpressType": args.express_type,
        "ExpressTypeName": "自提",
        "CRMGiftNoCoupon": 0,
        "ShareContent": {},
        "IsNotShowSellStock": False,
        "Photos": [args.cover_photo] if args.cover_photo else [],
        "IsWheelPlanting": False,
        "WheelPlantingRate": 0,
        "IsOpenDiscount": False,
        "DiscountPrices": [],
        "VoucherCoupons": voucher_coupons,
        "IsNewPeopleGift": False,
        "NewPeopleGiftRule": None,
        "DiscountCoreConfigInfoID": "",
        "DiscountCoreId": "",
        "IsDiscountUpdate": 0,
        "FirstOnlineTime": None,
        "IsOld": 0,
        "IsShare": True,
        "LimitStockType": 0,
        "LimitCount": 0,
        "LimitStockCount": 0,
        "UpdateLimitStockCountTime": None,
        "IsRefund": False,
        "RefundInfo": {
            "IsAnyTimeRefund": True,
            "IsExpireAutoRefund": True,
            "IsRefundAudit": True,
            "IsWholeRefund": True,
        },
        "IsCaptcha": False,
        "IsLimitStock": False,
        "SingleExCount": args.single_ex_count,
        "Labels": [],
        "IsCopy": False,
        "StatusName": "可兑换",
        "CreateTime": "0001-01-01 00:00:00",
        "CreatorID": 0,
        "UpdateTime": "0001-01-01 00:00:00",
        "UpdatorID": 0,
        "CurrentTime": args.current_time or "",
        "ExchangeMethod": args.exchange_method or "到店兑换",
    }
    return payload


def call_api(args, payload):
    """发起 HTTP 请求"""
    url = f"{args.base_url}/api/gift/Gift/UpdateGift"
    body = json.dumps(payload, ensure_ascii=False).encode("utf-8")

    headers = {
        "Content-Type": "application/json",
        "Accept": "application/json, text/plain, */*",
        "User-Agent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/133.0.0.0 Safari/537.36",
        "Origin": args.base_url,
        "Referer": f"{args.base_url}/a/gift/Gift/Edit?mallId={args.mall_id}&expressType={args.express_type}&payType={args.pay_type}",
        "X-Requested-With": "XMLHttpRequest",
        "Cache-Control": "no-cache",
        "Pragma": "no-cache",
    }

    if args.cookie:
        headers["Cookie"] = args.cookie

    req = urllib.request.Request(url, data=body, headers=headers, method="POST")

    try:
        with urllib.request.urlopen(req, timeout=30) as resp:
            text = resp.read().decode("utf-8")
            return resp.status, text
    except urllib.error.HTTPError as e:
        text = e.read().decode("utf-8")
        return e.code, text
    except Exception as e:
        return -1, str(e)


def main():
    parser = argparse.ArgumentParser(description="新增/编辑 mallcoo 积分换礼")

    # 接口基础
    parser.add_argument("--base-url", default="https://mp-t.mallcoo.cn", help="后台域名，默认 mp-t.mallcoo.cn")
    parser.add_argument("--cookie", required=True, help="请求 Cookie（从浏览器复制）")

    # 礼品基本信息
    parser.add_argument("--mall-id", type=int, default=10232, help="商场ID，默认 10232")
    parser.add_argument("--id", type=int, default=0, help="礼品ID，0=新增")
    parser.add_argument("--name", required=True, help="礼品名称")
    parser.add_argument("--gift-type", type=int, default=1, help="礼品类型，1=CRM礼品，默认 1")
    parser.add_argument("--gift-type-name", default="Mallcoo CRM礼品", help="礼品类型名称")
    parser.add_argument("--photo", default="", help="主图 OSS key")
    parser.add_argument("--cover-photo", default="", help="相册首图 OSS key（Photos数组第一张）")
    parser.add_argument("--content", default="", help="礼品详情 HTML")
    parser.add_argument("--exchange-desc", default="<p><br></p>", help="兑换说明 HTML")
    parser.add_argument("--exchange-method", default="到店兑换", help="兑换方式，默认 到店兑换")

    # 积分/库存
    parser.add_argument("--bonus", type=int, default=0, help="所需积分，默认 0")
    parser.add_argument("--stock-count", type=int, default=10, help="库存数量，默认 10")
    parser.add_argument("--max-change-count", type=int, default=1, help="每人最多兑换次数，默认 1")
    parser.add_argument("--single-ex-count", type=int, default=20, help="单次兑换上限，默认 20")

    # 分类
    parser.add_argument("--gift-category-id", type=int, required=True, help="礼品分类ID")
    parser.add_argument("--gift-category-name", default="", help="礼品分类名称")
    parser.add_argument("--order-rank", type=int, default=0, help="排序权重，默认 0")

    # 时间
    parser.add_argument("--online-time", required=True, help="上架时间，格式 2026-07-15 00:00:00")
    parser.add_argument("--offline-time", required=True, help="下架时间，格式 2026-07-31 00:00:00")
    parser.add_argument("--exchange-start-time", required=True, help="兑换开始时间，格式 2026-07-08 00:00:00")
    parser.add_argument("--exchange-end-time", required=True, help="兑换结束时间，格式 2026-07-30 00:00:00")
    parser.add_argument("--current-time", default="", help="当前时间（留空自动生成）")

    # 支付/配送
    parser.add_argument("--pay-type", type=int, default=0, help="支付类型，0=全积分，默认 0")
    parser.add_argument("--express-type", type=int, default=0, help="配送类型，0=自提，默认 0")

    # 券信息（必须用户提供 card-voucher-id）
    parser.add_argument("--card-voucher-id", type=int, required=True, help="券ID（必须用户提供）")
    parser.add_argument("--rule-no", default="", help="券规则号，如 KQ10232202606020002")
    parser.add_argument("--voucher-name", default="", help="券名称")
    parser.add_argument("--voucher-count", type=int, default=1, help="券数量，默认 1")
    parser.add_argument("--lock-count", type=int, default=0, help="锁定数量，默认 0")
    parser.add_argument("--store-count", type=int, default=0, help="门店库存，默认 0")
    parser.add_argument("--store-over-count", type=int, default=0, help="门店剩余，默认 0")
    parser.add_argument("--verification", default="商家", help="核销方")
    parser.add_argument("--join-shop-str", default="", help="参与门店字符串")
    parser.add_argument("--is-pwd-for-verify", default="否", help="是否密码核销")
    parser.add_argument("--yxq", default="", help="券有效期描述")
    parser.add_argument("--statu-name", default="审核成功", help="券状态名称")

    args = parser.parse_args()

    # 自动生成当前时间
    if not args.current_time:
        from datetime import datetime
        args.current_time = datetime.now().strftime("%Y-%m-%d %H:%M:%S")

    payload = build_payload(args)

    print("=== 即将提交的礼品信息 ===")
    print(f"  商场ID:       {args.mall_id}")
    print(f"  礼品名称:     {args.name}")
    print(f"  分类ID:       {args.gift_category_id}")
    print(f"  所需积分:     {args.bonus}")
    print(f"  库存数量:     {args.stock_count}")
    print(f"  上架时间:     {args.online_time}")
    print(f"  下架时间:     {args.offline_time}")
    print(f"  兑换开始:     {args.exchange_start_time}")
    print(f"  兑换结束:     {args.exchange_end_time}")
    print(f"  券ID:         {args.card_voucher_id}")
    print(f"  目标地址:     {args.base_url}/api/gift/Gift/UpdateGift")
    print()

    status, body = call_api(args, payload)

    print(f"=== 响应 (HTTP {status}) ===")
    try:
        result = json.loads(body)
        print(json.dumps(result, ensure_ascii=False, indent=2))
        if isinstance(result, dict):
            # 判断各种成功标志
            if (
                result.get("success") is True
                or result.get("m") == 1
                or result.get("code") == 0
                or result.get("IsSuccess") is True
                or result.get("isSuccess") is True
            ):
                print("\n[SUCCESS] 积分换礼创建/更新成功")
                sys.exit(0)
            else:
                msg = (
                    result.get("message")
                    or result.get("Message")
                    or result.get("e")
                    or result.get("msg")
                    or "未知错误"
                )
                print(f"\n[FAILED] 接口返回失败: {msg}")
                sys.exit(1)
        else:
            print("\n[SUCCESS] HTTP 200（响应非对象，请手动确认）")
    except json.JSONDecodeError:
        print(body)
        if status == 200:
            print("\n[SUCCESS] HTTP 200（响应非 JSON，请手动确认）")
        else:
            print(f"\n[FAILED] HTTP {status}")
            sys.exit(1)


if __name__ == "__main__":
    main()
