package com.jd.mallcoo.mp.user.passport.web.controllers;

import com.jd.mallcoo.mall.enums.SmsTypeEnum;
import com.jd.mallcoo.mall.service.SenghuoDingTalkService;
import com.jd.mallcoo.mall.service.SmsVCodeService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.UrlUtil;
import com.jd.mallcoo.mp.user.contract.passport.auth.AuthCheckCodeRequest;
import com.jd.mallcoo.mp.user.contract.passport.auth.GetCodeRequest;
import com.jd.mallcoo.mp.user.passport.core.domain.LoginParam;
import com.jd.mallcoo.mp.user.passport.core.service.DongshengValiateService;
import com.jd.mallcoo.mp.user.passport.core.service.UserService;
import com.jd.mallcoo.mp.user.passport.web.advices.IgnoreResponseBodyAdvice;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.util.UriComponentsBuilder;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.io.IOException;

/**
 * @Author: xingyuyang
 * @Date: 2021/06/23
 */
@SuppressWarnings("ALL")
@RestController
@RequestMapping("/app/authcheck")
@Validated
@Slf4j
public class AuthCheckController {

    //region 服务依赖注入
    @Autowired
    private SmsVCodeService smsVCodeService;

    @Autowired
    private UserService userService;


    @Autowired
    private DongshengValiateService dongshengValiateService;

    @Autowired
    private SenghuoDingTalkService senghuoDingTalkService;

    @Value("${innerAuthAdr}")
    private String redirectHost;


    @Value("${mpSiteDomain}")
    private String mpSiteDomain;
    //endregion

    /**
     * 获取短信验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/GetCode")
    public boolean getSmsCode(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                              @RequestBody @Validated GetCodeRequest request) throws Exception {

        try {
            LoginParam loginParam = userService.getLoginParam(servletRequest);
            var userRealMobile = loginParam.getMobile();
            //验证手机号匹配
            if (!org.springframework.util.StringUtils.isEmpty(userRealMobile) && !request.getMobile().equals(userRealMobile)) {
                throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
            }
        } catch (Exception ex) {
        }

        userService.checkLimitPhoneCode(request.getMobile());

        boolean success = smsVCodeService.sendSmsVCode(request.getMallId(), request.getMobile(), SmsTypeEnum.getEnum(request.getSmsType()));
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
    @PostMapping("/CheckCodeForLogin")
    public boolean checkCodeForLogin(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                     @RequestBody @Validated AuthCheckCodeRequest request) throws Exception {

        LoginParam loginParam = userService.getLoginParam(servletRequest);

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

        if (!StringUtils.isEmpty(userRealMobile) && !userRealMobile.equals(request.getMobile())) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }

        smsVCodeService.verifySmsVCode(mallId, request.getMobile(), SmsTypeEnum.Login, request.getVcode());

        userService.clearPhoneCodeCount(request.getMobile());

        CMSUser user = userService.getUserByNameAndPwd(userName, pwd);

        if (user == null) {
            throw new BizException(ExceptionEnum.USER_NOT_EXIST);
        }
        Boolean first = user.getIsActivation() == 1;

        if (user.getMobile() == null || user.getMobile().trim().length() == 0) {
            userService.modifyMobile(user.getId(), request.getMobile());
        }

        userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);

        return true;
    }

    /**
     * 验证短信验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/CheckCodeForUpdate")
    public boolean checkCodeForUpdate(@RequestBody @Validated AuthCheckCodeRequest request) throws Exception {

        smsVCodeService.verifySmsVCode(request.getMallId(), request.getMobile(), SmsTypeEnum.BIND_MOBILE, request.getVcode());

        userService.clearPhoneCodeCount(request.getMobile());

        return true;
    }

    @IgnoreResponseBodyAdvice
    @GetMapping(value = "/validate/dongsheng")
    public String validateDongsheng(@RequestParam(required = true) String ticket) {
        log.info("ticket:" + ticket);
        return dongshengValiateService.valiadte(ticket);
    }

    @GetMapping(value = "/dongsheng")
    public void dongsheng(@RequestParam(required = true) String phone,HttpServletResponse response) throws IOException {
        log.info("phone:" + phone);
        String redirectHostUrl = redirectHost + "Auth/Index2";
        log.info("基础重定向URL: {}", redirectHostUrl);

        String redirectUrl = UriComponentsBuilder.fromHttpUrl(redirectHostUrl)
                .queryParam("ticket", phone)
                .queryParam("_iaid", "yKL_im")
                .queryParam("callbackMP", "")
                .toUriString();
        log.info("完整重定向URL: {}", redirectUrl);
        response.sendRedirect(redirectUrl);
    }

    @GetMapping(value = "/senghuodingding")
    public void senghuodingding(@RequestParam("code") String code,@RequestParam("corpId")  String corpId,  @RequestParam(value = "redirectUrl",required = false) String redirectUrl,HttpServletResponse response) throws IOException {
        log.info("code:{},corpId:{}",code,corpId);
        String redirectHostUrl = redirectHost + "Auth/Index2";
        log.info("基础重定向URL: {}", redirectHostUrl);
        String ticket = senghuoDingTalkService.getTicket(code, corpId);

        if (ticket == null) {
            response.sendRedirect(mpSiteDomain);
        }

         redirectHostUrl = UriComponentsBuilder.fromHttpUrl(redirectHostUrl)
                .queryParam("ticket", ticket)
                .queryParam("_iaid", "e05u9P")
                .queryParam("callbackMP", StringUtils.isEmpty(redirectUrl) ? "":redirectUrl)
                .toUriString();
        log.info("完整重定向URL: {}", redirectHostUrl);
        response.sendRedirect(redirectHostUrl);
    }


    @IgnoreResponseBodyAdvice
    @GetMapping(value = "/validate/senghuo")
    public String validateSenghuo(@RequestParam(required = true) String ticket) {
        log.info("ticket:" + ticket);
        return senghuoDingTalkService.validate(ticket);
    }
}