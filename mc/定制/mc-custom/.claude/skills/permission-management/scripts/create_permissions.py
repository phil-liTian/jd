#!/usr/bin/env python3
"""
用法: python3 create_permissions.py <HOST> <COOKIE> <PARENT_ID>
示例: python3 create_permissions.py mp-t.mallcoo.cn 'mp_session=xxx' 5815

修改下方 ITEMS 列表后执行。
格式: ('权限点name', '权限点desc')
返回码: m=1 成功 | m=521 name 已存在（跳过）
"""
import sys
import json
import urllib.request

ITEMS = [
    ('XTD3RightsView',                '会员权益-列表查看'),
    ('XTD3RightsManage',              '会员权益-增删改'),
    ('XTD3RightsCategoryManage',      '权益分类-增删改'),
    ('XTD3RightsGlobalConfigManage',  '全局配置-增删改'),
]

def create_permission(host, cookie, name, desc, parent_id):
    url = f'https://{host}/api/pmsn/permission/insert'
    body = json.dumps({
        'siteId': 76,
        'name': name,
        'desc': desc,
        'parentId': int(parent_id),
    }).encode()
    req = urllib.request.Request(url, data=body, headers={
        'content-type': 'application/json',
        'cookie': cookie,
    })
    with urllib.request.urlopen(req) as resp:
        return json.loads(resp.read())

def main():
    if len(sys.argv) < 4:
        print('用法: python3 create_permissions.py <HOST> <COOKIE> <PARENT_ID>')
        sys.exit(1)

    host = sys.argv[1]
    cookie = sys.argv[2]
    parent_id = sys.argv[3]

    for name, desc in ITEMS:
        result = create_permission(host, cookie, name, desc, parent_id)
        m = result.get('m')
        status = '成功' if m == 1 else ('已存在' if m == 521 else f'失败(m={m})')
        print(f'{name} => {status} | {json.dumps(result, ensure_ascii=False)}')

if __name__ == '__main__':
    main()
