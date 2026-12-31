package com.jd.mallcoo.open.app.web.controllers.user.v2;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.open.app.web.controllers.BaseController;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;

/**
 * C端用户授权-V1版本
 *
 * @author zhangzhiheng19
 */
@Controller("OAuth2Controller")
@RequestMapping("User/OAuth/v2")
public class OAuthController extends BaseController {

    private static CMSUserType[] oauthUserType = new CMSUserType[]{
            CMSUserType.InnerUser, CMSUserType.OperatingUser, CMSUserType.MallUser, CMSUserType.ShopUser};

    /**
     * 后台用户基础信息授权
     */
    @RequestMapping("/BaseInfo")
    public void baseInfo(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {

    }

    /**
     * 用户会员卡信息授权页面
     */
    @RequestMapping("/CardInfo")
    public void cardInfo(@RequestParam(value = "AppID", required = false) String appId
            , @RequestParam(value = "PublicKey", required = false) String publicKey
            , @RequestParam(value = "CallbackUrl", required = false) String callbackUrl
            , HttpServletRequest request, HttpServletResponse response) throws Exception {

    }

}
