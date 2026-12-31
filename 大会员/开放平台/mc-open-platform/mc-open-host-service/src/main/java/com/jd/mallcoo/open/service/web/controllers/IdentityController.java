package com.jd.mallcoo.open.service.web.controllers;

import com.jd.mallcoo.open.contract.service.CheckOpenAuthRequest;
import com.jd.mallcoo.open.contract.service.dto.ApiAuthorityDTO;
import com.jd.mallcoo.open.core.mongo.open.service.ApiAuthorityService;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

/**
 * 认证、鉴权相关接口
 *
 * @author zhangzhiheng19
 */
@Api(tags = "接口鉴权")
@RestController
@RequestMapping("/Identity")
public class IdentityController extends BaseController {

    @Autowired
    private ApiAuthorityService apiAuthorityService;

    /**
     * 认证鉴权
     */
    @PostMapping("/CheckOpenAuth")
    public BizResult<ApiAuthorityDTO> checkOpenAuth(@RequestBody @Validated CheckOpenAuthRequest request) {

        return apiAuthorityService.checkOpenAuth(request);
    }

}
