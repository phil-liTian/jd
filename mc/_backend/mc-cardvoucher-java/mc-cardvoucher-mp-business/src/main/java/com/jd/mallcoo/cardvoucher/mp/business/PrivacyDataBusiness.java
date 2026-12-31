package com.jd.mallcoo.cardvoucher.mp.business;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

/**
 * 隐私数据处理逻辑
 */
public final class PrivacyDataBusiness {

    private PrivacyDataBusiness() {
        // 工具类，禁止实例化
    }

    // region 用户数据脱敏处理

    /**
     * 姓名脱敏处理
     *
     * @param cmsUser 后台登录用户
     * @param name    需要处理的姓名
     * @param type    权限检查类型
     * @return 脱敏后的姓名
     */
    public static String replaceName(CMSUserDTO cmsUser, String name, DataPermissionType type) {
        return replaceWithSpecialChars(name, 1, 0, '*', checkName(cmsUser, type));
    }

    /**
     * 身份证号脱敏处理
     *
     * @param cmsUser      后台登录用户
     * @param idCardNumber 需要处理的身份证号
     * @param type         权限检查类型
     * @return 脱敏后的身份证号
     */
    public static String replaceIdCardNumber(CMSUserDTO cmsUser, String idCardNumber, DataPermissionType type) {
        return replaceWithSpecialChars(idCardNumber, 3, 4, '*', checkIdCardNumber(cmsUser, type));
    }

    /**
     * 手机号脱敏处理 - 兼容老的按照权限点处理的脱敏方式
     *
     * @param cmsUser                后台登录用户
     * @param mobile                 需要处理的手机号
     * @param haveSensitiveDataExport 数据权限点
     * @param type                   权限检查类型
     * @return 脱敏后的手机号
     */
    public static String replaceMobile(CMSUserDTO cmsUser, String mobile, boolean haveSensitiveDataExport, DataPermissionType type) {
        // 新的数据隐私配置
        if (checkMobile(cmsUser, type)) {
            return replaceMobile(cmsUser, mobile, type);
        }

        // 老的按照权限点脱敏的方式
        return NumberBusiness.mobileCoverup(mobile, haveSensitiveDataExport);
    }

    /**
     * 手机号脱敏处理
     *
     * @param cmsUser 后台登录用户
     * @param mobile  需要处理的手机号
     * @param type    权限检查类型
     * @return 脱敏后的手机号
     */
    public static String replaceMobile(CMSUserDTO cmsUser, String mobile, DataPermissionType type) {
        return replaceWithSpecialChars(mobile, 3, 4, '*', checkMobile(cmsUser, type));
    }

    /**
     * 家庭住址脱敏处理
     *
     * @param cmsUser     后台登录用户
     * @param homeAddress 需要处理的家庭住址
     * @param type        权限检查类型
     * @return 脱敏后的家庭住址
     */
    public static String replaceHomeAddress(CMSUserDTO cmsUser, String homeAddress, DataPermissionType type) {
        return replaceWithSpecialChars(homeAddress, 3, 0, '*', checkHomeAddress(cmsUser, type));
    }

    /**
     * 电子邮件地址脱敏处理
     *
     * @param cmsUser 后台登录用户
     * @param email   需要处理的电子邮件地址
     * @param type    权限检查类型
     * @return 脱敏后的电子邮件地址
     */
    public static String replaceEmail(CMSUserDTO cmsUser, String email, DataPermissionType type) {
        return replaceWithSpecialChars(email, 3, 0, '*', checkEmail(cmsUser, type));
    }

    /**
     * 车牌号脱敏处理
     *
     * @param cmsUser   后台登录用户
     * @param carNumber 需要处理的车牌号
     * @param type      权限检查类型
     * @return 脱敏后的车牌号
     */
    public static String replaceCarNumber(CMSUserDTO cmsUser, String carNumber, DataPermissionType type) {
        return replaceWithSpecialChars(carNumber, 3, 1, '*', checkCarNumber(cmsUser, type));
    }

    /**
     * 昵称脱敏处理
     *
     * @param cmsUser  后台登录用户
     * @param nickName 需要处理的昵称
     * @param type     权限检查类型
     * @return 脱敏后的昵称
     */
    public static String replaceNickName(CMSUserDTO cmsUser, String nickName, DataPermissionType type) {
        return replaceWithSpecialChars(nickName, 1, 0, '*', checkNickName(cmsUser, type));
    }

    /**
     * 字符串指定位置替换成*
     *
     * @param value       原始值
     * @param startLen    前面保留长度
     * @param endLen      后面保留长度
     * @param specialChar 替换字符
     * @param isReplace   是否替换
     * @return 处理后的字符串
     */
    public static String replaceWithSpecialChars(String value, int startLen, int endLen, char specialChar, boolean isReplace) {
        if (value == null || value.trim().isEmpty() || !isReplace) {
            return value;
        }
        int length = value.length() - startLen - endLen;
        if (length <= 0) {
            return value;
        }
        String replaceStr = value.substring(startLen, startLen + length);
        StringBuilder specialStr = new StringBuilder();
        for (int i = 0; i < replaceStr.length(); i++) {
            specialStr.append(specialChar);
        }
        value = value.substring(0, startLen) + specialStr + value.substring(startLen + length);
        return value;
    }

    // endregion

    // region 用户数据隐私权限检查

    /**
     * 检查姓名是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkName(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "Name");
    }

    /**
     * 检查身份证号是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkIdCardNumber(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "IdCardNumber");
    }

    /**
     * 检查手机号是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkMobile(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "Mobile");
    }

    /**
     * 检查家庭住址是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkHomeAddress(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "HomeAddress");
    }

    /**
     * 检查电子邮件地址是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkEmail(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "Email");
    }

    /**
     * 检查车牌号是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkCarNumber(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "CarNumber");
    }

    /**
     * 检查昵称是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkNickName(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "NickName");
    }

    /**
     * 检查券码是否需要脱敏
     *
     * @param cmsUser 后台用户
     * @param type    权限检查类型
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkCouponVCode(CMSUserDTO cmsUser, DataPermissionType type) {
        return checkField(cmsUser, type, "CouponCode");
    }

    /**
     * 检查指定字段是否需要脱敏
     *
     * @param cmsUser  后台用户
     * @param type     权限检查类型
     * @param fileName 要检查的字段名
     * @return true：需要脱敏，false：无需
     */
    public static boolean checkField(CMSUserDTO cmsUser, DataPermissionType type, String fileName) {
        if (!checkDataPermission(cmsUser, type)) {
            return false;
        }

        if (cmsUser.getDataPermission() != null 
                && cmsUser.getDataPermission().getSensitiveFieldNameList() != null
                && cmsUser.getDataPermission().getSensitiveFieldNameList().contains(fileName)) {
            return true;
        }
        return false;
    }

    /**
     * 数据脱敏权限基础检查
     *
     * @param cmsUser 后台用户实体信息
     * @param type    权限检查类型
     * @return 是否有权限
     */
    private static boolean checkDataPermission(CMSUserDTO cmsUser, DataPermissionType type) {
        if (type == DataPermissionType.QUERY) {
            return checkQueryDataPermission(cmsUser);
        } else if (type == DataPermissionType.EXPORT) {
            return checkExportDataPermission(cmsUser);
        }

        return false;
    }

    /**
     * 列表查看的脱敏权限基础检查
     *
     * @param cmsUser 后台用户
     * @return 是否需要脱敏
     */
    private static boolean checkQueryDataPermission(CMSUserDTO cmsUser) {
        if (cmsUser.getId() > 0
                && cmsUser.getDataPermission() != null
                && cmsUser.getDataPermission().isSensitiveFieldControl()
                && cmsUser.getDataPermission().isSensitiveFieldQuery()
                && cmsUser.getDataPermission().getSensitiveFieldNameList() != null 
                && !cmsUser.getDataPermission().getSensitiveFieldNameList().isEmpty()) {
            return true;
        }

        return false;
    }

    /**
     * 数据导出的脱敏权限基础检查
     *
     * @param cmsUser 后台用户
     * @return 是否需要脱敏
     */
    private static boolean checkExportDataPermission(CMSUserDTO cmsUser) {
        if (cmsUser.getId() > 0
                && cmsUser.getDataPermission() != null
                && cmsUser.getDataPermission().isSensitiveFieldControl()
                && cmsUser.getDataPermission().isSensitiveFieldExport()
                && cmsUser.getDataPermission().getSensitiveFieldNameList() != null
                && !cmsUser.getDataPermission().getSensitiveFieldNameList().isEmpty()) {
            return true;
        }

        return false;
    }

    // endregion
}
