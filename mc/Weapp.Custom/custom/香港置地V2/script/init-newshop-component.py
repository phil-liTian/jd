#!/usr/bin/env python3
"""
香港置地V2 首页 — 新店推荐组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.3

执行：
  python3 init-newshop-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-newshop-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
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
    'name': '香港置地-小程序-首页-新店推荐组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/81/e3/m9/3b-7a1e-4e55-a0ee-53e010a88da9.png',
    'description': '首页新店推荐，横向流式卡片，最多 5 张，关联商户详情页',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'cardList', 'name': '商户卡片', 'type': 'list', 'required': True,
         'ext': {'maxCount': 9},
         'children': [
             {'id': 11, 'key': 'image', 'name': '商户图片', 'type': 'image', 'required': True,
              'description': '建议 329×378px，≤4M，png/jpg/jpeg',
              'imageCheck': {'width': 329, 'height': 378}},
             # select-shop 缺省多选返回 number[]，显式 multiple=False 存单个 ID；
             # 读取侧仍要兼容数组形态（旧值或后台改配）
             {'id': 12, 'key': 'shop', 'name': '商户', 'type': 'select-shop', 'required': True,
              'multiple': False},
             {'id': 13, 'key': 'title', 'name': '卡片主标题', 'type': 'input'},
             {'id': 14, 'key': 'subTitle', 'name': '卡片副标题', 'type': 'textarea'},
         ]},
    ],
}


def main():
    parser = build_parser('创建/更新新店推荐组件定义')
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
