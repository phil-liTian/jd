# 小程序 mallId 为 0 导致小程序不可用

- **记录日期**：2026-10-20
- **影响环境**：测试环境已确认（`liteapp.mp-t.mallcoo.cn`）

---

## 一、数据库连接

小程序数据存放在 MongoDB，三个库共用同一实例。连接配置见各项目下的
`appsettings.{环境}.json`，MP 后台为
`source/Mallcoo.LiteApp.MP/Mallcoo.LiteApp.MP/Mallcoo.LiteApp.MP.Website/appsettings.test.json`。

| 配置项 | 库名 | 本次涉及的集合 |
|---|---|---|
| `MongoDB_MP_LiteApp` | `LiteApp` | `WxMiniApp`（小程序主数据） |
| `MongoDB_MP_OPService` | `SP_OPService` | `WxMiniAppAuth`（授权小程序的 `MallIDs`） |
| `MongoDB_MP_SP_Mall` | `SP_Mall` | 商场基础数据 |

测试环境实例：

- 主库（可写）：`master-t.stand.mongo:29003`
- 从库（只读）：`slave01-t.stand.mongo:29004`
- 账号：`muser`，密码见上述 `appsettings.test.json` 的 `ConnString`

```bash
mongosh "mongodb://muser:<password>@master-t.stand.mongo:29003/LiteApp?authSource=admin"
```

注意事项：

- 刷数据必须连主库，配置里的连接串带 `slaveOk=true`，直接用会落到从库。
- `authSource` 配置串中未指定，按实际情况试 `admin` 或 `LiteApp`，连不上则去掉该参数。
- 主机名为内网域名，需在公司网络或 VPN 环境下解析。
- 集合名由框架 `MallCoo.Framework.MongoDB` 按实体名映射，执行前先 `show collections` 核对。

---

## 二、现象

1. MP 后台接口 `POST /api/WxMiniAppApi/GetWxMiniApp` 返回的 `MallID` 为 `0`。
2. 微信小程序端 `wx.getExtConfigSync()` 取到的 `mallId` 为 `0`，小程序启动后无法定位商场，页面不可用。

---

## 三、业务场景

**小程序解绑后重新绑定，会触发该问题。**

重新授权时，`SP_OPService.WxMiniAppAuth` 中的授权记录会被重建。若此时该记录的 `MallIDs`
为空（商场关联尚未重新建立），后台新增小程序页从授权列表取到的就是空值，`MallID` 直接落成 0。

> `WxMiniAppAuth.MallIDs` 在本仓库中**只有读取、没有写入**，由开放平台授权服务维护。
> 排查时若发现该字段为空，需要到对应系统确认商场关联是否已恢复。

除解绑重绑外，以下情况同样会落成 0（见 4.1）：授权记录绑定了多个商场。

---

## 四、根因

两个表现来自同一个字段 `WxMiniApp.MallID`，但生效路径不同，**修复后必须重新提交发布**，否则小程序端不会变化。

| | 后台返回的 `MallID` | 小程序端 `getExtConfigSync().mallId` |
|---|---|---|
| 取值方式 | 实时读库 | 提交代码包时固化的 ext_json 快照 |
| 刷库后是否立即生效 | 是 | 否，需重新提交并发布 |

### 4.1 `WxMiniApp.MallID` 写入时就是 0

`GetWxMiniApp` 原样返回库里的值，中间无任何计算
（`WxMiniAppApiController.cs:511` → `WxMiniAppRepository.cs:118`）。

新增页取值逻辑（`js/WxLiteApp/add.js:61`）：

```javascript
$("#hidMallID").val(trSelected.find(".liteapp_list_MallIDs").text());
```

`MallIDs` 是授权记录中的 `List<long>`（`SP_OPService.WxMiniAppAuth.MallIDs`），
直接取整列的渲染文本。两种情况都会落成 0：

- 授权记录 `MallIDs` 为空 → 文本为空串 → 模型绑定 `long` 得 `0`（**解绑重绑即属此类**）
- 授权了多个商场 → 文本为 `"1234,5678"` → 无法绑定为 `long` → 同样得 `0`

### 4.2 后台编辑改不回来

编辑路径根本不写 `MallID`，三处共同导致：

1. `UpdateMiniAppRequest.cs` 没有 `MallID` / `MallName` 字段，前端 `add.js:212` 虽然 post 了，服务端直接丢弃
2. `WxMiniAppRepository.cs:150-168` 的 `UpdateOne` 的 `Update.Set(...)` 链里没有 `MallID`
3. `add.js:432` 编辑模式只填展示用的 `#selectliteapp_list_MallIDs`，没有回填隐藏域 `#hidMallID`

结果：`MallID` 自创建那一刻起被永久冻结，后台只能改 `Malls` 列表，改不动 `MallID`。
**这也是必须直接改库的原因。**

### 4.3 ext_json 的 `mallId` 来自 `MallID`，且是快照

`WxMiniAppService.cs:502` 把 `MallID` 写进 ext_json 的占位符参数：

```csharp
result.Add("mallid", app.MallID.ToString());
result.Add("homePageUrl", homePageUrl + app.MallID.ToString());   // 首页地址也会错成 .../0
```

随后由 `MiniAppBuilder.CalculateExtJson` 替换模板 `Config.ExtJson` 中的 `{{mallid--商场ID--string}}` 占位符。

关键在于：**ext_json 只在调用微信 `WxaCommit` 时固化上传**，入口有两个 ——
`WxMiniAppService.SubmitExp`（后台手动提交体验版）与自动升级 Job
（`WxMiniAppAutoUpgradeService.cs:464-486`，逻辑完全相同）。

只刷库不重新提交，微信侧拿到的仍是旧快照。

### 4.4 客户端本地缓存优先级更高

`Mallcoo.Weapp.Mall/utils/struts/miniLaunch.js:99`：

```javascript
app.setMallId(common.getCookie(siteCommon.Cookie_MallID) || extjson.mallId, extjson.domain)
```

本地 cookie 中的旧 `MallID` 优先于 ext_json。即使 ext_json 已修正，未清缓存的客户端读到的还是 0。

---

## 五、解决方案

三步缺一不可。只做第一步，后台显示会恢复正常，但小程序端毫无变化。

### 5.1 刷 `MallID` 字段

执行前先 dry-run 看影响范围：

```js
use LiteApp
db.WxMiniApp.find({ IsDel: false, MallID: 0 }, { _id:1, Name:1, AppID:1, MallID:1, Malls:1 })
```

单条修复：

```js
db.WxMiniApp.updateOne(
  { _id: NumberLong(177) },
  { $set: { MallID: NumberLong(1234), MallName: "<商场名>" } }
)
```

批量按 `Malls[0]` 兜底：

```js
db.WxMiniApp.find({ IsDel: false, MallID: 0, "Malls.0": { $exists: true } }).forEach(function (d) {
  db.WxMiniApp.updateOne(
    { _id: d._id },
    { $set: { MallID: NumberLong(d.Malls[0].MallId), MallName: d.Malls[0].MallName } }
  );
});
```

> ⚠️ 必须用 `NumberLong`。`MallData.MallId` 是 `int`(int32)，而 `WxMiniApp.MallID` 是 `long`(int64)。
> 直接写数字会存成 int32，C# 反序列化 `long` 时抛类型异常。

### 5.2 重新提交并发布

后台走「提交体验版」→ 审核 → 发布。ext_json 是提交时的快照，不重新提交则微信侧不会更新。

### 5.3 清客户端缓存

- 微信开发者工具：清缓存 → 全部清除
- 真机：删除小程序后重新进入

> 排查「改完还是 0」时，先核对 5.2、5.3 是否执行过 —— 漏做这两步的表现与「没修」完全一致。

---

## 六、验证方式

### 6.1 后台接口

```bash
curl --url 'https://liteapp.mp-t.mallcoo.cn/api/WxMiniAppApi/GetWxMiniApp' \
  -H 'content-type: application/x-www-form-urlencoded; charset=UTF-8' \
  -H 'x-requested-with: XMLHttpRequest' \
  -b '<管理后台登录 Cookie>' \
  --data-raw 'MiniAppId=177'
```

返回的 `MallID` 应为正确商场 ID。

### 6.2 小程序端

```javascript
console.log('ext:', JSON.stringify(wx.getExtConfigSync()))
```

| 输出 | 结论 |
|---|---|
| `mallId: "1234"`（正确值） | ext_json 已修复 |
| `mallId: "0"` | 5.2 未执行或未发布成功，微信侧仍是旧快照 |
| 值正确但业务仍为 0 | 客户端本地缓存 → 执行 5.3 |

### 6.3 验收标准

三条全部通过才算修复完成：

1. `GetWxMiniApp` 返回正确的 `MallID`
2. `wx.getExtConfigSync()` 输出正确的 `mallId`
3. 清缓存后冷启动，首页能正常加载对应商场数据
