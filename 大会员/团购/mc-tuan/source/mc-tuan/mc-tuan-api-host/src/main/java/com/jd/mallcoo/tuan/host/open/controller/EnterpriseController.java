package com.jd.mallcoo.tuan.host.open.controller;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.request.QueryEnterpriseConfigRequest;
import com.jd.mallcoo.tuan.api.contract.response.QueryEnterpriseConfigResponse;
import com.jd.mallcoo.tuan.api.core.service.EnterpriseService;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 企业配置
 */
@RestController
@RequestMapping("/Enterprise/")
@Tag(name = "企业配置")
public class EnterpriseController {

    @Autowired
    private EnterpriseService enterpriseService;

    /**
     * 查询企微配置
     * @param request 查询请求
     * @return 企微配置响应
     */
    @PostMapping("QueryEnterpriseConfig")
    @Operation(summary = "查询企微配置")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public ResultVO<QueryEnterpriseConfigResponse> queryEnterpriseConfig(@RequestBody QueryEnterpriseConfigRequest request) {
        return enterpriseService.queryEnterpriseConfig(request);
    }
}
