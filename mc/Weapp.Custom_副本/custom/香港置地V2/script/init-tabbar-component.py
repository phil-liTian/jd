#!/usr/bin/env python3
"""
香港置地V2 首页 — 固底组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.2

执行：
  python3 init-tabbar-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-tabbar-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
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
    'name': '香港置地-小程序-首页-固底组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/8e/ed/me/2f-141b-45ed-a9ca-e2f074e45442.png',
    'description': '首页固底导航，4 个 Tab + 中间凸起按钮，支持活动模式换图标',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'tabList', 'name': 'Tab 项', 'type': 'list', 'required': True,
         'ext': {'maxCount': 9},
         'children': [
             {'id': 11, 'key': 'text', 'name': 'Tab 文案', 'type': 'input', 'required': True},
             {'id': 12, 'key': 'icon', 'name': 'Tab 图标', 'type': 'image', 'required': True,
              'description': '建议 53×53px，≤200KB，透明底 png',
              'imageCheck': {'width': 53, 'height': 53}},
             {'id': 13, 'key': 'link', 'name': '跳转链接', 'type': 'link'},
         ]},

        {'id': 2, 'key': 'centerIcon', 'name': '中间按钮图标（常态）', 'type': 'image',
         'description': '建议 114×114px，≤800KB，透明底 png 整图（含红圆+白 logo）',
         'imageCheck': {'width': 114, 'height': 114}},
        {'id': 3, 'key': 'centerLink', 'name': '中间按钮跳转', 'type': 'link'},

        {'id': 5, 'key': 'activityIcon', 'name': '中间按钮图标（活动态）', 'type': 'image',
         'description': '建议 114×114px，≤800KB，透明底 png 整图（含背景圆+logo）',
         'imageCheck': {'width': 114, 'height': 114}},
    ],
}


def main():
    parser = build_parser('创建/更新固底组件定义')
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
