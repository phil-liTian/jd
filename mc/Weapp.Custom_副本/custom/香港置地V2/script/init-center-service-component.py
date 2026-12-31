#!/usr/bin/env python3
"""
香港置地V2 个人中心 — 会员服务组件定义
来源：.joycode/specs/hkland-v2-user-center/design.md §3

可配置核心：区块标题 + 功能入口列表（4列×3行网格，10 项）。
配置为空时 C 端回退 centerConstants.js 的 SERVICE_DEFS 默认 10 项。

执行：
  python3 init-center-service-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-center-service-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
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
    'name': '香港置地-小程序-个人中心-会员服务组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/89/ee/qb/39-f6b0-4919-a0f7-598ed9191e40.png',
    'description': '个人中心功能网格，4列×3行，空则回退默认 10 项',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'title', 'name': '区块标题', 'type': 'input',
         'defaultValue': '我的会员服务'},

        {'id': 2, 'key': 'services', 'name': '功能入口', 'type': 'list',
         'ext': {'maxCount': 10},
         'children': [
             {'id': 21, 'key': 'icon', 'name': '图标', 'type': 'image',
              'description': '建议 92×92px，透明底 png',
              'imageCheck': {'width': 92, 'height': 92}},
             {'id': 22, 'key': 'text', 'name': '文案', 'type': 'input', 'required': True},
             {'id': 23, 'key': 'link', 'name': '跳转链接', 'type': 'link'},
             {'id': 24, 'key': 'visibleTo', 'name': '可见性', 'type': 'radio-group',
              'defaultValue': 'all',
              'options': [
                  {'value': 'all', 'name': '全部'},
                  {'value': 'office', 'name': '仅办公'},
                  {'value': 'apartment', 'name': '仅公寓'},
              ]},
             {'id': 26, 'key': 'startTime', 'name': '上架时间', 'type': 'datetime'},
             {'id': 27, 'key': 'endTime', 'name': '下架时间', 'type': 'datetime'},
         ]},
    ],
}


def main():
    parser = build_parser('创建/更新个人中心会员服务组件定义')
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
