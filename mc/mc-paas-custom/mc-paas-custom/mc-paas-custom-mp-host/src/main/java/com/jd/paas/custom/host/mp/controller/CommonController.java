package com.jd.paas.custom.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.mp.contract.response.dto.RobotCodeDto;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.bouncycastle.jce.provider.BouncyCastleProvider;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestMethod;
import org.springframework.web.bind.annotation.RestController;

import javax.crypto.Cipher;
import javax.crypto.spec.IvParameterSpec;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.Security;
import java.util.Base64;
import java.util.HashMap;

/**
 * @author liuxiaoqing45
 * @date 2026-01-22
 */
@RestController
@RequestMapping("/Common")
@Api(tags = "通用接口")
public class CommonController extends BaseController{
    
    static {
        Security.addProvider(new BouncyCastleProvider());
    }
    @ApiOperation("获取机器人Code")
    @RequestMapping(value = "/GetRobotCode", method = RequestMethod.POST)
    public BizResult<RobotCodeDto> getRobotCode() throws Exception {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var jsonStr = JsonUtil.obj2String(new HashMap<>(){{
                                             {put("iamAccount",currentUser.getName());}
                                             { put("channel","DYC-SYHY");}
        }});
        String keyHex = "10DB27177BE60E31165756EBFB865A61"; // 示例密钥（Hex）
        String ivHex = "00000000000000000000000000000000"; // 示例IV（Hex）
        String code= generateCode(jsonStr, keyHex, ivHex);
        return new BizResult<>(new RobotCodeDto(code));
    }

    /**
     * AES-128-CBC加密（Hex密钥/IV）
     * @param plainText 明文（JSON字符串）
     * @param keyHex 密钥（Hex格式，16字节）
     * @param ivHex 初始化向量（Hex格式，16字节）
     * @return 加密后的二进制数据
     * @throws Exception 加密异常
     */
    public static byte[] aes128CbcEncrypt(String plainText, String keyHex, String ivHex) throws Exception {
        // 将Hex格式的密钥和IV转为字节数组
        byte[] keyBytes = hexToBytes(keyHex);
        byte[] ivBytes = hexToBytes(ivHex);

        // 校验密钥长度（128位=16字节）
        if (keyBytes.length != 16) {
            throw new IllegalArgumentException("AES-128密钥长度必须为16字节（Hex格式32字符）");
        }
        // 校验IV长度（16字节）
        if (ivBytes.length != 16) {
            throw new IllegalArgumentException("CBC模式IV长度必须为16字节（Hex格式32字符）");
        }

        // 构建密钥和IV规格
        SecretKeySpec keySpec = new SecretKeySpec(keyBytes, "AES");
        IvParameterSpec ivSpec = new IvParameterSpec(ivBytes);

        // 初始化加密器（PKCS7Padding）
        Cipher cipher = Cipher.getInstance("AES/CBC/PKCS7Padding", "BC");
        cipher.init(Cipher.ENCRYPT_MODE, keySpec, ivSpec);

        // 加密（UTF-8编码明文）
        return cipher.doFinal(plainText.getBytes(StandardCharsets.UTF_8));
    }

    /**
     * 生成code参数（JSON字符串→AES加密→Base64编码）
     * @param jsonStr 原始JSON字符串
     * @param keyHex 密钥（Hex格式）
     * @param ivHex IV（Hex格式）
     * @return code参数值
     * @throws Exception 处理异常
     */
    public static String generateCode(String jsonStr, String keyHex, String ivHex) throws Exception {
        // AES加密
        byte[] encryptedBytes = aes128CbcEncrypt(jsonStr, keyHex, ivHex);
        // Base64编码（标准RFC 4648）
        String code= Base64.getEncoder().encodeToString(encryptedBytes);
        return Base64.getEncoder().encodeToString(code.getBytes());
    }

    /**
     * Hex字符串转字节数组
     * @param hex Hex字符串（大小写不敏感）
     * @return 字节数组
     */
    public static byte[] hexToBytes(String hex) {
        int len = hex.length();
        byte[] result = new byte[len / 2];
        for (int i = 0; i < len; i += 2) {
            result[i / 2] = (byte) ((Character.digit(hex.charAt(i), 16) << 4)
                    + Character.digit(hex.charAt(i + 1), 16));
        }
        return result;
    }

    /**
     * 测试方法
     * @param args 命令行参数
     */
    public static void main(String[] args) {
        try {
            // 测试参数（实际使用时替换为我方提供的密钥/IV）
            String jsonStr = "{\"iamAccount\":\"sunzhichao.qd\",\"channel\":\"ERP\"}";
            String keyHex = "10DB27177BE60E31165756EBFB865A61"; // 示例密钥（Hex）
            String ivHex = "00000000000000000000000000000000"; // 示例IV（Hex）

            // 生成code
            String code = generateCode(jsonStr, keyHex, ivHex);
            System.out.println("生成的code参数：" + code);
        } catch (Exception e) {
            e.printStackTrace();
        }
    }
}
