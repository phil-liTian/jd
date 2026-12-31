#!/usr/bin/env python3
"""
香港置地V2 首页 — 卡片 Banner 组件定义
与主 Banner 组件结构相同（media + supportLink），但无活动模式。

执行：
  cd custom/香港置地V2/temp
  python3 init-card-banner-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-card-banner-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
更新（幂等）：加 --update COMP_XXX
"""

import os
import sys

SCRIPTS = os.path.expanduser(
    '~/Desktop/JoyCodeCliProject/weapp/.joycode/skills/visual-config-admin/scripts')
sys.path.insert(0, SCRIPTS)

from cc_client import (BizError, TransportError, assert_depth_ok, build_parser,
                       client_from_args, config_depth)


def card_banner_item_children(base):
    # 与主 Banner 相同：media 开启 supportLink，图片可配链接、视频不可
    return [
        {'id': base + 1, 'key': 'media', 'name': '图片/视频', 'type': 'media',
         'required': True,
         'supportLink': True,
         'description': '建议 657×493px，支持图片/视频，图片可配跳转链接',
         'ext': {'defaultMediaType': 'image'}},
    ]


COMPONENT = {
    'name': '香港置地-小程序-首页-卡片Banner组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/84/ec/r2/20-1d4a-4b0a-b8c5-aeaea1220006.png',
    'description': '首页卡片Banner，图片/视频混排轮播，最多 9 个',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'bannerList', 'name': '图片', 'type': 'list',
         'required': True,
         'ext': {'maxCount': 9},
         'children': card_banner_item_children(10)},
        {'id': 2, 'key': 'interval', 'name': '轮播间隔(秒)', 'type': 'number',
         'defaultValue': 5,
         'ext': {'min': 0, 'max': 60, 'step': 1, 'precision': 0}},
    ],
}


def main():
    parser = build_parser('创建/更新 卡片Banner 组件定义')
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
