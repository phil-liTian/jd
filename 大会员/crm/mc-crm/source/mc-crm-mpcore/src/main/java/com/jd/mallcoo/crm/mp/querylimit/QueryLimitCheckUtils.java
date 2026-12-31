package com.jd.mallcoo.crm.mp.querylimit;

import com.jd.mallcoo.crm.mp.desensitize.DesensitizeSetting;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.DataPermissionDTO;

import javax.annotation.Nullable;
import javax.validation.constraints.NotNull;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;

/**
 * @author yuanchengman
 * @date 2021-02-18
 */
public class QueryLimitCheckUtils {
    public static boolean isQueryLimit(@Nullable DesensitizeSetting info, @NotNull QueryTimeLimitTypeEnum type) {
        if (info != null) {
            return info.getBizCodes().stream().anyMatch(t -> t.equals(type.getCode()));
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null) {
            DataPermissionDTO dataPermission = currentUser.getDataPermission();
            if (dataPermission != null) {
                return dataPermission.isDataControl()
                        && dataPermission.getDataControlList().stream().anyMatch(t -> t.equals(type.getCode()));
            }
        }
        return false;
    }

    public static boolean isExportLimit(@Nullable DesensitizeSetting info, @NotNull QueryTimeLimitTypeEnum type) {
        if (info != null) {
            return info.getBizCodes().stream().anyMatch(t -> t.equals(type.getCode()));
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null) {
            DataPermissionDTO dataPermission = currentUser.getDataPermission();
            if (dataPermission != null) {
                return dataPermission.isDataControl()
                        && dataPermission.getDataControlList().stream().anyMatch(t -> t.equals(type.getCode())
                        && dataPermission.isControlExport());
            }
        }
        return false;
    }


    public static Integer getMonth(@Nullable DesensitizeSetting info, QueryTimeLimitCategoryEnum categoryEnum) {
        if (info != null) {
            return info.getMonth();
        }

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null) {
            DataPermissionDTO dataPermission = currentUser.getDataPermission();
            if (dataPermission != null && dataPermission.isDataControl()
                    && (dataPermission.isControlQuery() && categoryEnum.equals(QueryTimeLimitCategoryEnum.QUERY)
                    || dataPermission.isControlExport() && categoryEnum.equals(QueryTimeLimitCategoryEnum.EXPORT))
            ) {
                return dataPermission.getDataControlByMonth();
            }
        }

        return null;
    }

    public static LocalDateTime getQueryTime(@Nullable DesensitizeSetting info, @NotNull QueryTimeLimitCategoryEnum categoryEnum, int index) {
        Integer month = QueryLimitCheckUtils.getMonth(info, categoryEnum);
        if (month == null) {
            return null;
        }

        if (index == 1) {
            return LocalDateTime.now();
        }

        return LocalDateTime.of(LocalDate.now().withDayOfMonth(1), LocalTime.MIN).minusMonths(month - 1);
    }
}
