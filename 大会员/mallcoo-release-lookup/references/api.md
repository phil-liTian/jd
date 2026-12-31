# 已验证接口

基址：`https://midendpub.mallcoo.cn`。以下字段在 2026-12-22 使用用户提供的登录态只读验证。

## 请求

保留 `accept: application/json`、`midend: false`、`x-requested-with: XMLHttpRequest` 和 Cookie。浏览器的 `sec-ch-ua`、`priority`、`sec-fetch-*` 无需复制。脚本额外提供与接口对应的 Referer。

| 接口 | 查询参数 | Referer |
| --- | --- | --- |
| `/api/customer` | `pageSize=1000`，分页补 `pageIndex` | `/a/deployapply/deployhistory` |
| `/api/app` | `isDel=false&isK8s=true&pageIndex=1&pageSize=1000&customerId=<id>` | `/a/app` |
| `/api/deployapply` | `isDel=false&pageIndex=1&pageSize=100&customerId=<id>` | `/a/deployapply/deployhistory` |

应用和发布接口仅在指定范围时追加 URL 编码的 `keyword`。`isK8s=true` 限制 K8s 应用，并非客户的所有类型应用。

如需 curl，在环境中临时提供 `MALLCOO_COOKIE` 后，通过标准输入配置传入 Cookie，避免放在 curl 参数中；不要把真实值写入示例文件：

```bash
printf 'cookie = "%s"\n' "$MALLCOO_COOKIE" | curl --config - \
  --silent --show-error --fail --max-time 30 \
  --get 'https://midendpub.mallcoo.cn/api/app' \
  -H 'accept: application/json' -H 'midend: false' \
  -H 'x-requested-with: XMLHttpRequest' \
  --data-urlencode 'isDel=false' --data-urlencode 'isK8s=true' \
  --data-urlencode 'pageIndex=1' --data-urlencode 'pageSize=100' \
  --data-urlencode 'customerId=33'
```

优先使用脚本；curl 配置示例仅适用于不含双引号或换行的正常浏览器 Cookie。不要使用 `-v`、shell `set -x` 或 `--location` 传播登录态。

## 响应与分页

响应包装为：

```json
{"d":{"pageIndex":1,"pageSize":10,"totalCount":28,"totalPage":0,"data":[]},"m":1,"e":""}
```

`m=1` 表示本次验证中的业务成功。`e` 可能含调试信息且非空，不能单凭 `e` 非空判失败。`d.data` 是列表。

`totalPage` 实际返回 0，即使有 28 条数据、每页 10 条。必须累计 `d.data` 并以 `totalCount` 和实际分页数据判断结束，不能因 `totalPage=0` 停止。返回页码不增长、重复 ID、提前空页或总数变化时报告分页异常，不能冒充完整查询。

## 字段

客户：`id`、`name`、`code`、`status`、`isDel`、`namespace`。`status` 不是环境类型；用名称/code 及已核实映射区分生产与测试。

应用：`id`、`customerId`、`customerName`、`projectCode`、`projectName`、`sourceAddress`、`projFileAddress`、`isK8s`、`autoBranchTest`、`tagNames`。`sourceAddress` 是 Git 仓库地址。

发布：`id`、`customerId`、`customerName`、`projectCode`、`projectName`、`environmentType`、`environmentTypeDesc`、`deployStatus`、`deployStatusDesc`、`branch`、`commit`、`shortCommit`、`isConfigOnly`、`createTime`、`updateTime`、`applyOnlineBeginTime`、`gitAddress`。

生产成功样例：`environmentType=2` / `Product`，`deployStatus=3` / `Success`。失败样例：`deployStatus=4` / `Fail`。其余枚举未验证，不自行推断。

`branch` 可存 Git tag；`gitAddress` 可为空。未观察到独立 `tag` 或实际部署完成时间字段。若接口新增字段，先核实语义再替换判定口径。
