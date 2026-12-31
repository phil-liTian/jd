#!/usr/bin/env python3
"""
香港置地V2 首页 — 近期热门组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.7

执行：
  python3 init-hotcontent-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-hotcontent-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
更新（幂等）：加 --update COMP_XXX
"""

import os
import sys

SCRIPTS = os.path.expanduser(
    '~/Desktop/JoyCodeCliProject/weapp/.joycode/skills/visual-config-admin/scripts')
sys.path.insert(0, SCRIPTS)

from cc_client import (BizError, TransportError, assert_depth_ok, build_parser,
                       client_from_args, config_depth)

COMPONENT = {
    'name': '香港置地-小程序-首页-近期热门组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/8a/e8/m7/60-409f-4c27-8a4d-5956522e1a0b.png',
    'description': '首页近期热门，按身份出业态 TAB + 双列瀑布流卡片',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        # 三个业态各自关联一个文章一级分类（category-article 单选）。
        # 值格式 "父id"（仅选一级）或 "父id|子id"（选到二级），
        # 未配置时为 ""，组件跳过该业态不发请求也不出 TAB。
        #
        # 商业业态默认不展示（requirements §5），但仍需配置 ——
        # 「所有」TAB 取三个业态的并集，商业数据是其中一部分。
        {
            'id': 1,
            'name': '商业分类',
            'key': 'businessCategory',
            'type': 'category-article',
        },
        {
            'id': 2,
            'name': '公寓分类',
            'key': 'apartmentCategory',
            'type': 'category-article',
        },
        {
            'id': 3,
            'name': '办公分类',
            'key': 'officeCategory',
            'type': 'category-article',
        },
    ],
}


def main():
    parser = build_parser('创建/更新近期热门组件定义')
    parser.add_argument('--update', metavar='COMPONENT_NO', default=None)
    parser.add_argument('--disable', action='store_true')
    args = parser.parse_args()

    payload = dict(COMPONENT)
    if args.mall_id and payload.get('type') == 2:
        payload['supportMallIds'] = [args.mall_id]

    stat = assert_depth_ok(payload.get('configItems'))
    print(f"[check] configItems 深度={stat['depth']} 节点={stat['nodes']}（上限 10 / 10000）")

    keys = [it.get('key') for it in payload.get('configItems') or []]
    dup = {k for k in keys if keys.count(k) > 1}
    if dup:
        sys.exit(f'[check] 顶层 key 重复：{dup}')

    cli = client_from_args(args)
    print(f'[cc] env={cli.env} base={cli.base}')

    try:
        if args.update:
            payload['componentNo'] = args.update
            cli.component_update(payload)
            no = args.update
            print(f'[ok] 已更新组件 {no}')
        else:
            no = cli.component_create(payload)
            print(f'[ok] 已创建组件 componentNo={no}')

        if args.disable and not args.dry_run:
            cli.component_status(no, 0)
            print(f'[ok] 已停用 {no}')

        if not args.dry_run:
            back = cli.component_detail(no)
            print(f"[verify] name={back.get('name')} status={back.get('status')} "
                  f"深度={config_depth(back.get('configItems'))} "
                  f"顶层项={[i.get('key') for i in back.get('configItems') or []]}")
    except BizError as e:
        sys.exit(f'[fail] 业务失败 bizCode={e.biz_code} msg={e.msg}')
    except TransportError as e:
        sys.exit(f'[fail] 传输失败 {e}')


if __name__ == '__main__':
    main()
