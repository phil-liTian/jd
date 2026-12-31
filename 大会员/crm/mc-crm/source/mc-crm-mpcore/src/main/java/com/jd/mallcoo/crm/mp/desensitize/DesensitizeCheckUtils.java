package com.jd.mallcoo.crm.mp.desensitize;

import cn.hutool.core.collection.CollUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.DataPermissionDTO;

import javax.annotation.Nullable;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-01-29
 */
public class DesensitizeCheckUtils {
    /**
     * 是否需要脱敏
     *
     * @return
     */
    public static boolean isDesensitized(@Nullable DesensitizeSetting info, @NotNull SensitiveTypeEnum type) {
        if (info != null && !CollUtil.isEmpty(info.getFiledNames())) {
            return info.getFiledNames().stream().anyMatch(t -> t.equals(type.getDesc()));
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null) {
            DataPermissionDTO dataPermission = currentUser.getDataPermission();
            if (dataPermission != null) {
                return dataPermission.isSensitiveFieldControl()
                        && dataPermission.isSensitiveFieldQuery()
                        && dataPermission.getSensitiveFieldNameList().stream().anyMatch(t -> t.equals(type.getDesc()));
            }
        }
        return false;
    }

    public static String getDataControl() {
        DesensitizeSetting info = new DesensitizeSetting();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null) {
            DataPermissionDTO dataPermission = currentUser.getDataPermission();
            if (dataPermission != null) {
                if (dataPermission.isDataControl()) {
                    info.setBizCodes(dataPermission.getDataControlList());
                    info.setMonth(dataPermission.getDataControlByMonth());
                }

                if (dataPermission.isSensitiveFieldControl() && dataPermission.isSensitiveFieldExport()) {
                    info.setFiledNames(dataPermission.getSensitiveFieldNameList());
                }
            }
        }

        return JSON.toJSONString(info);
    }
}
