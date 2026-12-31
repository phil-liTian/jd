#!/usr/bin/env python3
"""
香港置地V2 首页 — 探索更多组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.5

执行：
  python3 init-explore-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-explore-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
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
    'name': '香港置地-小程序-首页-探索更多组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/81/eb/m4/d8-8376-4ef5-be45-25f7b33852c9.png',
    'description': '首页探索更多，办公商务合作 + 服务公寓预约两个固定入口',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        # 跳转链接开放配置，支持 H5 链接或小程序路径
        {'id': 1, 'key': 'office', 'name': '办公商务合作', 'type': 'group', 'children': [
            {'id': 11, 'key': 'image', 'name': '图片', 'type': 'image', 'required': True,
             'description': '建议 329×378px，≤4M，png/jpg/jpeg'},
            {'id': 12, 'key': 'title', 'name': '标题', 'type': 'input'},
            {'id': 13, 'key': 'subTitle', 'name': '副标题', 'type': 'input'},
            {'id': 14, 'key': 'contentUrl', 'name': '跳转链接', 'type': 'link'},
        ]},
        {'id': 2, 'key': 'apartment', 'name': '服务公寓预约', 'type': 'group', 'children': [
            {'id': 21, 'key': 'image', 'name': '图片', 'type': 'image', 'required': True,
             'description': '建议 329×378px，≤4M，png/jpg/jpeg'},
            {'id': 22, 'key': 'title', 'name': '标题', 'type': 'input'},
            {'id': 23, 'key': 'subTitle', 'name': '副标题', 'type': 'input'},
            {'id': 24, 'key': 'contentUrl', 'name': '跳转链接', 'type': 'link'},
        ]},
    ],
}


def main():
    parser = build_parser('创建/更新探索更多组件定义')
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
