# Controller Examples - Controller 完整转换示例

**本文档提供完整的 C# 到 Java Controller 转换示例。**

---

## 示例 1: C端 API Controller

### C# 源码

```csharp
using Microsoft.AspNetCore.Mvc;
using Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Lottery.Param;
using Mallcoo.Fun.ClientAPI.ContractModel.DTO.API.V1.Lottery.Model;

namespace Mallcoo.Fun.ClientAPI.Areas.Lottery.Controllers.V1
{
    [ApiController]
    [Route("Lottery/V1/Common")]
    public class CommonController : BaseController
    {
        private readonly CommonService _commonService;

        public CommonController(CommonService commonService)
        {
            _commonService = commonService;
        }

        [HttpPost("ExchangeChance")]
        [TypeFilter(typeof(CheckUserTokenAttribute))]
        public async Task<APIResponse<int>> ExchangeChance(ExchangeChanceParam param)
        {
            param.UserID = UID;
            return await _commonService.ExchangeChance(param);
        }
    }
}
```

### Java 目标码

```java
package com.jd.mallcoo.fun.host.open.controller.lottery;

import com.jd.mallcoo.fun.api.contract.request.ExchangeChanceParam;
import com.jd.mallcoo.fun.common.response.ResultVO;
import com.jd.mallcoo.fun.core.service.CommonService;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.LoginUtil;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 公用接口
 */
@RestController
@RequestMapping("Lottery/V1/Common/")
@Tag(name = "公用接口")
public class CommonController {

    @Autowired
    private CommonService commonService;

    /**
     * 兑换抽奖机会
     *
     * @param param 兑换抽奖机会参数
     * @return 兑换次数
     */
    @PostMapping("ExchangeChance")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<Integer> exchangeChance(@RequestBody ExchangeChanceParam param) {
        param.setUserID(LoginUtil.getUserId());
        return commonService.exchangeChance(param);
    }
}
```

### 转换要点

| 要点 | C# | Java |
|------|-----|------|
| 类注解 | `[ApiController]` | `@RestController` |
| 路由 | `[Route("Lottery/V1/Common")]` | `@RequestMapping("Lottery/V1/Common/")` |
| HTTP 方法 | `[HttpPost("ExchangeChance")]` | `@PostMapping("ExchangeChance")` |
| 参数绑定 | `(ExchangeChanceParam param)` | `@RequestBody ExchangeChanceParam param)` |
| 用户上下文 | `param.UserID = UID;` | `param.setUserID(LoginUtil.getUserId());` |
| 登录验证 | `[TypeFilter(typeof(CheckUserTokenAttribute))]` | `@UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)` |
| 依赖注入 | `private readonly CommonService _commonService;` | `@Autowired private CommonService commonService;` |

---

## 示例 2: 后台管理 API Controller

### C# 源码

```csharp
[TypeFilter(typeof(CheckLoginAttribute))]
[TypeFilter(typeof(CheckPermissionAttribute))]
[Route("MP/User")]
public class UserController : BaseController
{
    private readonly UserService _userService;
    public IdentityContext Identity { get; set; }

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet("UserListData")]
    public IActionResult GetUserListData(int page)
    {
        var users = _userService.GetUsers(page, Identity.CMSUser.ID);
        return Ok(users);
    }
}
```

### Java 目标码

```java
package com.jd.mallcoo.fun.host.mp.controller.user;

import com.jd.mallcoo.fun.common.response.ResultVO;
import com.jd.mallcoo.fun.core.service.UserService;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContext;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

/**
 * 用户控制器
 */
@UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
@CheckPermission
@RequestMapping("MP/User")
public class UserController {

    @Autowired
    private UserService userService;

    /**
     * 获取用户列表数据
     *
     * @param page 页码
     * @return 用户列表
     */
    @GetMapping("UserListData")
    @Operation(summary = "获取用户列表数据")
    public ResultVO getUserListData(int page) {
        AuthContext authContext = AuthContextUtil.getAuthContext();
        CMSUserDTO cmsUser = authContext.getCmsUser();
        Long adminId = cmsUser.getId();
        return ResultVO.success(userService.getUsers(page, adminId));
    }
}
```

### 转换要点

| 要点 | C# | Java |
|------|-----|------|
| 登录验证 | `[TypeFilter(typeof(CheckLoginAttribute))]` | `@UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)` |
| 权限验证 | `[TypeFilter(typeof(CheckPermissionAttribute))]` | `@CheckPermission` |
| 管理员上下文 | `Identity.CMSUser.ID` | `AuthContextUtil.getAuthContext().getCmsUser().getId()` |
| 返回类型 | `IActionResult` | `ResultVO` |
| 返回方式 | `Ok(users)` | `ResultVO.success(users)` |

---

## 📚 相关文档

- **[CORE.md](../CORE.md)** - 核心规则（四大铁律、类型映射、注解映射）
- **[quick-lookup.md](../quick-lookup.md)** - AI 速查卡（决策树、优先级表、错误修复）
- **[errors/common-errors.md](../errors/common-errors.md)** - 通用错误诊断库
- **[controller-conversion.md](../controller-conversion.md)** - Controller 转换规则（精简版）

---

**文档版本**: 1.0.0
**最后更新**: 2026-01-26
**用途**: Controller 完整转换示例
