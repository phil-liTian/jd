package com.jd.mallcoo.open.core.mongo.open.service;


import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mallservice.contract.service.GetMallInfoRequest;
import com.jd.mallcoo.open.common.utils.HttpUtil;
import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.common.utils.ImgUtil;
import com.jd.mallcoo.open.contract.openapi.dto.UserTokenDTO;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.contract.proxy.response.UserInfoDTO;
import com.jd.mallcoo.open.contract.service.*;
import com.jd.mallcoo.open.contract.service.dto.*;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mongo.open.mapper.OAuthMapper;
import com.jd.mallcoo.open.repository.open.*;
import com.jd.mallcoo.open.repository.open.ext.OAuthTempTicketRepository;
import com.jd.mallcoo.open.repository.open.ext.OAuthTokenRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.entity.AppTypeOpenRole;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppTypeOpenRole;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthTempTicket;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthToken;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 用户授权
 *
 * @author zhangzhiheng19
 */
@Service
public class OAuthService {

    @Autowired
    private DeveloperInfoRepository developerInfoRepository;

    @Autowired
    private MallServiceClient mallServiceClient;

    @Autowired
    private AppKeyRepository appKeyRepository;

    @Autowired
    private AppRepository appRepository;

    @Autowired
    private AuthorityRepository authorityRepository;

    @Autowired
    private BaseAppTypeOpenRoleRepository baseAppTypeOpenRoleRepository;

    @Autowired
    private AppTypeOpenRoleRepository appTypeOpenRoleRepository;

    @Autowired
    private OpenRoleAuthorityRepository openRoleAuthorityRepository;

    @Autowired
    private OAuthTempTicketRepository oAuthTempTicketRepository;

    @Autowired
    private OAuthTokenRepository oAuthTokenRepository;

    @Autowired
    private BasicInfoService basicInfoService;

    @Value("${dynamic.image.path}")
    private String uploadUrl;

    @Value("${site.mp.user.center}")
    protected String userCenterUrl;

    @Value("${site.mp.oauth}")
    protected String oAuthUrl;

    @Autowired
    private CmsUserService cmsUserService;

    @Autowired
    private ApiLogService apiLogService;

    @Autowired
    private OpenUserService openUserService;

    @Autowired
    private ApiAuthorityService apiAuthorityService;

    /**
     * 错误页
     */
    private static final String ERROR_INDEX = "error/index?msg=";

    /**
     * 根据UserID + TPSTID + UserType.SP_Lapp（默认）获取其对应的OpenUser
     * 如果没有，则新增一条，并将新赠的返回
     *
     * @Request request
     */
    public BizResult<OpenUserDTO> getOpenUserByCreate(GetOpenUserByCreateRequest request) {

        var openUser = openUserService.getByUserIdAndTpstId(request.getUserId(), request.getTpstId());

        if (openUser == null) {

            // 根据mallId查询ProjectConfigID
            long projectId = getProjectConfigIdByMallId(request.getMallId());
            if (projectId < 1) {
                return BizResultBuilder.Fail("获取项目信息失败");
            }

            //有效防止并发时重复添加数据（其实应该用唯一索引，但目前还没有）
            openUser = openUserService.getByUserIdAndTpstId(request.getUserId(), request.getTpstId());
            if (openUser == null) {
                openUser = new OpenUser(request.getUserId(), UserType.SP_Lapp.getCode(), projectId, request.getTpstId());
                openUser = openUserService.addOpenUser(openUser);
            }
        }

        var openUserDTO = OAuthMapper.INSTANCE.toOpenUserDTO(openUser);
        return BizResultBuilder.Success(openUserDTO);
    }

    /**
     * 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的OpenUser
     * 如果没有，则新增一条，并将新增的OpenUser返回
     *
     * @Request request
     */
    public BizResult<OpenUserDTO> getOpenUserByDevID(GetOpenUserByDevIDRequest request) {

        // 根据mallId查询ProjectConfigID
        long projectId = getProjectConfigIdByMallId(request.getMallId());
        if (projectId < 1) {
            return BizResultBuilder.Fail("获取项目信息失败");
        }

        // 验证DevID是否存在且可用
        var devExists = developerInfoRepository.existsById(request.getDevId());
        if (!devExists) {
            return BizResultBuilder.Create(BizCodeEnum.DEVELOPER_NOT_EXISTS);
        }

        // 获取SP_LAPP的用户
        var openUser = openUserService.getByUserIdAndDevId(request.getUserId(), request.getDevId());

        // OpenUser存在且ProjectID与当前不一致，则返回错误提示
        if (openUser != null && openUser.getProjectId() != projectId) {
            return BizResultBuilder.Create(BizCodeEnum.USER_PROJECT_ID_DISAGREE);
        }

        if (openUser == null) {
            openUser = new OpenUser(request.getUserId(), UserType.SP_Lapp.getCode(), projectId, request.getDevId());
            openUser = openUserService.addOpenUser(openUser);
        }

        var openUserDTO = OAuthMapper.INSTANCE.toOpenUserDTO(openUser);
        return BizResultBuilder.Success(openUserDTO);
    }

    /**
     * 根据PublicKey来获取对应的应用信息
     * 前提是该应用以及对应的密钥正常可用
     * 注：经与范哥及懿哥确认，目前一条密钥仅对应一个AppID，以后也不会对应多个
     *
     * @Request request
     */
    public BizResult<OpenAppDTO> getAppByPubKey(GetAppByPubKeyRequest request) {

        // 通过公钥查询应用信息
        var appKey = appKeyRepository.getByPublicKey(request.getPublicKey());
        if (appKey == null) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_ERROR);
        }

        // 判断此公钥是否为临时公钥，且是否已经过期
        if (appKey.getIsTemporary() && appKey.getAnnulTime().isAfter(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_EXPIRED);
        }

        // 通过应用ID查询应用信息
        String appId = appKey.getAppIdList().get(0);
        var app = appRepository.getById(appId);
        if (app == null) {
            return BizResultBuilder.Create(BizCodeEnum.APP_NOT_EXISTENT);
        }

        if (appKey.getDevId() != app.getDevId()) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_ERROR);
        }

        //判断是否为临时应用
        if (!app.getIsPerpetual()) {
            //判断应用是否开始
            if (app.getBeginTime().isAfter(LocalDateTime.now())) {
                return BizResultBuilder.Create(BizCodeEnum.APP_NOT_START);
            }

            //判断应用是否过期
            if (app.getEndTime().isBefore(LocalDateTime.now())) {
                return BizResultBuilder.Create(BizCodeEnum.APP_EXPIRED);
            }
        }

        // 通过开发者ID查询开发者信息
        var developer = developerInfoRepository.getById(app.getDevId());
        if (developer == null || developer.getState() != 1) {
            return BizResultBuilder.Create(BizCodeEnum.DEVELOPER_FREEZED);
        }

        // 通过接口名称查询接口权限
        var authority = authorityRepository.getByApiName(request.getApiName());
        if (authority == null) {
            return BizResultBuilder.Create(BizCodeEnum.API_NOT_EXISTENT);
        }

        // 角色ID 判断使用的是基础应用类型还是自定义应用类型
        List<Long> openRoleIdList = new ArrayList<>();
        if (app.getIsBaseType()) {
            var batorList = baseAppTypeOpenRoleRepository.findListByAppTypeId(app.getAppTypeId());
            if (CollectionUtils.isEmpty(batorList)) {
                return BizResultBuilder.Fail("应用类型与角色关联数据不存在");
            }
            openRoleIdList = batorList.stream().map(BaseAppTypeOpenRole::getRoleId).collect(Collectors.toList());
        } else {
            var atorList = appTypeOpenRoleRepository.findListByAppTypeId(app.getAppTypeId());
            if (CollectionUtils.isEmpty(atorList)) {
                return BizResultBuilder.Fail("应用类型与角色关联数据不存在");
            }
            openRoleIdList = atorList.stream().map(AppTypeOpenRole::getRoleId).collect(Collectors.toList());
        }

        // 获取角色与权限关联数据
        var ora = openRoleAuthorityRepository.findListByRoleIdAndAuthId(openRoleIdList, authority.getId());
        if (CollectionUtils.isEmpty(ora)) {
            return BizResultBuilder.Create(BizCodeEnum.NOT_PERMISSION);
        }

        OpenAppDTO openAppDTO = new OpenAppDTO();
        openAppDTO.setPrivateKey(appKey.getPrivateKey());
        openAppDTO.setPublicKey(request.getPublicKey());
        openAppDTO.setMallId(app.getMallId());
        openAppDTO.setDevId(developer.getId());
        openAppDTO.setAppId(app.getId());
        openAppDTO.setProjectId(appKey.getProjectId());
        return BizResultBuilder.Success(openAppDTO);
    }

    /**
     * 根据OpenUserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）获取其对应的User
     *
     * @Request request
     */
    public BizResult<OpenUserBriDTO> getUserByOpenUID(GetUserByOpenUIDRequest request) {

        // 根据MallID获取其对应的ProjectID
        long projectId = getProjectConfigIdByMallId(request.getMallId());
        if (projectId < 1) {
            return BizResultBuilder.Fail("获取项目信息失败");
        }

        // 验证DevID是否存在且可用
        var devExists = developerInfoRepository.existsById(request.getDevId());
        if (!devExists) {
            return BizResultBuilder.Create(BizCodeEnum.DEVELOPER_NOT_EXISTS);
        }

        // 获取SP_LAPP的用户
        var openUser = openUserService.getByOpenUserIdAndDevId(request.getOpenUid(), request.getDevId());
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_NOT_EXIST_IN_OPEN_PLATFORM);
        }

        // OpenUser存在且ProjectID与当前不一致，则返回错误提示
        if (openUser.getProjectId() != projectId) {
            return BizResultBuilder.Create(BizCodeEnum.USER_PROJECT_ID_DISAGREE);
        }

        OpenUserBriDTO openUserBriDTO = new OpenUserBriDTO();
        openUserBriDTO.setUserId(openUser.getUserId());
        return BizResultBuilder.Success(openUserBriDTO);
    }

    /**
     * 根据UserID + DevID + MallID对应的ProjectID + UserType.SP_Lapp（默认）生成临时票据
     * 如果用户不存在，则新增一条，同时新增Ticket返回
     *
     * @Request request
     */
    public BizResult<OAuthTempTicketBriDTO> getTicketByDevID(GetTicketByDevIDRequest request) {

        // 根据MallID获取其对应的ProjectID
        long projectId = getProjectConfigIdByMallId(request.getMallId());
        if (projectId < 1) {
            return BizResultBuilder.Fail("获取项目信息失败");
        }

        // 验证DevID是否存在且可用
        if (!developerInfoRepository.existsById(request.getDevId())) {
            return BizResultBuilder.Create(BizCodeEnum.DEVELOPER_NOT_EXISTS);
        }

        // 获取SP_LAPP的用户
        var openUser = openUserService.getByUserIdAndDevIdAndProjectId(request.getUserId(), request.getDevId(), projectId);
        if (openUser == null) {
            openUser = new OpenUser(request.getUserId(), UserType.SP_Lapp.getCode(), projectId, request.getDevId());
            openUser = openUserService.addOpenUser(openUser);
        }

        // 创建Ticket
        OAuthTempTicket oatt = new OAuthTempTicket(request.getUserId(), openUser.getProjectId()
                , UserType.SP_Lapp.getCode(), request.getDevId());
        oatt = addOAuthTempTicket(oatt);

        OAuthTempTicketBriDTO dto = new OAuthTempTicketBriDTO();
        dto.setTicket(oatt.getTicket());
        dto.setUserId(request.getUserId());
        dto.setOpenUserId(openUser.getOpenUserId());
        return BizResultBuilder.Success(dto);
    }

    /**
     * 根据UserID + DevID + MallID检查对应的用户是否已做过授权
     *
     * @Request request
     */
    public BizResult<UserAuthorityBriDTO> checkIsUserAuthored(GetTicketByDevIDRequest request) {

        // 根据MallID获取其对应的ProjectID
        long projectId = getProjectConfigIdByMallId(request.getMallId());
        if (projectId < 1) {
            return BizResultBuilder.Fail("获取项目信息失败");
        }

        // 验证DevID是否存在且可用
        if (!developerInfoRepository.existsById(request.getDevId())) {
            return BizResultBuilder.Create(BizCodeEnum.DEVELOPER_NOT_EXISTS);
        }

        UserAuthorityBriDTO userAuthorityBriDTO = new UserAuthorityBriDTO();
        userAuthorityBriDTO.setMallId(request.getMallId());
        userAuthorityBriDTO.setUserId(request.getUserId());
        userAuthorityBriDTO.setDevId(request.getDevId());

        // 获取SP_LAPP的用户
        var openUser = openUserService.getByUserIdAndDevIdAndProjectId(request.getUserId(), request.getDevId(), projectId);
        if (openUser != null) {
            userAuthorityBriDTO.setIsAuth(true);
        }

        return BizResultBuilder.Success(userAuthorityBriDTO);
    }

    /**
     * 根据项目id查询对应的ConfigId
     *
     * @param mallId
     * @return
     */
    private Long getProjectConfigIdByMallId(Long mallId) {

        GetMallInfoRequest getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallId(mallId);
        var result = mallServiceClient.getMallInfo(getMallInfoRequest);
        if (result.code != 1) {
            return 0L;
        }

        var bizResult = result.data;
        if (bizResult == null || bizResult.getBizCode() != 1) {
            return 0L;
        }

        return bizResult.getData().getGroupID();
    }

    /**
     * 获取UserToken和用户基本信息
     */
    public BizResult<UserTokenDTO> getUserByTicket(String ticket) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 查询Ticket
        var oAuthTempTicket = oAuthTempTicketRepository.getByTicket(ticket);
        if (oAuthTempTicket == null) {
            return BizResultBuilder.Fail("未找到Ticket");
        }

        if (oAuthTempTicket.getProjectId() != basicInfo.getProjectID() || oAuthTempTicket.getDevId() != basicInfo.getDevID()) {
            return BizResultBuilder.Fail("Ticket与开发者或项目不匹配");
        }

        // 判断Ticket是否已经失效
        if (LocalDateTime.now().minusMinutes(5).isAfter(oAuthTempTicket.getUpdateTime())) {
            return BizResultBuilder.Create(BizCodeEnum.TICKET_EXPIRED);
        }

        // 查询用户是否存在
        var openUser = openUserService.getByUserIdAndDevIdAndProjectId(oAuthTempTicket.getUserId(), basicInfo.getProjectID(), basicInfo.getDevID());
        if (openUser == null) {
            openUser = new OpenUser(oAuthTempTicket.getUserId(), UserType.SP_Lapp.getCode(), basicInfo.getProjectID(), oAuthTempTicket.getDevId());
            openUser = openUserService.addOpenUser(openUser);
        }

        // 查询token信息
        OAuthToken oAuthToken = new OAuthToken();
        oAuthToken.setStatus(1);
        oAuthToken.setProjectId(basicInfo.getProjectID());
        oAuthToken.setDevId(basicInfo.getDevID());
        oAuthToken.setType(UserType.SP_Lapp.getCode());
        oAuthToken.setEndTime(LocalDateTime.now().plusDays(30));
        oAuthToken.setUserId(oAuthTempTicket.getUserId());
        oAuthToken = this.addOAuthToken(oAuthToken);

        // 获取C端用户信息
        var userForOpen = cmsUserService.getUserForOpen(basicInfo.getMallID(), oAuthTempTicket.getUserId());
        if (userForOpen == null) {
            return BizResultBuilder.Create(BizCodeEnum.ERROR);
        }

        UserTokenDTO userTokenDTO = new UserTokenDTO();
        userTokenDTO.setOpenUserId(openUser.getOpenUserId());
        userTokenDTO.setUserToken(oAuthToken.getUserToken());
        userTokenDTO.setExpires(ChronoUnit.MINUTES.between(LocalDateTime.now(), oAuthToken.getEndTime()));
        buildUserTokenDTO(userTokenDTO, userForOpen, basicInfo);
        return BizResultBuilder.Success(userTokenDTO);
    }

    /**
     * 根据UserToken获取用户信息
     */
    public BizResult<UserTokenDTO> getUserByToken(String userToken) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 检查UserToken的正确性
        var oAuthToken = oAuthTokenRepository.getByToken(userToken);
        if (oAuthToken == null || oAuthToken.getStatus() != 1) {
            return BizResultBuilder.Create(BizCodeEnum.TOKEN_ERROR);
        }

        if (oAuthToken.getEndTime().isBefore(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.TICKET_EXPIRED);
        }

        // 查询用户是否存在
        var openUser = openUserService.getByUserIdAndDevIdAndProjectId(oAuthToken.getUserId(), basicInfo.getProjectID(), basicInfo.getDevID());
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        // 获取C端用户信息
        var userForOpen = cmsUserService.getUserForOpen(basicInfo.getMallID(), oAuthToken.getUserId());
        if (userForOpen == null) {
            return BizResultBuilder.Create(BizCodeEnum.ERROR);
        }

        UserTokenDTO userTokenDTO = new UserTokenDTO();
        userTokenDTO.setOpenUserId(openUser.getOpenUserId());
        userTokenDTO.setUserToken(oAuthToken.getUserToken());
        userTokenDTO.setExpires(ChronoUnit.MINUTES.between(LocalDateTime.now(), oAuthToken.getEndTime()));
        buildUserTokenDTO(userTokenDTO, userForOpen, basicInfo);
        return BizResultBuilder.Success(userTokenDTO);
    }

    /**
     * 根据openUserId获取用户信息
     */
    public BizResult<UserTokenDTO> getUserByOpenUserId(String openUserId) {

        // 获取基础信息
        var basicInfo = basicInfoService.getBasicInfo();
        if (basicInfo == null) {
            return BizResultBuilder.Create(BizCodeEnum.BASIC_INFO_IS_NULL);
        }

        // 查询用户是否存在
        var openUser = openUserService.getOpenUserByOpenUserId(openUserId);
        if (openUser == null) {
            return BizResultBuilder.Create(BizCodeEnum.USER_IS_NULL);
        }

        // 获取C端用户信息
        var userForOpen = cmsUserService.getUserForOpen(basicInfo.getMallID(), openUser.getUserId());
        if (userForOpen == null) {
            return BizResultBuilder.Create(BizCodeEnum.ERROR);
        }

        UserTokenDTO userTokenDTO = new UserTokenDTO();
        userTokenDTO.setOpenUserId(openUser.getOpenUserId());
        buildUserTokenDTO(userTokenDTO, userForOpen, basicInfo);
        return BizResultBuilder.Success(userTokenDTO);
    }

    /**
     * 组装用户信息
     */
    private void buildUserTokenDTO(UserTokenDTO userTokenDTO, UserInfoDTO userForOpen, BasicInfo basicInfo) {

        userTokenDTO.setAge(userForOpen.getAge());
        userTokenDTO.setUserName(userForOpen.getUserName());
        userTokenDTO.setNickName(userForOpen.getNickName());
        userTokenDTO.setGender(userForOpen.getGender() == null ? 0 : userForOpen.getGender());
        userTokenDTO.setBirthDay(userForOpen.getBirthDay());
        userTokenDTO.setInternationalMobileCode(getInternationalMobileCode(userForOpen.getMobile()));

        if (userForOpen.getAvatar() != null) {
            if (userForOpen.getAvatar().startsWith("http://") || userForOpen.getAvatar().startsWith("https://")) {
                userTokenDTO.setAvatar(userForOpen.getAvatar());
            } else {
                userTokenDTO.setAvatar(ImgUtil.convertPhotoUrl(userForOpen.getAvatar(), uploadUrl));
            }
        }
        if (!basicInfo.getCheckSensitiveInfo() || !basicInfo.getDisableOutputMobile()) {
            userTokenDTO.setMobile(userForOpen.getMobile());
        }
        if (!basicInfo.getCheckSensitiveInfo() || !basicInfo.getDisableOutputWXID()) {
            userTokenDTO.setWxOpenId(userForOpen.getWxOpenId());
        }
    }

    /**
     * 新增Token
     *
     * @param oAuthToken
     * @return
     */
    public OAuthToken addOAuthToken(OAuthToken oAuthToken) {

        oAuthToken.setUserToken(IDHelper.getBy16());
        oAuthToken.setId(oAuthToken.getUserToken() + oAuthToken.getUserId().toString());
        return oAuthTokenRepository.addOAuthToken(oAuthToken);
    }

    /**
     * 获取国际手机号区号
     *
     * @param mobile
     * @return
     */
    private String getInternationalMobileCode(String mobile) {

        if (StringUtils.hasLength(mobile) && mobile.contains("-")) {
            return mobile.split("-")[0];
        }

        return mobile;
    }

    /**
     * 新增Ticket
     *
     * @param oAuthTempTicket
     * @return
     */
    public OAuthTempTicket addOAuthTempTicket(OAuthTempTicket oAuthTempTicket) {

        oAuthTempTicket.setTicket(IDHelper.getBy16());
        oAuthTempTicket.setId(oAuthTempTicket.getTicket() + "" + oAuthTempTicket.getUserId());
        return oAuthTempTicketRepository.addOAuthTempTicket(oAuthTempTicket);
    }

    /**
     * C端用户授权登录，用户基础信息授权页面，H5
     *
     * @return
     */
    public String oAuthBaseInfoForClientUser(String appId, String publicKey, String callbackUrl, String token, Long mallId) {

        var apiName = "/User/V1/OAuth/BaseInfo/";

        // 新增进入日志
        apiLogService.addApiLog(apiName, appId, publicKey, callbackUrl);

        // 判断参数是否传入
        if (!StringUtils.hasLength(appId) || !StringUtils.hasLength(publicKey) || !StringUtils.hasLength(callbackUrl)) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, "参数错误");
            return oAuthUrl + ERROR_INDEX + HttpUtil.urlEncoder("参数错误");
        }

        // 检查接口权限
        CheckAPIAuthorityRequest checkAPIAuthorityRequest = new CheckAPIAuthorityRequest();
        checkAPIAuthorityRequest.setApiName("/User/OAuth/BaseInfo/");
        checkAPIAuthorityRequest.setAppId(appId.trim());
        checkAPIAuthorityRequest.setPublicKey(publicKey.trim());
        var checkResult = apiAuthorityService.checkApiAuthority(checkAPIAuthorityRequest);
        if (checkResult.getBizCode() != 1) {
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, checkResult.getMsg());
            return oAuthUrl + ERROR_INDEX + HttpUtil.urlEncoder(checkResult.getMsg());
        }

        // 判断用户是否已经登录
        if (!StringUtils.hasLength(token)) {
            //未登录，跳转到轻应用进行登录
            return getLappLoginUrl_BaseInfo_V1(checkResult.data.getMallId(), appId
                    , getLappLoginCallbackUrl_BaseInfo_V1(appId, publicKey, callbackUrl));
        }

        // 通过Token获取用户
        token = token.split(",")[0];
        var cmsUser = cmsUserService.getUserByToken(token);

        if (cmsUser == null) {
            //Token获取用户信息失败，跳转到轻应用进行登录
            return getLappLoginUrl_BaseInfo_V1(checkResult.data.getMallId(), appId
                    , getLappLoginCallbackUrl_BaseInfo_V1(appId, publicKey, callbackUrl));
        }

        if (cmsUser.getStatus() != 1) {
            var msg = "目前的用户状态为：【" + StatusEnum.getEnum(cmsUser.getStatus()).getDesc() + "】,无法进行授权登录操作！";
            apiLogService.addApiLogWithContext(apiName, appId, publicKey, msg);
            return oAuthUrl + ERROR_INDEX + HttpUtil.urlEncoder(msg);
        }

        // 查询OpenUser是否存在，不存在则立即创建
        var openUser = openUserService.getByUserIdAndDevIdAndProjectId(cmsUser.getId(), checkResult.data.getProjectId()
                , checkResult.data.getDevID());

        if (openUser == null) {
            openUser = new OpenUser(cmsUser.getId(), UserType.SP_Lapp.getCode(), checkResult.data.getProjectId()
                    , checkResult.data.getDevID());
            openUserService.addOpenUser(openUser);
        }

        // 创建Ticket
        OAuthTempTicket oAuthTempTicket = new OAuthTempTicket(cmsUser.getId(), checkResult.data.getProjectId()
                , UserType.SP_Lapp.getCode(), checkResult.data.getDevID());
        oAuthTempTicket = addOAuthTempTicket(oAuthTempTicket);

        // 拼接回调地址 TODO
        String url = MessageFormat.format("{0}{1}Ticket={2}&DataSource={3}", callbackUrl, callbackUrl.contains("?") ? "&" : "?"
                , HttpUtil.urlEncoder(oAuthTempTicket.getTicket()));

        // 新增返回日志
        apiLogService.addApiLogWithContext(apiName, appId, publicKey, url);

        return url;
    }

    /**
     * C端用户授权登录，用户会员卡信息授权页面，H5
     *
     * @return
     */
    public String oAuthCardInfoForClientUser(String appId, String publicKey, String callbackUrl, String token, Long mallId) {

        // TODO
        return null;
    }

    /**
     * 获取Lapp登录地址(用户基础信息授权页面)
     */
    public String getLappLoginUrl_BaseInfo_V1(Long mallId, String appId, String callbackUrl) {

        appId = HttpUtil.urlEncoder(appId);
        return MessageFormat.format("{0}{1}/Identity/MobileUser/?_ops_id=1&_ops_data={2}&CallbackUrl={3}"
                , userCenterUrl, mallId, appId, HttpUtil.urlEncoder(callbackUrl));
    }

    /**
     * 获取Lapp登录后重定向URL(用户基础信息授权页面)
     */
    public String getLappLoginCallbackUrl_BaseInfo_V1(String appId, String publicKey, String callbackUrl) {

        var traceId = MyThreadLocalHelper.getTraceId();
        return oAuthUrl + "User/V1/OAuth/BaseInfo/?AppID=" + HttpUtil.urlEncoder(appId) + "&PublicKey="
                + HttpUtil.urlEncoder(publicKey) + "&CallbackUrl=" + HttpUtil.urlEncoder(callbackUrl) + "&TraceID=" + HttpUtil.urlEncoder(traceId);
    }
}
