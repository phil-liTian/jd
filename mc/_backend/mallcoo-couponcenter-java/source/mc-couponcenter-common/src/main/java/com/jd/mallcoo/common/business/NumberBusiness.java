package com.jd.mallcoo.common.business;

import com.jd.mallcoo.enums.basic.PlatformType;

import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Arrays;
import java.util.List;
import java.util.UUID;

/**
 * 编号 通用处理类
 */
public class NumberBusiness {

    /**
     * 券中心的券模板码前缀
     */
    private static final String RULE_NO_PREFIX = "CC";

    /**
     * 券中心的券码前缀
     */
    private static final String COUPON_VCODE_PREFIX = "91";

    /**
     * 发券接口中，每张券的订单号前缀
     */
    private static final String SEND_COUPON_SINGLE_ORDER_PREFIX = "MC";

    /**
     * 不对券模板编号做特殊处理的券平台集合
     */
    private static final List<Integer> RuleNo_NoSplicing_PTList = Arrays.asList(PlatformType.Mallcoo.getCode(), PlatformType.Weixin.getCode());

    /**
     * 获取券模块类型对应的字符串值（两位）
     *
     * @param platformType 券模块枚举
     * @return 对应的字符串值
     */
    private static String getPlatformTypeStr(PlatformType platformType) {
        return String.format("%02d", platformType.getCode());
    }

    /**
     * 根据券模块自己的券模板编号，获取其对应的卡券中心新的券模板编号
     *
     * @param platformRuleNo 券模块的券模板编号
     * @param platformType   券模块类型
     * @return 卡券中心新的券模板编号
     */
    public static String getCenterRuleNo(String platformRuleNo, PlatformType platformType) {
        return platformRuleNo;

        // if (platformRuleNo == null || platformRuleNo.trim().isEmpty()) {
        //     return platformRuleNo;
        // }
        // if (RuleNo_NoSplicing_PTList.contains(platformType)) {
        //     return platformRuleNo;
        // }

        // return RULE_NO_PREFIX + getPlatformTypeStr(platformType) + platformRuleNo;
    }

    /**
     * 根据券中心的模板编号，获取各券模块自己的模板编号
     *
     * @param centerRuleNo 券中心模板编号
     * @param platformType 券模块类型
     * @return 券模块自己的模板编号
     */
    public static String getPlatformRuleNo(String centerRuleNo, PlatformType platformType) {
        if (centerRuleNo == null || centerRuleNo.trim().isEmpty()) {
            return centerRuleNo;
        }

        String ccRuleNo_Prefix = RULE_NO_PREFIX + getPlatformTypeStr(platformType);
        if (centerRuleNo.startsWith(ccRuleNo_Prefix)) {
            centerRuleNo = centerRuleNo.substring(ccRuleNo_Prefix.length());
        }

        return centerRuleNo;
    }

    /**
     * 券中心的券码
     *
     * @param platformVcode 券模块券码
     * @param platformType  券模块类别
     * @return 券中心的券码
     */
    public static String getCenterVCode(String platformVcode, PlatformType platformType) {
        if (platformVcode == null || platformVcode.trim().isEmpty()) {
            return platformVcode;
        }

        return COUPON_VCODE_PREFIX + getPlatformTypeStr(platformType) + platformVcode;
    }

    /**
     * 券中心 - 发券接口 - 单张券订单号（二级订单号）
     *
     * @param mallID  商场ID
     * @param userID  用户ID
     * @param traceID 追踪ID
     * @return 单张券订单号
     */
    public static String getSendCouponOrderNo(long mallID, long userID, String traceID) {
        String rawKey = String.format("%d_%d_%s", mallID, userID, traceID);
        return getMD5_16D(rawKey);
    }

    /**
     * 生成16位大写MD5字符串
     *
     * @param value 需要转换的原始字符串
     * @return 16位大写MD5字符串
     */
    public static String getMD5_16D(String value) {
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] hash = md.digest(value.getBytes(java.nio.charset.StandardCharsets.UTF_8));

            // 取16位：从第8字节开始截取8字节（对应C#的offset 4取8字节）
            byte[] truncated = Arrays.copyOfRange(hash, 8, 16);

            // 转换为大写十六进制字符串
            String hex = bytesToHex(truncated);
            return hex.toUpperCase();
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("MD5 algorithm not found", e);
        }
    }

    private static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder();
        for (byte b : bytes) {
            sb.append(String.format("%02x", b));
        }
        return sb.toString();
    }
}
