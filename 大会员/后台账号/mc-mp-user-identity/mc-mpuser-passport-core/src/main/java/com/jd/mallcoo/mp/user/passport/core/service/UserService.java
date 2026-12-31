package com.jd.mallcoo.mp.user.passport.core.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.common.exceptions.BizException;
import com.jd.mallcoo.mp.user.common.exceptions.ExceptionEnum;
import com.jd.mallcoo.mp.user.common.utils.AesUtil;
import com.jd.mallcoo.mp.user.common.utils.DesUtil;
import com.jd.mallcoo.mp.user.common.utils.IpUtil;
import com.jd.mallcoo.mp.user.common.utils.Md5Util;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.passport.core.dao.MpUserDao;
import com.jd.mallcoo.mp.user.passport.core.dao.RequestLimitDao;
import com.jd.mallcoo.mp.user.passport.core.domain.LoginParam;
import com.jd.mallcoo.mp.user.passport.core.domain.MpToken;
import com.jd.mallcoo.mp.user.pojo.AuthToken;
import com.jd.mallcoo.mp.user.pojo.CMSUser;
import com.jd.mallcoo.mp.user.pojo.TempAuthTicket;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.lang.Nullable;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import javax.servlet.http.Cookie;
import javax.servlet.http.HttpServletRequest;
import javax.servlet.http.HttpServletResponse;
import java.time.LocalDateTime;

/**
 * @author damon
 * @date 2020-08-14
 */
@Service
public class UserService {

    @Autowired
    private MpUserDao mpUserDao;

    @Autowired
    private RequestLimitDao requestLimitDao;

    @Autowired
    private AuthTokenService authTokenService;

    @Autowired
    private TempAuthTicketService tempAuthTicketService;

    @Autowired
    private LoginLogService loginLogService;

    /**
     * 默认三十分钟过期
     */
    private final int LOGIN_EXPIRE_MINUTES = 30;

    /**
     * 限制登录错误次数上限
     */
    private final int LOGIN_LIMIT_COUNT = 5;

    /**
     * 验证码限制时间
     */
    private final int PHONE_CODE_EXPIRE_MINUTES = 15;

    /**
     * 验证码错误次数上限
     */
    private final int PHONE_CODE_LIMIT_COUNT = 3;

    private final String SESSION_COOKIE_NAME = "mp_session";

    private final String LOGIN_PARAM_COOKIE_NAME = "login_param";

    private final String SESSION_SIGN_KEY = "&(H&%^$Fyghg55DVG";

    @Value("${authdomain}")
    private String AUTH_DOMAIN;

    @Value("${passportdomain}")
    private String PASSPORT_DOMAIN;

    @Value("${cookie.samesite:}")
    private String COOKIE_SAMESITE;

    @Value("${cookie.secure:false}")
    private Boolean COOKIE_SECURE;

    private final String DES_KEY = "1q2w#E$R";

    private final int PASSWORD_LENGTH = 16;

    private final String PWD_PATTERN="/^(?![^a-z]+$)(?![^A-Z]+$)(?!\\D+$).{6,}$/";

    /**
     * 查询用户信息
     *
     * @param userId 用户id
     * @return
     */
    public CMSUser getUser(long userId) {
        return mpUserDao.getUserByID(userId);
    }
    /**
     * 根据Name查询有效用户
     *
     * @param userName
     * @param isAll    查询所有
     * @return
     */
    public CMSUser getUserByName(String userName, Boolean isAll) {
        return mpUserDao.getUserByName(userName, isAll);
    }


    /**
     * 修改用户密码
     *
     * @param uid        用户ID
     * @param oldPwd     原来的用户密码
     * @param newPwd     新的密码
     * @param modifyDate 时间
     * @param uName
     * @return
     */
    public void modifyPassWord(long uid, String oldPwd, String newPwd, @Nullable LocalDateTime modifyDate, String uName) throws BizException {
        if (!mpUserDao.modifyPassWord(uid, oldPwd, newPwd, modifyDate, uName)) {
            throw new BizException(ExceptionEnum.MODIFY_LOGIN_INFO_FAILED);
        }
    }



    /**
     * 修改激活状态
     *
     * @param userId       用户ID
     * @param isActivation 1：未激活，2：已激活 default:2
     * @return
     */
    public Boolean modifyIsActivation(long userId, int isActivation) {
        return mpUserDao.modifyIsActivation(userId, isActivation);
    }

    /**
     * 修改手机号
     *
     * @param userId
     * @param mobile
     * @return
     */
    public void modifyMobile(long userId, String mobile) {
        mpUserDao.modifyMobile(userId, mobile);
    }

    /**
     * 根据用户ID修改用户头像、真实姓名、手机号
     *
     * @param userId   用户ID
     * @param avatar   头像
     * @param realName 手机号
     * @param mobile   真实姓名
     * @return
     */
    public Boolean modifyAvatarARNameAPhone(long userId, String avatar, String realName, String mobile) {
        return mpUserDao.modifyAvatarARNameAPhone(userId, avatar, realName, mobile);
    }



    /**
     * @param mobile
     * @throws Exception
     */
    public void setLimitPhoneCode(String mobile) throws Exception {
        //TODO redis改mongo if userBiz.setLoginCount(mobile);
        requestLimitDao.addOrUpdate(2, null, mobile, PHONE_CODE_EXPIRE_MINUTES);

    }

    /**
     * 验证电话请求次数
     *
     * @param mobile
     * @throws BizException
     */
    public void checkLimitPhoneCode(String mobile) throws Exception {
        //TODO redis改mongo if (userBiz.IsLimitPhoneCode(mobile))
        //throw new BizException(ExceptionEnum.GET_CODE_FREQUENTLY);
        int count = requestLimitDao.query(2, null, mobile);
        if (count >= PHONE_CODE_LIMIT_COUNT) {
            throw new BizException(ExceptionEnum.GET_CODE_FREQUENTLY);
        }
    }

    /**
     * 验证电话请求次数
     *
     * @param mobile
     * @throws Exception
     */
    public void clearPhoneCodeCount(String mobile) {
        //TODO redis改mongo if userBiz.ClearPhoneCodeCount(mobile);
        requestLimitDao.remove(2, null, mobile);
    }


    public void clearUserNameCount(String userName) {
        requestLimitDao.remove(1, userName, null);
    }

    /**
     * @param username
     * @throws Exception
     */
    public void setLoginCount(String username) {
        //TODO redis改mongo if userBiz.setLoginCount(mobile);
        requestLimitDao.addOrUpdate(1, username, null, LOGIN_EXPIRE_MINUTES);

    }

    /**
     * 是否限制登陆次数 TODO
     *
     * @param userName
     * @return
     */
    public void checkLimitLogin(String userName) throws BizException {
        //TODO throw new BizException(ExceptionEnum.LOGIN_TOO_MANY);
        int count = requestLimitDao.query(1, userName, null);
        if (count >= LOGIN_LIMIT_COUNT) {
            throw new BizException(ExceptionEnum.LOGIN_TOO_MANY);
        }
    }

    /**
     * 通过用户名密码查询实体
     *
     * @param name 用户名
     * @param pwd  密码
     * @return 用户实体
     */
    public CMSUser getUserByNameAndPwd(String name, String pwd) {
        return mpUserDao.getMPUserByNameAPWord(name, pwd);
    }

    /**
     * 根据手机号与用户名查找
     *
     * @param name   用户登录名称
     * @param mobile 手机号
     * @return
     */
    public CMSUser getUserByMobile(String name, String mobile) {
        return mpUserDao.getUserByMobile(name, mobile);
    }

    /**
     * 根据ID修改密码
     *
     * @param id
     * @param password
     * @throws BizException
     */
    public void modifyPassWordById(long id, String password) throws BizException {
        if (!mpUserDao.modifyPassWordById(id, password)) {
            throw new BizException(ExceptionEnum.MODIFY_PASSWORD_FAILED);
        }
    }


    /**
     * 添加Cookie
     *
     * @param servletResponse
     * @param loginParam
     */
    public void addLoginCookie(HttpServletResponse servletResponse, LoginParam loginParam) {
        String str = String.format("%d,%s,%s,%s,%b,%d,%s,%s,%s,%s",
                loginParam.getMallId(), loginParam.getMobile(), loginParam.getUserName(),
                loginParam.getPassword(), loginParam.getPersistent(),
                loginParam.getPersistentDays(), loginParam.getGoogleAuthSecretKey(),
                loginParam.getCheckPhoneForLogin(), loginParam.getCheckAuthCode(), loginParam.getFirstLogin());
        String token = DesUtil.encrypt(DES_KEY, str);
        Cookie cookie = new Cookie(LOGIN_PARAM_COOKIE_NAME, token);
        cookie.setDomain(PASSPORT_DOMAIN);
        cookie.setPath("/");
        servletResponse.addCookie(cookie);
    }

    /**
     * 添加Cookie - 设置SameSite和secure属性
     * @param servletResponse
     * @param loginParam
     */
    public void addLoginCookie_Secure(HttpServletResponse servletResponse, LoginParam loginParam){
        String str = String.format("%d,%s,%s,%s,%b,%d,%s,%s,%s,%s",
                loginParam.getMallId(), loginParam.getMobile(), loginParam.getUserName(),
                loginParam.getPassword(), loginParam.getPersistent(),
                loginParam.getPersistentDays(), loginParam.getGoogleAuthSecretKey(),
                loginParam.getCheckPhoneForLogin(), loginParam.getCheckAuthCode(), loginParam.getFirstLogin());
        String token = DesUtil.encrypt(DES_KEY, str);

        var cookieHeader = new StringBuilder()
                .append(LOGIN_PARAM_COOKIE_NAME)
                .append("=")
                .append(token)
                .append("; ")
                .append("Domain=").append(PASSPORT_DOMAIN).append("; ")
                .append("Path=").append("/").append("; ");

        if(StringUtils.hasText(COOKIE_SAMESITE)){
            cookieHeader.append("SameSite=").append(COOKIE_SAMESITE).append("; ");
        }
        if(COOKIE_SECURE){
            //注意：只有true需要设置，false时则无需指定Secure。一旦设置了Secure则那只能在https下传输cookie
            cookieHeader.append("Secure=").append("true").append("; ");
        }

        servletResponse.addHeader("Set-Cookie", cookieHeader.toString());
    }

    /**
     * 解析cookie
     *
     * @param cookie
     * @return
     */
    public LoginParam getLoginCookie(String cookie) {
        if (StringUtils.isEmpty(cookie)) {
            return null;
        }
        String[] params = DesUtil.decrypt(DES_KEY, cookie).split(",");
        try {
            LoginParam loginParam = new LoginParam();
            loginParam.setMallId(Integer.valueOf(params[0]));
            loginParam.setMobile(params[1]);
            loginParam.setUserName(params[2]);
            loginParam.setPassword(params[3]);
            loginParam.setPersistent(Boolean.valueOf(params[4]));
            loginParam.setPersistentDays(Integer.valueOf(params[5]));
            loginParam.setGoogleAuthSecretKey(params[6]);
            loginParam.setCheckPhoneForLogin(Boolean.valueOf(params[7]));
            loginParam.setCheckAuthCode(Boolean.valueOf(params[8]));
            loginParam.setFirstLogin(Boolean.valueOf(params[9]));
            return loginParam;
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 把token写入Cookie
     *
     * @param request
     * @param response
     * @param persistent     是否记住密码
     * @param persistentDays 记住天数
     * @param currentUser    用户实体
     * @return
     */
    public TempAuthTicket writeCookie(HttpServletRequest request, HttpServletResponse response, Boolean persistent, int persistentDays, CMSUser currentUser) throws Exception {
        //region 修改密码成功之后写入cookie
        AuthToken authToken = authTokenService.getOrUpdateByUidAndSiteId(currentUser.getId(), 1);
        TempAuthTicket tempAuth = tempAuthTicketService.saveByUserIdAndSiteId(currentUser.getId(), 1, 600);
        //设置跨域
        response.setHeader("P3P", "CP='IDC DSP COR ADM DEVi TAIi PSA PSD IVAi IVDi CONi HIS OUR IND CNT'");
        //customSession
        String token = authToken.getToken();
        saveSessionToCookie_Secure(response, token, persistent, persistentDays);


        currentUser.setLastLoginIp(IpUtil.getIpAddr(request));
        currentUser.setLoginCount(currentUser.getLoginCount() + 1);
        currentUser.setLastLoginTime(LocalDateTime.now());
        mpUserDao.modifyMpUser(currentUser);

        loginLogService.writeLog(currentUser, 1);
        return tempAuth;
    }

    /**
     * 删除cookie中的会话
     *
     * @param response
     */
    public void removeSessionInCookie(HttpServletResponse response) {
        Cookie mpCookie = new Cookie(SESSION_COOKIE_NAME, null);
        mpCookie.setMaxAge(0);
        mpCookie.setPath("/");
        mpCookie.setDomain(AUTH_DOMAIN);

        Cookie loginCookie = new Cookie(LOGIN_PARAM_COOKIE_NAME, null);
        loginCookie.setMaxAge(0);
        loginCookie.setPath("/");

        response.addCookie(mpCookie);
        response.addCookie(loginCookie);
    }

    /**
     * 修改用户的令牌码
     *
     * @param userID
     * @param secretKey
     * @return
     */
    public Boolean updateSecretKey(long userID, String secretKey) {
        return mpUserDao.updateSecretKey(userID, secretKey, 0, "");
    }

    /**
     * 清除所有第三方关系
     *
     * @param userId
     * @return
     */
    public Boolean clearOpenId(long userId) {
        return mpUserDao.clearOpenId(userId);
    }


    /**
     * 将会话写入cookie
     *
     * @param response
     * @param token
     * @param persistent
     * @param persistentDays
     */
    private void saveSessionToCookie(HttpServletResponse response, String token, Boolean persistent, int persistentDays) throws Exception {
        MpToken mpToken = new MpToken();
        mpToken.setToken(token);
        String tokenJson = JsonUtil.serialize(mpToken);
        String sessionString = AesUtil.encrypt(tokenJson);
        String sign = Md5Util.md5EncryptTo16(sessionString + SESSION_SIGN_KEY);
        String signedSessionString = sessionString + sign;

        Cookie cookie = new Cookie(SESSION_COOKIE_NAME, signedSessionString);
        cookie.setDomain(AUTH_DOMAIN);
        cookie.setMaxAge(24 * 60 * 60 * persistentDays);
        cookie.setPath("/");
        //cookie.setHttpOnly(true); //注释原因：前后台分离，前端需要操作Cookie
        response.addCookie(cookie);
    }

    /**
     * 将会话写入cookie - 设置SameSite和secure属性
     *
     * @param response
     * @param token
     * @param persistent
     * @param persistentDays
     */
    private void saveSessionToCookie_Secure(HttpServletResponse response, String token, Boolean persistent, int persistentDays) throws Exception {
        MpToken mpToken = new MpToken();
        mpToken.setToken(token);
        String tokenJson = JsonUtil.serialize(mpToken);
        String sessionString = AesUtil.encrypt(tokenJson);
        String sign = Md5Util.md5EncryptTo16(sessionString + SESSION_SIGN_KEY);
        String signedSessionString = sessionString + sign;

        var cookieHeader = new StringBuilder()
                .append(SESSION_COOKIE_NAME)
                .append("=")
                .append(signedSessionString)
                .append("; ")
                .append("Domain=").append(AUTH_DOMAIN).append("; ")
                .append("Path=").append("/").append("; ")
                .append("Max-Age=").append(24 * 60 * 60 * persistentDays).append("; ");
        if(StringUtils.hasText(COOKIE_SAMESITE)){
            cookieHeader.append("SameSite=").append(COOKIE_SAMESITE).append("; ");
        }
        if(COOKIE_SECURE){
            //注意：只有true需要设置，false时则无需指定Secure。一旦设置了Secure则那只能在https下传输cookie
            cookieHeader.append("Secure=").append("true").append("; ");
        }

        response.addHeader("Set-Cookie", cookieHeader.toString());
    }

    public long insertCmsUser(CMSUserDTO cmsUser) {
        CMSUser user = new CMSUser();
        user.setAvatar(cmsUser.getAvatar());
        user.setCity(cmsUser.getCity());
        user.setCompany(cmsUser.getCompany());
        user.setUserType(cmsUser.getUserType());
        user.setLastLoginTime(cmsUser.getLastLoginTime());
        user.setMallIdList(cmsUser.getMallIdList());
        user.setMobile(cmsUser.getMobile());
        user.setName(cmsUser.getName());
        user.setNickName(cmsUser.getNickName());
        user.setRealName(cmsUser.getRealName());
        user.setPassword(cmsUser.getUserAddPassword());
        user.setPayType(cmsUser.getPayType());
        user.setShopIdList(cmsUser.getShopIDList());
        user.setStatus(cmsUser.getStatus());
        user.setRoleIdList(cmsUser.getRoleIdList());
        user.setUpdateTime(LocalDateTime.now());
        mpUserDao.insert(user);
        return user.getId();
    }

    /**
     * 根据Mobile查询
     *
     * @param mobile
     * @return
     */
    public Boolean isUserMobileExists(String mobile) {
        return mpUserDao.isUserMobileExists(mobile);
    }


    /**
     * 修改供应商类型状态(注销)
     *
     * @param sid          供应商ID
     * @param opId         操作人ID
     * @param opUser       操作人
     * @param delOrRecover 注销还是恢复,默认删除
     * @return
     */
    public Boolean delSupplier(long sid, long opId, String opUser, Boolean delOrRecover) {
        return mpUserDao.delSupplier(sid, opId, opUser, delOrRecover);
    }


    /**
     * 根据Cookie获取用户
     *
     * @param signedSessionString
     * @return
     */
    public CMSUser getUserFromCookie(String signedSessionString) throws Exception {
        String token = getTokenFromCookie(signedSessionString);
        CMSUser loginUser= getUserByToken(token);
        if (loginUser == null) {
            throw new BizException(ExceptionEnum.TOKEN_ERROR);
        }
        return loginUser;
    }

    /**
     * 根据Token获取用户
     *
     * @param token
     * @return
     */
    public CMSUser getUserByToken(String token) {
        return authTokenService.getUserByToken(token);
    }

    /**
     * 从Cookie读取Token
     *
     * @param signedSessionString
     * @return
     */
    public String getTokenFromCookie(String signedSessionString) throws Exception {
        String sessionString = signedSessionString.substring(0, signedSessionString.length() - PASSWORD_LENGTH);
        String expectSign = signedSessionString.substring(signedSessionString.length() - PASSWORD_LENGTH);
        String actualSign = Md5Util.md5EncryptTo16(sessionString + SESSION_SIGN_KEY);
        if (!expectSign.equals(actualSign)) {
            return null;
        }
        String tokenJson = AesUtil.decrypt(sessionString);
        MpToken mpToken = JsonUtil.parseObject(tokenJson, MpToken.class);
        if (mpToken == null || StringUtils.isEmpty(mpToken.getToken())) {
            throw new BizException(ExceptionEnum.TOKEN_ERROR);
        }
        return mpToken.getToken();
    }

    public String getValidatePwd(String pwd) {
        String validatePwd = DesUtil.decrypt(DES_KEY, pwd);
        if(validatePwd.length()>16||validatePwd.length()<8){
            throw  new BizException(ExceptionEnum.PWD_LENGTH_ERROR);
        }
        return validatePwd;
    }
}

