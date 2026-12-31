package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.OpenByMallCardTypeIDRequest;
import com.jd.mallcoo.open.api.web.client.user.request.OpenByMobileRequest;
import com.jd.mallcoo.open.api.web.client.user.response.OpenByMallCardTypeIDResponse;
import com.jd.mallcoo.open.api.web.client.user.response.OpenByMobileResponse;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.model.user.param.OpenByMobileParam;
import com.jd.mallcoo.open.api.web.model.user.v2.param.OpenByMallCardTypeIDParam;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;

import javax.servlet.http.HttpServletRequest;
import java.util.Date;
import java.util.UUID;

/**
 * 开放用户服务实现类
 */
@Slf4j
@Service("userOpenService")
public class UserOpenService {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private OAuthServiceV2 oauthService;

    /**
     * 获取BasicInfo
     */
    private BasicInfo getBasicInfo() {
        try {
            var basicInfoStr = (String) com.jd.mallcoo.trace.utility.MyThreadLocalHelper.get("BasicInfo");
            if (basicInfoStr == null || basicInfoStr.isEmpty()) {
                return null;
            }
            return com.jd.mallcoo.framework.utils.JsonUtil.parseObject(basicInfoStr, BasicInfo.class);
        } catch (Exception e) {
            log.error("获取BasicInfo失败", e);
            return null;
        }
    }

    /**
     * 通过手机号开通会员卡
     */
    
    public APIResponse<OpenUserModel> openByMobile(OpenByMobileParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
        }

        if (param.getMobile() == null || param.getMobile().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "手机号不能为空");
        }

        OpenByMobileRequest request = new OpenByMobileRequest();
        request.setMallID(basicInfo.getMallID());
        request.setMobile(param.getMobile());
        request.setWxOpenID(param.getWxOpenID());
        request.setUserInfo(param.getUserInfo());
        request.setDataSource(param.getDataSource());

        OpenByMobileResponse response = userApiClient.openByMobile(request);

        if (response == null || response.getUserID() == null || response.getUserID() <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR, "开卡失败，未获取到用户信息");
        }

        Long userID = response.getUserID();
        Long projectID = basicInfo.getProjectID();
        Long devID = basicInfo.getDevID();

        OpenUserModel openUserModel = getOpenUser(userID, projectID, devID);
        if (openUserModel == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "创建OpenUser失败");
        }

        return ResponseBuilder.create(ClientCode.SUCCESS, openUserModel);
    }

    /**
     * 通过手机号和会员卡类型开通会员卡
     */
    
    public APIResponse<OpenUserModel> openByMallCardTypeID(OpenByMallCardTypeIDParam param) {
        BasicInfo basicInfo = getBasicInfo();
        if (basicInfo == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
        }

        if (param.getMobile() == null || param.getMobile().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "手机号不能为空");
        }

        OpenByMallCardTypeIDRequest request = new OpenByMallCardTypeIDRequest();
        request.setMallId(basicInfo.getMallID());
        request.setMobile(param.getMobile());
        request.setOpenId(param.getWxOpenID());
        request.setMemberCardConfigId(param.getMallCardTypeID());
        request.setUserInfo(param.getUserInfo());
        request.setDataSource(param.getDataSource());
        request.setBusinessSourceId(1);
        request.setBusinessSourceData(basicInfo.getAppID());
        request.setAppId(basicInfo.getAppID());

        Long response = userApiClient.openByMallCardTypeID(request);

        if (response == null || response <= 0) {
            return ResponseBuilder.create(ClientCode.ERROR, "开卡失败，未获取到用户信息");
        }

        Long userID = response;
        Long projectID = basicInfo.getProjectID();
        Long devID = basicInfo.getDevID();

        OpenUserModel openUserModel = getOpenUser(userID, projectID, devID);
        if (openUserModel == null) {
            return ResponseBuilder.create(ClientCode.ERROR, "创建OpenUser失败");
        }

        return ResponseBuilder.create(ClientCode.SUCCESS, openUserModel);
    }

    /**
     * 获取或创建OpenUser
     */
    private OpenUserModel getOpenUser(Long userID, Long projectID, Long devID) {
        if (userID == null || userID <= 0) {
            return null;
        }

        try {
            OpenUserModel existingUser = oauthService.getOpenUser(userID, projectID, devID).join();
            if (existingUser != null) {
                return existingUser;
            }

            OpenUserModel newUser = new OpenUserModel();
            newUser.setOpenUserID(generateOpenUserID());
            newUser.setUserID(userID);
            newUser.setProjectID(projectID);
            newUser.setDeveloperInfoID(devID);
            newUser.setType(1);
            newUser.setCreateTime(new Date());

            log.warn("OpenUserServiceImpl.getOpenUser - TODO: Save new OpenUser to database");

            return newUser;
        } catch (Exception ex) {
            log.error("获取OpenUser异常", ex);
            return null;
        }
    }

    /**
     * 生成OpenUserID (16位)
     */
    private String generateOpenUserID() {
        return UUID.randomUUID().toString().replace("-", "").substring(0, 16);
    }
}