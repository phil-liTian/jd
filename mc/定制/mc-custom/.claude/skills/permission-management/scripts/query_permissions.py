#!/usr/bin/env python3
"""
用法: python3 query_permissions.py <HOST> <COOKIE>
示例: python3 query_permissions.py mp-t.mallcoo.cn 'mp_session=xxx;login_param=xxx'
"""
import sys
import json
import urllib.request

def main():
    if len(sys.argv) < 3:
        print('用法: python3 query_permissions.py <HOST> <COOKIE>')
        sys.exit(1)

    host = sys.argv[1]
    cookie = sys.argv[2]

    url = f'https://{host}/api/pmsn/permission/permissions/structure'
    body = json.dumps({'siteIds': [76]}).encode()
    req = urllib.request.Request(url, data=body, headers={
        'content-type': 'application/json',
        'cookie': cookie,
    })

    with urllib.request.urlopen(req) as resp:
        data = json.loads(resp.read())

    for g in data['d'][0]['group']:
        print(f'Group: {g["id"]} | {g["name"]}')
        for c in g.get('children', []):
            print(f'  {c["id"]} | {c["name"]} | {c["desc"]}')

if __name__ == '__main__':
    main()
