package com.jd.mallcoo.open.core.mongo.open.service;

import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mallservice.contract.client.MallServiceClient;
import com.jd.mallcoo.mallservice.contract.service.GetMallInfoRequest;
import com.jd.mallcoo.open.common.utils.MD5Util;
import com.jd.mallcoo.open.contract.service.CheckAPIAuthorityRequest;
import com.jd.mallcoo.open.contract.service.CheckOpenAuthRequest;
import com.jd.mallcoo.open.contract.service.dto.ApiAuthorityDTO;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.repository.open.*;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.model.mongo.open.entity.AppTypeOpenRole;
import com.jd.mallcoo.open.model.mongo.open.entity.BaseAppTypeOpenRole;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 接口权限管理服务
 *
 * @author zhangzhiheng19
 */
@Service
public class ApiAuthorityService {

    @Autowired
    private DeveloperInfoRepository developerInfoRepository;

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
    private MallServiceClient mallServiceClient;

    private static final Logger logger = LoggerFactory.getLogger(ApiAuthorityService.class);

    /**
     * 检查接口权限
     *
     * @Request request
     */
    public BizResult<ApiAuthorityDTO> checkApiAuthority(String apiName, String appId, String publicKey) {

        // 通过公钥查询应用信息
        var appKey = appKeyRepository.getByPublicKeyAndAppId(publicKey, appId);
        if (appKey == null) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_APP_ID_ERROR);
        }

        // 判断此公钥是否为临时公钥，且是否已经过期
        if (appKey.getIsTemporary() && appKey.getAnnulTime().isBefore(LocalDateTime.now())) {
            return BizResultBuilder.Create(BizCodeEnum.PUBLIC_KEY_EXPIRED);
        }

        // 通过应用ID查询应用信息
        var app = appRepository.getById(appId);
        if (app == null || app.getState() != 1) {
            return BizResultBuilder.Create(BizCodeEnum.APP_NOT_EXISTENT);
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
        var authority = authorityRepository.getByApiName(apiName);
        if (authority == null) {
            return BizResultBuilder.Create(BizCodeEnum.API_NOT_EXISTENT);
        }

        // 角色ID 判断使用的是基础应用类型还是自定义应用类型
        List<Long> openRoleIdList;
        if (app.getIsBaseType()) {
            var batorList = baseAppTypeOpenRoleRepository.findListByAppTypeId(app.getAppTypeId());
            if (CollectionUtils.isEmpty(batorList)) {
                return BizResultBuilder.Create(BizCodeEnum.APP_TYPE_ROLE_NOT_ASSOCIATED);
            }
            openRoleIdList = batorList.stream().map(BaseAppTypeOpenRole::getRoleId).collect(Collectors.toList());
        } else {
            var atorList = appTypeOpenRoleRepository.findListByAppTypeId(app.getAppTypeId());
            if (CollectionUtils.isEmpty(atorList)) {
                return BizResultBuilder.Create(BizCodeEnum.APP_TYPE_ROLE_NOT_ASSOCIATED);
            }
            openRoleIdList = atorList.stream().map(AppTypeOpenRole::getRoleId).collect(Collectors.toList());
        }

        // 获取角色与权限关联数据
        var ora = openRoleAuthorityRepository.findListByRoleIdAndAuthId(openRoleIdList, authority.getId());
        if (CollectionUtils.isEmpty(ora)) {
            return BizResultBuilder.Create(BizCodeEnum.NOT_PERMISSION);
        }

        ApiAuthorityDTO apiAuthorityDTO = new ApiAuthorityDTO();
        apiAuthorityDTO.setApiName(apiName);
        apiAuthorityDTO.setPrivateKey(appKey.getPrivateKey());
        apiAuthorityDTO.setPublicKey(appKey.getPublicKey());
        apiAuthorityDTO.setProjectId(appKey.getProjectId());
        apiAuthorityDTO.setMallId(app.getMallId());
        apiAuthorityDTO.setMallGroupId(app.getMallGroupId());
        apiAuthorityDTO.setMallIdList(app.getMallIdList());
        apiAuthorityDTO.setOrgType(app.getOrgType());
        apiAuthorityDTO.setDevLogo(app.getLogo());
        apiAuthorityDTO.setAppId(app.getId());
        apiAuthorityDTO.setAppName(app.getName());
        apiAuthorityDTO.setDevID(developer.getId());
        apiAuthorityDTO.setDevName(developer.getName());
        apiAuthorityDTO.setIsCheckSensitiveInfo(developer.getIsCheckSensitiveInfo());
        apiAuthorityDTO.setDisableOutputEmail(developer.getDisableOutputEmail());
        apiAuthorityDTO.setDisableOutputAddress(developer.getDisableOutputAddress());
        apiAuthorityDTO.setDisableOutputMobile(developer.getDisableOutputMobile());
        apiAuthorityDTO.setDisableOutputQQ(developer.getDisableOutputQQ());
        apiAuthorityDTO.setDisableOutputPlateNumber(developer.getDisableOutputPlateNumber());
        apiAuthorityDTO.setDisableOutputWXID(developer.getDisableOutputWXID());
        return BizResultBuilder.Success(apiAuthorityDTO);
    }

    /**
     * 检查接口权限
     *
     * @Request request
     */
    public BizResult<ApiAuthorityDTO> checkApiAuthority(CheckAPIAuthorityRequest request) {

        return this.checkApiAuthority(request.getApiName(), request.getAppId(), request.getPublicKey());
    }

    /**
     * 接口认证鉴权
     *
     * @Request request
     */
    public BizResult<ApiAuthorityDTO> checkOpenAuth(CheckOpenAuthRequest request) {

        if (!StringUtils.hasLength(request.getApiName()) || !StringUtils.hasLength(request.getPublicKey())
                || !StringUtils.hasLength(request.getAppId()) || !StringUtils.hasLength(request.getTimeStamp())
                || !StringUtils.hasLength(request.getSign())) {
            return BizResultBuilder.Create(BizCodeEnum.PARAMS_ERROR);
        }

        // 获取去除版本号的接口名称
        var apiName = request.getApiName().toLowerCase().replaceFirst("/v\\d{1}", "");
        apiName = apiName.endsWith("/") ? apiName : apiName + "/";
        // 接口权限验证，并返回对应的的应用信息
        var checkResult = this.checkApiAuthority(apiName, request.getAppId(), request.getPublicKey());
        if (checkResult.getBizCode() != 1) {
            return checkResult;
        }

        // 检验传入的商场ID
        var mallCheckResult = checkMallId(checkResult.data, request.getMallId());
        if (mallCheckResult.getBizCode() != 1) {
            return mallCheckResult;
        }

        // 签名认证
        String encryptString = "{publicKey:" + request.getPublicKey() + ",timeStamp:" + request.getTimeStamp()
                + ",data:" + request.getJsonData() + ",privateKey:" + checkResult.data.getPrivateKey() + "}";

        // md5加密
        try {
            var sign = MD5Util.getMD5(encryptString);
            if (!request.getSign().equals(sign)) {
                return BizResultBuilder.Create(BizCodeEnum.SIGN_ERROR);
            }
        } catch (Exception e) {
            logger.error("getMD5 exception", e);
            return BizResultBuilder.Create(BizCodeEnum.SIGN_ERROR);
        }

        return checkResult;

    }

    /**
     * 检验商场权限
     *
     * @param apiAuthorityDTO
     * @param mallId
     */
    private BizResult checkMallId(ApiAuthorityDTO apiAuthorityDTO, String mallId) {

        var defaultMallId = 0;
        var result = BizResultBuilder.Success();

        if (apiAuthorityDTO.getOrgType() == 2) {
            // 商场应用直接过
            return result;
        }

        if (!StringUtils.hasLength(mallId)) {
            // 商场ID未传，直接过，值赋予0
            apiAuthorityDTO.setMallId(defaultMallId);
            return result;
        }

        long mallIdValue = 0;
        try {
            mallIdValue = Long.parseLong(mallId);
        } catch (NumberFormatException e) {
            return BizResultBuilder.Fail("请传入正确格式的项目ID");
        }

        long mallGroupId = 0;
        GetMallInfoRequest request = new GetMallInfoRequest();
        request.setMallId(mallIdValue);
        var mallResult = mallServiceClient.getMallInfo(request);
        if (mallResult.code != 1 && mallResult.data.bizCode != 1) {
            return BizResultBuilder.Fail("项目信息不存在");
        }

        mallGroupId = mallResult.data.data.getGroupID();

        if (!CollectionUtils.isEmpty(apiAuthorityDTO.getMallIdList())) {
            if (!apiAuthorityDTO.getMallIdList().contains(mallIdValue)) {
                return BizResultBuilder.Fail("无权操作该项目");
            }
        } else {
            if (apiAuthorityDTO.getOrgType() == 1 && mallGroupId != apiAuthorityDTO.getMallGroupId()) {
                return BizResultBuilder.Fail("无权操作该项目");
            }
        }

        apiAuthorityDTO.setMallId(mallIdValue);
        return result;
    }

}
