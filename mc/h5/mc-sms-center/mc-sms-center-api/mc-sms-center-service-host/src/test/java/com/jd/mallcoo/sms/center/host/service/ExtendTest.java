package com.jd.mallcoo.sms.center.host.service;

import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import org.junit.Test;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.io.UnsupportedEncodingException;
import java.nio.charset.Charset;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.*;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * @author lxq
 * @date 2023-05-24
 */
public class ExtendTest {
    @Test
    public void TestExtend() throws NoSuchAlgorithmException {
        var message = "18827506221";
        //32
        var md5_v32 = ExtendHelper.MD5Encrypt(message,32);
        boolean flag=false;
        if(md5_v32.equals("90eec3ea6e3d4f3602f02591c1fa3f68")){
            flag=true;
        }
        //16
        var md5_v16 = ExtendHelper.MD5Encrypt(message,16);
        if(md5_v16.equals("6e3d4f3602f02591")){
            flag=true;
        }
        //all
        var md5_vAll = ExtendHelper.MD5Encrypt(message,8);
        if(md5_v32.equals("90eec3ea6e3d4f3602f02591c1fa3f68")){
            flag=true;
        }
    }

    @Test
    public void  TestURLEncoder() throws UnsupportedEncodingException {
        var content = "尊敬的用户，您的验证码是5674，30分钟内有效。为保障账户安全，请勿泄露。";
        content=ExtendHelper.getEncode(content, Charset.defaultCharset());
        boolean flag=false;
        if(content.equals("%e5%b0%8a%e6%95%ac%e7%9a%84%e7%94%a8%e6%88%b7%ef%bc%8c%e6%82%a8%e7%9a%84%e9%aa%8c%e8%af%81%e7%a0%81%e6%98%af5674%ef%bc%8c30%e5%88%86%e9%92%9f%e5%86%85%e6%9c%89%e6%95%88%e3%80%82%e4%b8%ba%e4%bf%9d%e9%9a%9c%e8%b4%a6%e6%88%b7%e5%ae%89%e5%85%a8%ef%bc%8c%e8%af%b7%e5%8b%bf%e6%b3%84%e9%9c%b2%e3%80%82")){
            flag=true;
        }
        var contentGBK = ExtendHelper.getEncode(content, Charset.forName("GBK"));
        if(contentGBK.equals("%25e5%25b0%258a%25e6%2595%25ac%25e7%259a%2584%25e7%2594%25a8%25e6%2588%25b7%25ef%25bc%258c%25e6%2582%25a8%25e7%259a%2584%25e9%25aa%258c%25e8%25af%2581%25e7%25a0%2581%25e6%2598%25af5674%25ef%25bc%258c30%25e5%2588%2586%25e9%2592%259f%25e5%2586%2585%25e6%259c%2589%25e6%2595%2588%25e3%2580%2582%25e4%25b8%25ba%25e4%25bf%259d%25e9%259a%259c%25e8%25b4%25a6%25e6%2588%25b7%25e5%25ae%2589%25e5%2585%25a8%25ef%25bc%258c%25e8%25af%25b7%25e5%258b%25bf%25e6%25b3%2584%25e9%259c%25b2%25e3%2580%2582")){
            flag=true;
        }
    }

    @Test
    public void TestBase64Encode() throws UnsupportedEncodingException {
        var content = "尊敬的用户，您的验证码是5674，30分钟内有效。为保障账户安全，请勿泄露。";
        content = ExtendHelper.Base64Encode(content);
        boolean flag=false;
        if(content.equals("5bCK5pWs55qE55So5oi377yM5oKo55qE6aqM6K+B56CB5pivNTY3NO+8jDMw5YiG6ZKf5YaF5pyJ5pWI44CC5Li65L+d6Zqc6LSm5oi35a6J5YWo77yM6K+35Yu/5rOE6Zyy44CC")){
            flag=true;
        }


    }
    @Test
    public void  TestContentBase64Encode(){
        var content = "尊敬的用户，您的验证码是5674，30分钟内有效。为保障账户安全，请勿泄露。";
        Charset unicode = Charset.forName("utf-16");
        Charset utf_8 = Charset.forName("UTF-8");
        byte[] unicodeBytes = content.getBytes(unicode);
        content = new String(unicodeBytes, utf_8);
        boolean flag=false;
        if(content.equals("5bCK5pWs55qE55So5oi377yM5oKo55qE6aqM6K+B56CB5pivNTY3NO+8jDMw5YiG6ZKf5YaF5pyJ5pWI44CC5Li65L+d6Zqc6LSm5oi35a6J5YWo77yM6K+35Yu/5rOE6Zyy44CC")){
            flag=true;
        }
    }

    @Test
    public void  TestGuid(){
        var guid = UUID.randomUUID().toString();
        var guid_n=UUID.randomUUID().toString().replace("-","");
    }

    @Test
    public void TestMD5UserIdAndPassword() throws NoSuchAlgorithmException {
        var userid = "32343jwejwwjb43k4idb";
        var password = "34378chbshjeg374dbw432";
        LocalDateTime time=LocalDateTime.of(2023,05,24,17,02,00);
        String sign =userid + password + time.toInstant(ZoneOffset.ofHours(8)).toEpochMilli();
        var content=ExtendHelper.MD5Encrypt(sign,32).toLowerCase();
        boolean flag=false;
        if(sign.equals("32343jwejwwjb43k4idb34378chbshjeg374dbw4321684918920000")){
            flag=true;
        }
        if(content.equals("f8eb0ec214720249a925dcad84e9e0bd")){
            flag=true;
        }
    }

    /**
     * 取短信验证码
     * @return
     */
    @Test
    public void getCode()
    {
        var content = "尊敬的用户，您的验证码是7792，30分钟内有效。为保障账户安全，请勿泄露。";
        Pattern pattern = Pattern.compile("\\d+"); // 匹配一个或多个数字
        Matcher matcher = pattern.matcher(content);

        while (matcher.find()) {
            String number = matcher.group();
            if(number.length()>=4){
               // return  number;
                System.out.println(number);
                return;
            }
        }
    }

    /**
     * url编码
     */
    @Test
    public void  urlEncode(){
        System.out.println(UrlHelper.urlEncode("application/json"));
    }

    @Test
    public void StrToMd5All() throws NoSuchAlgorithmException {
        var content = "ewrewrwer请勿泄露";
        var C_StrToMd5AllVal = "03DB2B50BDA99CACB5DB25A8B12583B9";
        var j_StrToMd5AllVal = Md5Helper.StrToMd5AllToUpper(content);
        System.out.println(C_StrToMd5AllVal);
        System.out.println(j_StrToMd5AllVal);
        System.out.println(C_StrToMd5AllVal.equals(j_StrToMd5AllVal));
    }

    @Test
    public  void  MD5Encrypt() throws NoSuchAlgorithmException {
        var content = "请勿泄露";
        var C_Encrypt= "4d9d905a4cd1383e9c1d216b6286887f";
        var j_Encrypt = Md5Helper.StrToMd5AllToLower(content);
        System.out.println(C_Encrypt);
        System.out.println(j_Encrypt);
        System.out.println(C_Encrypt.equals(j_Encrypt));
    }

    @Test
    public void  SHA256Encrypt() {
        var content = "{\r\n    \"PhoneNumbers\": \"18656310853\",\r\n    \"Sign\": \"HiPlace三亚天悦城\",\r\n    \"SmsAccount\": \"79bc5491\",\r\n    \"TemplateId\": \"ST_79bf1705\",\r\n    \"TemplateParam\":  \"{\\\"code\\\":\\\"666666\\\"}\"\r\n}";
        var j_Encrypt = SHAHelper.SHA256Encrypt(content).toLowerCase();
        var C_Encrypt = "baa1b4800de07f3ca877c11feece9eacf7fe28de63277fa75d8758cf160de7f6";
        System.out.println(C_Encrypt);
        System.out.println(j_Encrypt);
        System.out.println(C_Encrypt.equals(j_Encrypt));
    }

    @Test
    public void  buildWSSEHeaderEncrypt() {
        var content = "d73437fe7bb04875abcdf82c730384532023-12-05T20:17:54Zmoz68d9NMHwbH85JSonhLMt2EopH";
        var j_Encrypt = buildWSSEHeader(content);
        var C_Encrypt = "NUIwMzZCRTE0MkE3MTVFREIyMkZEMDhBNDlEQkQ3NUYyN0RGMjJBMzAyN0QxNDI5MzkzOUUxQTVCNUVEN0VBQQ==";
        System.out.println(C_Encrypt);
        System.out.println(j_Encrypt);
        System.out.println(C_Encrypt.equals(j_Encrypt));
    }

    //region
    public  String buildWSSEHeader(String param) {
        try {
            byte[] material = param.getBytes(StandardCharsets.UTF_8);
            MessageDigest digest = MessageDigest.getInstance("SHA-256");
            byte[] hashed = digest.digest(material);
            String hexdigest = bytesToHex(hashed).toUpperCase();
            String base64Digest = Base64.getEncoder().encodeToString(hexdigest.getBytes(StandardCharsets.UTF_8));
            return base64Digest;
        } catch (NoSuchAlgorithmException e) {
            e.printStackTrace();
        }
        return null;
    }

    public  String bytesToHex(byte[] bytes) {
        StringBuilder hexString = new StringBuilder();
        for (byte b : bytes) {
            String hex = Integer.toHexString(0xff & b);
            if (hex.length() == 1) {
                hexString.append('0');
            }
            hexString.append(hex);
        }
        return hexString.toString();
    }

    //endregion
    @Test
    public void  AliSMSSignEncrypt() throws NoSuchAlgorithmException, InvalidKeyException {
        var content = "GET&%2F&AccessKeyId%3DLTAI5tQfPq894BRNmV91Jztb%26Action%3DSendSms%26Format%3DJSON%26PhoneNumbers%3D18656310853%26RegionId%3Dcn-hangzhou%26SignName%3D%25E6%2588%2591%25E7%259A%2584%25E7%25A5%259E%25E6%259C%25A8%26SignatureMethod%3DHMAC-SHA1%26SignatureNonce%3Dd08783231207408b983ee4a90d56a141%26SignatureVersion%3D1.0%26TemplateCode%3DSMS_462100055%26TemplateParam%3D%257B%2522code%2522%253A%25226564%2522%257D%26Timestamp%3D2023-12-06T02%253A49%253A18Z%26Version%3D2017-05-25";
        var accessSecret="ii2Hzch2JA1SlIdAq0rNR8I340nVJb&";
        var j_Encrypt = AliSMSSign(content,accessSecret);
        var C_Encrypt = "dTG55xlQgnBUAQR2l4lCVWJSFPM=";
        System.out.println(C_Encrypt);
        System.out.println(j_Encrypt);
        System.out.println(C_Encrypt.equals(j_Encrypt));
    }

    public static String AliSMSSign(String s, String accessSecret) throws NoSuchAlgorithmException, InvalidKeyException {
        Mac hmacSha1 = Mac.getInstance("HmacSHA1");
        SecretKeySpec secretKey = new SecretKeySpec(accessSecret.getBytes(StandardCharsets.UTF_8), "HmacSHA1");
        hmacSha1.init(secretKey);
        byte[] hashBytes = hmacSha1.doFinal(s.getBytes(StandardCharsets.UTF_8));
        return Base64.getEncoder().encodeToString(hashBytes);
    }
    @Test
    public void matcher(){
        List<String> allVariables = new ArrayList<>();
        String content = "亲爱的用户{{userNickName}}{{Gender}}，你当前积分{{curScore}}，五一活动进行中，快去参加吧";
        Pattern pattern = Pattern.compile("\\{\\{(.*?)\\}\\}");
        Matcher matcher = pattern.matcher(content);
        while (matcher.find()) {
            String value = matcher.group(1);
            int variableIndex = allVariables.indexOf(value);
            if (variableIndex == -1) {
                allVariables.add(value);
            }
            String replacement = String.format("$p{%d}", allVariables.indexOf(value));
            content = matcher.replaceAll(replacement);
        }

        System.out.println(content);
    }

    @Test
    public void  matcherV2(){
        String input = "亲爱的用户{{userNickName}}{{Gender}}，你当前积分{{curScore}}，五一活动进行中，快去参加吧";
        String pattern = "\\{\\{(.*?)\\}\\}";
        Pattern r = Pattern.compile(pattern);
        Matcher m = r.matcher(input);
        StringBuffer sb = new StringBuffer();
        Map<String, Integer> variableMap = new HashMap<>();
        int count = 0;
        while (m.find()) {
            String variable = m.group(1);
            if (!variableMap.containsKey(variable)) {
                variableMap.put(variable, count);
                count++;
            }
            m.appendReplacement(sb, "\\$p" + variableMap.get(variable));
        }
        m.appendTail(sb);
        String result = sb.toString();
        System.out.println(result);
    }
}
