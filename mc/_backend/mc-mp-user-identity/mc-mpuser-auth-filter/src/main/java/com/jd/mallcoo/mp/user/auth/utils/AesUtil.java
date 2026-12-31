package com.jd.mallcoo.mp.user.auth.utils;

import org.apache.commons.codec.binary.Base64;
import org.apache.commons.codec.binary.Hex;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;

import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;


/**
 * @author zzc
 */
public class AesUtil {

    private static final Logger logger = LoggerFactory.getLogger(AesUtil.class);
    //编码
    private static final String ENCODING = "UTF-8";
    // 算法定义
    private static final String AES_ALGORITHM = "AES";

    private static final String CIPHER_CBC_PADDING = "AES/CBC/PKCS5Padding";
    /**
     * 密钥
     */
    private static final String SECRET_KEY = "Pe1d7zYerdaZocbtESLTJNqnebrQ5srYpqO66ab7qIY=";
    /**
     * 偏移量(CBC中使用，增强加密算法强度)
     */
    private static final String IV_SEED = "2JEAsL0CpWDneamQgecoJg==";

    /**
     * AES_CBC解密
     *
     * @param content 待解密内容
     * @return
     */
    public static String decryptCBC(String content) {
        if (StringUtils.isBlank(content)) {
            logger.info("AES_CBC decrypt: the content is null!");
            return null;
        }
        try {
            //对密码进行编码
            byte[] bytes = Base64.decodeBase64(SECRET_KEY);
            //设置解密算法，生成秘钥
            SecretKeySpec skeySpec = new SecretKeySpec(bytes, AES_ALGORITHM);
            //偏移
            IvParameterSpec iv = new IvParameterSpec(Base64.decodeBase64(IV_SEED));
            // "算法/模式/补码方式"
            Cipher cipher = Cipher.getInstance(CIPHER_CBC_PADDING);
            //选择解密
            cipher.init(Cipher.DECRYPT_MODE, skeySpec, iv);
            //先转16进制
            byte[] decrypted = cipher.doFinal(Hex.decodeHex(content));
            //将字节数组转成字符串
            return new String(decrypted, ENCODING);
        } catch (Exception e) {
            logger.info("AES_CBC decrypt exception:" + e.getMessage());
            throw new RuntimeException(e);
        }
    }

}
