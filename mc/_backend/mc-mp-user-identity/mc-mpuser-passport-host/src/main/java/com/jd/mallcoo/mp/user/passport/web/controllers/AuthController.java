package com.jd.mallcoo.mp.user.passport.web.controllers;

import com.jd.mallcoo.mall.contract.client.MPServiceClient;
import com.jd.mallcoo.mall.contract.service.GetBasicDataByCodeRequest;
import com.jd.mallcoo.mall.pojo.AuthConfig;
import com.jd.mallcoo.mall.service.AuthConfigService;
import com.jd.mallcoo.mall.service.MallService;
import com.jd.mallcoo.mall.service.ShopService;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.DesUtil;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.common.utils.UrlUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.passport.auth.AuthLoginRequest;
import com.jd.mallcoo.mp.user.contract.passport.auth.AuthUpdatePasswordRequest;
import com.jd.mallcoo.mp.user.contract.passport.auth.LoginResponse;
import com.jd.mallcoo.mp.user.contract.passport.auth.ModifyUserInfoRequest;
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
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import javax.validation.constraints.NotNull;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @Author: xingyuyang
 * @Date: 2021/06/23
 */
@SuppressWarnings("ALL")
@RestController
@RequestMapping("/app/auth")
@Validated
@Slf4j
public class AuthController {

    //region 服务依赖注入
    @Autowired
    private UserService userService;

    @Autowired
    private AuthConfigService authConfigService;

    @Autowired
    private AuthTokenService authTokenService;

    @Autowired
    private TempAuthTicketService tempAuthTicketService;

    @Autowired
    private OpenUserService openUserService;

    @Autowired
    private ShopService shopService;

    @Autowired
    private MallService mallService;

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

    //endregion

    // region 自定义常量

    private final String LOGIN_PARAM_COOKIE_NAME = "login_param";

    private final String DES_KEY = "1q2w#E$R";

    private final String SESSION_COOKIE_NAME = "mp_session";

    private final int THIRTY_DAYS = 30;

    private final int NINETY_DAYS = 90;

    private final String CHECK_PHONE_FOR_LOGIN = "checkPhoneForLogin";

    private final String CHECK_AUTH_CODE = "checkAuthCode";

    private final String MALL_ID = "mallId";

    //endregion

    //region 登录

    /**
     * 小程序登录
     */
    @PostMapping("/login")
    public LoginResponse login(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                               @RequestBody @Validated AuthLoginRequest request) throws Exception {

        //region 登录限制
        String userName = request.getUserName();
        if (userService.isLimitLogin(userName)) {
            throw new BizException(-1, "短时间内密码错误次数过多，请稍后再试");
        }
        //endregion

        //region 入参控制
        String password = request.getPassword();
        Boolean persistent = request.getPersistent();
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
        CMSUser user = userService.getUserByNameAndPwd(userName, password.toUpperCase());
        checkUserStatus(user, userName);
        //endregion

        //region 校验用户二次认证
        long mallId = 0;
        String mobile = user.getMobile();
        Boolean checkPhoneForLogin = false;
        Boolean checkAuthCode = false;
        Map map = buildUserCheck(user);
        if (map.containsKey(CHECK_PHONE_FOR_LOGIN)) {
            checkPhoneForLogin = (Boolean) map.get(CHECK_PHONE_FOR_LOGIN);
        }
//        if (map.containsKey(CHECK_AUTH_CODE)) {
//            checkAuthCode = (Boolean) map.get(CHECK_AUTH_CODE);
//        }
        if (map.containsKey(MALL_ID)) {
            mallId = (Long) map.get(MALL_ID);
        }
        //endregion

        //region 内部|运营用户用户默认mallId
        //内部|运营用户用户默认mallId
        if (user.getUserType() == UserTypeEnum.INNER_USER.getCode() || user.getUserType() == UserTypeEnum.OPERATION_USER.getCode()) {
            mallId = Long.valueOf(DEFAULT_MALLID);
        } else {
            mallId = user.getMallIdList().stream().findFirst().get();
        }
        //endregion

        //region 首次登录
        if (user.getIsActivation() == 1) {
            return buildLoginResponse(servletResponse, userName, true, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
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
                    return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                } else {
                    Integer passwordModifyDays = (int) Duration.between(user.getModifyPasswordTime(), LocalDateTime.now()).toDays();
                    if (authConfig.getModifyValidDays() <= passwordModifyDays) {
                        return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                    }
                }
            }
        }
        //endregion

        LoginResponse dto = buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
        if (crossDomain) {
            dto.setTicket(tempAuth.getTicket());
        }
        //endregion

        return dto;
    }

    /**
     * 小程序登录
     */
    @PostMapping("/login2")
    public LoginResponse login2(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                @RequestBody @Validated AuthLoginRequest request) throws Exception {

        //region 登录限制
        String userName = request.getUserName();
        if (userService.isLimitLogin(userName)) {
            throw new BizException(-1, "短时间内密码错误次数过多，请稍后再试");
        }
        //endregion

        //region 入参控制
        var reqPassword = request.getPassword();
        String password = DesUtil.decrypt(DES_KEY, reqPassword);
        if (reqPassword.equals(password)) {
            throw new BizException(ExceptionEnum.PASSWORD_NOT_EFFECTIVE);
        }
        Boolean persistent = request.getPersistent();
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
        var weakPwd = commonService.checkWeakPassword(userName, password);
        // region 校验用户
        password = Md5Util.md5EncryptTo16(password);
        CMSUser user = userService.getUserByNameAndPwd(userName, password);
        checkUserStatus(user, userName);
        //endregion

        //region 校验用户二次认证
        long mallId = 0;
        String mobile = user.getMobile();
        Boolean checkPhoneForLogin = false;
        Boolean checkAuthCode = false;
        Map map = buildUserCheck(user);
        if (map.containsKey(CHECK_PHONE_FOR_LOGIN)) {
            checkPhoneForLogin = (Boolean) map.get(CHECK_PHONE_FOR_LOGIN);
        }
//        if (map.containsKey(CHECK_AUTH_CODE)) {
//            checkAuthCode = (Boolean) map.get(CHECK_AUTH_CODE);
//        }
        if (map.containsKey(MALL_ID)) {
            mallId = (Long) map.get(MALL_ID);
        }
        //endregion

        //region 内部|运营用户用户默认mallId
        //内部|运营用户用户默认mallId
        if (user.getUserType() == UserTypeEnum.INNER_USER.getCode() || user.getUserType() == UserTypeEnum.OPERATION_USER.getCode()) {
            mallId = Long.valueOf(DEFAULT_MALLID);
        } else {
            mallId = user.getMallIdList().stream().findFirst().get();
        }
        //endregion

        //region 首次登录
        if (user.getIsActivation() == 1) {
            return buildLoginResponse(servletResponse, userName, true, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
        }
        //endregion
        //region 弱口令强制修改密码
        if (user.getFlag() == 3) {
            return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 2);
        }
        //endregion

        //region 登录弱口令强制修改密码
        if (weakPwd) {
            return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 3);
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
                    return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                } else {
                    Integer passwordModifyDays = (int) Duration.between(user.getModifyPasswordTime(), LocalDateTime.now()).toDays();
                    if (authConfig.getModifyValidDays() <= passwordModifyDays) {
                        return buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 1);
                    }
                }
            }
        }
        //endregion

        LoginResponse dto = buildLoginResponse(servletResponse, userName, false, password, persistent, persistentDays, user, mallId, mobile, checkPhoneForLogin, checkAuthCode, 0);
        if (crossDomain) {
            dto.setTicket(tempAuth.getTicket());
        }
        //endregion

        return dto;
    }

    //endregion

    //region 写入登录参数cookie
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
        userService.addLoginCookie(servletResponse, loginParam);
    }
    //endregion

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
            if (userType == UserTypeEnum.SHOP_USER.getCode() || userType == UserTypeEnum.GROUP_SHOP_USER.getCode()) {
                authConfig = authConfigService.getByMallGroup(mallId, null, AuthOrgEnum.SHOP);
            }
            if (userType == UserTypeEnum.MALL_USER.getCode() || userType == UserTypeEnum.GROUP_MALL_USER.getCode()) {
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
            throw new BizException(-1, "用户名或密码错误，请重新输入");
        }
        if (user.getStatus() == 0) {
            throw new BizException(-1, "该用户已被冻结,请联系管理员");
        }
        if (user.getStatus() == -1) {
            throw new BizException(-1, "该用户已被删除,请联系管理员");
        }
    }
    //endregion

    //region 登录返回

    /**
     * 登录返回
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
    private LoginResponse buildLoginResponse(HttpServletResponse servletResponse, String userName, boolean firstLogin, String password, Boolean persistent, Integer persistentDays,
                                             CMSUser user, long mallId, String mobile, Boolean checkPhoneForLogin,
                                             Boolean checkAuthCode, Integer forceModifyPwd) {
        addCookie(servletResponse, userName, password, persistent, persistentDays, user,
                mallId, mobile, checkPhoneForLogin, checkAuthCode, firstLogin);

        LoginResponse response = new LoginResponse();
        response.setFirstLogin(firstLogin);
        response.setForceModifyPwd(forceModifyPwd);
        response.setMallId(mallId);
        response.setMobile(mobile);
        response.setCheckPhoneForLogin(checkPhoneForLogin);
        response.setCheckAuthCode(checkAuthCode);
        response.setPersistent(persistent);
        response.setPersistentDays(persistentDays);
        response.setPassword(password);
        response.setUserName(user.getName());
        return response;
    }
    //endregion

    // region 第三方ID登录

    /**
     * 第三方ID登录
     *
     * @param servletResponse
     * @param servletRequest
     * @param params
     * @return
     * @throws Exception
     */
    @PostMapping("/LoginByOpenID")
    public LoginResponse loginByOpenID(HttpServletResponse servletResponse, HttpServletRequest servletRequest, @RequestBody @NotNull Map<String, Object> params) throws Exception {

        return userService.getUserByOpenId(servletResponse, servletRequest, params);
    }
    //endregion

    @PostMapping("/GetLoginUser")
    public CMSUserDTO getLoginUser(HttpServletResponse servletResponse, HttpServletRequest servletRequest) throws Exception {

        var cmsUser = userService.getLoginUser(servletRequest);
        if (cmsUser == null) {
            throw new BizException(-1, "当前用户已失效请，重新登录！");
        }
        if (cmsUser.getShopIDList() != null) {
            var shops = shopService.getShopList(cmsUser.getShopIDList());
            var shopNames = "";
            if (shops != null && shops.size() > 0) {
                if (shops.size() == 1) {
                    shopNames = shops.get(0).getName();
                } else {
                    for (var shop : shops) {
                        shopNames += shop.getName() + ',';
                    }
                }
            }
            cmsUser.setShopName(shopNames);
        }
        if (cmsUser.getMallIdList() != null) {
            var malls = mallService.getMallListByIds(cmsUser.getMallIdList());
            var mallName = "";
            if (malls != null && malls.size() > 0) {
                if (malls.size() == 1) {
                    mallName = malls.get(0).getName();
                } else {
                    for (var mall : malls) {
                        mallName += mall.getName() + ',';
                    }
                }
            }
            cmsUser.setMallName(mallName);
        }
        var dto = ModelConverter.toVo(cmsUser, CMSUserDTO.class);

        return dto;
    }

    // region 登出

    /**
     * 登出
     *
     * @param servletResponse
     * @param servletRequest
     * @param params
     * @return
     * @throws Exception
     */
    @PostMapping("/LogOut")
    public boolean logout(HttpServletResponse servletResponse, HttpServletRequest servletRequest) throws Exception {

        var mpsession = Arrays.stream(servletRequest.getCookies()).filter(x -> SESSION_COOKIE_NAME.equals(x.getName())).findFirst();
        if (!mpsession.isPresent()) {
            return true;
        }
        var cookie = mpsession.get().getValue();
        var token = userService.getTokenFromCookie(cookie);
        var user = userService.getLoginUser(servletRequest);
        if (user == null) {
            return true;
        }
        userService.clearOpenId(user.getId());
        authTokenService.clearAuthToken(token, user.getId(), 1);
        userService.removeSessionInCookie(servletResponse);

        return true;
    }
    //endregion

    // region  修改密码（支持首次登录修改密码）

    /**
     * 修改密码（支持首次登录修改密码）
     */
    @PostMapping("/UpdatePassword")
    public boolean updatePassword(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                  @RequestBody @Validated AuthUpdatePasswordRequest request) throws Exception {

        LoginParam loginParam = new LoginParam();
        var loginParamCookie = Arrays.stream(servletRequest.getCookies()).filter(x -> LOGIN_PARAM_COOKIE_NAME.equals(x.getName())).findFirst();
        if (loginParamCookie.isPresent()) {
            loginParam = userService.getLoginCookie(loginParamCookie.get().getValue());
        } else {
            throw new BizException(-1, "登录信息有误，请重新登录！");
        }

        String userName = loginParam.getUserName();
        userName = UrlUtil.urlDecode(userName);
        String password = loginParam.getPassword();
        Boolean persistent = loginParam.getPersistent();
        var persistentDays = loginParam.getPersistentDays();
        persistentDays = persistentDays > 90 ? 90 : persistentDays;

        var oldPassword = request.getOldPassword().toUpperCase();
        var newPassword = request.getNewPassword().toUpperCase();

        if (newPassword.equals(oldPassword)) {
            throw new BizException(-1, "新密码必须与原密码不一样");
        }
        CMSUser currentUser = userService.getUserByNameAndPwd(userName, oldPassword);
        if (currentUser == null) {
            throw new BizException(-1, "旧密码错误，请重新输入");
        }
        if (currentUser.getPasswordHistory() != null && currentUser.getPasswordHistory().size() > 0) {
            if (currentUser.getPasswordHistory().indexOf(newPassword) >= 0) {
                throw new BizException(-1, "修改密码不能与之前五次密码重复");
            }
        }
        userService.modifyPassWord(currentUser.getId(), oldPassword, newPassword, LocalDateTime.now(), currentUser.getName());
        if (request.isFirstLogin()) {
            userService.modifyIsActivation(currentUser.getId(), 2);
            openUserService.deleteOpenUser(currentUser.getId());
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, currentUser);
            addCookie(servletResponse, userName, newPassword, persistent, persistentDays, currentUser, loginParam.getMallId(), loginParam.getMobile(),
                    loginParam.getCheckPhoneForLogin(), loginParam.getCheckAuthCode(), loginParam.getFirstLogin());
        }

        return true;
    }

    @PostMapping("/UpdatePassword2")
    public boolean updatePassword2(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                   @RequestBody @Validated AuthUpdatePasswordRequest request) throws Exception {

        LoginParam loginParam = new LoginParam();
        var loginParamCookie = Arrays.stream(servletRequest.getCookies()).filter(x -> LOGIN_PARAM_COOKIE_NAME.equals(x.getName())).findFirst();
        if (loginParamCookie.isPresent()) {
            loginParam = userService.getLoginCookie(loginParamCookie.get().getValue());
        } else {
            throw new BizException(-1, "登录信息有误，请重新登录！");
        }

        String userName = loginParam.getUserName();
        userName = UrlUtil.urlDecode(userName);
        String password = loginParam.getPassword();
        Boolean persistent = loginParam.getPersistent();
        var persistentDays = loginParam.getPersistentDays();
        persistentDays = persistentDays > 90 ? 90 : persistentDays;

        var oldPwd = request.getOldPassword();
        var oldPassword = DesUtil.decrypt(DES_KEY, oldPwd);
        var md5oldPassword = Md5Util.md5EncryptTo16(oldPassword);
        var reqPwd = request.getNewPassword();
        var newPassword = DesUtil.decrypt(DES_KEY, reqPwd);
        var md5newPassword = Md5Util.md5EncryptTo16(newPassword);
        if (newPassword.equals(reqPwd)) {
            throw new BizException(ExceptionEnum.PASSWORD_NOT_EFFECTIVE);
        }
        if (newPassword.equals(oldPassword)) {
            throw new BizException(-1, "新密码必须与原密码不一样");
        }

        userService.checkWeakPassword(userName, newPassword);

        CMSUser currentUser = userService.getUserByNameAndPwd(userName, md5oldPassword);
        if (currentUser == null) {
            throw new BizException(-1, "旧密码错误，请重新输入");
        }
        if (currentUser.getPasswordHistory() != null && currentUser.getPasswordHistory().size() > 0) {
            if (currentUser.getPasswordHistory().indexOf(md5newPassword) >= 0) {
                throw new BizException(-1, "修改密码不能与之前五次密码重复");
            }
        }

        userService.modifyPassWord(currentUser.getId(), md5oldPassword, md5newPassword, LocalDateTime.now(), currentUser.getName());
        if (request.isFirstLogin()) {
            userService.modifyIsActivation(currentUser.getId(), 2);
            openUserService.deleteOpenUser(currentUser.getId());
            userService.writeCookie(servletRequest, servletResponse, persistent, persistentDays, currentUser);
            addCookie(servletResponse, userName, md5newPassword, persistent, persistentDays, currentUser, loginParam.getMallId(), loginParam.getMobile(),
                    loginParam.getCheckPhoneForLogin(), loginParam.getCheckAuthCode(), loginParam.getFirstLogin());
        }else {
            userService.removeSessionInCookie(servletResponse);
            userService.clearOpenId(currentUser.getId());
            authTokenService.clearAuthToken("", currentUser.getId(), 1);
        }

        return true;
    }
    //endregion

    //region 修改用户信息

    /**
     * 修改用户信息
     */
    @PostMapping("/ModifyUserInfo")
    public boolean modifyUserInfo(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                  @RequestBody @Validated ModifyUserInfoRequest request) throws Exception {

        CMSUser currentUser = userService.getLoginUser(servletRequest);
        if (currentUser == null) {
            throw new BizException(-1, "当前帐号已经失效请重新登录");
        }

        userService.modifyUserInfo(currentUser.getId(), request.getAvatar(), request.getRealName(), request.getMobile());

        return true;

    }
    //endregion

    //region 更新用户第三方绑定关系

    /**
     * 更新用户第三方绑定关系
     */
    @PostMapping("/ModifyOpenID")
    public boolean modifyOpenId(HttpServletResponse servletResponse, HttpServletRequest servletRequest,
                                @RequestBody @NotNull Map<String, Object> param) throws Exception {

        CMSUser currentUser = userService.getLoginUser(servletRequest);
        if (currentUser == null) {
            throw new BizException(-1, "当前帐号已经失效请重新登录");
        }
        if (param == null || param.size() == 0) {
            throw new BizException(-1, "请传入要修改的参数");
        }

        userService.modifyOpenId(currentUser.getId(), param);

        return true;
    }
    //endregion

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
}