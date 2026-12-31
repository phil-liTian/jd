#!/usr/bin/env python3
"""
新增/编辑优惠活动脚本
调用 mallcoo 后台 DoMallPromEdit 接口
"""

import argparse
import json
import sys
import urllib.parse
import urllib.request


def build_post_data(args):
    """构建 postData JSON"""
    post_data = {
        "ID": str(args.id) if args.id else "",
        "MallID": str(args.mall_id),
        "MallName": "",
        "usedForType": "Promotion",
        "Name": args.name,
        "txtLinkUrl": args.link_url or f"https://m-t.mallcoo.cn/a/hui/{args.mall_id}/promotion/detail?id={args.id}" if args.id else "",
        "SubTitle": args.sub_title or "",
        "SubCategoryID": str(args.sub_category_id),
        "StartTime": args.start_time,
        "EndTime": args.end_time,
        "Rank": str(args.rank),
        "IsSupportShare": True,
        "ShowStartTime": "",
        "ShowEndTime": "",
        "Photo": args.photo or "",
        "PhotoForList": "",
        "MidPhotoForList": "",
        "Pact": args.pact or "",
        "IsEPMaxGetInfinite_1": "true",
        "IsEDMaxGetInfinite_1": "false",
        "hi_AppletPhoto": "",
        "appletTitle": "",
        "appletContent": "",
        "hi_WeiXinPhoto": "",
        "weiXinTitle": "",
        "weiXinContent": "",
        "NotShowInList": False,
        "IsShowLeftCouponCount": False,
        "SubCategoryName": args.sub_category_name or "",
        "CategoryID": args.category_id,
        "CategoryName": args.category_name or "",
        "WeixinRelay": {"Photo": "", "Title": "", "Content": ""},
        "AppletRelay": {"Photo": "", "Title": "", "Content": ""},
        "MemberLimit": {"IsGetLimit": False},
        "IsBindMobile": False,
        "IsIncludeVipCard": False,
        "CommpageID": "",
    }
    return post_data


def build_reward_plan(args):
    """构建 rewardPlanData JSON 数组（单券）"""
    reward = {
        "ID": args.reward_id or 0,
        "Available": args.available,
        "SortNum": 1,
        "StartDay": 0,
        "EndDay": 0,
        "CardVoucherID": args.card_voucher_id,  # 券ID，用户必须提供
        "UseNumber": args.use_number,
        "BalanceUseNumber": args.use_number,
        "PerDayLimite": args.per_day_limit,
        "BalancePerDayLimite": args.per_day_limit,
        "CardVoucherTypeID": args.card_voucher_type_id,
        "RefID": args.ref_id or 0,
        "RewardType": "0",
        "PerLimit": 0,
        "EPEDMaxGet": 0,
        "IsEDMaxGetInfinite": "false",
        "IsEPMaxGetInfinite": True,
        "RewardTitle": args.reward_title or "",
    }
    return [reward]


def call_api(args, post_data_json, reward_plan_json):
    """发起 HTTP 请求"""
    url = f"{args.base_url}/a/hui/Promotion/DoMallPromEdit/"

    params = {
        "postData": json.dumps(post_data_json, ensure_ascii=False),
        "isCopy": "false",
        "rewardPlanData": json.dumps(reward_plan_json, ensure_ascii=False),
        "strArticle": args.pact or "",
        "pact": args.pact or "",
        "wxContent": "",
        "signFieldData": "undefined",
        "wxTitle": "",
        "mallID": str(args.mall_id),
    }

    encoded = urllib.parse.urlencode(params).encode("utf-8")

    headers = {
        "Content-Type": "application/x-www-form-urlencoded; charset=UTF-8",
        "X-Requested-With": "XMLHttpRequest",
        "User-Agent": "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/133.0.0.0 Safari/537.36",
        "Accept": "*/*",
        "Referer": f"{args.base_url}/a/hui/Promotion/PromotionEdit?mallID={args.mall_id}",
    }

    if args.cookie:
        headers["Cookie"] = args.cookie

    req = urllib.request.Request(url, data=encoded, headers=headers, method="POST")

    try:
        with urllib.request.urlopen(req, timeout=30) as resp:
            body = resp.read().decode("utf-8")
            return resp.status, body
    except urllib.error.HTTPError as e:
        body = e.read().decode("utf-8")
        return e.code, body
    except Exception as e:
        return -1, str(e)


def main():
    parser = argparse.ArgumentParser(description="新增/编辑 mallcoo 优惠活动")

    # 接口基础
    parser.add_argument("--base-url", default="https://mp-t.mallcoo.cn", help="后台域名，默认 mp-t.mallcoo.cn")
    parser.add_argument("--cookie", required=True, help="请求 Cookie（从浏览器复制）")

    # 活动基本信息
    parser.add_argument("--mall-id", type=int, default=10232, help="商场ID，默认 10232")
    parser.add_argument("--id", type=int, default=0, help="活动ID，0 表示新增")
    parser.add_argument("--name", required=True, help="活动名称")
    parser.add_argument("--sub-title", default="", help="副标题")
    parser.add_argument("--link-url", default="", help="跳转链接，留空自动生成")
    parser.add_argument("--photo", default="", help="封面图 key（如 sp_mall/xx/xx.png）")
    parser.add_argument("--pact", default="", help="活动说明/协议内容")
    parser.add_argument("--start-time", required=True, help="开始时间，格式 2026-07-01 00:00:00")
    parser.add_argument("--end-time", required=True, help="结束时间，格式 2026-07-31 23:59:59")
    parser.add_argument("--rank", type=int, default=0, help="排序权重，默认 0")

    # 分类
    parser.add_argument("--category-id", type=int, required=True, help="一级分类ID")
    parser.add_argument("--category-name", default="", help="一级分类名称")
    parser.add_argument("--sub-category-id", type=int, required=True, help="二级分类ID")
    parser.add_argument("--sub-category-name", default="", help="二级分类名称")

    # 券/奖励配置
    parser.add_argument("--card-voucher-id", type=int, required=True, help="券ID（CardVoucherID），必填")
    parser.add_argument("--available", type=int, default=100, help="可领取总数量，默认 100")
    parser.add_argument("--use-number", type=int, default=1, help="每人可领数量，默认 1")
    parser.add_argument("--per-day-limit", type=int, default=1, help="每日领取上限，默认 1")
    parser.add_argument("--card-voucher-type-id", type=int, default=4, help="券类型ID，默认 4")
    parser.add_argument("--reward-id", type=int, default=0, help="奖励计划ID，新增时为 0")
    parser.add_argument("--ref-id", type=int, default=0, help="关联ID")
    parser.add_argument("--reward-title", default="", help="奖励标题")

    args = parser.parse_args()

    # 构建数据
    post_data = build_post_data(args)
    reward_plan = build_reward_plan(args)

    print("=== 即将提交的活动信息 ===")
    print(f"  商场ID:    {args.mall_id}")
    print(f"  活动名称:  {args.name}")
    print(f"  开始时间:  {args.start_time}")
    print(f"  结束时间:  {args.end_time}")
    print(f"  券ID:      {args.card_voucher_id}")
    print(f"  可领数量:  {args.available}")
    print(f"  目标地址:  {args.base_url}/a/hui/Promotion/DoMallPromEdit/")
    print()

    status, body = call_api(args, post_data, reward_plan)

    print(f"=== 响应 (HTTP {status}) ===")
    try:
        result = json.loads(body)
        print(json.dumps(result, ensure_ascii=False, indent=2))
        # 判断成功
        if isinstance(result, dict):
            if result.get("success") or result.get("m") == 1 or result.get("code") == 0:
                print("\n[SUCCESS] 优惠活动创建/更新成功")
                sys.exit(0)
            else:
                msg = result.get("message") or result.get("e") or result.get("msg") or "未知错误"
                print(f"\n[FAILED] 接口返回失败: {msg}")
                sys.exit(1)
    except json.JSONDecodeError:
        print(body)
        if status == 200:
            print("\n[SUCCESS] HTTP 200（响应非 JSON，请手动确认）")
        else:
            print(f"\n[FAILED] HTTP {status}")
            sys.exit(1)


if __name__ == "__main__":
    main()
