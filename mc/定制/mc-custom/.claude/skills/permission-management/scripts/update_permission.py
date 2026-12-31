#!/usr/bin/env python3
"""
用法: python3 update_permission.py <HOST> <COOKIE> <ID> <NAME> <DESC> <PARENT_ID>
示例: python3 update_permission.py mp-t.mallcoo.cn 'mp_session=xxx' 5816 GHPETView '宠物-列表查看' 5815
"""
import sys
import json
import urllib.request

def main():
    if len(sys.argv) < 7:
        print('用法: python3 update_permission.py <HOST> <COOKIE> <ID> <NAME> <DESC> <PARENT_ID>')
        sys.exit(1)

    host = sys.argv[1]
    cookie = sys.argv[2]
    perm_id = sys.argv[3]
    name = sys.argv[4]
    desc = sys.argv[5]
    parent_id = sys.argv[6]

    url = f'https://{host}/api/pmsn/permission/update/{perm_id}'
    body = json.dumps({
        'name': name,
        'desc': desc,
        'parentId': int(parent_id),
    }).encode()
    req = urllib.request.Request(url, data=body, headers={
        'content-type': 'application/json',
        'cookie': cookie,
    })

    with urllib.request.urlopen(req) as resp:
        data = json.loads(resp.read())

    print(json.dumps(data, ensure_ascii=False))
    if data.get('m') == 1:
        print('更新成功')
    else:
        print('更新失败')
        sys.exit(1)

if __name__ == '__main__':
    main()
