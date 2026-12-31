package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;

@Service
public class ServiceBase {
    public ServiceBase() {
        logger = LoggerFactory.getLogger(this.getClass());
    }
    protected final Logger logger;

    protected CMSUserDTO getCurrUser(){
        return AuthContextUtil.getCurrentUser();
    }

    //region 隐私字段
    protected boolean isDataPermissionSensitiveFieldForMobile(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains("Mobile");
                }
            }
        }
        return false;
    }
    protected boolean isDataPermissionSensitiveFieldForName(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains("Name");
                }
            }
        }
        return false;
    }
    protected boolean isDataPermissionSensitiveFieldForStr(String fieldName){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains(fieldName);
                }
            }
        }
        return false;
    }
    /**
     * SensitiveFieldNameList
     *     [Name, Mobile, IdCardNumber, HomeAddress, CarNumber, Email, NickName, CouponCode, MembershipNumber, UserID]
     */
    protected boolean isDataPermissionSensitiveFieldQuery(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.isSensitiveFieldQuery();
                }
            }
        }
        return false;
    }

    protected boolean isDataPermissionSensitiveFieldExport(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.isSensitiveFieldExport();
                }
            }
        }
        return false;
    }

    public static String replaceWithSpecialChars(String value) {
        return replaceWithSpecialChars(value, 3, 3, '*', true);
    }

    public static String replaceWithSpecialChars(String value, int showLen) {
        return replaceWithSpecialChars(value, showLen, showLen, '*', true);
    }

    public static String replaceWithSpecialChars(String value, int startLen, int endLen, char specialChar, boolean isReplace) {
        try {
            if (value == null || value.trim().isEmpty() || !isReplace) {
                return value;
            }
            int length = value.length() - startLen - endLen;
            if (length <= 0) {
                return value;
            }
            String replaceStr = value.substring(startLen, startLen + length);
            String specialStr = new String(new char[replaceStr.length()]).replace('\0', specialChar);
            value = value.substring(0, startLen) + specialStr + value.substring(startLen + length, startLen + length + endLen);
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
        return value;
    }
    //endregion
}
