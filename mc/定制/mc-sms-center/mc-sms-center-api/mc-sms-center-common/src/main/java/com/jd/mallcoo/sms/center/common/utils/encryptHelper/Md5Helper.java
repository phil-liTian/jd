package com.jd.mallcoo.sms.center.common.utils.encryptHelper;

import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
public class Md5Helper {
    //region MD5加密

    /**
     * MD5加密大写
     *
     * @param source
     * @return
     * @throws NoSuchAlgorithmException
     */
    public static String StrToMd5AllToUpper(String source) throws NoSuchAlgorithmException {
        return MD5Encrypt(source, 32).toUpperCase();
    }

    /**
     * MD5加密小写
     * @param source
     * @return
     * @throws NoSuchAlgorithmException
     */
    public static  String StrToMd5AllToLower(String source) throws NoSuchAlgorithmException{
        return MD5Encrypt(source, 32).toLowerCase();
    }

    /**
     * MD5加密
     *
     * @param source
     * @param length
     * @return
     * @throws NoSuchAlgorithmException
     */
    public static String MD5Encrypt(String source, int length) throws NoSuchAlgorithmException {
        String result = "";//通过result返回结果值
        MessageDigest md = MessageDigest.getInstance("MD5");
        md.update(source.getBytes());//2.传入需要计算的字符串更新摘要信息，传入的为字节数组byte[],将字符串转换为字节数组使用getBytes()方法完成
        byte b[] = md.digest();//3.计算信息摘要digest()方法,返回值为字节数组
        int i;//定义整型
        //声明StringBuffer对象
        StringBuffer buf = new StringBuffer("");
        for (int offset = 0; offset < b.length; offset++) {
            i = b[offset];//将首个元素赋值给i
            if (i < 0)
                i += 256;
            if (i < 16)
                buf.append("0");//前面补0
            buf.append(Integer.toHexString(i));//转换成16进制编码
        }
        switch (length) {
            case 16://16位密文是32位密文的9到24位字符
                return buf.toString().substring(8, 24);
            case 32:
                return buf.toString().substring(0, 32);
            default:
                return buf.toString();
        }
    }
    //endregion
}
