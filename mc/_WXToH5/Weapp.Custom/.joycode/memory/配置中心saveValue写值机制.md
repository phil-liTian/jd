---
name: 配置中心 saveConfig/saveValue 分离机制
description: >-
  customv3 配置中心 schema 与 value 是两个独立接口——新增 value key 必须走 saveValue，saveConfig 只写
  schema
type: reference
---

customv3 配置中心（/api/customv3/CustomPage/）的 schema 与 value 由两个独立接口负责，混用会导致新 key 的 value 被静默丢弃：

- `saveConfig` —— 只写 schema（configItemsJson/tabs/configItems）。它会**忽略 configValuesJson 里的新增 key**，即使 payload 带了新 key 的 value，回读也不会有；返回 `{data:true}` 无报错，极具迷惑性。
- `saveValue` —— 真正写入 value。payload：`{key, keyName, keyDescription, configValuesJson, MallID}`。缺 keyName 会报"配置名称不能为空"。value 写入必须走这里。
- `getConfig` / `getValue` —— 读取，二者返回结构一致（含 configItemsJson + configValuesJson）。

**Why:** 新天地V3 bottomBar 配置耗费大量时间排查——schema 每次都能存、value 恒丢，误判为"服务端 value 白名单"。真相是一直用 saveConfig 写 value，而 value 必须走 saveValue。floatList 等历史 value 都是后台界面经 saveValue 保存的。

**How to apply:** 向配置中心新增/修改任何 configValues 时，务必两步提交：先 saveConfig 写 schema，再 saveValue 写 value。只调 saveConfig 会导致 value 丢失。图片字段用 mallcoo 图床相对路径 `sp_mall/...png?width=&height=`（外链 URL 也能存，非丢失原因）。