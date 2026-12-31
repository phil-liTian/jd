package com.jd.mallcoo.mp.user.auth.client.proxy;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.contract.*;
import com.jd.mallcoo.mp.user.contract.client.AuthApi;
import com.jd.mallcoo.mp.user.contract.crm2.*;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PlatformDTO;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.PermissionSimpleDTO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.Duration;
import java.time.LocalDateTime;
import java.util.*;

/**
 * @author zzc
 */
@Component
public class AuthApiClientProxy {

    private static final Logger logger = LoggerFactory.getLogger(AuthApiClientProxy.class);
    @Value("${site.id:0}")
    private Long siteId;

    @Value("${callCrm3:true}")
    private boolean callCrm3;

    @Resource
    private AuthApi authApi;

    public CMSUserDTO getUser(String token) {
        try {
            if (callCrm3) {
                GetCMSUserResponse response = authApi.getUser(token);
                return Optional.ofNullable(response).orElse(new GetCMSUserResponse()).data;
            } else {
                GetCMSUserResponseType response = authApi.getUser4Crm2(token);
                return Optional.ofNullable(response).orElse(new GetCMSUserResponseType()).data;
            }
        } catch (Exception ex) {
            logger.error("getCMSUserErr", ex);
            return null;
        }
    }

    public boolean validatePassword(CMSUserDTO user) {
        long days = -180;
        if (user.getModifyPasswordTime() != null) {
            days = Duration.between(LocalDateTime.now(), user.getModifyPasswordTime()).toDays();
        }
        ValidatePasswordRequest request = new ValidatePasswordRequest();
        request.UpdateDays = days;
        int identityType = user.getUserType();
        request.AuthOrgType = identityType;
        if (identityType == CMSUserType.ShopUser.getCode() || identityType == CMSUserType.MallUser.getCode()) {
            if (!CollectionUtils.isEmpty(user.getMallIdList())) {
                request.MallID = user.getMallIdList().get(0);
            }
            if (identityType == CMSUserType.ShopUser.getCode()) {
                request.AuthOrgType = 3;
            } else {
                request.AuthOrgType = 2;
            }
        } else if (identityType == CMSUserType.MallGroupUser.getCode()) {
            request.AuthOrgType = 1;
            if (!CollectionUtils.isEmpty(user.getGroupIdList())) {
                request.GroupID = user.getGroupIdList().get(0);
            }
        } else {
            return true;
        }
        try {
            if (callCrm3) {
                ValidatePasswordResponse response = authApi.validatePassword(request);
                return Optional.ofNullable(response).orElse(new ValidatePasswordResponse()).code.equals(1);
            } else {
                ValidatePasswordResponseType response = authApi.validatePassword4Crm2(request);
                return Optional.ofNullable(response).orElse(new ValidatePasswordResponseType()).code.equals(1);
            }
        } catch (Exception ex) {
            logger.error("validatePasswordErr", ex);
            return false;
        }

    }

    public PlatformDTO getPlatformInfo(long shopId, long mallId, long groupId) {
        Map<String, Long> map = new HashMap<>();
        map.put("shopId", shopId);
        map.put("mallId", mallId);
        map.put("mgroupId", groupId);
        PlatformDTO platform = null;
        try {
            if (callCrm3) {
                GetPlatformInfoResponse response = authApi.getPlatformInfo(map);
                platform = Optional.ofNullable(response).orElse(new GetPlatformInfoResponse()).data;
            } else {
                GetPlatformInfoResponseType response = authApi.getPlatformInfo4Crm2(map);
                platform = Optional.ofNullable(response).orElse(new GetPlatformInfoResponseType()).data;
            }
        } catch (Exception ex) {
            logger.error("getPlatformInfoErr", ex);
        }
        return platform;
    }

    public boolean hasPermission(Long userId, String permissionName) {
        Map<String, Object> map = new HashMap<>(8);
        map.put("userId", userId);
        map.put("permissionName", permissionName);
        map.put("siteId", siteId);
        try {
            if (callCrm3) {
                GetPermissionResponse response = authApi.hasPermission(map);
                response = Optional.ofNullable(response).filter(p -> p != null).orElse(new GetPermissionResponse());
                return response.code.equals(1);
            } else {
                GetPermissionResponseType response = authApi.hasPermission4Crm2(map);
                response = Optional.ofNullable(response).filter(p -> p != null).orElse(new GetPermissionResponseType());
                return response.code.equals(1);
            }
        } catch (Exception ex) {
            logger.error("hasPermissionErr", ex);
            return false;
        }
    }

    public List<PermissionSimpleDTO> getPermissionByToken(String userToken) {
        GetPermissionByTokenRequestType request = new GetPermissionByTokenRequestType();
        request.UserToken = userToken;
        try {
            GetPermissionByTokenResponseType response = authApi.getPermissionByToken(userToken,request);
            response = Optional.ofNullable(response).filter(p -> p != null).orElse(new GetPermissionByTokenResponseType());
            return response.data;
        } catch (Exception ex) {
            logger.error("getPermissionByTokenRequestErr", ex);
            return new ArrayList<>();
        }
    }

    public boolean isDataControl(long userId, int businessId) {
        try {
            Map<String, Object> map = new HashMap<>();
            map.put("userId", userId);
            map.put("businessId", businessId);
            return  authApi.isDataControl(map);
        }catch (Exception ex){
            logger.error("isDataControl", ex);
            return false;
        }
    }
}
