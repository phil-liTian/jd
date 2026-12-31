#!/usr/bin/env python3
"""
清理脚本：删除 Banner 组件 configItemValues 中遗留的 link 字段

背景：Banner 组件 schema 已改为 media 的 supportLink（数据落 mediaLink），
      C 端只读 mediaLink（extractLinkUrl(item.mediaLink)）。
      草稿里每条 banner 的 {link: ...} 是旧 schema 遗留脏数据，直接删除，不迁移值。

操作：读页面草稿 → 遍历两个 Banner 组件实例 → 删除每条 banner item 的 link 字段
      （mediaLink 保持原样）→ 回写草稿。只改草稿，不自动 publish。

用法：
  python3 custom/香港置地V2/script/remove-banner-link.py \
      --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --key hklandhomeconfig
  # 同步线上快照需再 publish（C 端只读 mediaLink，不 publish 行为也不变）：
  python3 .joycode/skills/visual-config-admin/scripts/page.py \
      --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --key hklandhomeconfig publish --yes
"""

import os
import sys

# 仓库根目录（script/ 上三级）
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
SCRIPTS = os.path.join(ROOT, '.joycode', 'skills', 'visual-config-admin', 'scripts')
sys.path.insert(0, SCRIPTS)

from cc_client import (BizError, TransportError, build_parser, client_from_args,
                       resolve_owner)

# 只处理这两个组件（link 字段已废弃）
BANNER_COMPONENT_NOS = {
    'COMP_AAA5225AEBD4455E',  # 香港置地-小程序-首页-Banner组件
    'COMP_7ABEECA36DD64B3C',  # 香港置地-小程序-首页-卡片Banner组件
}

# 主 Banner 的 bannerList 所在 group；卡片 Banner 的 bannerList 在顶层
BANNER_GROUPS = ['normalBanner', 'activityBanner']
CARD_BANNER_TOP_KEY = 'bannerList'


def remove_link(values):
    """删除单个组件实例 bannerList 每条 item 的 link 字段。返回 (删除数, 明细)。"""
    removed = 0
    details = []

    def strip(item_list, path):
        nonlocal removed
        for i, item in enumerate(item_list):
            if not isinstance(item, dict) or 'link' not in item:
                continue
            old_link = item.pop('link')
            removed += 1
            if isinstance(old_link, dict):
                url = old_link.get('Url', '') or ''
            else:
                url = old_link or ''
            details.append(f'    {path}[{i}] 删除 link ({url})')

    for group_key in BANNER_GROUPS:
        group = values.get(group_key)
        if isinstance(group, dict) and isinstance(group.get('bannerList'), list):
            strip(group['bannerList'], f'{group_key}.bannerList')

    card_list = values.get(CARD_BANNER_TOP_KEY)
    if isinstance(card_list, list):
        strip(card_list, 'bannerList')

    return removed, details


def main():
    parser = build_parser('删除 Banner 草稿中遗留 link 字段（不迁移值，不自动发布）')
    parser.add_argument('--key', required=True, help='页面 key（如 hklandhomeconfig）')
    args = parser.parse_args()

    mall_id, group_id = resolve_owner(args)
    cli = client_from_args(args)
    print(f'[cc] env={cli.env} base={cli.base}')
    print(f'[page] mall_id={mall_id} group_id={group_id} key={args.key}')

    try:
        detail = cli.page_detail(mall_id=mall_id, group_id=group_id, key=args.key)
    except BizError as e:
        sys.exit(f'[fail] 读页面失败 bizCode={e.biz_code} msg={e.msg}')
    except TransportError as e:
        sys.exit(f'[fail] 传输失败 {e}')

    components = detail.get('components') or []
    if not components:
        sys.exit('[skip] 页面无组件实例')

    print(f'[page] 共 {len(components)} 个组件实例')

    total = 0
    all_details = []
    for comp in components:
        if comp.get('componentNo') not in BANNER_COMPONENT_NOS:
            continue
        values = comp.get('configItemValues')
        if not values or not isinstance(values, dict):
            continue
        print(f"\n[comp] {comp.get('componentNo')} {comp.get('componentName')}")
        removed, details = remove_link(values)
        if removed:
            total += removed
            all_details.extend(details)
            comp['configItemValues'] = values

    if total == 0:
        print('\n[done] 草稿中没有 link 字段，无需清理')
        return

    print(f'\n[remove] 共删除 {total} 处 link：')
    for d in all_details:
        print(d)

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
        print(f'[ok] 草稿已保存（删除 {total} 处 link）')
    except BizError as e:
        sys.exit(f'[fail] 回写失败 bizCode={e.biz_code} msg={e.msg}')
    except TransportError as e:
        sys.exit(f'[fail] 传输失败 {e}')

    print(f'[hint] 未发布。同步线上快照：page.py --mall-id {mall_id} --key {args.key} publish --yes')


if __name__ == '__main__':
    main()
