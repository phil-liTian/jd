#!/usr/bin/env python3
"""
迁移脚本：Banner 组件 configItemValues 中 link → mediaLink

背景：banner 组件原来有独立 link 子项，现改为 media 的 supportLink。
      旧数据里每条 banner 的 {link: {Url,...}} 需搬到 {mediaLink: {Url,...}}。

操作：读页面草稿 → 遍历 banner 组件实例 → normalBanner.bannerList[] 和
      activityBanner.bannerList[] 每条 item：link → mediaLink，清 link → 回写草稿。
      只改草稿，不自动 publish。

用法：
  cd custom/香港置地V2/temp
  python3 ../script/migrate-banner-link-to-medialink.py \
      --env test --cookie '...' --mall-id 10232 --key home --dry-run
  # 确认无误后去掉 --dry-run 执行
  python3 ../script/migrate-banner-link-to-medialink.py \
      --env test --cookie '...' --mall-id 10232 --key home
  # 生效需再 publish：
  python3 ../../.joycode/skills/visual-config-admin/scripts/page.py \
      --env test --cookie '...' --mall-id 10232 --key home publish --yes
"""

import copy
import os
import sys

SCRIPTS = os.path.expanduser(
    '~/Desktop/JoyCodeCliProject/weapp/.joycode/skills/visual-config-admin/scripts')
sys.path.insert(0, SCRIPTS)

from cc_client import (BizError, TransportError, build_parser, client_from_args,
                       resolve_owner, resolve_cookie)

# Banner 组件名（匹配页面中所有含 bannerList 的 Banner 类组件）
BANNER_COMPONENT_NAMES = [
    '香港置地-小程序-首页-Banner组件',
    '香港置地-小程序-首页-卡片Banner组件',
]

# 含 bannerList 的 group key（主 Banner 有 normalBanner/activityBanner，卡片 Banner 顶层即 bannerList）
BANNER_GROUPS = ['normalBanner', 'activityBanner']
# 卡片 Banner 的 bannerList 在顶层，不嵌在 group 里
CARD_BANNER_TOP_KEY = 'bannerList'


def migrate_values(values):
    """在单个组件实例的 configItemValues 中做 link → mediaLink 迁移。

    返回 (changed_count, details) 供日志输出。
    """
    changed = 0
    details = []

    # 主 Banner：normalBanner.bannerList[] / activityBanner.bannerList[]
    for group_key in BANNER_GROUPS:
        group = values.get(group_key)
        if not group or not isinstance(group, dict):
            continue
        banner_list = group.get('bannerList')
        if not isinstance(banner_list, list):
            continue
        for i, item in enumerate(banner_list):
            if not isinstance(item, dict):
                continue
            old_link = item.get('link')
            if old_link and not item.get('mediaLink'):
                item['mediaLink'] = copy.deepcopy(old_link)
                del item['link']
                changed += 1
                url = ''
                if isinstance(old_link, dict):
                    url = old_link.get('Url', '') or ''
                elif isinstance(old_link, str):
                    url = old_link
                details.append(f"    {group_key}.bannerList[{i}] link→mediaLink ({url})")
            elif old_link and item.get('mediaLink'):
                del item['link']
                changed += 1
                details.append(f"    {group_key}.bannerList[{i}] 已有 mediaLink，仅删除旧 link")

    # 卡片 Banner：顶层 bannerList[]
    card_list = values.get(CARD_BANNER_TOP_KEY)
    if isinstance(card_list, list):
        for i, item in enumerate(card_list):
            if not isinstance(item, dict):
                continue
            old_link = item.get('link')
            if old_link and not item.get('mediaLink'):
                item['mediaLink'] = copy.deepcopy(old_link)
                del item['link']
                changed += 1
                url = ''
                if isinstance(old_link, dict):
                    url = old_link.get('Url', '') or ''
                elif isinstance(old_link, str):
                    url = old_link
                details.append(f"    bannerList[{i}] link→mediaLink ({url})")
            elif old_link and item.get('mediaLink'):
                del item['link']
                changed += 1
                details.append(f"    bannerList[{i}] 已有 mediaLink，仅删除旧 link")

    return changed, details


def main():
    parser = build_parser('迁移 Banner link → mediaLink（仅草稿，不自动发布）')
    add_owner = parser.add_argument
    add_owner('--key', required=True, help='页面 key（如 home）')
    parser.add_argument('--publish', action='store_true',
                        help='迁移后自动 publish（默认只改草稿）')
    args = parser.parse_args()

    mall_id, group_id = resolve_owner(args)
    cli = client_from_args(args)
    print(f"[cc] env={cli.env} base={cli.base}")
    print(f"[page] mall_id={mall_id} group_id={group_id} key={args.key}")

    # 1. 读页面草稿
    try:
        detail = cli.page_detail(mall_id=mall_id, group_id=group_id, key=args.key)
    except BizError as e:
        sys.exit(f"[fail] 读页面失败 bizCode={e.biz_code} msg={e.msg}")
    except TransportError as e:
        sys.exit(f'[fail] 传输失败 {e}')

    components = detail.get('components') or []
    if not components:
        sys.exit('[skip] 页面无组件实例，无需迁移')

    print(f"[page] 共 {len(components)} 个组件实例")

    # 2. 遍历找 banner 组件
    total_changed = 0
    all_details = []
    for comp in components:
        comp_no = comp.get('componentNo', '')
        comp_name = comp.get('componentName', '')
        # 按组件名匹配（兼容所有 Banner 类组件）
        if not any(name in (comp_name or '') for name in BANNER_COMPONENT_NAMES):
            continue

        values = comp.get('configItemValues')
        if not values or not isinstance(values, dict):
            continue

        print(f"\n[comp] {comp_no} {comp_name}")
        changed, details = migrate_values(values)
        if changed:
            total_changed += changed
            all_details.extend(details)
            comp['configItemValues'] = values  # 确保写回

    if total_changed == 0:
        print('\n[done] 未发现需要迁移的 link 数据（可能已迁移或无旧数据）')
        return

    print(f"\n[migrate] 共迁移 {total_changed} 条：")
    for d in all_details:
        print(d)

    # 3. 回写草稿
    if args.dry_run:
        print('\n[dry-run] 未实际写入。去掉 --dry-run 执行迁移。')
        return

    payload = {
        'key': args.key,
        'name': detail.get('name'),
        'description': detail.get('description'),
        'components': components,
    }
    if mall_id is not None:
        payload['mallId'] = mall_id
    if group_id is not None:
        payload['groupId'] = group_id

    try:
        cli.page_update(payload)
        print(f'[ok] 草稿已保存（{total_changed} 条 link→mediaLink）')
    except BizError as e:
        sys.exit(f'[fail] 回写失败 bizCode={e.biz_code} msg={e.msg}')
    except TransportError as e:
        sys.exit(f'[fail] 传输失败 {e}')

    # 4. 可选 publish
    if args.publish:
        try:
            cli.page_publish(mall_id, group_id, args.key)
            print(f'[ok] 已发布，C 端生效')
        except BizError as e:
            sys.exit(f'[fail] 发布失败 bizCode={e.biz_code} msg={e.msg}')
    else:
        print(f'[hint] 草稿已保存但未发布。生效需：page.py --mall-id {mall_id} --key {args.key} publish --yes')


if __name__ == '__main__':
    main()
