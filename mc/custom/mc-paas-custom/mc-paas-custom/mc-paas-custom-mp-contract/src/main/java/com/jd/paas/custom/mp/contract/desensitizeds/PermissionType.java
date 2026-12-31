package com.jd.paas.custom.mp.contract.desensitizeds;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

public enum PermissionType {
    None(0, "无"),
    Name(1, "姓名"),
    Mobile(2, "手机号"),
    IDCard(3, "身份证"),
    Address(4, "地址"),
    Email(5, "邮箱"),
    CarNO(6, "车牌号"),
    NickName(7, "昵称");
    private final int code;

    PermissionType(int code, String desc) {
        this.code = code;
    }

    public String replace(String val, int sourceType, CMSUserDTO cmsUser) {
        boolean needDesensitized = false;
        if (sourceType == 1 && cmsUser.getDataPermission().isSensitiveFieldQuery()) {
            needDesensitized = true;
        }
        if (sourceType == 2 && cmsUser.getDataPermission().isSensitiveFieldExport()) {
            needDesensitized = true;
        }
        if (sourceType == 3 && (cmsUser.getDataPermission().isSensitiveFieldExport() || cmsUser.getDataPermission().isSensitiveFieldQuery())) {
            needDesensitized = true;
        }

        boolean isSName = false;
        boolean isSIdCardNumber = false;
        boolean isSMobile = false;
        boolean isSHomeAddress = false;
        boolean isSEmail = false;
        boolean isSCarNumber = false;
        boolean isNickName = false;
        if (cmsUser.getId() > 0
                && cmsUser.getDataPermission() != null
                && cmsUser.getDataPermission().isSensitiveFieldControl()
                && needDesensitized
                && cmsUser.getDataPermission().getSensitiveFieldList() != null && cmsUser.getDataPermission().getSensitiveFieldNameList().size() > 0) {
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
        var value = val;

        switch (code) {
            case 0:
                return value;
            case 1:
                if (isSName) {
                    value = ReplaceWithSpecialChars(val, 1, 0, '*', true);
                }
                break;
            case 2:
                if (isSMobile) {
                    value = ReplaceWithSpecialChars(val, 3, 4, '*', true);
                }
                break;
            case 3:
                if (isSIdCardNumber) {
                    value = ReplaceWithSpecialChars(val, 3, 4, '*', true);
                }
                break;
            case 4:
                if (isSHomeAddress) {
                    value = ReplaceWithSpecialChars(val, 3, 0, '*', true);
                }
                break;
            case 5:
                if (isSEmail) {
                    value = ReplaceWithSpecialChars(val, 3, val.length(), '*', true);
                }
                break;
            case 6:
                if (isSCarNumber) {
                    value = ReplaceWithSpecialChars(val, 3, 1, '*', true);
                }
                break;
            case 7:
                if (isNickName) {
                    value = ReplaceWithSpecialChars(val, 1, 0, '*', true);
                }
                break;
        }
        return value;
    }

    /// <summary>
    /// 字符串指定位置替换成*
    /// </summary>
    /// <param name="value"></param>
    /// <param name="startLen"></param>
    /// <param name="endLen"></param>
    /// <param name="specialChar"></param>
    /// <returns></returns>
    public String ReplaceWithSpecialChars(String value, int startLen, int endLen, char specialChar, Boolean isReplace) {
        try {
            if (StrUtil.isEmpty(value) || !isReplace) {
                return value;
            }
            int lenth = value.length() - startLen - endLen;
            if (lenth <= 0) {
                return value;
            }
            String replaceStr = value.substring(startLen, startLen + lenth);
            String specialStr = "";
            for (int i = 0; i < replaceStr.length(); i++) {
                specialStr += specialChar;
            }
            value = value.substring(0, startLen) + specialStr + value.substring(startLen + lenth, endLen + startLen + lenth);
        } catch (Exception exception) {
            throw exception;
        }
        return value;
    }
}

