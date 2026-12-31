#!/usr/bin/env python3
"""
用法: python3 create_group.py <HOST> <COOKIE> <商场名称>
示例: python3 create_group.py mp-t.mallcoo.cn 'mp_session=xxx' '光环集团'
成功后运行 query_permissions.py 确认新分组 ID
"""
import sys
import json
import urllib.request

def main():
    if len(sys.argv) < 4:
        print('用法: python3 create_group.py <HOST> <COOKIE> <商场名称>')
        sys.exit(1)

    host = sys.argv[1]
    cookie = sys.argv[2]
    name = sys.argv[3]

    url = f'https://{host}/api/pmsn/permission/insert'
    body = json.dumps({'siteId': 76, 'name': name, 'desc': name}).encode()
    req = urllib.request.Request(url, data=body, headers={
        'content-type': 'application/json',
        'cookie': cookie,
    })

    with urllib.request.urlopen(req) as resp:
        data = json.loads(resp.read())

    print(json.dumps(data, ensure_ascii=False))
    if data.get('m') == 1:
        print('创建成功，请运行 query_permissions.py 确认新分组 ID')
    else:
        print('创建失败')
        sys.exit(1)

if __name__ == '__main__':
    main()
