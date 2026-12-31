package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.contract.auth.dto.GetAuthConfigRequest;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 15:58
 */
@RestController
@RequestMapping("/authConfig")
@Validated
public class AuthConfigController {


    @Autowired
    private AuthConfigService authConfigService;

    /**
     * 判断用户密码是否有效
     *
     * @param authConfig
     */
    @RequestMapping(value = "/getByTicket", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean isPasswordEffect(@RequestBody GetAuthConfigRequest authConfig) throws BizException {
        authConfigService.checkPassForceModifyPassword(authConfig.getUpdateDays(), authConfig.getMallId(), authConfig.getGroupId(), authConfig.getAuthOrgType());
        return true;
    }
}
