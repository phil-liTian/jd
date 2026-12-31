package com.jd.mallcoo.custom.host.mp.web;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import org.junit.Test;

import javax.crypto.Cipher;
import javax.crypto.spec.SecretKeySpec;
import java.nio.charset.StandardCharsets;
import java.security.KeyFactory;
import java.security.KeyPair;
import java.security.KeyPairGenerator;
import java.security.PrivateKey;
import java.security.PublicKey;
import java.security.SecureRandom;
import java.security.Signature;
import java.security.spec.PKCS8EncodedKeySpec;
import java.security.spec.X509EncodedKeySpec;
import java.util.ArrayList;
import java.util.Base64;
import java.util.Collections;
import java.util.List;
import java.util.Map;

/**
 * 瑞安荟+ 对接测试：AES 加密 + RSA 加密密钥 + RFC 8785 规范化序列化 + RSA 私钥签名
 *
 * @author liuxiaoqing45
 * @date 2026-09-16
 */
public class RuiAnHUiTest {

    /**
     * 瑞安荟+ 提供的公钥（Base64，X.509 格式）
     */
    private static final String RUI_AN_HUI_PUBLIC_KEY = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAyof2T9k2xaUVU8d9e11ASi7GMMweqJA8KcwoVhubjdNo41lkNcrgWZ608G+SWAkX53Plok/yo+5CmBVxicQO2R/5YjqadGI0GcCUPbzuMFNrvXJx6Dg8mduBgQIxsFYLUr5Oi4ZIXgdHukli9nXibgl9J9oI4xdTNxmsx9KB/5WiaQF+Nw2FNywqIZEROuJKX4TvFPcB0OdJI8RbtYUGt8UichzLy/JcFkg2Hrx3oFta/v1C97V4VWwYXAAvedsdYyX/kPLB4jWmNe09dD0NeHGlnuO8Q6POEAfoyiskMrwQvNh0YWyjRKOCp+flF/Y6yT2dtENhOiAj0k7Xm+A8UQIDAQAB";

    /**
     * 调用方自己的私钥（Base64，PKCS#8 格式）—— TODO 替换为自己生成的私钥
     */
    private static final String THIRDPARTY_PRIVATE_KEY = "MIIEvQIBADANBgkqhkiG9w0BAQEFAASCBKcwggSjAgEAAoIBAQDIABryxmZCmB6Pq8QqgzRlczRbKb8e4enaC/G8cbgDX7/sBvzigLy2wkIUmbMi/az34WDwVAsP6/l6YIDBZtB2Phd9TCkg9ReAFnm+hwrbHW3Io4rm6hTkk/aYO01subTzuotG1u2GsEGDgih5FvvJnJIK+ud7AubXH9qP8Ii5siRBkGy/OC+xunsP7NvC7rIIxj7z5fnSdpw4rgJetNuF3dFJTpPoCkge+d2/csaYMOxAvQy49UPj1gAFsjSc1Sj3j4ydq76HetEUYNxlu9ezMVaS8MmsBfuSz9a8PV6sJ/WwC8sV+MuUzGLGB4moe7JVqf58EOWx7wqhLwTc8xqbAgMBAAECggEACif3Nlzc1ITlCGawj3gaMQyom/iCvA680VXJ8MfVkFZMaK/yJ45iBuXWdTVY423+WpgXVBzwct6IzK4Z27hc3aRJjRNRA1tu1hJOHF6/LmFQMeAcLZ21ceYRn6ljRSIpDjdq2y4O4cgRi5wQchW4s4Q/5k7XcmezUTlM4AJW7xcFub9N/dy7X3/MUx9j/4kiGzLQnMVpWcQXh6zrWBhaLxQZA2MFz+Fe1NafUpODsemMlBoz9RqRUhXfhjpYJE85Gta7O8OtxL8ng/OY+1QRT4ddU51sZ/0GTHukMxB1ufvBGeiKIzWP+K32i9f+VJiZmHdZuYWMasla74VScMuwAQKBgQDw0poHebaubKuFHf6X+L/HNSFX/J2ujFQy45yRB3bm87zxzE67/v575kyN5E+IOnBxLy/P3QDhShj+KiWTF4/Q4BYD+lm7b/LN6O88xT9SFOR/lnafq0x9HQO39Mph+aM62h7UZDK/s4v8X7yUBlPQMSrDLj5NGzy+oX7LFsLAeQKBgQDUmuIbpK5VQIG+VfPe8wTx4M3W/281LvJPz82EpboWdfPxX8QPElb5SEHqObBMt89dtfQAmtZaPhunFKLpAj4ojGkRD7YzrLDqUL4qyVQqQ8ljrhyfvYmgMLmbL7TFvXtDA/QJe6SSK0GwuN3egtp76B3VFUNet3uz7nATJlU2swKBgQDAidCGO4SX7eAwHKwJeuJxdYQEIb8754wF576soUgqHCMrOwqT+aojCxyXsTr5EqgFhhF24h4rAR/8TVwfPw5HlHFlmsoVNsrsX9iuQJGAoZ2SeIy82arcuM7ZS4hnTrx3eB5/9uAwLm+0RiKyQmDOKhEjXZyH70fgraN+4eKxGQKBgEv7Zp+2hU+WlEfv9A5UEApZ63bRJ298bcE0ZSDpEc6BLUOwlCNGzKqetl/9ahKhBo1ZP/EPZVgvJjbaWzanRIu9Urd0RAvHxhqX7L7h4SCRxWHIkhZM6OjFQTBDJnodM/ZJbWgONky/BOUhzLl/TpJF7JOA2+j37k/qAUf2xTGdAoGASLQyDrDkXBBgGnIQXCb8TkX9G1G8Vxs6RCdKS6+YupvbSmAyfODrX58LCJf6fwcHIUOYPfGAP1PC0o0gT57c517OGjr7nBVEy/7wtxorfcni/fYxGpfP1BybaRQGiRBLlGLVig+OlEBmC8QyBBDm2abXSphUIrHcsiv6loI9jco=";

    /**
     * 调用方自己的公钥（Base64，X.509 格式），仅用于本地自验签
     */
    private static final String THIRDPARTY_PUBLIC_KEY = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAyAAa8sZmQpgej6vEKoM0ZXM0Wym/HuHp2gvxvHG4A1+/7Ab84oC8tsJCFJmzIv2s9+Fg8FQLD+v5emCAwWbQdj4XfUwpIPUXgBZ5vocK2x1tyKOK5uoU5JP2mDtNbLm087qLRtbthrBBg4IoeRb7yZySCvrnewLm1x/aj/CIubIkQZBsvzgvsbp7D+zbwu6yCMY+8+X50nacOK4CXrTbhd3RSU6T6ApIHvndv3LGmDDsQL0MuPVD49YABbI0nNUo94+Mnau+h3rRFGDcZbvXszFWkvDJrAX7ks/WvD1erCf1sAvLFfjLlMxixgeJqHuyVan+fBDlse8KoS8E3PMamwIDAQAB";

    /** 获取 token 接口地址 */
    private static final String TOKEN_URL = "https://shuionlakevilletest.shuion.com.cn/api/open/tp/auth/token";

    /** 积分变更接口地址 */
    private static final String POINT_UPDATE_URL = "https://shuionlakevilletest.shuion.com.cn/api/open/tp/point/updateMemberPoint";

    /** 原始入参 */
    private static final String GRANT_TYPE = "client_credentials";
    private static final String API_KEY = "oneXTD-uat";
    private static final String API_SECRET = "UE4dEeec7ERfgc3ZiJHder";

    /**
     * 与服务方约定的 AES Key（Base64 编码，解码后 32 字节 = AES-256）
     * 使用时需 Base64 解码，不能直接 getBytes()
     */
    private static final String AGREED_AES_KEY = "IWfwiLq37TmyJqPje7L34RnFsXkzzqmspwPUm4ouMJs=";

    /** 公共请求头：客户端代码（clientCode），与令牌匹配，缺失报"未知的客户端" */
    private static final String CLIENT_ID = "oneXTD";

    /** 公共请求头：客户端版本号 */
    private static final String CLIENT_VERSION = "1.0.0";

    /**
     * 步骤1：生成 RSA 密钥对（调用方自己使用，私钥签名、公钥提供给瑞安荟验签）
     */
    @Test
    public void generateRsaKeyPair() throws Exception {
        KeyPairGenerator keyPairGenerator = KeyPairGenerator.getInstance("RSA");
        keyPairGenerator.initialize(2048);
        KeyPair keyPair = keyPairGenerator.generateKeyPair();
        System.out.println("----- 调用方公钥 (Base64) -----");
        System.out.println(Base64.getEncoder().encodeToString(keyPair.getPublic().getEncoded()));
        System.out.println("----- 调用方私钥 (Base64, PKCS#8) -----");
        System.out.println(Base64.getEncoder().encodeToString(keyPair.getPrivate().getEncoded()));
    }

    /**
     * 步骤2：生成 AES 密钥并加密业务数据，再用瑞安荟公钥加密 AES 密钥
     * 步骤3：业务数据按 RFC 8785 规范化后，用调用方私钥生成数字签名
     */
    @Test
    public void testEncryptAndSign() throws Exception {
        // 业务数据（示例，按实际接口组装）
        JSONObject businessData = new JSONObject();
        businessData.put("memberId", "123456789");
        businessData.put("points", 100);
        businessData.put("orderNo", "20260916120000");

        // ===== 步骤2：生成 AES 密钥和加密 =====
        String aesKey = generateAESKey();
        String encryptedData = aesEncrypt(JSON.toJSONString(businessData), aesKey);
        String encryptedKey = rsaEncrypt(aesKey, RUI_AN_HUI_PUBLIC_KEY);
        System.out.println("AES 密钥（32字节随机字符串）: " + aesKey);
        System.out.println("encryptedData = " + encryptedData);
        System.out.println("encryptedKey  = " + encryptedKey);

        // ===== 步骤3：生成数字签名 =====
        String canonicalString = canonicalize(businessData);
        String signature = rsaSign(canonicalString, THIRDPARTY_PRIVATE_KEY);
        System.out.println("canonicalString = " + canonicalString);
        System.out.println("signature       = " + signature);
    }

    /**
     * 本地自验证：AES 解密回原文 + 公钥验签（需先填入调用方公私钥）
     */
    @Test
    public void testSelfVerify() throws Exception {
        JSONObject businessData = new JSONObject();
        businessData.put("memberId", "123456789");
        businessData.put("points", 100);
        businessData.put("orderNo", "20260916120000");

        String aesKey = generateAESKey();
        String encryptedData = aesEncrypt(JSON.toJSONString(businessData), aesKey);
        String decrypted = aesDecrypt(encryptedData, aesKey);
        System.out.println("AES 解密回原文: " + decrypted);

        String canonicalString = canonicalize(businessData);
        String signature = rsaSign(canonicalString, THIRDPARTY_PRIVATE_KEY);
        boolean ok = rsaVerify(canonicalString, signature, THIRDPARTY_PUBLIC_KEY);
        System.out.println("本地验签结果: " + ok);
    }

    /**
     * 调用获取 token 接口（请求加密步骤：第三方 -> 服务方）：
     * ① 组装：业务参数 + timestamp（毫秒时间戳）+ nonce（随机串）-> 业务 JSON
     * ② 随机生成 16 字节 IV
     * ③ AES-256/CBC 加密业务 JSON -> encrypted_data（约定 AES Key + 随机 IV）
     * ④ 服务方 RSA 公钥加密随机 IV -> encrypted_key
     * ⑤ 业务 JSON 按 JCS（RFC 8785）规范化后 SHA256withRSA 签名 -> signature（第三方 RSA 私钥）
     */
    @Test
    public void testGetToken() throws Exception {
        // ① 组装业务 JSON
        JSONObject businessData = new JSONObject();
        businessData.put("grantType", GRANT_TYPE);
        businessData.put("apiKey", API_KEY);
        businessData.put("apiSecret", API_SECRET);
        businessData.put("timestamp", System.currentTimeMillis());
        businessData.put("nonce", randomString(16));

        // ② 随机生成 16 字节 IV
        byte[] iv = new byte[16];
        new SecureRandom().nextBytes(iv);

        // ③ 约定 AES Key（Base64 解码得到 32 字节）+ IV 做 AES-256/CBC 加密业务 JSON
        byte[] agreedAesKeyBytes = Base64.getDecoder().decode(AGREED_AES_KEY);
        String encryptedData = aesEncryptCbc(JSON.toJSONString(businessData), agreedAesKeyBytes, iv);
        // ④ 服务方 RSA 公钥加密 IV
        String encryptedKey = rsaEncryptBytes(iv, RUI_AN_HUI_PUBLIC_KEY);

        // ⑤ 签名（JCS 规范化 + SHA256withRSA）
        String canonicalString = canonicalize(businessData);
        String signature = rsaSign(canonicalString, THIRDPARTY_PRIVATE_KEY);

        System.out.println("canonicalString = " + canonicalString);
        System.out.println("IV(Hex)         = " + bytesToHex(iv));
        System.out.println("encrypted_data  = " + encryptedData);
        System.out.println("encrypted_key   = " + encryptedKey);
        System.out.println("signature       = " + signature);

        // 5. 请求入参并调用接口
        JSONObject requestBody = new JSONObject();
        requestBody.put("encrypted_data", encryptedData);
        requestBody.put("encrypted_key", encryptedKey);
        requestBody.put("signature", signature);

        // 公共请求头（令牌接口无需 Authorization）
        String response = httpPostJson(TOKEN_URL, requestBody.toJSONString(), buildCommonHeaders(null));
        System.out.println("接口响应 = " + response);

        // ===== 解码响应体 =====
        // ① 第三方 RSA 私钥解密 encrypted_key -> 随机 IV
        // ② 约定 AES Key（即请求时生成的 aesKey）+ IV 做 AES-256/CBC 解密 encrypted_data
        // ③ 明文 JSON 经 JCS 规范化后，用服务方 RSA 公钥（RUI_AN_HUI_PUBLIC_KEY）验签
        JSONObject responseJson = JSON.parseObject(response);
        String respEncryptedData = responseJson.getString("encrypted_data");
        String respEncryptedKey = responseJson.getString("encrypted_key");
        String respSignature = responseJson.getString("signature");

        // ① 调用方 RSA 私钥解密 encrypted_key -> 随机 IV（16 字节；若被 Base64 二次编码则先解码）
        byte[] respIv = rsaDecryptBytes(respEncryptedKey, THIRDPARTY_PRIVATE_KEY);
        if (respIv.length != 16) {
            respIv = Base64.getDecoder().decode(new String(respIv, StandardCharsets.UTF_8));
        }
        System.out.println("================ 响应解码 ================");
        System.out.println("随机 IV(Hex) = " + bytesToHex(respIv) + " 长度 = " + respIv.length + " 字节");

        // ② 约定 AES Key（Base64 解码得到 32 字节）+ IV 做 AES-256/CBC 解密 encrypted_data -> 明文业务数据（accessToken 等）
        String respPlainText = aesDecryptCbc(respEncryptedData, agreedAesKeyBytes, respIv);
        System.out.println("响应明文 = " + respPlainText);

        // 3. 解码响应 signature（Base64 -> 原始签名字节）
        byte[] respSignatureBytes = Base64.getDecoder().decode(respSignature);
        System.out.println("响应 signature 解码后长度 = " + respSignatureBytes.length + " 字节");

        // 4. 用瑞安荟公钥（RUI_AN_HUI_PUBLIC_KEY）解密 signature，得到签名摘要
        byte[] decryptedDigest = rsaPublicDecrypt(respSignatureBytes, RUI_AN_HUI_PUBLIC_KEY);
        System.out.println("signature 公钥解密后(Hex) = " + bytesToHex(decryptedDigest));

        // 5. 明文按 RFC 8785 规范化后计算 SHA-256，与解密出的摘要对比验签
        JSONObject respBusinessData = JSON.parseObject(respPlainText);
        String respCanonicalString = canonicalize(respBusinessData);
        byte[] localDigest = sha256(respCanonicalString);
        System.out.println("响应canonicalString = " + respCanonicalString);
        System.out.println("本地 SHA-256(Hex)   = " + bytesToHex(localDigest));
        boolean verifyOk = rsaVerify(respCanonicalString, respSignatureBytes, RUI_AN_HUI_PUBLIC_KEY);
        System.out.println("响应验签结果 = " + verifyOk);
    }

    /**
     * 调用积分变更接口：/api/open/tp/point/updateMemberPoint
     * 公共加密/解密流程同获取 Token，请求头需额外带 Authorization: Bearer {accessToken}
     *
     * 请求体字段：
     * mobile       用户手机号（必填）
     * pointType    积分类型（必填，按场景区分，由接口提供方提供：1001-通用新增 / 1002-通用扣减）
     * points       积分值（按场景，若由三方自定义则必填；全局固定值可不传）
     * remark       备注（必填，描述加积分理由/场景，会在 C 端显示）
     * bizId        业务流水号（必填，唯一，用于对账、防重）
     * houseCodes   房屋编码列表（可选，预留字段，部分积分规则需房屋维度统计）
     */
    @Test
    public void testUpdateMemberPoint() throws Exception {
        //// 1. 先调用令牌接口获取 accessToken
        //JSONObject tokenData = new JSONObject();
        //tokenData.put("grantType", GRANT_TYPE);
        //tokenData.put("apiKey", API_KEY);
        //tokenData.put("apiSecret", API_SECRET);
        //tokenData.put("timestamp", System.currentTimeMillis());
        //tokenData.put("nonce", randomString(16));
        //String tokenPlainText = encryptedPost(TOKEN_URL, tokenData, null);
        //
        //// 令牌响应结构：{"code":0,"data":{"accessToken":"..."},"msg":"请求成功","timestamp":...}
        //JSONObject tokenJson = JSON.parseObject(tokenPlainText);
        //if (tokenJson.getIntValue("code") != 0) {
        //    throw new IllegalStateException("获取 Token 失败：" + tokenPlainText);
        //}
        //String accessToken = tokenJson.getJSONObject("data").getString("accessToken");
        //if (accessToken == null || accessToken.isEmpty()) {
        //    throw new IllegalStateException("响应中未找到 accessToken：" + tokenPlainText);
        //}
        //System.out.println("accessToken = " + accessToken);

        // 2. 组装积分变更业务参数
        JSONObject businessData = new JSONObject();
        businessData.put("mobile", "18656310853");
        // 积分类型：固定 3002
        businessData.put("pointType", "3002");
        businessData.put("points", -1);
        businessData.put("remark", "瑞安荟积分转换");
        // 业务流水号，唯一，用于对账/防重，按业务生成
        businessData.put("bizId", "id-" + System.currentTimeMillis());
        // houseCodes 可选，需要房屋维度统计时传：
        // businessData.put("houseCodes", new JSONArray(Collections.singletonList("")));
        businessData.put("timestamp", System.currentTimeMillis());
        businessData.put("nonce", randomString(16));

        // 3. 加密调用（请求头带 Authorization）
        // 注意：此处只传令牌本身，方法内部会自动补 "Bearer " 前缀
        String respPlainText = encryptedPost(POINT_UPDATE_URL, businessData, "eyJhbGciOiJSUzI1NiJ9.eyJVSUQiOiIwMWEwYWU2YS04MTkxLTdiYjctOTgxOS02YTI1MDdmOTlhZGIiLCJ0eXBlIjoiYWNjZXNzIiwiZXhwIjoxNzg5NjM5ODEwfQ.PaY27kKVsfqEedw9O3D6bJOB2GFx3Uydijmij6lqwA3tY_r1rDcCMZREhrefWYoViJxiyhjt0A_4aZW8MzA5oQTMJDvtzhEjIxss4C1NjRCXYCpL514lSKrzZ97ZLaRj8uF_EBMImWATIrOKtBaAHO6_0W-ihhw5VXT_V2Ku30AdtbPfAAD3sUrKybrHIgClU-fFLER4BEAI8JwrpvXUQWk5C2aO24zGKouaHRZXV4drlJ7lNQ1Poc_Omb2DduRU0vMZL365kG9LuqbwuVvcBHZEoTm8AUlt7eBWos7qumKF7e5FCDhbFtAWZOQc7lAU8ErtLgd8mYqEGMsnG1Be8g");
        System.out.println("积分变更响应明文 = " + respPlainText);
    }

    /**
     * 解析已拿到的加密响应（不发请求，直接解码 + 验签）：
     * ① 调用方 RSA 私钥解密 encrypted_key -> 随机 IV
     * ② 约定 AES Key + IV 做 AES-256/CBC 解密 encrypted_data -> 明文
     * ③ 明文 JCS 规范化后用服务方公钥验签
     */
    @Test
    public void testDecryptResponse() throws Exception {
        String response = "{\"signature\":\"xFHCQQ93LA3sO8We6g+8K0mGJDmRleTPjUkcv/9WszESyMelSdPTaDTVF9Ct8fRALO0Kt94cR0T0hLZc56vYnY0dvAsaXymx/+DzzQ6gH6TX2Ha8qkN7EtSUnhEKSzBEJFBul3euSmJRoPjpu1/xiB8zZ0tsAaeJw3jNK0Zz4iglzk3NqzLV4tiEf8kMnyCG9B55UEc97wF5UAIl2nq0t5bJU0y/sXJbnZbjDT+sE98fpye26kms/PbmDJQ7fUQofHnXN1gKC5gN5uimmUZSUwWxQtHPO7P+15eTYmXbEHn2WtkqDIOzRB6PkaIpjEXukcQnALfm7khvFhYenOy41Q==\",\"encrypted_data\":\"hDL8+p0gTcHhPgEtv66EMFR9c/AklIANjtHFHL4Ngc5jEx1DqDvCUB0f6oNvY1xS0wZA02kZCdoRjp4SenHt6ICCWqoH5xnzlR4x1A5VrCY=\",\"encrypted_key\":\"sXq4fMjHAx2nV4Li1LzE/0MVE7TsqPL5NrWAnVfqbB0pW7RWmAwVs7NwDxfSR5c2cldC9l/KSQXyszumz2dY5/w6JojYO47xwYQlWVekAf8CgJPzlM5+akx0wnBDqJnjSU+oAVyUz+5Q8yhH72tTBmgXILgPSa79PeSpNVpW44UjDUkDfk7DXwMrpUT4g1e9j6t1pGVOT2TzyZ6EAl3jAk4jde7SXwj8tmTZKVJ9qmcMUnO+9ng0vvAFlSES46VdF6AyZIbd89EqXt7F0kvb8Ignj4s6BjLCyizoVnb7LzjXNSSjywCrCchAljZP0NXLXTJwxnuUl1stfbzr8/7u0Q==\"}";

        JSONObject responseJson = JSON.parseObject(response);
        String respEncryptedData = responseJson.getString("encrypted_data");
        String respEncryptedKey = responseJson.getString("encrypted_key");
        String respSignature = responseJson.getString("signature");

        // ① 调用方 RSA 私钥解密 encrypted_key -> 随机 IV（16 字节；若被 Base64 二次编码则先解码）
        byte[] respIv = rsaDecryptBytes(respEncryptedKey, THIRDPARTY_PRIVATE_KEY);
        if (respIv.length != 16) {
            respIv = Base64.getDecoder().decode(new String(respIv, StandardCharsets.UTF_8));
        }
        System.out.println("随机 IV(Hex) = " + bytesToHex(respIv) + " 长度 = " + respIv.length + " 字节");

        // ② 约定 AES Key + IV 做 AES-256/CBC 解密 encrypted_data -> 明文
        byte[] agreedAesKeyBytes = Base64.getDecoder().decode(AGREED_AES_KEY);
        String respPlainText = aesDecryptCbc(respEncryptedData, agreedAesKeyBytes, respIv);
        System.out.println("响应明文 = " + respPlainText);

        // ③ 用服务方 RSA 公钥（RUI_AN_HUI_PUBLIC_KEY）验签
        byte[] respSignatureBytes = Base64.getDecoder().decode(respSignature);
        JSONObject respBusinessData = JSON.parseObject(respPlainText);
        String respCanonicalString = canonicalize(respBusinessData);
        System.out.println("响应canonicalString = " + respCanonicalString);
        System.out.println("本地 SHA-256(Hex)   = " + bytesToHex(sha256(respCanonicalString)));
        boolean verifyOk = rsaVerify(respCanonicalString, respSignatureBytes, RUI_AN_HUI_PUBLIC_KEY);
        System.out.println("响应验签结果 = " + verifyOk);
    }

    /**
     * 通用加密接口调用（与获取 Token 相同的双向加解密流程）：
     * ① 随机生成 16 字节 IV
     * ② 约定 AES Key（Base64 解码 32 字节）+ IV 做 AES-256/CBC 加密业务 JSON -> encrypted_data
     * ③ 服务方 RSA 公钥加密 IV -> encrypted_key
     * ④ 业务 JSON 按 JCS（RFC 8785）规范化后 SHA256withRSA 签名（调用方私钥）-> signature
     * ⑤ POST 请求（accessToken 非空则带 Authorization: Bearer）
     * ⑥ 响应：调用方私钥解 encrypted_key 得 IV -> AES-256/CBC 解密 -> JCS 规范化 -> 服务方公钥验签
     *
     * @param url          接口地址
     * @param businessData 业务参数
     * @param accessToken  访问令牌，令牌接口传 null
     * @return 解密后的响应明文 JSON
     */
    private static String encryptedPost(String url, JSONObject businessData, String accessToken) throws Exception {
        System.out.println("请求地址     = " + url);
        System.out.println("businessData = " + businessData.toJSONString());

        // ① 随机生成 16 字节 IV
        byte[] iv = new byte[16];
        new SecureRandom().nextBytes(iv);

        // ② 约定 AES Key + IV 做 AES-256/CBC 加密业务 JSON
        byte[] agreedAesKeyBytes = Base64.getDecoder().decode(AGREED_AES_KEY);
        String encryptedData = aesEncryptCbc(JSON.toJSONString(businessData), agreedAesKeyBytes, iv);
        // ③ 服务方 RSA 公钥加密 IV
        String encryptedKey = rsaEncryptBytes(iv, RUI_AN_HUI_PUBLIC_KEY);
        // ④ 签名（JCS 规范化 + SHA256withRSA）
        String canonicalString = canonicalize(businessData);
        String signature = rsaSign(canonicalString, THIRDPARTY_PRIVATE_KEY);

        System.out.println("canonicalString = " + canonicalString);
        System.out.println("IV(Hex)         = " + bytesToHex(iv));
        System.out.println("encrypted_data  = " + encryptedData);
        System.out.println("encrypted_key   = " + encryptedKey);
        System.out.println("signature       = " + signature);

        // ⑤ 请求入参并调用接口
        JSONObject requestBody = new JSONObject();
        requestBody.put("encrypted_data", encryptedData);
        requestBody.put("encrypted_key", encryptedKey);
        requestBody.put("signature", signature);
        String response = httpPostJson(url, requestBody.toJSONString(), buildCommonHeaders(accessToken));
        System.out.println("接口响应 = " + response);

        // ===== 解码响应体 =====
        JSONObject responseJson = JSON.parseObject(response);
        String respEncryptedData = responseJson.getString("encrypted_data");
        String respEncryptedKey = responseJson.getString("encrypted_key");
        String respSignature = responseJson.getString("signature");

        // ① 调用方 RSA 私钥解密 encrypted_key -> 随机 IV（16 字节；若被 Base64 二次编码则先解码）
        byte[] respIv = rsaDecryptBytes(respEncryptedKey, THIRDPARTY_PRIVATE_KEY);
        if (respIv.length != 16) {
            respIv = Base64.getDecoder().decode(new String(respIv, StandardCharsets.UTF_8));
        }
        System.out.println("================ 响应解码 ================");
        System.out.println("随机 IV(Hex) = " + bytesToHex(respIv) + " 长度 = " + respIv.length + " 字节");

        // ② 约定 AES Key + IV 做 AES-256/CBC 解密 encrypted_data -> 明文业务数据
        String respPlainText = aesDecryptCbc(respEncryptedData, agreedAesKeyBytes, respIv);
        System.out.println("响应明文 = " + respPlainText);

        // ③ 用服务方 RSA 公钥（RUI_AN_HUI_PUBLIC_KEY）验签
        byte[] respSignatureBytes = Base64.getDecoder().decode(respSignature);
        JSONObject respBusinessData = JSON.parseObject(respPlainText);
        String respCanonicalString = canonicalize(respBusinessData);
        System.out.println("响应canonicalString = " + respCanonicalString);
        System.out.println("本地 SHA-256(Hex)   = " + bytesToHex(sha256(respCanonicalString)));
        boolean verifyOk = rsaVerify(respCanonicalString, respSignatureBytes, RUI_AN_HUI_PUBLIC_KEY);
        System.out.println("响应验签结果 = " + verifyOk);

        return respPlainText;
    }

    /**
     * 组装公共请求头：
     * X-Client-ID      客户端代码（clientCode），必填，缺失报"未知的客户端"
     * X-Request-ID     请求唯一 ID（UUID），必填，缺失报"未知的请求id"，响应原样回传
     * X-Client-Version 客户端版本号，必填，缺失报错
     * Authorization    Bearer {accessToken}，除令牌接口外必填，令牌必须与 X-Client-ID 匹配
     */
    private static Map<String, String> buildCommonHeaders(String accessToken) {
        Map<String, String> headers = new java.util.LinkedHashMap<>();
        headers.put("X-Client-ID", CLIENT_ID);
        headers.put("X-Request-ID", java.util.UUID.randomUUID().toString());
        headers.put("X-Client-Version", CLIENT_VERSION);
        if (accessToken != null && !accessToken.isEmpty()) {
            headers.put("Authorization", "Bearer "+accessToken);
        }
        return headers;
    }

    /**
     * POST application/json 请求，返回响应体，并打印完整 HTTP 请求/响应日志
     */
    private static String httpPostJson(String url, String jsonBody, Map<String, String> headers) throws Exception {
        // ===== HTTP 请求日志 =====
        System.out.println("================ HTTP 请求 ================");
        System.out.println("POST " + url);
        System.out.println("Content-Type: application/json; charset=UTF-8");
        if (headers != null) {
            for (Map.Entry<String, String> header : headers.entrySet()) {
                System.out.println(header.getKey() + ": " + header.getValue());
            }
        }
        System.out.println("请求体: " + jsonBody);

        java.net.HttpURLConnection conn = (java.net.HttpURLConnection) new java.net.URL(url).openConnection();
        conn.setRequestMethod("POST");
        conn.setRequestProperty("Content-Type", "application/json; charset=UTF-8");
        if (headers != null) {
            for (Map.Entry<String, String> header : headers.entrySet()) {
                conn.setRequestProperty(header.getKey(), header.getValue());
            }
        }
        conn.setConnectTimeout(10000);
        conn.setReadTimeout(30000);
        conn.setDoOutput(true);
        try (java.io.OutputStream os = conn.getOutputStream()) {
            os.write(jsonBody.getBytes(StandardCharsets.UTF_8));
        }
        int code = conn.getResponseCode();
        java.io.InputStream is = code < 400 ? conn.getInputStream() : conn.getErrorStream();
        StringBuilder sb = new StringBuilder();
        if (is != null) {
            try (java.io.BufferedReader br = new java.io.BufferedReader(new java.io.InputStreamReader(is, StandardCharsets.UTF_8))) {
                String line;
                while ((line = br.readLine()) != null) {
                    sb.append(line);
                }
            }
        }

        // ===== HTTP 响应日志 =====
        System.out.println("================ HTTP 响应 ================");
        System.out.println("HTTP 状态码 = " + code);
        System.out.println("响应头:");
        for (Map.Entry<String, List<String>> header : conn.getHeaderFields().entrySet()) {
            System.out.println("  " + (header.getKey() == null ? "(status)" : header.getKey()) + ": " + header.getValue());
        }
        System.out.println("响应体: " + sb);
        return sb.toString();
    }

    /* ================= 步骤2 相关方法 ================= */

    /**
     * 生成指定长度的随机字符串（字母+数字），用于 nonce 等场景
     */
    public static String randomString(int length) {
        String chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        SecureRandom random = new SecureRandom();
        StringBuilder sb = new StringBuilder(length);
        for (int i = 0; i < length; i++) {
            sb.append(chars.charAt(random.nextInt(chars.length())));
        }
        return sb.toString();
    }

    /**
     * 生成 32 字节的随机字符串作为 AES 密钥（字母+数字）
     */
    public static String generateAESKey() {
        String chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        SecureRandom random = new SecureRandom();
        StringBuilder sb = new StringBuilder(32);
        for (int i = 0; i < 32; i++) {
            sb.append(chars.charAt(random.nextInt(chars.length())));
        }
        return sb.toString();
    }

    /**
     * AES 加密（AES/ECB/PKCS5Padding），返回 Base64
     */
    public static String aesEncrypt(String plainText, String aesKey) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, new SecretKeySpec(aesKey.getBytes(StandardCharsets.UTF_8), "AES"));
        return Base64.getEncoder().encodeToString(cipher.doFinal(plainText.getBytes(StandardCharsets.UTF_8)));
    }

    /**
     * AES 解密，输入 Base64 密文
     */
    public static String aesDecrypt(String encryptedBase64, String aesKey) throws Exception {
        return aesDecrypt(encryptedBase64, aesKey.getBytes(StandardCharsets.UTF_8));
    }

    /**
     * AES 解密，输入 Base64 密文和原始密钥字节
     */
    public static String aesDecrypt(String encryptedBase64, byte[] aesKey) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/ECB/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, new SecretKeySpec(aesKey, "AES"));
        return new String(cipher.doFinal(Base64.getDecoder().decode(encryptedBase64)), StandardCharsets.UTF_8);
    }

    /**
     * AES-256/CBC/PKCS5Padding 解密，输入 Base64 密文、原始密钥字节和 IV
     */
    public static String aesDecryptCbc(String encryptedBase64, byte[] aesKey, byte[] iv) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/CBC/PKCS5Padding");
        cipher.init(Cipher.DECRYPT_MODE, new SecretKeySpec(aesKey, "AES"), new javax.crypto.spec.IvParameterSpec(iv));
        return new String(cipher.doFinal(Base64.getDecoder().decode(encryptedBase64)), StandardCharsets.UTF_8);
    }

    /**
     * AES-256/CBC/PKCS5Padding 加密，输入明文、原始密钥字节和 IV，返回 Base64
     */
    public static String aesEncryptCbc(String plainText, byte[] aesKey, byte[] iv) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/CBC/PKCS5Padding");
        cipher.init(Cipher.ENCRYPT_MODE, new SecretKeySpec(aesKey, "AES"), new javax.crypto.spec.IvParameterSpec(iv));
        return Base64.getEncoder().encodeToString(cipher.doFinal(plainText.getBytes(StandardCharsets.UTF_8)));
    }

    /**
     * RSA 公钥加密（RSA/ECB/PKCS1Padding），返回 Base64
     */
    public static String rsaEncrypt(String plainText, String base64PublicKey) throws Exception {
        return rsaEncryptBytes(plainText.getBytes(StandardCharsets.UTF_8), base64PublicKey);
    }

    /**
     * RSA 公钥加密（RSA/ECB/PKCS1Padding），输入原始字节，返回 Base64
     */
    public static String rsaEncryptBytes(byte[] plainBytes, String base64PublicKey) throws Exception {
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(Base64.getDecoder().decode(base64PublicKey));
        PublicKey publicKey = KeyFactory.getInstance("RSA").generatePublic(keySpec);
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(Cipher.ENCRYPT_MODE, publicKey);
        return Base64.getEncoder().encodeToString(cipher.doFinal(plainBytes));
    }

    /**
     * RSA 私钥解密（RSA/ECB/PKCS1Padding），输入 Base64 密文，返回明文
     */
    public static String rsaDecrypt(String encryptedBase64, String base64PrivateKey) throws Exception {
        return new String(rsaDecryptBytes(encryptedBase64, base64PrivateKey), StandardCharsets.UTF_8);
    }

    /**
     * RSA 私钥解密（RSA/ECB/PKCS1Padding），输入 Base64 密文，返回原始字节
     */
    public static byte[] rsaDecryptBytes(String encryptedBase64, String base64PrivateKey) throws Exception {
        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(Base64.getDecoder().decode(base64PrivateKey));
        PrivateKey privateKey = KeyFactory.getInstance("RSA").generatePrivate(keySpec);
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(Cipher.DECRYPT_MODE, privateKey);
        return cipher.doFinal(Base64.getDecoder().decode(encryptedBase64));
    }

    /**
     * RSA 公钥解密（RSA/ECB/PKCS1Padding），用于将响应 signature 用瑞安荟公钥解密出签名摘要
     */
    public static byte[] rsaPublicDecrypt(byte[] encryptedBytes, String base64PublicKey) throws Exception {
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(Base64.getDecoder().decode(base64PublicKey));
        PublicKey publicKey = KeyFactory.getInstance("RSA").generatePublic(keySpec);
        Cipher cipher = Cipher.getInstance("RSA/ECB/PKCS1Padding");
        cipher.init(Cipher.DECRYPT_MODE, publicKey);
        return cipher.doFinal(encryptedBytes);
    }

    /**
     * 计算内容（UTF-8）的 SHA-256 摘要
     */
    public static byte[] sha256(String content) throws Exception {
        java.security.MessageDigest digest = java.security.MessageDigest.getInstance("SHA-256");
        return digest.digest(content.getBytes(StandardCharsets.UTF_8));
    }

    /**
     * 字节数组转 Hex 字符串（小写）
     */
    public static String bytesToHex(byte[] bytes) {
        StringBuilder sb = new StringBuilder(bytes.length * 2);
        for (byte b : bytes) {
            sb.append(String.format("%02x", b));
        }
        return sb.toString();
    }

    /* ================= 步骤3 相关方法 ================= */

    /**
     * RFC 8785 (JCS) 规范化序列化：
     * 1. 对象键按 UTF-16 码元升序排序
     * 2. 字符串仅转义必需字符（\" \\ \b \f \n \r \t 及 <0x20 的控制字符）
     * 3. 数字按 ECMAScript Number.toString 最短可逆格式输出
     * 4. 无空白字符
     */
    public static String canonicalize(Object json) {
        StringBuilder sb = new StringBuilder();
        serialize(json instanceof String ? JSON.parse((String) json) : json, sb);
        return sb.toString();
    }

    private static void serialize(Object value, StringBuilder sb) {
        if (value == null) {
            sb.append("null");
        } else if (value instanceof JSONObject) {
            sb.append('{');
            List<String> keys = new ArrayList<>(((JSONObject) value).keySet());
            Collections.sort(keys);
            for (int i = 0; i < keys.size(); i++) {
                if (i > 0) {
                    sb.append(',');
                }
                serializeString(keys.get(i), sb);
                sb.append(':');
                serialize(((JSONObject) value).get(keys.get(i)), sb);
            }
            sb.append('}');
        } else if (value instanceof JSONArray) {
            sb.append('[');
            JSONArray array = (JSONArray) value;
            for (int i = 0; i < array.size(); i++) {
                if (i > 0) {
                    sb.append(',');
                }
                serialize(array.get(i), sb);
            }
            sb.append(']');
        } else if (value instanceof Map) {
            serialize(new JSONObject((Map<String, Object>) value), sb);
        } else if (value instanceof String) {
            serializeString((String) value, sb);
        } else if (value instanceof Boolean) {
            sb.append(value.toString());
        } else if (value instanceof Number) {
            sb.append(serializeNumber((Number) value));
        } else {
            // 其他类型按 JSON 解析后递归
            serialize(JSON.parse(JSON.toJSONString(value)), sb);
        }
    }

    /**
     * RFC 8785 字符串转义规则
     */
    private static void serializeString(String s, StringBuilder sb) {
        sb.append('"');
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            switch (c) {
                case '"':
                    sb.append("\\\"");
                    break;
                case '\\':
                    sb.append("\\\\");
                    break;
                case '\b':
                    sb.append("\\b");
                    break;
                case '\f':
                    sb.append("\\f");
                    break;
                case '\n':
                    sb.append("\\n");
                    break;
                case '\r':
                    sb.append("\\r");
                    break;
                case '\t':
                    sb.append("\\t");
                    break;
                default:
                    if (c < 0x20) {
                        sb.append(String.format("\\u%04x", (int) c));
                    } else {
                        sb.append(c);
                    }
            }
        }
        sb.append('"');
    }

    /**
     * 数字按 ECMAScript Number.toString 风格输出：
     * 整数值且 |v| < 1e21 时输出整数形式，否则用科学计数法（小写 e、指数带符号、无前导零）
     */
    private static String serializeNumber(Number number) {
        if (number instanceof Double || number instanceof Float) {
            double d = number.doubleValue();
            if (d == Math.floor(d) && !Double.isInfinite(d) && Math.abs(d) < 1e21) {
                return Long.toString((long) d);
            }
            // Double.toString 转 JS 风格指数：1.0E20 -> 1e+20
            String s = Double.toString(d);
            int eIdx = s.indexOf('E');
            if (eIdx > 0) {
                String mantissa = s.substring(0, eIdx);
                if (mantissa.endsWith(".0")) {
                    mantissa = mantissa.substring(0, mantissa.length() - 2);
                }
                int exp = Integer.parseInt(s.substring(eIdx + 1));
                return mantissa + "e" + (exp >= 0 ? "+" : "") + exp;
            }
            return s;
        }
        return number.toString();
    }

    /* ================= 签名相关方法 ================= */

    /**
     * RSA 私钥签名（SHA256withRSA），返回 Base64
     */
    public static String rsaSign(String content, String base64PrivateKey) throws Exception {
        PKCS8EncodedKeySpec keySpec = new PKCS8EncodedKeySpec(Base64.getDecoder().decode(base64PrivateKey));
        PrivateKey privateKey = KeyFactory.getInstance("RSA").generatePrivate(keySpec);
        Signature signature = Signature.getInstance("SHA256withRSA");
        signature.initSign(privateKey);
        signature.update(content.getBytes(StandardCharsets.UTF_8));
        return Base64.getEncoder().encodeToString(signature.sign());
    }

    /**
     * RSA 公钥验签（SHA256withRSA），仅用于本地自验证
     */
    public static boolean rsaVerify(String content, String base64Sign, String base64PublicKey) throws Exception {
        return rsaVerify(content, Base64.getDecoder().decode(base64Sign), base64PublicKey);
    }

    /**
     * RSA 公钥验签（SHA256withRSA），入参为解码后的签名字节
     */
    public static boolean rsaVerify(String content, byte[] signBytes, String base64PublicKey) throws Exception {
        X509EncodedKeySpec keySpec = new X509EncodedKeySpec(Base64.getDecoder().decode(base64PublicKey));
        PublicKey publicKey = KeyFactory.getInstance("RSA").generatePublic(keySpec);
        Signature signature = Signature.getInstance("SHA256withRSA");
        signature.initVerify(publicKey);
        signature.update(content.getBytes(StandardCharsets.UTF_8));
        return signature.verify(signBytes);
    }
}