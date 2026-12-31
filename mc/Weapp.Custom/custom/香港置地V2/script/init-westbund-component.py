#!/usr/bin/env python3
"""
香港置地V2 首页 — 精彩西岸组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.4

执行：
  python3 init-westbund-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-westbund-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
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
    'name': '香港置地-小程序-首页-精彩西岸组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/88/e3/ma/a7-577a-4306-8c78-dc1d3bdb1a73.png',
    'description': '首页精彩西岸，横向流式卡片，最多 5 张，卡片与列表页共用配置',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'cardList', 'name': '内容卡片', 'type': 'list', 'required': True,
         'ext': {'maxCount': 9},
         'children': [
             # PRD 的「卡片配置 / 列表配置」分段标题用 group 嵌套实现层级，
             # 后台递归渲染即可，无需定制分栏 UI
             {'id': 11, 'key': 'cardConfig', 'name': '卡片配置', 'type': 'group', 'children': [
                 {'id': 111, 'key': 'image', 'name': '卡片图片', 'type': 'image', 'required': True,
                  'description': '建议 329×378px，≤4M，png/jpg/jpeg',
                  'imageCheck': {'width': 329, 'height': 378}},
                 {'id': 112, 'key': 'contentUrl', 'name': '内容链接', 'type': 'link', 'required': True},
                 {'id': 113, 'key': 'title', 'name': '卡片主标题', 'type': 'input'},
                 {'id': 114, 'key': 'subTitle', 'name': '卡片副标题', 'type': 'textarea'},
             ]},
             {'id': 12, 'key': 'listConfig', 'name': '列表配置', 'type': 'group', 'children': [
                 {'id': 121, 'key': 'image', 'name': '列表图', 'type': 'image', 'required': True,
                  'description': '建议 191×220px，≤4M，png/jpg/jpeg',
                  'imageCheck': {'width': 191, 'height': 220}},
                 {'id': 122, 'key': 'summary', 'name': '内容简介', 'type': 'textarea'},
             ]},
         ]},
    ],
}


def main():
    parser = build_parser('创建/更新精彩西岸组件定义')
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
