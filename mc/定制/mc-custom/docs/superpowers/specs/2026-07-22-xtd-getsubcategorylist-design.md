# XTD 获取内容二级分类列表（代理接口）设计

**日期：** 2026-07-22
**模块：** 新天地（XTD）后台 · 内容配置
**接口类型：** MPAPI（后台管理）
**关联：** `2026-07-21-xtd-content-config-crud-design.md`（内容配置 CRUD，本接口为其同 region 的查询代理）

## 背景

XTDController 的「内容配置」region 已有 Save / GetList / Get / Delete 四个 CRUD 接口。前端在内容配置编辑场景下，需要拉取 content 服务（`content.service.url`）的内容二级分类列表，用于二级分类的下拉/选择。

现新增一个代理接口：透传调用 content 服务的 `Article/GetSubCategoryList`，把其返回结果解包后回传前端，不做任何业务加工。接口物理位置放在「删除内容配置」之后、内容配置 region 结束之前。

## 数据流

```
前端 POST /XTD/Article/GetSubCategoryList  { MallID, OnlyNotHide }
  → XTDController.getSubCategoryList   (@CheckPermission XTD_CONTENT_CONFIG)
  → XTDService.getSubCategoryList(request)
  → ArticleClient.GetSubCategoryList(request)   // retrofit, baseUrl = ${content.service.url}
  → content 服务返回 McBaseResponse<Object> { m:code, d:data, e:message }
  → 解包：new BizResult<>(code, message, data)
  → 前端 { Code, Message, Data }
```

content 服务的成功 code 为 `1`，与 `BizResult` 成功语义（`getBizCode() == 1`）一致，可直接映射，无需转换。

## 改动清单

### 1. 新建 `ArticleSubCategoryRequest`

路径：`mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/article/dto/ArticleSubCategoryRequest.java`

仿现有 `ArticleCategoryRequest` 风格（public 字段，无 getter/setter），承接前端入参并作为 retrofit 请求体：

```java
package com.jd.mallcoo.custom.mpcore.client.article.dto;

/**
 * 内容二级分类列表请求
 */
public class ArticleSubCategoryRequest {
    /** 商场ID */
    public Long MallID;
    /** 仅返回未隐藏的（true 只返回未隐藏） */
    public Boolean OnlyNotHide;
}
```

字段名（`MallID` / `OnlyNotHide`）与前端约定保持一致，Jackson 按字段名序列化发给 content 服务。

### 2. `ArticleClient` 新增方法

路径：`mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/client/article/ArticleClient.java`

```java
/**
 * 内容二级分类列表
 */
@POST("Article/GetSubCategoryList")
McBaseResponse<Object> GetSubCategoryList(@Body ArticleSubCategoryRequest request);
```

返回类型用 `McBaseResponse<Object>`：`d` 由 Jackson 反序列化为 `ArrayList` / `LinkedHashMap`，原样透传给前端，**不臆造子分类强类型模型**（需求仅要求"把返回返回给前端即可"）。如后续需要强类型字段，再补 `SubCategoryModel` 即可。

### 3. `XTDService` 新增方法 + 注入 `ArticleClient`

路径：`mc-custom-mpcore/src/main/java/com/jd/mallcoo/custom/mpcore/service/custom/XTDService.java`

在类字段区注入 ArticleClient，并在「内容配置」region 内、`deleteContentConfig` 之后新增：

```java
@Autowired
private ArticleClient articleClient;

/**
 * 获取内容二级分类列表（代理 content 服务）
 *
 * @param request
 * @return
 */
public BizResult<Object> getSubCategoryList(ArticleSubCategoryRequest request) {
    McBaseResponse<Object> resp = articleClient.GetSubCategoryList(request);
    if (resp == null) {
        return new BizResult<>(0, "内容服务调用失败");
    }
    return new BizResult<>(resp.getCode(), resp.getMessage(), resp.getData());
}
```

需要新增 import：`com.jd.mallcoo.custom.mpcore.client.article.ArticleClient`、`com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleSubCategoryRequest`、`com.jd.mallcoo.custom.mpcore.client.McBaseResponse`。`BizResult` 已 import。

### 4. `XTDController` 新增接口

路径：`mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/controller/XTDController.java`

放在 `deleteContentConfig` 方法之后、`//endregion` 之前：

```java
/**
 * 获取内容二级分类列表（代理 content 服务）
 *
 * @param request
 * @return
 */
@ApiOperation("获取内容二级分类列表")
@PostMapping("/Article/GetSubCategoryList")
@CheckPermission(PermissionList.XTD_CONTENT_CONFIG)
public BizResult<Object> getSubCategoryList(@RequestBody ArticleSubCategoryRequest request) {
    return xtdService.getSubCategoryList(request);
}
```

Controller 需新增 import：`com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleSubCategoryRequest`。其余（`BizResult`、`PostMapping`、`RequestBody`、`ApiOperation`、`CheckPermission`、`PermissionList`）均已存在。

## 关键决策

| 决策点 | 选择 | 理由 |
|--------|------|------|
| 路径 | `/XTD/Article/GetSubCategoryList` | 镜像 content 服务路径，加 `/XTD` 类级前缀；语义清晰 |
| 权限 | `XTD_CONTENT_CONFIG` | 与同 region 其他接口统一校验 |
| 入参 DTO | 直接用 client DTO（`ArticleSubCategoryRequest`） | 与 `CommonController` 文章代理（`GetArticleCategoryList`）风格一致；纯透传无需 mpcontract 层 |
| 返回 | 解包成 `BizResult<Object>` 透传 `data` | 避免 content 响应被框架再包一层导致 `{ d: { d: [...] } }` 双层结构 |
| 不建子分类强类型模型 | 用 `Object` | 需求仅要求透传；避免臆造字段 |
| 代理方法归属 | `XTDService`（注入 ArticleClient） | 与内容配置功能内聚；符合 XTDService 直接注入 client 的现有风格 |

## 不做的事

- 不改 content 服务本身。
- 不改 `McBaseResponse` 等公共类。
- 不新增 mpcontract 层 Request/Response（直接用 client DTO 透传）。
- 不对 content 返回做字段映射 / 过滤 / 排序等业务加工。

## 错误处理

- `articleClient.GetSubCategoryList` 返回 `null`（网络/反序列化异常被 retrofit 吞掉时）：返回 `BizResult(0, "内容服务调用失败")`。
- content 服务返回非成功 code（`code != 1`）：原样透传其 `code` 与 `message`，前端据此提示。

## 验证

- 编译：`mvn package -pl mc-custom-host-mp -am -DskipTests` 通过。
- 重启本地服务后，`POST /XTD/Article/GetSubCategoryList` 带 `MallID`（如 10008）+ `OnlyNotHide: true`，预期返回 content 服务的二级分类列表，结构为单层 `BizResult`。