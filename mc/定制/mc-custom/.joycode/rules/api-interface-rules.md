# API 接口开发规范

## 概述

本文档定义了 mc-custom 项目中新增/创建 API 接口的格式和规范，包括命名规范、代码结构、代码风格等方面。

---

## 一、接口类型定义

### 1.1 三种接口类型

| 接口类型 | 说明 | 用途 |
|---------|------|------|
| **API** | 面向 C 端用户的接口 | 小程序、APP 等前端调用 |
| **MPAPI** | 面向后台管理的接口 | 运营后台管理系统调用 |
| **ServiceAPI** | 内部服务调用接口 | MQ 消费、定时任务、内部服务调用 |

---

## 二、代码目录位置

### 2.1 各层代码存放目录

| 接口类型 | Controller 层 | Service 层 | Request/Response |
|---------|---------------|------------|------------------|
| **API** | `mc-custom-host-api` | `mc-custom-core` | `mc-custom-contract` |
| **MPAPI** | `mc-custom-host-mp` | `mc-custom-mpcore` | `mc-custom-mpcontract` |
| **ServiceAPI** | `mc-custom-host-service` | `mc-custom-core` | `mc-custom-contract` |

### 2.2 具体包路径

| 类型 | Controller 包路径 | Service 包路径 | DTO 包路径 |
|------|------------------|----------------|------------|
| API | `com.jd.mallcoo.custom.host.open.web.controller` | `com.jd.mallcoo.custom.core.service.custom` | `com.jd.mallcoo.custom.contract.request/dto/response` |
| MPAPI | `com.jd.mallcoo.custom.host.mp.web.controller` | `com.jd.mallcoo.custom.mpcore.service.custom` | `com.jd.mallcoo.custom.mp.contract.request/dto/response` |
| ServiceAPI | `com.jd.mallcoo.custom.host.service.web.controller` | `com.jd.mallcoo.custom.core.service.custom` | `com.jd.mallcoo.custom.contract.base.mq` |

---

## 三、命名规范

### 3.1 Controller 命名

**格式**：`项目缩写 + Controller` / `项目缩写 + MpController`

```
示例：
- BFCController        # API 接口
- CDDYCMpController    # MPAPI 接口（后台管理）
- JialeController      # ServiceAPI 接口
```

### 3.2 Service 命名

**格式**：`项目缩写 + Service`

```
示例：
- BFCService
- CDDYCService
- JialeService
```

### 3.3 Request/Response 命名

**格式**：`项目缩写 + 功能描述 + 类型后缀`

```
示例：
- CDDYCGiftPackageRequest      # 请求类
- CDDYCGiftPackageResponse     # 响应类
- BaseUserIdRequest            # 基础请求类
```

### 3.4 API 路径命名

**格式**：`/项目缩写/Pascal方法名`

```
示例：
- /BFC/IsXingXuanMember
- /CDDYC/GetGiftPackageConfig
- /CDDYC/SaveGiftPackageConfig
```

### 3.5 Service 方法命名

**按操作类型使用统一前缀**：

| 操作类型 | 前缀 | 示例 |
|---------|------|------|
| 单条查询 | `get` | `getGiftPackageConfig` |
| 列表查询 | `query`/`list` | `queryOrderList` |
| 保存/新增 | `save` | `saveGiftPackageConfig` |
| 更新 | `update` | `updateStatus` |
| 删除 | `delete` | `deleteConfig` |
| 判断 | `is`/`has`/`check` | `isXingxXuanMember` |
| 批量操作 | `batch` + 操作 | `batchDelete` |

---

## 四、代码规范

### 4.1 注释规范

**必须包含类注释和方法注释**：

```java
/**
 * 成都大悦城新人礼包管理接口
 * 提供新人礼包配置的查询和保存功能
 */
@RestController
@RequestMapping("/CDDYC")
@Api(tags = "成都大悦城相关定制后台接口")
public class CDDYCMpController extends BaseController {

    /**
     * 查询新人礼包配置
     * @param request 请求参数，包含商场ID
     * @return 新人礼包配置信息
     */
    @ApiOperation("查询新人礼包配置")
    @RequestMapping(value = "/GetGiftPackageConfig", method = RequestMethod.POST)
    public BizResult<DYCGiftPackageResponse> getGiftPackageConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> cddycService.getGiftPackageConfig(x), request);
    }
}
```

### 4.2 权限控制

**权限控制为可选配置，根据业务需要灵活选择**：

```java
// API 接口 - 用户登录验证（可选）
@UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)

// MPAPI 接口 - 后台权限验证（可选）
@CheckPermission(PermissionList.CDDYC_GiftPackageConfig)

// ServiceAPI 接口 - 无需权限验证
```

### 4.3 异常处理

**保持现有方式，使用 BizException**：

```java
throw new BizException(0, "未找到配置信息");
throw new BizException(0, String.format("操作失败：%s", ex.getMessage()));
```

### 4.4 日志记录

**日志记录为可选，开发人员根据需要自行决定**。

---

## 五、完整示例

### 5.1 API 接口示例

#### Controller（mc-custom-host-api）

```java
package com.jd.mallcoo.custom.host.open.web.controller;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.service.custom.BFCService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.AuthenticationModeEnum;
import com.jdd.mallcoo.user.login.UserLoginValidate;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * BFC定制接口
 * 提供BFC相关业务功能
 */
@RestController
@RequestMapping("/BFC")
@Api(tags = "BFC定制接口")
public class BFCController extends BaseController {
    
    @Autowired
    private BFCService bfcService;

    /**
     * 判断是否为星选会员
     * @param request 请求参数，包含用户ID
     * @return 是否为星选会员
     */
    @ApiOperation("判断是否为星选会员")
    @PostMapping("/IsXingXuanMember")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public BizResult<Boolean> isXingxXuanMember(@RequestBody BaseUserIdRequest request) {
        return getResult(x -> bfcService.isXingxXuanMember(x), request);
    }
}
```

#### Service（mc-custom-core）

```java
package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * BFC业务服务
 * 提供BFC相关业务逻辑处理
 */
@Service
public class BFCService extends ServiceBase {
    
    @Autowired
    private ThirdApi thirdApi;

    /**
     * 判断用户是否为星选会员
     * @param request 请求参数
     * @return 是否为星选会员
     */
    public Boolean isXingxXuanMember(BaseUserIdRequest request) {
        var mallcard = getCurrUserCard(request);
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(mallcard.getMobile());
            }});
            setMallID(request.getMallID());
            setMethod("identity_check");
        }});
        if (resp.getCode() == 1) {
            var data = resp.getFormatData(Identity_checkResponse.class);
            if (0 == data.getCode() && data.getSucceed()) {
                return data.getBody().isEMember();
            }
            throw new BizException(0, data.getMessage());
        }
        throw new BizException(0, resp.getMessage());
    }
}
```

### 5.2 MPAPI 接口示例

#### Controller（mc-custom-host-mp）

```java
package com.jd.mallcoo.custom.host.mp.web.controller;

import com.jd.mallcoo.custom.host.mp.web.core.PermissionList;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.request.cddyc.DYCGiftPackageRequest;
import com.jd.mallcoo.custom.mp.contract.response.cddyc.DYCGiftPackageResponse;
import com.jd.mallcoo.custom.mpcore.service.custom.CDDYCService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 成都大悦城相关定制后台接口
 * 提供新人礼包等后台管理功能
 */
@RestController
@RequestMapping("/CDDYC")
@Api(tags = "成都大悦城相关定制后台接口")
public class CDDYCMpController extends BaseController {

    @Autowired
    private CDDYCService cddycService;

    /**
     * 查询新人礼包配置
     * @param request 请求参数，包含商场ID
     * @return 新人礼包配置信息
     */
    @ApiOperation("查询新人礼包配置")
    @RequestMapping(value = "/GetGiftPackageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CDDYC_GiftPackageConfig)
    public BizResult<DYCGiftPackageResponse> getGiftPackageConfig(@RequestBody BaseMallIDRequest request) {
        return getResult(x -> cddycService.getGiftPackageConfig(x), request);
    }

    /**
     * 保存新人礼配置
     * @param request 请求参数，包含配置信息
     * @return 保存后的配置信息
     */
    @ApiOperation("保存新人礼配置")
    @RequestMapping(value = "/SaveGiftPackageConfig", method = RequestMethod.POST)
    @CheckPermission(PermissionList.CDDYC_GiftPackageConfig_Edit)
    public BizResult<DYCGiftPackageResponse> saveGiftPackageConfig(@RequestBody DYCGiftPackageRequest request) {
        return getResult(x -> cddycService.saveGiftPackageConfig(x), request);
    }
}
```

### 5.3 ServiceAPI 接口示例

#### Controller（mc-custom-host-service）

```java
package com.jd.mallcoo.custom.host.service.web.controller;

import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.service.custom.JialeService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 家乐内部服务接口
 * 提供MQ消息处理等内部服务调用
 */
@RestController
@RequestMapping("/Jiale")
public class JialeController extends BaseContoller {
    
    @Autowired
    private JialeService jialeService;

    /**
     * MQ消息处理 - 开卡或绑定会员卡
     * @param request MQ消息内容
     * @return 处理结果
     */
    @PostMapping("/MQOpenOrBindingMallCard")
    public BizResult<Boolean> MQOpenOrBindingMallCard(@RequestBody MQOpenOrBindingMallCardModel request) {
        return getResult(x -> jialeService.MQOpenOrBindingMallCard(x), request);
    }
}
```

---

## 六、规范速查表

### 6.1 新增接口检查清单

- [ ] Controller 类名符合命名规范（缩写 + Controller/MpController）
- [ ] Service 类名符合命名规范（缩写 + Service）
- [ ] Request/Response 类名符合命名规范（缩写 + 功能 + 类型后缀）
- [ ] API 路径符合命名规范（/缩写/Pascal方法名）
- [ ] 代码放在正确的模块目录
- [ ] 类注释完整
- [ ] 方法注释完整
- [ ] @ApiOperation 注解添加
- [ ] 权限注解按需添加
- [ ] Service 方法名使用正确前缀

### 6.2 模块选择指南

| 场景 | 选择模块 |
|------|---------|
| 小程序/APP 前端调用 | API（host-api + core + contract） |
| 运营后台管理 | MPAPI（host-mp + mpcore + mpcontract） |
| MQ 消息消费 | ServiceAPI（host-service + core + contract） |
| 定时任务 | ServiceAPI（host-service + core + contract） |
| 内部服务调用 | ServiceAPI（host-service + core + contract） |