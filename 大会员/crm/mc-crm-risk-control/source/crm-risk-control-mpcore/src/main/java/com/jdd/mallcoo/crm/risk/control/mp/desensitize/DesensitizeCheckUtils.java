package com.jdd.mallcoo.crm.risk.control.mp.desensitize;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.DataPermissionDTO;
import com.jdd.mallcoo.crm.risk.control.enums.SensitiveTypeEnum;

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
    public static boolean isDesensitized(SensitiveTypeEnum type) {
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
}
