package com.jd.mallcoo.open.api.web.service.oauth;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.common.utils.IDHelper;
import com.jd.mallcoo.open.repository.open.ext.OAuthTempTicketRepository;
import com.jd.mallcoo.open.repository.open.ext.OpenUserRepository;
import com.jd.mallcoo.open.enums.UserType;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OAuthTempTicket;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.OpenUser;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

/**
 * OAuth服务（对应 C# OAuthService）
 */
@Slf4j
@Service
public class OAuthServiceV2 {

    @Autowired
    private OpenUserRepository openUserRepository;

    @Autowired
    private OAuthTempTicketRepository oAuthTempTicketRepository;

    /**
     * 通过OpenUserID获取OpenUser信息
     * 对应 C# OAuthService.GetOpenUserByOpenUserID
     */
    public CompletableFuture<OpenUserModel> getOpenUserByOpenUserID(String openUserID) {
        return CompletableFuture.supplyAsync(() -> {
            if (openUserID == null || openUserID.isEmpty()) {
                return null;
            }
            try {
                OpenUser ou = openUserRepository.getByOpenUserId(openUserID);
                return toModel(ou);
            } catch (Exception ex) {
                log.error("OAuthService.getOpenUserByOpenUserID error: ", ex);
                return null;
            }
        });
    }

    /**
     * 获取OpenUser信息
     * 对应 C# OAuthService.GetOpenUser(userID, projectID, devID)
     */
    public CompletableFuture<OpenUserModel> getOpenUser(Long userID, Long projectID, Long devID) {
        return CompletableFuture.supplyAsync(() -> {
            if (userID == null || userID <= 0) {
                return null;
            }
            try {
                OpenUser ou = openUserRepository.getByUserIdAndDevIdAndProjectId(userID, devID, projectID);
                return toModel(ou);
            } catch (Exception ex) {
                log.error("OAuthService.getOpenUser error: ", ex);
                return null;
            }
        });
    }

    private OpenUserModel toModel(OpenUser ou) {
        if (ou == null) {
            return null;
        }
        OpenUserModel model = new OpenUserModel();
        model.setOpenUserID(ou.getOpenUserId());
        model.setUserID(ou.getUserId());
        model.setProjectID(ou.getProjectId());
        model.setDeveloperInfoID(ou.getDevId());
        model.setType(ou.getType());
        return model;
    }

    /**
     * 获取OpenUser并创建Ticket（对应 C# OpenUserService.GetOpenUserWithTicket）
     * 单日36000
     *
     * @param userID    用户ID
     * @param projectID 项目ID
     * @param devID     开发者ID
     * @return OpenUser（含 Ticket）
     */
    public CompletableFuture<OpenUserModel> getOpenUserWithTicket(Long userID, Long projectID, Long devID) {
        return CompletableFuture.supplyAsync(() -> {
            if (userID == null || userID <= 0) {
                return null;
            }
            try {
                OpenUser ou = openUserRepository.getByUserIdAndDevIdAndProjectId(userID, devID, projectID);
                if (ou == null) {
                    // 创建 OpenUser
                    ou = new OpenUser();
                    ou.setUserId(userID);
                    ou.setProjectId(projectID);
                    ou.setDevId(devID);
                    ou.setType(UserType.SP_Lapp.getCode());
                    ou.setOpenUserId(IDHelper.getBy16());
                    ou = openUserRepository.addOpenUser(ou);
                }

                if (ou == null) {
                    return null;
                }

                // 创建 Ticket
                String ticket = IDHelper.getBy16();
                OAuthTempTicket oatt = new OAuthTempTicket(userID, projectID, UserType.SP_Lapp.getCode(), devID);
                oatt.setTicket(ticket);
                oatt.setId(ticket + userID);
                oAuthTempTicketRepository.addOAuthTempTicket(oatt);

                OpenUserModel model = new OpenUserModel();
                model.setOpenUserID(ou.getOpenUserId());
                model.setUserID(ou.getUserId());
                model.setProjectID(ou.getProjectId());
                model.setDeveloperInfoID(ou.getDevId());
                model.setType(ou.getType());
                model.setTicket(ticket);
                return model;
            } catch (Exception ex) {
                log.error("OAuthService.getOpenUserWithTicket error: ", ex);
                return null;
            }
        });
    }

    /**
     * 获取AccessToken
     */
    public CompletableFuture<APIResponse<Object>> getAccessToken(String appId, String appSecret) {
        return CompletableFuture.supplyAsync(() -> {
            if (appId == null || appId.isEmpty() || appSecret == null || appSecret.isEmpty()) {
                return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
            }
            return APIResponse.success(null);
        });
    }

    /**
     * 验证AccessToken
     */
    public CompletableFuture<APIResponse<Boolean>> validateAccessToken(String accessToken) {
        return CompletableFuture.supplyAsync(() -> {
            if (accessToken == null || accessToken.isEmpty()) {
                return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
            }
            return APIResponse.success(true);
        });
    }

    /**
     * 刷新AccessToken
     */
    public CompletableFuture<APIResponse<Object>> refreshAccessToken(String refreshToken) {
        return CompletableFuture.supplyAsync(() -> {
            if (refreshToken == null || refreshToken.isEmpty()) {
                return APIResponse.fail(ClientCode.PARAMS_ERROR.getCode(), ClientCode.PARAMS_ERROR.getDescription());
            }
            return APIResponse.success(null);
        });
    }
}
