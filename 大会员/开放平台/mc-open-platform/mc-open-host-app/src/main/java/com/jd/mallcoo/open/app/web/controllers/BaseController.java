package com.jd.mallcoo.open.app.web.controllers;

import com.jd.mallcoo.open.core.mongo.open.service.OAuthService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.RestController;

import javax.servlet.http.Cookie;
import javax.servlet.http.HttpServletRequest;
import java.util.Arrays;

/**
 * @author zhangzhiheng19
 */
@RestController
public class BaseController {

    protected static final Logger logger = LoggerFactory.getLogger(BaseController.class);

    /**
     * 标准版Lapp存储token的cookie名字
     */
    protected static final String Cookie_MP_Lapp_TokenName = "_token";

    /**
     * 标准版Lapp存储token的MallID名字
     */
    protected static final String Cookie_MP_Lapp_MallID = "_mid";

    @Autowired
    protected OAuthService oAuthService;

    /**
     * 获取C端用户token，从cookie中获取token
     *
     * @param request
     * @return
     */
    public String getTokenFromCookie(HttpServletRequest request) {

        if (request.getCookies() == null) {
            return "";
        }

        Cookie[] cookies = request.getCookies();
        return Arrays.stream(cookies).filter(p -> p != null && Cookie_MP_Lapp_TokenName.equals(p.getName()))
                .map(Cookie::getValue).findFirst().orElse("");
    }

    /**
     * 获取C端用户mallId，从cookie中获取mallId
     *
     * @param request
     * @return
     */
    public Long getMallIdFromCookie(HttpServletRequest request) {

        if (request.getCookies() == null) {
            return null;
        }

        Cookie[] cookies = request.getCookies();
        var mallIdStr = Arrays.stream(cookies).filter(p -> p != null && Cookie_MP_Lapp_MallID.equals(p.getName()))
                .map(Cookie::getValue).findFirst().orElse("");
        return Long.parseLong(mallIdStr);
    }

}
