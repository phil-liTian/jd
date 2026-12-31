package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.contract.auth.dto.GetAuthConfigRequest;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.service.AuthTokenService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RequestParam;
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

    @Autowired
    private AuthTokenService authTokenService;

    /**
     * 判断用户密码是否有效
     *
     * @param authConfig
     * @param token      登录 token，用于解析当前用户并判断指定用户生效范围
     */
    @RequestMapping(value = "/isPasswordEffect", method = {RequestMethod.GET, RequestMethod.POST})
    public boolean isPasswordEffect(@RequestBody GetAuthConfigRequest authConfig,
                                    @RequestParam("_token") String token) throws BizException {
        String userName = null;
        CMSUser user = authTokenService.getUserByToken(token);
        if (user != null) {
            userName = user.getName();
        }
        return authConfigService.checkPassForceModifyPassword(authConfig.getUpdateDays(), authConfig.getMallId(),
                authConfig.getGroupId(), authConfig.getAuthOrgType(), userName);
    }
}
