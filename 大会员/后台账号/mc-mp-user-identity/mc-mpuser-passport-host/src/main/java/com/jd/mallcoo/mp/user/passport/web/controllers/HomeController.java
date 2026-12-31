package com.jd.mallcoo.mp.user.passport.web.controllers;

import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DesUtil;
import com.jd.mallcoo.mp.user.common.utils.IpUtil;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.common.utils.UrlUtil;
import com.jd.mallcoo.mp.user.contract.passport.LoginRequest;
import com.jd.mallcoo.mp.user.contract.passport.ModifyUserRequest;
import com.jd.mallcoo.mp.user.contract.passport.RetrievePassportRequest;
import com.jd.mallcoo.mp.user.contract.passport.UpdatePasswordRequest;
import com.jd.mallcoo.mp.user.contract.passport.dto.ModifyUserDTO;
import com.jd.mallcoo.mp.user.contract.passport.dto.PasswordChangeDTO;
import com.jd.mallcoo.mp.user.contract.passport.dto.PostLoginDTO;
import com.jd.mallcoo.mp.user.enums.AuthOrgEnum;
import com.jd.mallcoo.mp.user.enums.AuthTypeEnum;
import com.jd.mallcoo.mp.user.enums.UserTypeEnum;
import com.jd.mallcoo.mp.user.passport.core.domain.LoginParam;
import com.jd.mallcoo.mp.user.passport.core.service.*;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.validation.annotation.Validated;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import javax.validation.constraints.NotBlank;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/19 11:39
 */
@SuppressWarnings("ALL")
@RestController
@RequestMapping("/home")
@Validated
@Slf4j
public class HomeController {

    @Autowired
    private UserService userService;

    @Autowired
    private SendUserVCodeService sendUserVCodeService;

    @Autowired
    private LoginLogService loginLogService;

    @Autowired
    private AuthConfigService authConfigService;

    @Autowired
    private AuthTokenService authTokenService;

    @Autowired
    private TempAuthTicketService tempAuthTicketService;

    @Autowired
    private OpenUserService openUserService;

    @Value("${loginCheckPhoneUserType}")
    private String LOGIN_CHECK_PHONE_USER_TYPE;

    @Value("${defaultMallId}")
    private String DEFAULT_MALLID;

    @Value("${innerAuthLogOut}")
    private String INNER_AUTH_LOGOUT;

    @Value("${mpSiteDomain}")
    private String MP_SITE_DOMAIN;

    private final String LOGIN_PARAM_COOKIE_NAME = "login_param";

    private final String DES_KEY = "1q2w#E$R";

    private final String SESSION_COOKIE_NAME = "mp_session";

    private final String TOKEN_KEY = "_MPUserIdentity_Token";

    private final String CMSUSER_KEY = "_MPUserIdentity_MPUser";

    private final int THIRTY_DAYS = 30;

    private final int NINETY_DAYS = 90;

    private final String CHECK_PHONE_FOR_LOGIN = "checkPhoneForLogin";

    private final String CHECK_AUTH_CODE = "checkAuthCode";

    private final String MALL_ID = "mallId";

    @Value("${passportdomain}")
    private String PASSPORT_DOMAIN;

    @Value("${passportAdd}")
    private String PASSPORT_ADDRESS;

    @Value("${firstBindMobile}")
    private boolean FIRST_BINDMOBILE;

    /**
     * 登录
     *
     * @param userName
     * @param password
     * @param persistent  是否记住密码
     * @param crossDomain 持久化时间
     * @return
     */
    @PostMapping("/login")
    public PostLoginDTO login(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                              @RequestBody @Validated LoginRequest request) throws Exception {
        String userName = request.getUserName();
        userService.checkLimitLogin(userName);

        String password = DesUtil.decrypt(DES_KEY, request.getPassword());
        Boolean persistent = request.getPersistent();
        Integer persistentDays = request.getPersistentDays();
        Boolean crossDomain = false;
        if (request.getCrossDomain() != null) {
            crossDomain = request.getCrossDomain();
        }
        if (persistentDays == null) {
            persistentDays = THIRTY_DAYS;
        }
        if (persistentDays > NINETY_DAYS) {
            persistentDays = NINETY_DAYS;
        }
        CMSUser user = userService.getUserByNameAndPwd(userName, Md5Util.md5EncryptTo16(password));
        checkUserStatus(user, userName);
        long mallId = 0;
        String mobile = user.getMobile();
        Boolean checkPhoneForLogin = false;
        Boolean checkAuthCode = false;

        Map map = buildUserCheck(mallId, user);
        if (map.containsKey(CHECK_PHONE_FOR_LOGIN)) {
            checkPhoneForLogin = (Boolean) map.get(CHECK_PHONE_FOR_LOGIN);
        }
        if (map.containsKey(CHECK_AUTH_CODE)) {
            checkAuthCode = (Boolean) map.get(CHECK_AUTH_CODE);
        }
        if (map.containsKey(MALL_ID)) {
            mallId = (Long) map.get(MALL_ID);
        }
        //内部用户默认mallId
        if (user.getUserType() == UserTypeEnum.INNER_USER.getCode() || user.getUserType() == UserTypeEnum.OPERATION_USER.getCode()) {
            mallId = Long.valueOf(DEFAULT_MALLID);
        }
        if (user.getIsActivation() == 1) {
            return buildPostLoginDTO(servletResponse, userName, true, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, false);
        }
        //单商家用户在此出不加cookie，在手机验证通过之后再加  注意:清cookie（数据库缓存）会导致，同一账号其他用户退出 需要进行二次认证的用户在此不写cookie
        TempAuthTicket tempAuth;
        //if (checkPhoneForLogin || checkAuthCode || StringUtils.isEmpty(mobile)) {
        if (checkPhoneForLogin || checkAuthCode) {
            tempAuth = tempAuthTicketService.saveByUserIdAndSiteId(user.getId(), 1, 600);
        } else {
            tempAuth = userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }
        //region 需判断密码是否有效
        boolean isValidUser = user.getUserType() == UserTypeEnum.SHOP_USER.getCode() || user.getUserType() == UserTypeEnum.MALL_USER.getCode() || user.getUserType() == UserTypeEnum.MALL_GROUP_USER.getCode();
        if (isValidUser) {
            long groupID = 0;
            long searchMallId = mallId;
            AuthOrgEnum authOrg;
            if (user.getUserType() == UserTypeEnum.SHOP_USER.getCode() || user.getUserType() == UserTypeEnum.MALL_USER.getCode()) {
                authOrg = user.getUserType() == UserTypeEnum.SHOP_USER.getCode() ? AuthOrgEnum.SHOP : AuthOrgEnum.MALL;
                if (user.getMallIdList() != null && user.getMallIdList().size() > 0) {
                    searchMallId = user.getMallIdList().get(0);
                }
            } else {
                authOrg = AuthOrgEnum.GROUP;
                searchMallId = 0;
                if (user.getGroupIdList() != null && user.getGroupIdList().size() > 0) {
                    groupID = user.getGroupIdList().get(0);
                }
            }
            AuthConfig authConfig = authConfigService.getByMallGroup(searchMallId, groupID, authOrg);
            if (authConfig != null && authConfig.isForceModifyPassword()) {
                if (user.getModifyPasswordTime() == null) {
                    return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, true);
                } else {
                    Integer passwordModifyDays = (int) Duration.between(user.getModifyPasswordTime(), LocalDateTime.now()).toDays();
                    if (authConfig.getModifyValidDays() <= passwordModifyDays) {
                        return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, true);
                    }
                }
            }
        }
        //endregion
        PostLoginDTO dto = buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, false);
        if (crossDomain) {
            dto.setTicket(tempAuth.getTicket());
        }
        // 登录成功，清除失败计数
        userService.clearUserNameCount(userName);
        return dto;
    }

    private void addCookie(HttpServletResponse servletResponse, String userName, String password,
                           Boolean persistent, Integer persistentDays, CMSUser user, long mallId,
                           String mobile, Boolean checkPhoneForLogin, Boolean checkAuthCode, Boolean firstLogin) {
        LoginParam loginParam = new LoginParam();
        loginParam.setMallId(mallId);
        loginParam.setMobile(mobile);
        loginParam.setUserName(userName);
        loginParam.setPassword(password);
        loginParam.setPersistent(persistent);
        loginParam.setPersistentDays(persistentDays);
        loginParam.setGoogleAuthSecretKey(user.getGoogleAuthSecretKey());
        loginParam.setCheckPhoneForLogin(checkPhoneForLogin);
        loginParam.setCheckAuthCode(checkAuthCode);
        loginParam.setFirstLogin(firstLogin);
        userService.addLoginCookie_Secure(servletResponse, loginParam);
    }


    private Map buildUserCheck(long mallId, CMSUser user) {
        int userType = user.getUserType();
        List<Long> mallIdList = user.getMallIdList();
        List<Long> groupIdList = user.getGroupIdList();
        //region 集团/单商场/单商家用户根据认证配置 开启对应的验证方式
        Map map = new HashMap(3);
        AuthConfig authConfig = null;
        if (mallIdList != null && mallIdList.size() > 0) {
            mallId = mallIdList.get(0);
            map.put(MALL_ID, mallId);
            //单商家用户
            if (userType == UserTypeEnum.SHOP_USER.getCode()) {
                authConfig = authConfigService.getByMallGroup(mallId, AuthOrgEnum.SHOP);
            }
            //单商场用户
            if (userType == UserTypeEnum.MALL_USER.getCode()) {
                authConfig = authConfigService.getByMallGroup(mallId, AuthOrgEnum.MALL);
            }
        }
        //集团用户
        if (userType == UserTypeEnum.MALL_GROUP_USER.getCode() && groupIdList != null && groupIdList.size() > 0) {
            authConfig = authConfigService.getByMallGroup(0L, groupIdList.get(0), AuthOrgEnum.GROUP);
        }

        if (authConfig != null && authConfig.getAuth()) {
            if (authConfig.getAuthType() == AuthTypeEnum.MOBILE.getCode()) {
                map.put(CHECK_PHONE_FOR_LOGIN, true);
            }
            if (authConfig.getAuthType() == AuthTypeEnum.GOOGLE_AUTH.getCode()) {
                map.put(CHECK_AUTH_CODE, true);
            }
        }
        //endregion
        //region 配置用户类型默认开启手机登录验证
        List<Integer> checkUserTypeList = new ArrayList<>();
        if (!StringUtils.isEmpty(LOGIN_CHECK_PHONE_USER_TYPE)) {
            String[] loginCheckPhoneUserTypes = LOGIN_CHECK_PHONE_USER_TYPE.split(",");
            for (String checkPhoneUserType : loginCheckPhoneUserTypes) {
                checkUserTypeList.add(Integer.valueOf(checkPhoneUserType));
            }
        }
        if (checkUserTypeList.contains(userType)) {
            map.put(CHECK_AUTH_CODE, true);
            map.put(MALL_ID, Long.valueOf(DEFAULT_MALLID));
        }

        //endregion
        return map;
    }

    private void checkUserStatus(CMSUser user, String username) throws BizException {
        if (user == null) {
            //TODO 设置登录次数
            userService.setLoginCount(username);
            throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
        } else if (user.getStatus() == 0)
        //用户被禁用
        {
            throw new BizException(ExceptionEnum.ACCOUNT_FROZEN);
        } else if (user.getStatus() == -1)
        //用户被删除
        {
            throw new BizException(ExceptionEnum.ACCOUNT_DELETED);
        } else if (user.getStatus() != 1) {
            throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
        }

    }

    /**
     * buildPostLoginResponse
     *
     * @param firstLogin
     * @param password
     * @param persistent
     * @param persistentDays
     * @param user
     * @param mallId
     * @param mobile
     * @param checkPhoneForLogin
     * @param checkAuthCode
     * @param forceModifyPwd
     * @return
     */
    private PostLoginDTO buildPostLoginDTO(HttpServletResponse servletResponse, String userName, boolean firstLogin, String password, Boolean persistent, Integer persistentDays,
                                           CMSUser user, long mallId, String mobile, Boolean checkPhoneForLogin,
                                           Boolean checkAuthCode, boolean forceModifyPwd) {
        addCookie(servletResponse, userName, password, persistent, persistentDays, user,
                mallId, mobile, checkPhoneForLogin, checkAuthCode, firstLogin);

        PostLoginDTO dto = new PostLoginDTO();
        dto.setFirstLogin(firstLogin ? 1 : 0);
        dto.setForceModifyPwd(forceModifyPwd ? 1 : 0);
        dto.setMallId(mallId);
        dto.setMobile(mobile);
        dto.setCheckPhoneForLogin(checkPhoneForLogin ? 1 : 0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setPersistent(persistent ? 1 : 0);
        dto.setPersistentDays(persistentDays);
        //dto.setPassword(password);
        dto.setUserName(user.getName());
        dto.setGoogleSecretKey(user.getGoogleAuthSecretKey());
        return dto;
    }


    /**
     * 首次登录修改密码页面
     *
     * @param callbackUrl
     * @param userName
     * @param titleMsg
     * @param pwd
     * @param persistent
     * @param isFirst
     * @param forceModifyPwd
     */
    @GetMapping("/passwordChange")
    public PasswordChangeDTO passwordChange(HttpServletRequest servletRequest, HttpServletResponse servletResponse,
            @RequestParam("callbackUrl") String callbackUrl,
                                            @RequestParam(value = "isFirst", defaultValue = "false") Boolean isFirst,
                                            @RequestParam(value = "isForceModifyPwd", defaultValue = "false") Boolean forceModifyPwd,
                                            @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String loginParamCookie) throws Exception {
        LoginParam loginParam = userService.getLoginCookie(loginParamCookie);
        String userName = loginParam.getUserName();
        String pwd = loginParam.getPassword();
        Boolean persistent = loginParam.getPersistent();
        Boolean checkPhoneForLogin = loginParam.getCheckPhoneForLogin();
        Boolean checkAuthCode = loginParam.getCheckAuthCode();
        int persistentDays = loginParam.getPersistentDays();
        userName = UrlUtil.urlDecode(userName);
        if (callbackUrl == null || callbackUrl.trim().length() == 0) {
            callbackUrl = MP_SITE_DOMAIN;
        }
        String titleMsg = "";
        if (isFirst) {
            titleMsg = "首次登录需先修改密码";
        } else {
            titleMsg = "修改密码";
        }
        if (forceModifyPwd) {
            // 当是强制修改密码时 此登录不为第一次登录
            isFirst = false;
            titleMsg = "密码已过期，请重置密码";
        }
        return buildPasswordChangeDTO(callbackUrl, userName, titleMsg, pwd, persistent, isFirst, forceModifyPwd);
    }

    /**
     * buildPasswordChangeResponse
     *
     * @param callbackUrl
     * @param userName
     * @param titleMsg
     * @param pwd
     * @param isPersistent
     * @param isFirst
     * @param forceModifyPwd
     * @return
     */
    private PasswordChangeDTO buildPasswordChangeDTO(String callbackUrl, String userName, String titleMsg, String pwd,
                                                     Boolean isPersistent, Boolean isFirst, Boolean forceModifyPwd) {
        PasswordChangeDTO dto = new PasswordChangeDTO();
        dto.setPersistent(isPersistent ? 1 : 0);
        dto.setFirst(isFirst ? 1 : 0);
        dto.setForceModifyPwd(forceModifyPwd ? 1 : 0);
        dto.setPwd(Md5Util.encodeByMd5(pwd));
        dto.setTitleMsg(titleMsg);
        dto.setCallbackUrl(callbackUrl);
        dto.setUserName(userName);
        return dto;
    }

    /**
     * 首次登录修改密码
     *
     * @param oldPwd
     * @param pwd
     * @param userName
     * @param persistent
     * @param first
     * @return
     */
    @PostMapping("/updatePassword")
    public PostLoginDTO updatePassword(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                       @RequestBody @Validated UpdatePasswordRequest request,
                                       @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String loginParamCookie) throws Exception {
        LoginParam loginParam = userService.getLoginCookie(loginParamCookie);
        String userName = loginParam.getUserName();
        String oldPwd = Md5Util.md5EncryptTo16(loginParam.getPassword());
        Boolean persistent = loginParam.getPersistent();
        Boolean checkPhoneForLogin = loginParam.getCheckPhoneForLogin();
        Boolean checkAuthCode = loginParam.getCheckAuthCode();
        Boolean firstLogin = loginParam.getFirstLogin();
        String pwd = userService.getValidatePwd(request.getPwd());
        int persistentDays = 30;
        if (userName == null || userName.length() == 0) {
            throw new BizException(ExceptionEnum.OLD_PWD_ERROR);
        }
        CMSUser currentUser = userService.getUserByName(userName, false);
        if (currentUser == null) {
            throw new BizException(ExceptionEnum.OLD_PWD_ERROR);
        }
        String newPwd = Md5Util.md5EncryptTo16(pwd);
        if (currentUser.getPassword().equals(newPwd)) {
            throw new BizException(ExceptionEnum.PASSWORD_REPEAT);
        }
        if (currentUser.getPasswordHistory() != null && currentUser.getPasswordHistory().size() > 0) {
            if (currentUser.getPasswordHistory().indexOf(newPwd) >= 0) {
                throw new BizException(-1, "修改密码不能与之前六次密码重复");
            }
        }

        Boolean first = currentUser.getIsActivation() == 1;
        loginParam.setPassword(pwd);
        userService.addLoginCookie_Secure(servletResponse, loginParam);
        if(!first) {
            userService.modifyPassWord(currentUser.getId(), currentUser.getPassword(), newPwd, LocalDateTime.now(), currentUser.getName());
        }
        if (!FIRST_BINDMOBILE)
        {
            CMSUser user = userService.getUserByName(userName, false);
            if (user == null) {
                throw new BizException(ExceptionEnum.USER_NOT_EXIST);
            }
            //开启手机验证或者未开启Google验证，直接登录
            if (checkPhoneForLogin || !checkAuthCode) {
                if (firstLogin) {
                    userService.modifyPassWord(user.getId(), user.getPassword(), Md5Util.md5EncryptTo16(pwd), LocalDateTime.now(), user.getName());
                    Boolean isActivation = userService.modifyIsActivation(user.getId(), 2);
                    if (isActivation) {
                        openUserService.deleteOpenUser(user.getId());
                    }
                }
                userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
            }
        }
        PostLoginDTO dto = new PostLoginDTO();
        dto.setMobile(currentUser.getMobile());
        dto.setCheckPhoneForLogin(checkPhoneForLogin ? 1 : 0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setGoogleSecretKey(currentUser.getGoogleAuthSecretKey());
        dto.setFirstLogin(first? 1 : 0);
        return dto;
    }


    /**
     * 给后台用户发送验证码
     *
     * @param request
     * @return
     */
    @PostMapping("/sendBackendUserVCode")
    public void sendBackendUserVCode(@RequestBody @Validated RetrievePassportRequest request) throws Exception {
        //首先通过手机号与用户帐号查询帐号信息
        CMSUser userInfo = userService.getUserByMobile(request.getUserName(), request.getMobile());
        if (userInfo == null || userInfo.getId() < 1) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }
        if (userInfo.getStatus() != 1) {
            throw new BizException(ExceptionEnum.USER_STATUS_EXCEPTION);
        }
        //发送验证码
        long mallId = 1;
        if (checkUserTypeMall(userInfo.getUserType())) {
            mallId = userInfo.getMallIdList().get(0);
        }
        sendUserVCodeService.sendVCode(mallId, userInfo.getMobile());
    }

    /**
     * 通过手机号与密码
     *
     * @param request 修改参数
     * @return
     */
    @PostMapping("/modifyPasswordByMobile")
    public void modifyPasswordByMobile(@RequestBody @Validated RetrievePassportRequest request) throws Exception {
        if (request.getVerifyCode() == null || request.getVerifyCode().length() == 0) {
            throw new BizException(ExceptionEnum.SMS_CODE_NULL);
        }
        CMSUser userInfo = userService.getUserByMobile(request.getUserName(), request.getMobile());
        if (userInfo == null || userInfo.getId() < 1) {
            throw new BizException(ExceptionEnum.USER_PHONE_NOT_MATCH);
        }
        long mallId = 1;
        if (checkUserTypeMall(userInfo.getUserType())) {
            mallId = userInfo.getMallIdList().get(0);
        }
        sendUserVCodeService.verifySmsCode(mallId, userInfo.getMobile(), request.getVerifyCode());
        //把密码加密,并且根据ID修改密码
        userService.modifyPassWordById(userInfo.getId(), Md5Util.encodeByMd5(request.getUserPassport()));
    }

    private Boolean checkUserTypeMall(int userType) {
        return userType == UserTypeEnum.GROUP_MALL_USER.getCode()
                || userType == UserTypeEnum.GROUP_SHOP_USER.getCode()
                || userType == UserTypeEnum.MALL_USER.getCode()
                || userType == UserTypeEnum.SHOP_USER.getCode();
    }

    /**
     * 修改后台用户真实姓名、头像、
     *
     * @param param
     * @return
     */
    @PostMapping("/modifyMpUserInfo")
    public boolean modifyMpUserInfo(@RequestBody @Validated ModifyUserRequest request, @CookieValue(SESSION_COOKIE_NAME) @NotBlank String sessionCookie) throws Exception {
        CMSUser loginUser = userService.getUserFromCookie(sessionCookie);
        return userService.modifyAvatarARNameAPhone(loginUser.getId(), request.getAvatar(), request.getRealName(), null);

    }

    /**
     * 查询用户信息（首次登陆用户信息修改）
     *
     * @param sessionCookie
     * @return
     * @throws Exception
     */
    @GetMapping("/getMpUserInfo")
    public ModifyUserDTO getMpUserInfo(@CookieValue(SESSION_COOKIE_NAME) @NotBlank String sessionCookie) throws Exception {
        CMSUser loginUser = userService.getUserFromCookie(sessionCookie);

        ModifyUserDTO dto = new ModifyUserDTO();
        dto.setUserName(loginUser.getName());
        if (loginUser.getMallIdList() != null && loginUser.getMallIdList().size() > 0) {
            dto.setMallId(loginUser.getMallIdList().get(0));
            dto.setMallName(loginUser.getMallName());
        } else {
            dto.setMallId(0L);
        }
        dto.setMobile(loginUser.getMobile());
        dto.setAvatar(loginUser.getAvatar());
        dto.setRealName(loginUser.getRealName());
        return dto;
    }


    /**
     * 登出
     *
     * @param callbackUrl
     * @return
     */
    @GetMapping("/logout")
    public boolean logout(String callbackUrl,
                          HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                          @CookieValue(SESSION_COOKIE_NAME) @NotBlank String sessionCookie,
                          @RequestParam(value = "_isa", required = false) String isa) throws Exception {
        String token = userService.getTokenFromCookie(sessionCookie);
        CMSUser loginUser = userService.getUserByToken(token);
        if(loginUser!=null) {        //清除第三方绑定关系
            userService.clearOpenId(loginUser.getId());

            authTokenService.clearAuthToken(token, 0, 1);

            userService.removeSessionInCookie(servletResponse);

            //region 记退出日志
            var currentUser = userService.getUser(loginUser.getId());
            currentUser.setLastLoginIp(IpUtil.getIpAddr(servletRequest));
            loginLogService.writeLog(currentUser, 2);
            //endregion
        }

        if (callbackUrl == null || callbackUrl.length() == 0) {
            servletResponse.sendRedirect(PASSPORT_ADDRESS);
        } else {
            servletResponse.sendRedirect(PASSPORT_ADDRESS + "?callbackUrl=" + callbackUrl);
        }
        return false;
    }
}