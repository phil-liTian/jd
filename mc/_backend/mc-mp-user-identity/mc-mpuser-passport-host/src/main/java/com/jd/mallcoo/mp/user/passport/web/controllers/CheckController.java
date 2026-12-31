package com.jd.mallcoo.mp.user.passport.web.controllers;

import com.google.zxing.WriterException;
import com.jd.mallcoo.mall.enums.SmsTypeEnum;
import com.jd.mallcoo.mall.pojo.SmsVCode;
import com.jd.mallcoo.mall.service.SmsVCodeService;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.GoogleAuthenticator;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.common.utils.UrlUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.contract.passport.*;
import com.jd.mallcoo.mp.user.contract.passport.dto.*;
import com.jd.mallcoo.mp.user.passport.core.domain.LoginParam;
import com.jd.mallcoo.mp.user.passport.core.service.OpenUserService;
import com.jd.mallcoo.mp.user.passport.core.service.UserService;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.BooleanUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.util.StringUtils;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import javax.validation.constraints.NotBlank;
import java.io.IOException;
import java.time.LocalDateTime;

/**
 * 登录 手机验证码验证(单商家开启手机验证参数)
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/17 11:25
 */
@RestController
@RequestMapping("/check")
@Slf4j
@Validated
public class CheckController {

    private static final Logger logger = LoggerFactory.getLogger(CheckController.class);

    @Autowired
    private UserService userService;

    @Autowired
    private SmsVCodeService smsVCodeService;

    @Autowired
    private OpenUserService openUserService;

    private final String LOGIN_PARAM_COOKIE_NAME = "login_param";

    private final String NULL = "null";


    @Value("${defaultMallId}")
    private String DEFAULT_MALLID;
    /**
     * 手机验证码View
     */
    @GetMapping("/getMobile")
    public LoginDTO getMobile(@CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String loginParamCookie) {
        LoginParam loginParam = userService.getLoginCookie(loginParamCookie);
        LoginDTO dto = new LoginDTO();
        dto.setMallId(String.valueOf(loginParam.getMallId()));
        dto.setMobile(loginParam.getMobile());
        return dto;
    }
    /**
     * 获取短信验证码
     *
     * @return
     */
    @PostMapping("/getSmsCodeTest")
    public boolean getSmsCode() {

        return  smsVCodeService.sendSmsVCode(58, "13812402258", SmsTypeEnum.BIND_MOBILE);
    }

    /**
     * 获取短信验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/getSmsCode")
    public boolean getSmsCode(@RequestBody @Validated SendSmsCodeRequest request,
                              @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String paramCookie) throws Exception {
        LoginParam loginParam = userService.getLoginCookie(paramCookie);
        long mallId = loginParam.getMallId();
        var userRealMobile = loginParam.getMobile();
        //验证手机号匹配
        if (!StringUtils.isEmpty(userRealMobile) && !request.getMobile().equals(userRealMobile)) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }

        userService.checkLimitPhoneCode(request.getMobile());
        boolean success = smsVCodeService.sendSmsVCode(mallId, request.getMobile(), SmsTypeEnum.BIND_MOBILE);
        if (!success) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_FAILED);
        }
        //TODO redis改mongo userBiz.SetPhoneCodeCount(request.getMobile());
        userService.setLimitPhoneCode(request.getMobile());
        return true;
    }

    /**
     * 获取初次登录绑定手机号短信验证码
     *
     */
    @PostMapping("/getSmsCodeBind")
    public boolean getSmsCodeBind(@RequestBody @Validated SendSmsCodeRequest request,
                              @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String paramCookie) throws Exception {
        LoginParam loginParam = userService.getLoginCookie(paramCookie);
        long mallId = Long.parseLong(DEFAULT_MALLID);
        var userRealMobile = loginParam.getMobile();
        //验证手机号匹配
        if (!StringUtils.isEmpty(userRealMobile) && !request.getMobile().equals(userRealMobile)) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }

        userService.checkLimitPhoneCode(request.getMobile());
        boolean success = smsVCodeService.sendSmsVCode(mallId, request.getMobile(), SmsTypeEnum.BIND_MOBILE);
        if (!success) {
            throw new BizException(ExceptionEnum.SEND_SMS_CODE_FAILED);
        }
        userService.setLimitPhoneCode(request.getMobile());
        return true;
    }


    /**
     * 验证短信验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/checkSmsCode")
    public PostLoginDTO checkSmsCode(HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                                     @RequestBody @Validated CheckSmsCodeRequest request,
                                     @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String paramCookie) throws Exception {

        LoginParam loginParam = userService.getLoginCookie(paramCookie);

        long mallId = loginParam.getMallId();
        String userRealMobile = loginParam.getMobile();
        String userName = loginParam.getUserName();
        Boolean persistent = loginParam.getPersistent();
        int persistentDays = loginParam.getPersistentDays();
        Boolean checkPhoneForLogin = loginParam.getCheckPhoneForLogin();
        Boolean checkAuthCode = loginParam.getCheckAuthCode();
        Boolean firstLogin = loginParam.getFirstLogin();
        String pwd = loginParam.getPassword();

        userName = UrlUtil.urlDecode(userName);
        //验证手机号
        if (!StringUtils.isEmpty(userRealMobile) && !request.getMobile().equals(userRealMobile)) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }
        //验证短信验证码
        smsVCodeService.verifySmsVCode(mallId, request.getMobile(), SmsTypeEnum.BIND_MOBILE, request.getCode());
        //TODO
        //验证成功清除redis缓存
        userService.clearPhoneCodeCount(request.getMobile());
        //手机验证成功之后加cookie
        CMSUser user = userService.getUserByName(userName, false);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        Boolean first = user.getIsActivation() == 1;
        //endregion
        //开启手机验证或者未开启Google验证，直接登录
        if (checkPhoneForLogin || !checkAuthCode) {
            //用户原手机号如果为空，把本次验证的手机号作为用户的绑定手机号
            if (user.getMobile() == null || user.getMobile().trim().length() == 0) {
                userService.modifyMobile(user.getId(), request.getMobile());
            }
            //region 首次登陆修改密码

            if (first) {
                userService.modifyPassWord(user.getId(), user.getPassword(),  Md5Util.md5EncryptTo16(pwd), LocalDateTime.now(), user.getName());
                Boolean isActivation = userService.modifyIsActivation(user.getId(), 2);
                if (isActivation) {
                    //把激活记录删除
                    openUserService.deleteOpenUser(user.getId());
                }
            }
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }

        if (checkPhoneForLogin) {
            checkAuthCode = false;
        }
        loginParam.setMobile(request.getMobile());
        loginParam.setCheckPhoneForLogin(false);
        loginParam.setCheckAuthCode(checkAuthCode);
        userService.addLoginCookie(servletResponse, loginParam);
        PostLoginDTO dto = new PostLoginDTO();
        dto.setMobile(request.getMobile());
        dto.setCheckPhoneForLogin(0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setFirstLogin(firstLogin ? 1 : 0);
        dto.setGoogleSecretKey(user.getGoogleAuthSecretKey());
        return dto;
    }

    /**
     * 验证短信验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/checkSmsCodeBind")
    public PostLoginDTO checkSmsCodeBind(HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                                     @RequestBody @Validated CheckSmsCodeRequest request,
                                     @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String paramCookie) throws Exception {

        LoginParam loginParam = userService.getLoginCookie(paramCookie);

        long mallId = Long.parseLong(DEFAULT_MALLID);
        String userRealMobile = loginParam.getMobile();
        String userName = loginParam.getUserName();
        Boolean persistent = loginParam.getPersistent();
        int persistentDays = loginParam.getPersistentDays();
        Boolean checkPhoneForLogin = loginParam.getCheckPhoneForLogin();
        Boolean checkAuthCode = loginParam.getCheckAuthCode();
        Boolean firstLogin = loginParam.getFirstLogin();
        String pwd = loginParam.getPassword();

        userName = UrlUtil.urlDecode(userName);
        //验证手机号
        if (!StringUtils.isEmpty(userRealMobile) && !request.getMobile().equals(userRealMobile)) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }
        //验证短信验证码
        smsVCodeService.verifySmsVCode(mallId, request.getMobile(), SmsTypeEnum.BIND_MOBILE, request.getCode());
        //TODO
        //验证成功清除redis缓存
        userService.clearPhoneCodeCount(request.getMobile());
        //手机验证成功之后加cookie
        CMSUser user = userService.getUserByName(userName, false);
        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        Boolean first = user.getIsActivation() == 1;

        if (BooleanUtils.isTrue(first)) {
            /************ 首次登陆验证手机号添加cookie ************/
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }

        //endregion
        //开启手机验证或者未开启Google验证，直接登录
        if (checkPhoneForLogin || !checkAuthCode) {
            //用户原手机号如果为空，把本次验证的手机号作为用户的绑定手机号
            if (user.getMobile() == null || user.getMobile().trim().length() == 0) {
                userService.modifyMobile(user.getId(), request.getMobile());
            }
            //region 首次登陆修改密码

            if (first) {
                userService.modifyPassWord(user.getId(), user.getPassword(),  Md5Util.md5EncryptTo16(pwd), LocalDateTime.now(), user.getName());
                Boolean isActivation = userService.modifyIsActivation(user.getId(), 2);
                if (isActivation) {
                    //把激活记录删除
                    openUserService.deleteOpenUser(user.getId());
                }
            }
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }

        if (checkPhoneForLogin) {
            checkAuthCode = false;
        }
        loginParam.setMobile(request.getMobile());
        loginParam.setCheckPhoneForLogin(false);
        loginParam.setCheckAuthCode(checkAuthCode);
        userService.addLoginCookie(servletResponse, loginParam);
        PostLoginDTO dto = new PostLoginDTO();
        dto.setMobile(request.getMobile());
        dto.setCheckPhoneForLogin(0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setFirstLogin(firstLogin ? 1 : 0);
        dto.setGoogleSecretKey(user.getGoogleAuthSecretKey());
        return dto;
    }


    /**
     * 令牌验证
     */
    @GetMapping("/getGoogleCode")
    public AuthCodeDTO getGoogleCode(@CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String paramCookie) throws IOException, WriterException {
        LoginParam loginParam = userService.getLoginCookie(paramCookie);
        String userName = loginParam.getUserName();
        String userSecretKey = loginParam.getGoogleAuthSecretKey();
        AuthCodeDTO dto = new AuthCodeDTO();
        if (userSecretKey == null || userSecretKey.length() == 0 || NULL.equals(userSecretKey)) {
            String secret = GoogleAuthenticator.generateUUIDSecretKey();
            String url = GoogleAuthenticator.getQRBarcode(userName, secret);
            dto.setBind(1);
            dto.setQrCodeUrl(url);
            userSecretKey = secret;
        }
        dto.setUserName(userName);
        dto.setIssuer("");
        dto.setSecretKey(userSecretKey);
        return dto;
    }

    //TODO

    /**
     * 验证口令(包含绑定操作)
     *
     * @param request
     * @return
     */
    @PostMapping("/checkGoogleCode")
    public PostLoginDTO checkGoogleCode(HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                                        @RequestBody @Validated CheckRequest request,
                                        @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String loginParamCookie) throws Exception {

        Long code = request.getCode();
        String secretKey = request.getSecretKey();
        Boolean bind = request.getBind() == 1;

        LoginParam loginParam = userService.getLoginCookie(loginParamCookie);
        String userName = loginParam.getUserName();
        Boolean persistent = loginParam.getPersistent();
        Integer persistentDays = loginParam.getPersistentDays();
        Boolean checkPhoneForLogin = loginParam.getCheckPhoneForLogin();
        Boolean checkAuthCode = loginParam.getCheckAuthCode();
        Boolean firstLogin = loginParam.getFirstLogin();
        String pwd = loginParam.getPassword();

        var user = userService.getUserByName(userName, false);
        if (user == null) {
            throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
        }
        if (!bind) {
            secretKey = user.getGoogleAuthSecretKey();
        }
        authenticateCode(code, secretKey);
        //判断是否需要绑定
        if (bind) {
            if (user.getGoogleAuthSecretKey() != null && user.getGoogleAuthSecretKey().length() > 0) {
                throw new BizException(ExceptionEnum.GOOGLE_AUTH_ALREADY_BIND);
            }
            userService.updateSecretKey(user.getId(), secretKey);
        }
        //验证成功之后写cookie
        if (!checkPhoneForLogin) {

            //region 首次登陆修改密码
            Boolean first = user.getIsActivation() == 1;
            if (first) {
                //用户原手机号如果为空，把本次验证的手机号作为用户的绑定手机号
                if (user.getMobile() == null || user.getMobile().trim().length() == 0) {
                    userService.modifyMobile(user.getId(), loginParam.getMobile());
                }
                userService.modifyPassWord(user.getId(), user.getPassword(), Md5Util.md5EncryptTo16(pwd), LocalDateTime.now(), user.getName());
                Boolean isActivation = userService.modifyIsActivation(user.getId(), 2);
                if (isActivation) {
                    //把激活记录删除
                    openUserService.deleteOpenUser(user.getId());
                }
            }
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }
        loginParam.setCheckAuthCode(false);
        userService.addLoginCookie(servletResponse, loginParam);
        PostLoginDTO dto = new PostLoginDTO();
        dto.setFirstLogin(firstLogin ? 1 : 0);
        dto.setMobile(user.getMobile());
        dto.setCheckPhoneForLogin(checkPhoneForLogin ? 1 : 0);
        return dto;
    }

    private void authenticateCode(Long code, String secretKey) throws BizException {
        GoogleAuthenticator authenticator = new GoogleAuthenticator();
        if (!authenticator.checkCode(secretKey, code, System.currentTimeMillis())) {
            throw new BizException(ExceptionEnum.GOOGLE_AUTH_CODE_ERROR);
        }
    }

    @GetMapping("/get/pin")
    public String getLastPin(String mobile) {
        SmsVCode lastByMobile = smsVCodeService.getLastByMobile(mobile);
        return lastByMobile.getVCode();
    }
}
