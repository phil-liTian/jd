package com.jd.mallcoo.open.core.mongo.open.service;


import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.open.common.utils.HttpUtil;
import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.contract.openapi.dto.MpUserTokenDTO;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.contract.proxy.client.Mall2ServiceApi;
import com.jd.mallcoo.open.contract.proxy.dto.v1.ShopThirdCodeDTO;
import com.jd.mallcoo.open.contract.proxy.request.GetThirdShopCodeRequest;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.repository.open.ext.MpOAuthTempTicketRepository;
import com.jd.mallcoo.open.repository.open.ext.MpOAuthTokenRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOAuthTempTicket;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOAuthToken;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.MpOpenUser;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.Arrays;

/**
 * @author zhangzhiheng19
 */
@Service
public class MpOAuthService {
    private static final Logger logger = LoggerFactory.getLogger(MpOAuthService.class);


    @Autowired
    private MpOAuthTokenRepository mpOAuthTokenRepository;

    @Autowired
    private MpOAuthTempTicketRepository mpOAuthTempTicketRepository;

    @Autowired
    private MallServiceClient mallServiceClient;

    @Autowired
    private BasicInfoService basicInfoService;

    @Autowired
    private CmsUserService cmsUserService;

    @Autowired
    private MpOpenUserService mpOpenUserService;

    @Autowired
    private ApiLogService apiLogService;

    @Autowired
    private ApiAuthorityService apiAuthorityService;

    @Value("${site.openEx.mp}")
    private String openExUrl;

    @Value("${site.passport.mp}")
    private String passportUrl;

    @Autowired
    private Mall2ServiceApi mallService;

    private static final String ERROR_INDEX = "error/index?msg=";

    private static CMSUserType[] oauthUserType = new CMSUserType[]{
            CMSUserType.InnerUser, CMSUserType.OperatingUser, CMSUserType.MallUser, CMSUserType.ShopUser};

    /**
     * 新增Ticket
     *
     * @param mpOAuthTempTicket
     * @return
     */
    public MpOAuthTempTicket addOAuthTempTicket(MpOAuthTempTicket mpOAuthTempTicket) {

        mpOAuthTempTicket.setTicket(IDHelper.getBy16());
        mpOAuthTempTicket.setId(mpOAuthTempTicket.getTicket() + "" + mpOAuthTempTicket.getUserId());
        return mpOAuthTempTicketRepository.addMpOAuthTempTicket(mpOAuthTempTicket);
    }

    /**
     * 新增Token
     *
     * @param mpOAuthToken
     * @return
     */
    public MpOAuthToken addOAuthToken(MpOAuthToken mpOAuthToken) {

        mpOAuthToken.setUserToken(IDHelper.getBy16());
        mpOAuthToken.setId(mpOAuthToken.getUserToken() + mpOAuthToken.getUserId().toString());
        return mpOAuthTokenRepository.addMpOAuthToken(mpOAuthToken);
    }


    /**
     * 设置OpenToken和Ticket过期
     *
     * @param userId    用户ID
     * @param projectId 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     * @param devId     开发者ID
     * @return
     */
    public void clearTokenAndTicket(Long userId, Long projectId, Long devId) {

        mpOAuthTokenRepository.updateTicketExpired(userId, devId, projectId, UserType.SP_MP.getCode());
        mpOAuthTempTicketRepository.updateTicketExpired(userId, devId, projectId, UserType.SP_MP.getCode());
    }

    /**
     * 根据Ticket获取UserToken
     */
    public BizResult<MpUserTokenDTO> getUserTokenByTicket(String ticket) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 查询Ticket
        var mpOAuthTempTicket = mpOAuthTempTicketRepository.getByTicket(ticket);
        if (mpOAuthTempTicket == null) {
            return BizResultBuilder.Fail("未找到Ticket");
        }

        if (mpOAuthTempTicket.getProjectId() != basicInfo.getProjectID() || mpOAuthTempTicket.getDevId() != basicInfo.getDevID()) {
            return BizResultBuilder.Fail("Ticket与开发者或项目不匹配");
        }

        // 判断Ticket是否已经失效
        if (LocalDateTime.now().minusMinutes(5).isAfter(mpOAuthTempTicket.getUpdateTime())) {
            return BizResultBuilder.Create(BizCodeEnum.TICKET_EXPIRED);
        }

        // 查询用户是否存在
        var openUser = mpOpenUserService.getByUserIdAndDevIdAndProjectId(mpOAuthTempTicket.getUserId(), basicInfo.getProjectID()
                , basicInfo.getDevID());
        if (openUser == null) {
            openUser = new MpOpenUser(basicInfo.getProjectID(), UserType.SP_MP.getCode(), basicInfo.getProjectID()
                    , mpOAuthTempTicket.getDevId());
            openUser = mpOpenUserService.addMpOpenUser(openUser);
        }

        // 查询token信息
        MpOAuthToken mpOAuthToken = new MpOAuthToken();
        mpOAuthToken.setStatus(1);
        mpOAuthToken.setProjectId(basicInfo.getProjectID());
        mpOAuthToken.setDevId(basicInfo.getDevID());
        mpOAuthToken.setType(UserType.SP_MP.getCode());
        mpOAuthToken.setEndTime(LocalDateTime.now().plusDays(30));
        mpOAuthToken.setUserId(mpOAuthTempTicket.getUserId());
        mpOAuthToken = this.addOAuthToken(mpOAuthToken);

        // 获取用户信息
        var cmsUser = cmsUserService.getCmsUserById(mpOAuthToken.getUserId().toString());
        if (cmsUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        MpUserTokenDTO mpUserTokenDTO = new MpUserTokenDTO();
        buildMpUserTokenDTO(mpUserTokenDTO, cmsUser, basicInfo);
        mpUserTokenDTO.setOpenUserId(openUser.getOpenUserId());
        mpUserTokenDTO.setUserToken(mpOAuthToken.getUserToken());
        return BizResultBuilder.Success(mpUserTokenDTO);
    }

    /**
     * 根据UserToken获取用户信息
     */
    public BizResult<MpUserTokenDTO> getUserByToken(String userToken) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 检查UserToken的正确性
        var mpOAuthToken = mpOAuthTokenRepository.getByToken(userToken);
        if (mpOAuthToken == null || mpOAuthToken.getStatus() != 1) {
            return BizResultBuilder.Create(BizCodeEnum.TOKEN_ERROR);
        }

        if (mpOAuthToken.getEndTime().isBefore(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.TICKET_EXPIRED);
        }

        // 查询用户是否存在
        var openUser = mpOpenUserService.getByUserIdAndDevIdAndProjectId(mpOAuthToken.getUserId(), basicInfo.getProjectID(), basicInfo.getDevID());
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        // 获取用户信息
        var cmsUser = cmsUserService.getCmsUserById(mpOAuthToken.getUserId().toString());
        if (cmsUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        MpUserTokenDTO mpUserTokenDTO = new MpUserTokenDTO();
        buildMpUserTokenDTO(mpUserTokenDTO, cmsUser, basicInfo);
        mpUserTokenDTO.setOpenUserId(openUser.getOpenUserId());
        mpUserTokenDTO.setUserToken(userToken);
        return BizResultBuilder.Success(mpUserTokenDTO);
    }

    /**
     * 根据openUserId获取用户信息
     */
    public BizResult<MpUserTokenDTO> getUserByOpenUserId(String openUserId) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 查询用户是否存在
        var openUser = mpOpenUserService.getByOpenUserId(openUserId);
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        // 获取用户信息
        var cmsUser = cmsUserService.getCmsUserById(openUser.getUserId().toString());
        if (cmsUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        MpUserTokenDTO mpUserTokenDTO = new MpUserTokenDTO();
        buildMpUserTokenDTO(mpUserTokenDTO, cmsUser, basicInfo);
        mpUserTokenDTO.setOpenUserId(openUser.getOpenUserId());
        return BizResultBuilder.Success(mpUserTokenDTO);
    }

    /**
     * 组装用户信息
     */
    private void buildMpUserTokenDTO(MpUserTokenDTO mpUserTokenDTO, CMSUserDTO cmsUser, BasicInfo basicInfo) {

        // 获取商家id和第三方商户代码
        if (cmsUser.getUserType() == CMSUserType.ShopUser.getCode() && !CollectionUtils.isEmpty(cmsUser.getShopIDList())) {
            var third = getShopThirdCodeDTO(basicInfo.getMallID(), basicInfo.getDevID(), cmsUser.getShopIDList().get(0));
            if (third != null) {
                mpUserTokenDTO.setMcShopId(third.getShopId());
                mpUserTokenDTO.setDevShopId(third.getThirdPartyCode());
            }
        }

        if (!basicInfo.getCheckSensitiveInfo() || !basicInfo.getDisableOutputMobile()) {
            mpUserTokenDTO.setMobile(cmsUser.getMobile());
        }
        mpUserTokenDTO.setRealName(cmsUser.getRealName());
        mpUserTokenDTO.setNickName(cmsUser.getNickName());
        mpUserTokenDTO.setCompany(cmsUser.getCompany());
        mpUserTokenDTO.setIdentityType(cmsUser.getUserType());
    }

    /**
     * 创建Ticket
     *
     * @param projectId
     * @param userId
     * @param devId
     * @return
     */
    public MpOAuthTempTicket addMpOAuthTempTicket(long projectId, long userId, long devId) {

        MpOAuthTempTicket mpOAuthTempTicket = new MpOAuthTempTicket();
        mpOAuthTempTicket.setProjectId(projectId);
        mpOAuthTempTicket.setType(UserType.SP_MP.getCode());
        mpOAuthTempTicket.setUserId(userId);
        mpOAuthTempTicket.setDevId(devId);
        return this.addOAuthTempTicket(mpOAuthTempTicket);
    }

    /**
     * 后台用户基础信息授权
     */
    public String baseInfoV1(String appId, String publicKey, String callbackUrl, String token) {

        var apiName = "/MpUser/V1/OAuth/BaseInfo/";

        // 新增进入日志
        apiLogService.addApiLog(apiName, appId, publicKey, callbackUrl);

        // 判断参数是否传入
        if (!StringUtils.hasLength(appId) || !StringUtils.hasLength(publicKey) || !StringUtils.hasLength(callbackUrl)) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, "参数错误");
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("参数错误");
        }

        // 检查接口权限
        var checkResult = apiAuthorityService.checkApiAuthority("/MpUser/OAuth/BaseInfo/", appId, publicKey);
        if (checkResult.getBizCode() != 1) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, checkResult.getMsg());
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(checkResult.getMsg());
        }

        // 判断用户是否已经登录
        var cmsUser = cmsUserService.getCmsUserByToken(token);
        if (cmsUser == null) {
            // 未登录，跳转登录
            return getLoginUrl(appId, getLoginCallbackUrlV1(appId, publicKey, callbackUrl));
        }

        // 判断登录用户项目权限
        if (!cmsUser.getMallIdList().contains(checkResult.data.getMallId())) {
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("用户项目不匹配，拒绝授权");
        }

        if (cmsUser.getStatus() != 1) {
            var msg = "目前的用户状态为：【" + StatusEnum.getEnum(cmsUser.getStatus()).getDesc() + "】,无法进行授权登录操作！";
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, msg);
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(msg);
        }

        // 查询OpenUser是否存在，不存在则立即创建
        var openUser = mpOpenUserService.getByUserIdAndDevIdAndProjectId(cmsUser.getId(), checkResult.data.getProjectId()
                , checkResult.data.getDevID());

        if (openUser == null) {
            MpOpenUser mpOpenUser = new MpOpenUser(cmsUser.getId(), UserType.SP_MP.getCode(), checkResult.data.getProjectId()
                    , checkResult.data.getDevID());
            mpOpenUserService.addMpOpenUser(mpOpenUser);
        }

        // 创建Ticket
        var mpOAuthTempTicket = addMpOAuthTempTicket(checkResult.data.getProjectId(), cmsUser.getId()
                , checkResult.data.getDevID());

        // 拼接回调地址
        String url = MessageFormat.format("{0}{1}Ticket={2}", callbackUrl, callbackUrl.contains("?") ? "&" : "?"
                , HttpUtil.urlEncoder(mpOAuthTempTicket.getTicket()));

        // 新增返回日志
        apiLogService.addApiLogWithContext(apiName, appId, publicKey, url);
        return url;
    }

    /**
     * 后台用户授权退出
     */
    public String logOutV1(String appId, String publicKey, String callbackUrl, String token) {

        var apiName = "/MpUser/V1/OAuth/LogOut/";

        // 新增进入日志
        apiLogService.addApiLog(apiName, appId, publicKey, callbackUrl);

        // 判断参数是否传入
        if (!StringUtils.hasLength(appId) || !StringUtils.hasLength(publicKey) || !StringUtils.hasLength(callbackUrl)) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, "参数错误");
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("参数错误");
        }

        // 检查接口权限
        var checkResult = apiAuthorityService.checkApiAuthority("/MpUser/OAuth/LogOut/", appId, publicKey);
        if (checkResult.getBizCode() != 1) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, checkResult.getMsg());
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(checkResult.getMsg());
        }

        // 跳转到MP退出，回调地址传授权登录地址
        var logOutCallbackUrl = getLoginCallbackUrlV1(appId, publicKey, callbackUrl);
        var loginUser = cmsUserService.getCmsUserByToken(token);

        if (loginUser == null) {
            return logOutCallbackUrl;
        }

        // 设置OpenToken和Ticket过期
        this.clearTokenAndTicket(loginUser.getId(), checkResult.data.getProjectId(), checkResult.data.getDevID());
        return getLogOutUrl(logOutCallbackUrl);
    }

    /**
     * 后台用户基础信息授权
     *
     * @param appId
     * @param publicKey
     * @param callbackUrl
     * @param token
     * @return
     */
    public String baseInfoV2(String appId, String publicKey, String callbackUrl, String token) {
        var apiName = "/MpUser/V2/OAuth/BaseInfo/";

        // 新增进入日志
        apiLogService.addApiLog(apiName, appId, publicKey, callbackUrl);

        // 判断参数是否传入
        if (!StringUtils.hasLength(appId) || !StringUtils.hasLength(publicKey) || !StringUtils.hasLength(callbackUrl)) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, "参数错误");
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("参数错误");
        }

        // 检查接口权限
        var checkResult = apiAuthorityService.checkApiAuthority("/MpUser/OAuth/BaseInfo/", appId, publicKey);
        if (checkResult.getBizCode() != 1) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, checkResult.getMsg());
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(checkResult.getMsg());
        }

        // 判断用户是否已经登录
        var cmsUser = cmsUserService.getCmsUserByToken(token);
        if (cmsUser == null) {
            // 未登录，跳转登录
            return getLoginUrl(appId, getLoginCallbackUrlV2(appId, publicKey, callbackUrl));
        }

        // 判断登录用户项目权限 -- 京东钼媒定制开发，不限制项目获取账号，只限制用户类型
        if (Arrays.stream(oauthUserType).noneMatch(t -> t.getCode() == cmsUser.getUserType())) {
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("用户类型不匹配，拒绝授权");
        }

        if (cmsUser.getStatus() != 1) {
            var msg = "目前的用户状态为：【" + StatusEnum.getEnum(cmsUser.getStatus()).getDesc() + "】,无法进行授权登录操作！";
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, msg);
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(msg);
        }

        // 查询OpenUser是否存在，不存在则立即创建
        var openUser = mpOpenUserService.getByUserIdAndDevIdAndProjectId(cmsUser.getId(), checkResult.data.getProjectId()
                , checkResult.data.getDevID());
        if (openUser == null) {
            MpOpenUser mpOpenUser = new MpOpenUser(cmsUser.getId(), UserType.SP_MP.getCode(), checkResult.data.getProjectId()
                    , checkResult.data.getDevID());
            mpOpenUserService.addMpOpenUser(mpOpenUser);
        }

        // 创建Ticket
        var mpOAuthTempTicket = addMpOAuthTempTicket(checkResult.data.getProjectId(), cmsUser.getId()
                , checkResult.data.getDevID());

        // 拼接回调地址
        String url = MessageFormat.format("{0}{1}Ticket={2}", callbackUrl, callbackUrl.contains("?") ? "&" : "?"
                , HttpUtil.urlEncoder(mpOAuthTempTicket.getTicket()));

        // 新增返回日志
        apiLogService.addApiLogWithContext(apiName, appId, publicKey, url);
        return url;
    }

    /**
     * 后台用户授权退出
     *
     * @param appId
     * @param publicKey
     * @param callbackUrl
     * @param token
     * @return
     */
    public String logOutV2(String appId, String publicKey, String callbackUrl, String token) {

        var apiName = "/MpUser/V2/OAuth/LogOut/";

        // 新增进入日志
        apiLogService.addApiLog(apiName, appId, publicKey, callbackUrl);

        // 判断参数是否传入
        if (!StringUtils.hasLength(appId) || !StringUtils.hasLength(publicKey) || !StringUtils.hasLength(callbackUrl)) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, "参数错误");
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder("参数错误");
        }

        // 检查接口权限
        var checkResult = apiAuthorityService.checkApiAuthority("/MpUser/OAuth/LogOut/", appId, publicKey);
        if (checkResult.getBizCode() != 1) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, checkResult.getMsg());
            return openExUrl + ERROR_INDEX + HttpUtil.urlEncoder(checkResult.getMsg());
        }

        // 跳转到MP退出，回调地址传授权登录地址
        var logOutCallbackUrl = getLoginCallbackUrlV2(appId, publicKey, callbackUrl);
        var loginUser = cmsUserService.getCmsUserByToken(token);

        if (loginUser == null) {
            return logOutCallbackUrl;
        }

        // 设置OpenToken和Ticket过期
        this.clearTokenAndTicket(loginUser.getId(), checkResult.data.getProjectId(), checkResult.data.getDevID());
        return getLogOutUrl(logOutCallbackUrl);
    }


    /**
     * 获取后台登录地址(用户基础信息授权页面)
     *
     * @param appId
     * @param callbackUrl
     * @return
     */
    protected String getLoginUrl(String appId, String callbackUrl) {

        appId = HttpUtil.urlEncoder(appId);
        return MessageFormat.format("{0}Login?_ops_id=1&_ops_data={1}&CallbackUrl={2}", passportUrl, appId, HttpUtil.urlEncoder(callbackUrl));
    }

    /**
     * 获取后台登录地址(用户基础信息授权页面)
     */
    public String getLogOutUrl(String callbackUrl) {

        return MessageFormat.format("{0}/Home/LoginOutV2?callbackUrl={1}", passportUrl, HttpUtil.urlEncoder(callbackUrl));
    }

    /**
     * 获取后台登录后重定向URL(用户基础信息授权页面)
     *
     * @return
     */
    public String getLoginCallbackUrlV1(String appId, String publicKey, String callbackUrl) {

        var traceId = MyThreadLocalHelper.getTraceId();
        return openExUrl + "MpUser/V1/OAuth/BaseInfo/?AppID=" + HttpUtil.urlEncoder(appId) + "&PublicKey="
                + HttpUtil.urlEncoder(publicKey) + "&CallbackUrl=" + HttpUtil.urlEncoder(callbackUrl) + "&TraceID=" + HttpUtil.urlEncoder(traceId);
    }

    /**
     * 获取后台登录后重定向URL(用户基础信息授权页面)
     *
     * @return
     */
    public String getLoginCallbackUrlV2(String appId, String publicKey, String callbackUrl) {

        var traceId = MyThreadLocalHelper.getTraceId();
        return openExUrl + "MpUser/V2/OAuth/BaseInfo/?AppID=" + HttpUtil.urlEncoder(appId) + "&PublicKey="
                + HttpUtil.urlEncoder(publicKey) + "&CallbackUrl=" + HttpUtil.urlEncoder(callbackUrl) + "&TraceID=" + HttpUtil.urlEncoder(traceId);
    }

    /**
     * 根据mcShopId或crmShopId查询商户信息
     *
     * @param mallId   项目id
     * @param mcShopId 该商户在猫酷系统中的唯一编号
     * @return
     */
    private ShopThirdCodeDTO getShopThirdCodeDTO(Long mallId, Long devId, Long mcShopId) {

        GetThirdShopCodeRequest request = new GetThirdShopCodeRequest();
        request.setProjectId(mallId);
        request.setDevId(devId);
        request.setShopID(mcShopId);

//        var result = mallServiceClient.getThirdShopCode(request);
        var result = getThirdShopCode(request);
        if (result.code != 1 || result.data.bizCode != 1) {
            return null;
        }

        return result.data.data;
    }


    private ResultVO<BizResult<ShopThirdCodeDTO>> getThirdShopCode(GetThirdShopCodeRequest request) {
        try {
            var result = mallService.getThirdShopCode(request);
            return result;
        } catch (Exception ex) {
            logger.error("getThirdShopCode", ex);
            return new ResultVO<>(0, ex.getMessage());
        }
    }

}
