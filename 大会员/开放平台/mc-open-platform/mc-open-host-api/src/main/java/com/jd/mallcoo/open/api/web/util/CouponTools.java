package com.jd.mallcoo.open.api.web.util;

import com.jd.mallcoo.open.api.web.enums.ClientCode;

/**
 * 卡券工具类
 */
public class CouponTools {

    /**
     * 转换卡券API返回码
     * 将卡券服务的返回码转换为开放平台的返回码
     */
    public static int convertApiCode(int apiCode) {
        // 卡券服务成功码为1
        if (apiCode == 1) {
            return ClientCode.SUCCESS.getCode();
        }
        // 其他情况直接返回原始码
        return apiCode;
    }

    /**
     * 校验券码格式
     */
    public static boolean isValidVCode(String vCode) {
        return vCode != null && !vCode.trim().isEmpty();
    }
}
