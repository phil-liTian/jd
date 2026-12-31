# mc-custom 权限点开发规范

## 机制概述

MP 端接口通过 `@CheckPermission` 注解控制访问权限。注解由框架包 `mc-mpuser-auth-filter` 提供，在请求进入 Controller 方法时拦截，对比当前登录用户的权限列表，无权限则拒绝。

权限点 code 字符串统一在 `PermissionList.java` 中以常量形式管理，**同时需要在权限平台手动注册**。

---

## 权限点注册（两步缺一不可）

### 第一步：在 PermissionList.java 中添加常量

文件位置：`mc-custom-host-mp/src/main/java/com/jd/mallcoo/custom/host/mp/web/core/PermissionList.java`

按商场找到对应的 `//region` 区域，添加常量：

```java
//region 光环集团宠物管理
public static final String GH_PET_VIEW           = "GHPETView";
public static final String GH_PET_EXPORT         = "GHPETExport";
public static final String GH_PET_BREED_MANAGE   = "GHPETBreedManage";
public static final String GH_PET_TAG_MANAGE     = "GHPETTagManage";
public static final String GH_PET_AGREEMENT_EDIT = "GHPETAgreementEdit";
//endregion
```

### 第二步：在权限平台注册

调用 `/api/pmsn/permission/insert` 接口创建权限点（见下方 skill）。

---

## Controller 使用方式

```java
import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;

// 单权限点
@CheckPermission(PermissionList.GH_PET_VIEW)
@PostMapping("/QueryPetList")
public BizResult<GHMpPetListResponse> queryPetList(...) {}

// 多权限点（OR 关系，任一满足即可）
@CheckPermission({PermissionList.GH_PET_VIEW, PermissionList.Owner})
@PostMapping("/QueryPetList")
public BizResult<GHMpPetListResponse> queryPetList(...) {}
```

**原则：**
- 列表查询：加 `VIEW` 或主权限点
- 新增/编辑/删除/导入：加对应功能的 `MANAGE` 权限点
- 导出：加独立的 `EXPORT` 权限点
- 只读查询（GetBreedList、GetTagList 等供下拉/展示用）：可不加权限

---

## 命名规范

| 商场 | 前缀 | 示例 |
|------|------|------|
| 光环集团 | `GH` | `GHPETView`、`GHPETExport` |
| 重庆光环（票务） | `ChongQingGuangHuan_` | `ChongQingGuangHuan_Ticket_OrderList` |
| 荟聚 | `HJ_` | `HJ_ENERGY_BASE_CONFIG` |
| 太古 | `POC_` | `POC_MemberLevelConfig_View` |

**操作类型后缀：**

| 后缀 | 含义 |
|------|------|
| `View` / `List` | 列表查看 |
| `Manage` | 新增+编辑+删除 |
| `Edit` | 仅编辑 |
| `Export` | 导出 |
| `Add` | 仅新增 |

---

## 光环集团宠物权限点清单

| 常量名 | 权限点 code | 描述 | 平台 ID（测试） | 绑定接口 |
|--------|-------------|------|----------------|---------|
| `GH_PET_VIEW` | `GHPETView` | 宠物-列表查看 | 5816 | QueryPetList |
| `GH_PET_EXPORT` | `GHPETExport` | 宠物-列表导出 | 5817 | ExportPetList |
| `GH_PET_BREED_MANAGE` | `GHPETBreedManage` | 宠物-品种管理 | 5818 | SaveBreed / DeleteBreed / ImportBreeds |
| `GH_PET_TAG_MANAGE` | `GHPETTagManage` | 宠物-标签管理 | 5819 | SaveTag / DeleteTag |
| `GH_PET_AGREEMENT_EDIT` | `GHPETAgreementEdit` | 宠物-协议编辑 | 5820 | SaveAgreement |

权限平台分组：`光环集团`（groupId=5815，siteId=76）

---

## 如何在权限平台操作

见 skill：`permission-management`（位于 `.claude/skills/`）
