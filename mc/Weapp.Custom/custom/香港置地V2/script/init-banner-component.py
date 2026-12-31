#!/usr/bin/env python3
"""
香港置地V2 首页 — Banner 组件定义
来源：.joycode/specs/hkland-v2-home-components/design.md §4.0 + §4.1

执行：
  cd custom/香港置地V2/temp
  python3 init-banner-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232 --dry-run
  python3 init-banner-component.py --env test --cookie-file ~/.mc_cookie_test --mall-id 10232
更新（幂等）：加 --update COMP_XXX
"""

import os
import sys

SCRIPTS = os.path.expanduser(
    '~/Desktop/JoyCodeCliProject/weapp/.joycode/skills/visual-config-admin/scripts')
sys.path.insert(0, SCRIPTS)

from cc_client import (BizError, TransportError, assert_depth_ok, build_parser,
                       client_from_args, config_depth)

# Banner 单张的子项结构。活动态与非活动态规则完全相同，
# 但 id 在同级内必须唯一，所以用函数按 base 偏移生成，避免手抄两份抄错。
def banner_item_children(base):
    # 后台 list 控件原生支持拖拽排序，数组顺序即展示顺序，
    # 不再需要 sort 字段；「设为首页」需求已移除（视频不再强制置顶）。
    # Banner 素材推荐 750×1800px，C 端 aspectFill 裁剪。
    # media 支持动图/图片/视频，不设 imageCheck 精确宽高 ——
    # 动图与视频尺寸不固定，精确校验会拦掉；C 端 aspectFill 自适应裁剪。
    return [
        {'id': base + 1, 'key': 'media', 'name': '图片/视频', 'type': 'media',
         'required': True,
         'supportLink': True,
         'description': '建议 750×1800px，支持动图/图片/视频，图片可配跳转链接',
         'ext': {'defaultMediaType': 'image'}},
    ]


COMPONENT = {
    'name': '香港置地-小程序-首页-Banner组件',
    'type': 2,
    'supportMallIds': [10232],
    'previewImg': 'sp_mall/8b/e9/m5/16-12de-4147-b713-9a20e2cda2c4.png',
    'description': '首页 Banner，支持活动模式按时间自动切换',

    'layout': {
        'positionMode': 'flow',
        'colSpan': 24,
        'defaultPosition': {'mode': 'flow', 'x': 0, 'y': 0, 'w': 12, 'h': 0},
    },

    'configItems': [
        {'id': 1, 'key': 'activityEnabled', 'name': '活动模式', 'type': 'switch',
         'defaultValue': False},

        {'id': 2, 'key': 'normalBanner', 'name': '非活动模式', 'type': 'group',
         'children': [
             {'id': 21, 'key': 'bannerList', 'name': '图片', 'type': 'list',
              'required': True,
              'ext': {'maxCount': 9},
              'children': banner_item_children(210)},
             {'id': 22, 'key': 'interval', 'name': '轮播间隔(秒)', 'type': 'number',
              'defaultValue': 5,
              'ext': {'min': 0, 'max': 60, 'step': 1, 'precision': 0}},
         ]},

        {'id': 3, 'key': 'activityBanner', 'name': '活动模式', 'type': 'group',
         'children': [
             {'id': 31, 'key': 'bannerList', 'name': '图片', 'type': 'list',
              'ext': {'maxCount': 9},
              'children': banner_item_children(310)},
             {'id': 32, 'key': 'interval', 'name': '轮播间隔(秒)', 'type': 'number',
              'defaultValue': 5,
              'ext': {'min': 0, 'max': 60, 'step': 1, 'precision': 0}},
             {'id': 33, 'key': 'startTime', 'name': '展示开始时间', 'type': 'datetime'},
             {'id': 34, 'key': 'endTime', 'name': '展示结束时间', 'type': 'datetime'},
         ]},
    ],
}


def main():
    parser = build_parser('创建/更新 Banner 组件定义')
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
