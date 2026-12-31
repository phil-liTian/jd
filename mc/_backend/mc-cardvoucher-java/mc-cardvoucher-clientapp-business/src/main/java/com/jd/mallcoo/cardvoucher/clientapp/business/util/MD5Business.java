package com.jd.mallcoo.cardvoucher.clientapp.business.util;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * MD5 加密工具类
 * 
 * <p>提供 MD5 哈希计算功能，用于生成字符串的 MD5 摘要。</p>
 * 
 * <p><b>注意：</b> MD5 是一种哈希算法，不是加密算法，且已被证明存在安全漏洞，
 * 不建议用于安全敏感场景（如密码存储）。推荐用于非安全场景，如数据校验、生成唯一标识等。</p>
 *
 * @author System
 * @since 1.0.0
 */
public class MD5Business {

    /**
     * 计算字符串的 MD5 哈希值
     * 
     * <p>将输入字符串使用 UTF-8 编码转换为字节数组，计算其 MD5 哈希值，
     * 并将结果转换为 32 位小写十六进制字符串。</p>
     *
     * <p><b>示例：</b></p>
     * <pre>
     * String hash = MD5Business.calculateMD5("Hello World");
     * // 结果："b10a8db164e0754105b7a99be72e3fe5"
     * </pre>
     *
     * @param input 输入字符串，如果为 null 或空字符串，将返回空字符串
     * @return MD5 哈希值（32 位小写十六进制字符串），如果输入为 null 则返回 null
     * @throws IllegalStateException 如果当前 Java 环境不支持 MD5 算法（极罕见）
     */
    public static String calculateMD5(String input) {
        if (input == null) {
            return null;
        }

        try {
            MessageDigest md5 = MessageDigest.getInstance("MD5");
            byte[] inputBytes = input.getBytes(StandardCharsets.UTF_8);
            byte[] hashBytes = md5.digest(inputBytes);

            StringBuilder sb = new StringBuilder();
            for (byte b : hashBytes) {
                sb.append(String.format("%02x", b));
            }

            return sb.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException("MD5 algorithm not available", e);
        }
    }

    /**
     * 计算字符串的 MD5 哈希值（大写格式）
     * 
     * <p>与 {@link #calculateMD5(String)} 相同，但返回大写的十六进制字符串。</p>
     *
     * @param input 输入字符串
     * @return MD5 哈希值（32 位大写十六进制字符串）
     */
    public static String calculateMD5Upper(String input) {
        String result = calculateMD5(input);
        return result != null ? result.toUpperCase() : null;
    }

    /**
     * 验证字符串是否匹配指定的 MD5 哈希值
     * 
     * <p>计算输入字符串的 MD5 值，并与预期的哈希值进行比较（不区分大小写）。</p>
     *
     * @param input     原始字符串
     * @param expectedHash 预期的 MD5 哈希值
     * @return 如果匹配返回 true，否则返回 false
     */
    public static boolean verifyMD5(String input, String expectedHash) {
        if (input == null || expectedHash == null) {
            return input == null && expectedHash == null;
        }

        String actualHash = calculateMD5(input);
        return actualHash != null && actualHash.equalsIgnoreCase(expectedHash);
    }
}
