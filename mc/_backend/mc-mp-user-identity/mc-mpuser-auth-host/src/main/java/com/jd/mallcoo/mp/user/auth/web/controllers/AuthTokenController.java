package com.jd.mallcoo.mp.user.auth.web.controllers;

import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.pojo.AuthToken;
import com.jd.mallcoo.mp.user.service.AuthTokenService;
import lombok.NonNull;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import javax.validation.constraints.NotBlank;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 18:47
 */
@RestController
@RequestMapping("/authToken")
@Validated
public class AuthTokenController {

    @Autowired
    private AuthTokenService authTokenService;

    /**
     * 根据Code获取用户Token
     *
     * @param ticket
     * @return
     */
    @RequestMapping(value = "/getByTicket", method = {RequestMethod.GET, RequestMethod.POST})
    public String getByTicket(@RequestParam("ticket") @NotBlank String ticket) throws BizException {

        AuthToken authToken = authTokenService.getByTicket(ticket, 1);
        if (authToken == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return authToken.getToken();
    }


    /**
     * 获取用户Token
     *
     * @param uid
     * @param siteId
     * @return
     */
    @RequestMapping(value = "/getUserToken", method = {RequestMethod.GET, RequestMethod.POST})
    public String getUserToken(@RequestParam("uid") long uid, @RequestParam("siteId") int siteId) throws BizException {
        AuthToken model = authTokenService.getOrUpdateByUidAndSiteId(uid, siteId);
        if (model == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return model.getToken();
    }

    /**
     * 获取用户Token
     *
     */
    @RequestMapping(value = "/checkUserToken", method = {RequestMethod.GET, RequestMethod.POST})
    public String checkUserToken(@RequestParam("uid") long uid) throws BizException {
        AuthToken model = authTokenService.getUserEffectiveToken(uid);
        if (model == null) {
            throw new BizException(ExceptionEnum.NO_ITEM_FOUND);
        }
        return model.getToken();
    }
}
