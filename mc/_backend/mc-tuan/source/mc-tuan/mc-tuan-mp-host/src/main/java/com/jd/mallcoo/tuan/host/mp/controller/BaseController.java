package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.enums.CMSUserType;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.tuan.mp.contract.model.DesensitizationModel;

public class BaseController {

    public boolean isCanOperate(long mallID) {
        try {
            if (AuthContextUtil.getCurrentUser().getUserType() != CMSUserType.InnerUser.getCode()) {
                return AuthContextUtil.getCurrentUser().getMallIdList().contains(mallID);
            }
            return true;
        } catch (Exception e) {
            return false;
        }
    }

    public DesensitizationModel isHasOperatePermission(boolean isExport) {
        boolean isSName = false;
        boolean isSIdCardNumber = false;
        boolean isSMobile = false;
        boolean isSHomeAddress = false;
        boolean isSEmail = false;
        boolean isSCarNumber = false;
        boolean isNickName = false;

        CMSUserDTO cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0
                && cmsUser.getDataPermission() != null
                && cmsUser.getDataPermission().isSensitiveFieldControl()
                && cmsUser.getDataPermission().getSensitiveFieldNameList() != null && !cmsUser.getDataPermission().getSensitiveFieldNameList().isEmpty()) {
            boolean isDeclare = false;
            if (isExport) {
                if (cmsUser.getDataPermission().isSensitiveFieldExport()) {
                    isDeclare = true;
                }
            } else {
                if (cmsUser.getDataPermission().isSensitiveFieldQuery()) {
                    isDeclare = true;
                }
            }
            if (isDeclare) {
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Name")) {
                    isSName = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("IdCardNumber")) {
                    isSIdCardNumber = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Mobile")) {
                    isSMobile = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("HomeAddress")) {
                    isSHomeAddress = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("Email")) {
                    isSEmail = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("CarNumber")) {
                    isSCarNumber = true;
                }
                if (cmsUser.getDataPermission().getSensitiveFieldNameList().contains("NickName")) {
                    isNickName = true;
                }
            }
        }
        return new DesensitizationModel(
                isSName,
                isSIdCardNumber,
                isSMobile,
                isSHomeAddress,
                isSEmail,
                isSCarNumber,
                isNickName
        );
    }
}
