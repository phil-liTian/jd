package com.jd.mallcoo.mp.user.passport.web.controllers;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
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
import java.net.URLEncoder;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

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

    //region 服务依赖注入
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

    @Autowired
    private MPServiceClient mpServiceClient;
    @Autowired
    private CommonService commonService;
    //endregion

    // region 配置参数

    @Value("${loginCheckPhoneUserType}")
    private String LOGIN_CHECK_PHONE_USER_TYPE;

    @Value("${defaultMallId}")
    private String DEFAULT_MALLID;

    @Value("${innerAuthLogOut}")
    private String INNER_AUTH_LOGOUT;

    @Value("${mpSiteDomain}")
    private String MP_SITE_DOMAIN;

    @Value("${passportdomain}")
    private String PASSPORT_DOMAIN;

    @Value("${passportAdd}")
    private String PASSPORT_ADDRESS;

    @Value("${innerAuthAdr}")
    private String INNERAUTH_ADDRESS;
    //endregion

    // region 自定义常量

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

    //endregion

    //region 登录

    /**
     * 登录
     *
     * @param userName    账号名
     * @param password    账号密码（des加密）
     * @param persistent  是否记住密码
     * @param crossDomain 持久化时间
     * @return
     */
    @PostMapping("/login")
    public PostLoginDTO login(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                              @RequestBody @Validated LoginRequest request) throws BizException,Exception {

        //region 入参控制
        String userName = request.getUserName();
        userService.checkLimitLogin(userName);

        var reqPassword = request.getPassword();
        String password = DesUtil.decrypt(DES_KEY, reqPassword);
        if (reqPassword.equals(password)) {
            throw new BizException(ExceptionEnum.PASSWORD_NOT_EFFECTIVE);
        }

        Boolean persistent = request.getPersistent();
        if (persistent == null) {
            persistent = false;
        }
        Integer persistentDays = request.getPersistentDays();
        if (persistentDays == null) {
            persistentDays = THIRTY_DAYS;
        }
        if (persistentDays > NINETY_DAYS) {
            persistentDays = NINETY_DAYS;
        }

        Boolean crossDomain = false;
        if (request.getCrossDomain() != null) {
            crossDomain = request.getCrossDomain();
        }
        //endregion

        // region 校验用户
        CMSUser user = userService.getUserByNameAndPwd(userName, Md5Util.md5EncryptTo16(password));
        checkUserStatus(user, userName);
        //endregion

        var nosafeIp = false;
        if (StringUtils.isNotBlank(user.getLastLoginIp())) {
            var thisIp = IpUtil.getIpAddr(servletRequest);
            if (StringUtils.isNotBlank(thisIp)) {
                nosafeIp = !user.getLastLoginIp().equals(thisIp);
            }
        }
        var weakPwd = commonService.checkWeakPassword(userName, password);


        //region 校验用户二次认证
        long mallId = 0;
        String mobile = user.getMobile();
        Boolean checkPhoneForLogin = false;
        Boolean checkAuthCode = false;
        Map map = buildUserCheck(user);
        if (map.containsKey(CHECK_PHONE_FOR_LOGIN)) {
            checkPhoneForLogin = (Boolean) map.get(CHECK_PHONE_FOR_LOGIN);
        }
        if (map.containsKey(CHECK_AUTH_CODE)) {
            checkAuthCode = (Boolean) map.get(CHECK_AUTH_CODE);
        }
        if (map.containsKey(MALL_ID)) {
            mallId = (Long) map.get(MALL_ID);
        }
        //endregion

        //region 内部|运营用户用户默认mallId
        //内部|运营用户用户默认mallId
        if (user.getUserType() == UserTypeEnum.INNER_USER.getCode() || user.getUserType() == UserTypeEnum.OPERATION_USER.getCode()) {
            mallId = Long.valueOf(DEFAULT_MALLID);
        } else {
            mallId = user.getMallIdList().get(0);
        }
        //endregion

        //region 首次登录
        if (user.getIsActivation() == 1) {
            return buildPostLoginDTO(servletResponse, userName, true, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
        }
        //endregion

        //region 弱口令强制修改密码
        if (user.getFlag() == 3) {
            return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 2);
        }
        //endregion

        //region 登录弱口令强制修改密码
        if (weakPwd) {
            return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 3);
        }
        //endregion

        //region 非首次登录
        TempAuthTicket tempAuth;

        //需要进行二次认证的用户在此时不写cookie
        if (checkPhoneForLogin || checkAuthCode) {
            tempAuth = tempAuthTicketService.createUserTempAuthTicket(user.getId());
        } else {
            tempAuth = userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, user);
        }

        //region 集团、商场、商户用户判断密码修改时间，强制修改密码
        var userType = UserTypeEnum.getEnum(user.getUserType());
        if (userType.isMallType2() || userType.isShopType()) {
            AuthConfig authConfig = getUserAuthConfig(user);
            if (authConfig != null && authConfig.isForceModifyPassword()) {
                if (user.getModifyPasswordTime() == null) {
                    return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                } else {
                    Integer passwordModifyDays = (int) Duration.between(user.getModifyPasswordTime(), LocalDateTime.now()).toDays();
                    if (authConfig.getModifyValidDays() <= passwordModifyDays) {
                        return buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                    }
                }
            }
        }
        //endregion

        PostLoginDTO dto = buildPostLoginDTO(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
        if (crossDomain) {
            dto.setTicket(tempAuth.getTicket());
        }
        dto.setNoSafeIP(nosafeIp);
        dto.setWeakPwd(weakPwd);
        //endregion

        return dto;
    }

    //region 检察用户二次验证的开启状态

    /**
     * 检察用户二次验证的开启状态
     *
     * @param mallId 用户所属商场
     * @param user   用户信息
     * @return
     */
    private Map buildUserCheck(CMSUser user) {

        int userType = user.getUserType();
        List<Long> mallIdList = user.getMallIdList();
        List<Long> groupIdList = user.getGroupIdList();
        Map map = new HashMap(3);

        //region 集团/商场/商户用户根据商场或集团的登录配置 开启对应的验证方式
        AuthConfig authConfig = getUserAuthConfig(user);

        if (authConfig != null && authConfig.getAuth()) {
            if (authConfig.getAuthType() == AuthTypeEnum.MOBILE.getCode()) {
                map.put(CHECK_PHONE_FOR_LOGIN, true);
            }
            if (authConfig.getAuthType() == AuthTypeEnum.GOOGLE_AUTH.getCode()) {
                map.put(CHECK_AUTH_CODE, true);
            }
        }
        //endregion

        //region 配置文件设置的用户类型默认开启 手机登录验证|令牌认证
        List<Integer> checkUserTypeList = new ArrayList<>();
        if (StringUtils.isNotBlank(LOGIN_CHECK_PHONE_USER_TYPE)) {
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

    //endregion

    //region 获取用户登录配置

    /**
     * 获取用户登录配置
     */
    private AuthConfig getUserAuthConfig(CMSUser user) {

        if (user == null) return null;

        var mallIdList = user.getMallIdList();
        var groupIdList = user.getGroupIdList();
        var userType = user.getUserType();
        AuthConfig authConfig = null;
        if (mallIdList != null && mallIdList.size() > 0) {
            long mallId = mallIdList.get(0);
            if (userType == UserTypeEnum.SHOP_USER.getCode()) {
                authConfig = authConfigService.getByMallGroup(mallId, null, AuthOrgEnum.SHOP);
            }
            if (userType == UserTypeEnum.MALL_USER.getCode()) {
                authConfig = authConfigService.getByMallGroup(mallId, null, AuthOrgEnum.MALL);
            }
        }
        if (userType == UserTypeEnum.MALL_GROUP_USER.getCode() && groupIdList != null && groupIdList.size() > 0) {
            authConfig = authConfigService.getByMallGroup(null, groupIdList.get(0), AuthOrgEnum.GROUP);
        }
        //校验配置是否指定用户
        if (authConfig != null && authConfig.getHasAppointUser() != null && authConfig.getHasAppointUser().equals(1)) {
            var appointUserName = authConfig.getAppointUserName();
            if (StringUtils.isNotBlank(appointUserName)) {
                if (appointUserName.contains(user.getName())) {
                    return authConfig;
                } else {
                    return null;
                }
            }
        }

        return authConfig;
    }
    //endregion

    //region 校验用户状态

    /**
     * 校验用户状态
     *
     * @param user     用户信息
     * @param username 账号
     * @throws BizException
     */
    private void checkUserStatus(CMSUser user, String username) throws BizException {
        if (user == null) {
            userService.setLoginCount(username);
            throw new BizException(ExceptionEnum.USERNAME_OR_PWD_ERROR);
        }
        if (user.getStatus() == 0) {
            throw new BizException(ExceptionEnum.ACCOUNT_FROZEN);
        }
        if (user.getStatus() == -1) {
            throw new BizException(ExceptionEnum.ACCOUNT_DELETED);
        }
    }
    //endregion

    //region 登录返回

    /**
     * buildPostLoginResponse
     */
    private PostLoginDTO buildPostLoginDTO(HttpServletResponse servletResponse, String userName, boolean firstLogin, String password, Boolean persistent, Integer persistentDays,
                                           CMSUser user, long mallId, String mobile, Boolean checkPhoneForLogin,
                                           Boolean checkAuthCode, Integer forceModifyPwd) {
        addLoginParamCookie(servletResponse, userName, password, persistent, persistentDays, user,
                mallId, mobile, checkPhoneForLogin, checkAuthCode, firstLogin);

        PostLoginDTO dto = new PostLoginDTO();
        dto.setFirstLogin(firstLogin ? 1 : 0);
        dto.setForceModifyPwd(forceModifyPwd);
        dto.setMallId(mallId);
        dto.setMobile(mobile);
        dto.setCheckPhoneForLogin(checkPhoneForLogin ? 1 : 0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setPersistent(persistent ? 1 : 0);
        dto.setPersistentDays(persistentDays);
        dto.setUserName(user.getName());
        dto.setGoogleSecretKey(user.getGoogleAuthSecretKey());
        return dto;
    }
    //endregion

    //region 写入登录参数cookie

    /**
     * 写入登录参数cookie
     */
    private void addLoginParamCookie(HttpServletResponse servletResponse, String userName, String password,
                                     Boolean persistent, Integer persistentDays, CMSUser user, long mallId,
                                     String mobile, Boolean checkPhoneForLogin, Boolean checkAuthCode, Boolean firstLogin) {
        LoginParam loginParam = new LoginParam();
        loginParam.setMallId(mallId);
        loginParam.setMobile(mobile == null ? StringUtils.EMPTY : mobile);
        loginParam.setUserName(userName);
        loginParam.setPassword(password);
        loginParam.setPersistent(persistent);
        loginParam.setPersistentDays(persistentDays);
        loginParam.setGoogleAuthSecretKey(user.getGoogleAuthSecretKey());
        loginParam.setCheckPhoneForLogin(checkPhoneForLogin);
        loginParam.setCheckAuthCode(checkAuthCode);
        loginParam.setFirstLogin(firstLogin);
        userService.addLoginCookie(servletResponse, loginParam);
    }
    //endregion
    //endregion

    //region 修改密码

    /**
     * 修改密码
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
    public PasswordChangeDTO passwordChange(@RequestParam("callbackUrl") String callbackUrl,
                                            @RequestParam(value = "isFirst", defaultValue = "false") Boolean isFirst,
                                            @RequestParam(value = "isForceModifyPwd", defaultValue = "false") Boolean forceModifyPwd,
                                            @CookieValue(LOGIN_PARAM_COOKIE_NAME) @NotBlank String loginParamCookie) throws Exception {
        LoginParam loginParam = userService.getLoginCookie(loginParamCookie);
        String userName = loginParam.getUserName();
        String pwd = loginParam.getPassword();
        Boolean persistent = loginParam.getPersistent();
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
    //endregion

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


        int persistentDays = 30;
        if (userName == null || userName.length() == 0) {
            throw new BizException(ExceptionEnum.OLD_PWD_ERROR);
        }
        CMSUser currentUser = userService.getUserByName(userName, false);
        //if (currentUser == null || !currentUser.getPassword().equals(oldPwd)) {
        if (currentUser == null) {
            throw new BizException(ExceptionEnum.OLD_PWD_ERROR);
        }

        var reqPwd = request.getPwd();
        var pwd = DesUtil.decrypt(DES_KEY, reqPwd);
        if (reqPwd.equals(pwd)) {
            throw new BizException(ExceptionEnum.PASSWORD_NOT_EFFECTIVE);
        }

        userService.checkWeakPassword(userName, pwd);

        String newPwd = Md5Util.md5EncryptTo16(pwd);
        if (currentUser.getPassword().equals(newPwd)) {
            throw new BizException(ExceptionEnum.PASSWORD_REPEAT);
        }

        if (currentUser.getPasswordHistory() != null && currentUser.getPasswordHistory().size() > 0) {
            if (currentUser.getPasswordHistory().indexOf(newPwd) >= 0) {
                throw new BizException(-1, "修改密码不能与之前五次密码重复");
            }
        }
        Boolean first = currentUser.getIsActivation() == 1;

        loginParam.setPassword(pwd);
        userService.addLoginCookie(servletResponse, loginParam);
        userService.modifyPassWord(currentUser.getId(), currentUser.getPassword(), newPwd, LocalDateTime.now(), currentUser.getName());
        if (first) {
            openUserService.deleteOpenUser(currentUser.getId());
            /**
             *漏洞修复 首次登录修改密码后 不写入mp_seesion_cookie
             */
            //userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, currentUser);
        } else {
            userService.removeSessionInCookie(servletResponse);
            userService.clearOpenId(currentUser.getId());
            authTokenService.clearAuthToken("", currentUser.getId(), 1);
        }

        PostLoginDTO dto = new PostLoginDTO();
        dto.setMobile(currentUser.getMobile());
        dto.setCheckPhoneForLogin(checkPhoneForLogin ? 1 : 0);
        dto.setCheckAuthCode(checkAuthCode ? 1 : 0);
        dto.setGoogleSecretKey(currentUser.getGoogleAuthSecretKey());
        dto.setFirstLogin(first ? 1 : 0);
        return dto;
    }

    @PostMapping("/getPasswordKey")
    public List<String> getPasswordKey() throws Exception {
        GetBasicDataByCodeRequest request = new GetBasicDataByCodeRequest();
        request.setCode("26");
        var result = mpServiceClient.getBasicData(request);
        if (result.code == 1) {
            return result.data.data.stream().map(x -> x.getName()).collect(Collectors.toList());
        } else {
            return new ArrayList<>();
        }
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
        return userService.modifyUserInfo(loginUser.getId(), request.getAvatar(), request.getRealName(), null);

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


    //region 退出登录

    /**
     * 登出
     *
     * @param callbackUrl
     * @return
     */
    @GetMapping("/logout")
    public boolean logout(String callbackUrl,
                          HttpServletRequest servletRequest, HttpServletResponse servletResponse,
                          @CookieValue(SESSION_COOKIE_NAME) @NotBlank String sessionCookie) throws Exception {
        String token = userService.getTokenFromCookie(sessionCookie);
        CMSUser loginUser = userService.getUserByToken(token);

        // 定义重定向URL
        String redirectUrl;

        if (loginUser != null) {        //清除第三方绑定关系
            userService.clearOpenId(loginUser.getId());

            authTokenService.clearAuthToken(token, loginUser.getId(), 1);

            userService.removeSessionInCookie(servletResponse);

            //region 记退出日志
            var currentUser = userService.getUser(loginUser.getId());
            currentUser.setLastLoginIp(IpUtil.getIpAddr(servletRequest));
            loginLogService.writeLog(currentUser, 2);
            //endregion

            //region 认证用户退出
            var iauthId = loginUser.getAuthId();
            var IsInnerAuth = StringUtils.isNotBlank(iauthId);
            if (IsInnerAuth) {
                redirectUrl = INNERAUTH_ADDRESS + String.format("auth/logout?iauthId=%s&cmsUserID=%s", iauthId, loginUser.getId());
            } else {
                // 非内部认证用户，构建最终重定向URL
                if (callbackUrl == null || callbackUrl.length() == 0) {
                    redirectUrl = PASSPORT_ADDRESS;
                } else {
                    redirectUrl = PASSPORT_ADDRESS + "?callbackUrl=" + URLEncoder.encode(callbackUrl);
                }
            }
            //endregion
        } else {
            // 没有登录用户，构建最终重定向URL
            if (callbackUrl == null || callbackUrl.length() == 0) {
                redirectUrl = PASSPORT_ADDRESS;
            } else {
                redirectUrl = PASSPORT_ADDRESS + "?callbackUrl=" + URLEncoder.encode(callbackUrl);
            }
        }

        // 执行重定向
        servletResponse.sendRedirect(redirectUrl);
        return false;
    }
    //endregion
}