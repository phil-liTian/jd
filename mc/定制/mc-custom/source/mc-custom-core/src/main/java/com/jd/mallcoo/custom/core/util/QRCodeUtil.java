package com.jd.mallcoo.custom.core.util;

import com.jd.mallcoo.custom.common.constants.UnlicensedConstants;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Base64;
import java.util.UUID;

/**
 * 二维码工具类
 *
 * @author mallcoo
 */
public class QRCodeUtil {

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS");
    private static final String SIGN_SALT = "unlicensed_parking_2026";

    /**
     * 生成二维码ID
     * 
     * @return 二维码ID
     */
    public static String generateQRCodeId() {
        return UUID.randomUUID().toString().replace("-", "");
    }

    /**
     * 生成二维码签名
     * 
     * @param qrCodeId 二维码ID
     * @param parkingLotId 停车场ID
     * @param timestamp 时间戳
     * @return 签名
     */
    public static String generateSignature(String qrCodeId, String parkingLotId, long timestamp) {
        String data = qrCodeId + "_" + parkingLotId + "_" + timestamp + "_" + SIGN_SALT;
        try {
            MessageDigest digest = MessageDigest.getInstance("SHA-256");
            byte[] hash = digest.digest(data.getBytes(StandardCharsets.UTF_8));
            return Base64.getEncoder().encodeToString(hash).substring(0, 16);
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("生成签名失败", e);
        }
    }

    /**
     * 验证二维码签名
     * 
     * @param qrCodeId 二维码ID
     * @param parkingLotId 停车场ID
     * @param timestamp 时间戳
     * @param signature 待验证的签名
     * @return 是否有效
     */
    public static boolean verifySignature(String qrCodeId, String parkingLotId, long timestamp, String signature) {
        String expectedSignature = generateSignature(qrCodeId, parkingLotId, timestamp);
        return expectedSignature.equals(signature);
    }

    /**
     * 检查二维码是否过期
     * 
     * @param createTime 创建时间
     * @param expireTime 过期时间
     * @return 是否过期
     */
    public static boolean isExpired(LocalDateTime createTime, LocalDateTime expireTime) {
        return LocalDateTime.now().isAfter(expireTime);
    }

    /**
     * 检查二维码是否过期
     * 
     * @param createTime 创建时间
     * @param expireMillis 过期时间（毫秒）
     * @return 是否过期
     */
    public static boolean isExpired(LocalDateTime createTime, long expireMillis) {
        LocalDateTime expireTime = createTime.plusNanos(expireMillis * 1_000_000);
        return isExpired(createTime, expireTime);
    }

    /**
     * 生成二维码URL
     * 
     * @param baseUrl 基础URL
     * @param qrCodeId 二维码ID
     * @param parkingLotId 停车场ID
     * @param type 二维码类型（entry/exit）
     * @return 完整的二维码URL
     */
    public static String generateQRCodeUrl(String baseUrl, String qrCodeId, String parkingLotId, String type) {
        long timestamp = System.currentTimeMillis();
        String signature = generateSignature(qrCodeId, parkingLotId, timestamp);
        
        StringBuilder url = new StringBuilder(baseUrl);
        if (!baseUrl.endsWith("/")) {
            url.append("/");
        }
        url.append("unlicensed/")
           .append(type)
           .append("?id=").append(qrCodeId)
           .append("&parkingLotId=").append(parkingLotId)
           .append("&t=").append(timestamp)
           .append("&sign=").append(signature);
        
        return url.toString();
    }

    /**
     * 解析二维码URL中的参数
     * 
     * @param qrCodeUrl 二维码URL
     * @return 参数数组 [qrCodeId, parkingLotId, timestamp, signature]
     */
    public static String[] parseQRCodeUrl(String qrCodeUrl) {
        if (qrCodeUrl == null || qrCodeUrl.isEmpty()) {
            return null;
        }
        
        try {
            int queryStart = qrCodeUrl.indexOf('?');
            if (queryStart < 0 || queryStart >= qrCodeUrl.length() - 1) {
                return null;
            }
            
            String query = qrCodeUrl.substring(queryStart + 1);
            String[] params = query.split("&");
            
            String qrCodeId = null;
            String parkingLotId = null;
            String timestamp = null;
            String signature = null;
            
            for (String param : params) {
                String[] keyValue = param.split("=");
                if (keyValue.length != 2) {
                    continue;
                }
                
                switch (keyValue[0]) {
                    case "id":
                        qrCodeId = keyValue[1];
                        break;
                    case "parkingLotId":
                        parkingLotId = keyValue[1];
                        break;
                    case "t":
                        timestamp = keyValue[1];
                        break;
                    case "sign":
                        signature = keyValue[1];
                        break;
                }
            }
            
            if (qrCodeId == null || parkingLotId == null || timestamp == null || signature == null) {
                return null;
            }
            
            return new String[]{qrCodeId, parkingLotId, timestamp, signature};
        } catch (Exception e) {
            return null;
        }
    }

    /**
     * 生成二维码图片的Base64编码
     *
     * 注意：此方法为简化实现，实际项目中应使用ZXing等库生成真实二维码图片
     *
     * @param content 二维码内容
     * @param width 宽度
     * @param height 高度
     * @return Base64编码的二维码图片
     */
    public static String generateQRCodeBase64(String content, int width, int height) {
        // 简化实现：返回内容本身作为Base64编码
        // 实际项目中应使用ZXing库生成真实二维码图片
        // 这里仅用于演示，实际部署时需要集成真正的二维码生成库
        return "data:image/png;base64," + Base64.getEncoder().encodeToString(content.getBytes(StandardCharsets.UTF_8));
    }
}