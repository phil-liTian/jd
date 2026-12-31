# 远程 master_base_env 分支删除备份

**日期**：2026-09-16
**操作**：删除 31 个仓库的远程 `master_base_env` 分支
**目的**：记录删除前各分支指向的 commit，万一需要恢复。

## 恢复方法

在对应仓库目录下执行（用下表中的 hash 替换 `<HASH>`）：

```bash
git push origin <HASH>:refs/heads/master_base_env
```

## 删除前各仓库 master_base_env 的 commit hash

| 仓库 | remote | commit hash |
| ---- | ------ | ----------- |
| BI.IMS2 | origin | 9c070e06d284af5c52f07794b0a9f5e976dcdb5f |
| analysis.a.mp | origin | e17c6e66b925bf3d74edad192639d35feb04e20d |
| bi.a.mp | origin | 5a7531bde2197b08a100154bde855bc441a6b4d5 |
| bim.a.mp | origin | 269ef49eb5e2206ad45e2242f1cc92f542908d85 |
| console.a.mp | origin | b4f64bcd1a80df0b8ace9283b70a8b3dd4b53d2f |
| crm3.a.mp | origin | 9ba6b31acc6dd0f2d2c64693fee980ece831702c |
| customtools.a.mp | origin | af0b872491226680c207abafaaa19a96fb968c53 |
| dashboard.a.mp | origin | 148d9cd0eda626fa71eb538104167f13290d2901 |
| email.a.mp | origin | fb17d2625d7885cc8a5e21ef6cf33ab31cc6e2dd |
| general.a.mp | origin | 95f762a1c1373512a2e9452d1e69f79bc9f6bc44 |
| gift.a.mp | origin | 711b262f5e90b79810b1083211b0bf28d8f4ab3a |
| invoicecenter.a.mp | origin | 911dbcaa34f1ce035d478d44d082d8cc76897f8c |
| liteapp2.mpm | origin | 342ff692dd689a16260ac1c65e18b5e388c5766b |
| marketing.a.mp | origin | c52079aa6b1ddd19af233e1e45a141611cc5f6cb |
| mdocs.a.mp | origin | f8a8f8637e65cf48da16158d9df94fae46b21d0b |
| memberight.a.mp | origin | ae808909c8a775401bcb0c40013aaef6da24b543 |
| mp.base | origin | 4abbe4f91b29bdbdc53354cd3f4f0d6a0fa29fff |
| msg-cdp.mpm | origin | b2afa739d52131edb2127baa9daacd051f8637ee |
| msg2.a.mp | origin | b2afa739d52131edb2127baa9daacd051f8637ee |
| opapp.a.mp | origin | 1a015e8eba2b4f36c689b6856d3bec0763223d7d |
| open2.a.mp | origin | 597fb355f6ccd6ce2fd42f1e57314be079d4e13b |
| passport.a.mp | origin | 8132f4e43500a7bde90bb266f1720c562daaeff7 |
| pms.a.mp | origin | 4c27c28e5a3ad0ebd07fe78badd60aabd094a240 |
| pmsn.a.mp | origin | b327cb4dcfb69cc9b46a4f74747a1857145cf77e |
| publicpage.a.mp | origin | 069f1be64b2903a3ca03e62247a9d1720ed719f5 |
| serviceconfig.a.mp | origin | 074ffb6239acc49b54a5167103c3a3e012eb5ddf |
| skynet.a.mp | origin | 212bfb97d643274a978ee724e857966e35a33d9a |
| smscenter.a.mp | origin | d181d5cde91406fce8dbbfbb87dd49747b24f033 |
| userriskcontrol.a.mp | origin | 206c405b223a768ff4105f9458d83b2e0ca4bfec |
| vpay.a.mp | origin | a008baa87936e583cba417bf8ee0f551db8db860 |
| wecom.a.mp | origin | fb01244d2708c8f8b5d5b864290e3e4ae21355d4 |

> 注：msg-cdp.mpm 与 msg2.a.mp 指向同一 hash，属正常（可能同源）。
