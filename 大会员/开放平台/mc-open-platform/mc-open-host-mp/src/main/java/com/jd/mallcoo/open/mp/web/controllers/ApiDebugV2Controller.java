package com.jd.mallcoo.open.mp.web.controllers;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.open.contract.mpapi.ApiDebugRequest;
import com.jd.mallcoo.open.contract.mpapi.GetAppKeyRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDebugKeyDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.ApiDebugResultDTO;
import com.jd.mallcoo.open.core.mp.mongo.open.service.ApiDebugService;
import com.jd.mallcoo.open.mp.web.PermissionList;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 在线调试 V2 接口。
 *
 * <p>接口列表、接口详情、应用列表等查询仍复用原有 Controller；
 * 这里只承接 V2 新增的密钥查询和服务端签名调试。
 */
@Api(tags = "在线调试 V2")
@RestController
@RequestMapping("/v2")
public class ApiDebugV2Controller {
    private final ApiDebugService apiDebugService;

    public ApiDebugV2Controller(ApiDebugService apiDebugService) {
        this.apiDebugService = apiDebugService;
    }

    /** 查询应用可用签名密钥，返回公钥供选择；不返回私钥。 */
    @ApiOperation("查询应用可用签名密钥，不返回私钥")
    @PostMapping("/app/getKeyList")
//    @CheckPermission(value = PermissionList.QUERY_APP)
    public BizResult<ApiDebugKeyDTO> getAppKeyList(@RequestBody @Validated GetAppKeyRequest request) {
        return apiDebugService.getAppKeyList(request);
    }

    /** 校验参数后由服务端签名，并复用原 OpenApiService 调用目标接口。 */
    @ApiOperation("执行服务端签名调试")
    @PostMapping("/apiconfig/debugApiConfig")
    @CheckPermission(value = PermissionList.QUERY_APP)
    public BizResult<ApiDebugResultDTO> debugApiConfig(@RequestBody @Validated ApiDebugRequest request) {
        return apiDebugService.debugApiConfig(request);
    }
}
