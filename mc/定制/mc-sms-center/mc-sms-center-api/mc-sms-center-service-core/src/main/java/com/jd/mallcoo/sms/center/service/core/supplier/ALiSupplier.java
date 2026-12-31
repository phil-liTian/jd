package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.crypto.Mac;
import javax.crypto.spec.SecretKeySpec;
import java.io.UnsupportedEncodingException;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.security.InvalidKeyException;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.*;

/**
 * @author liuxiaoqing45
 * @date 2023-11-16
 */
@Component("aLiSupplier")
public class ALiSupplier extends DefaultSupplier {
    /**
     * 初始化参数
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    public List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws UnsupportedEncodingException, NoSuchAlgorithmException, InvalidKeyException {
        var vCode =getCode(content);//获取短信验证码
        List<String> result = new ArrayList<>();
        LocalDateTime dateTime = LocalDateTime.now(ZoneOffset.UTC);
        var timestamp = DateTimeUtil.format(dateTime,"yyyy-MM-dd'T'HH:mm:ss'Z'");
        var guid = GuidUtil.NewGuid();
        Map<String,String> objs = new TreeMap<>();
        if(smsSetting.getSmsNonstandard()==null|| CollectionUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsNonstandardArgs())){
             throw new AllowException("短信参数配置错误");
        }
        var accessKeyId =smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(o->o.getName().equals("AccessKeyId")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        if(StringUtils.isEmpty(accessKeyId)){
            throw new AllowException("短信参数配置错误");
        }
        var accessSecret =smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(o->o.getName().equals("AccessSecret")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        if(StringUtils.isEmpty(accessSecret)){
            throw new AllowException("短信参数配置错误");
        }
        var signName =smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(o->o.getName().equals("SignName")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        if(StringUtils.isEmpty(signName)){
            throw new AllowException("短信参数配置错误");
        }
        var templateCode =smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(o->o.getName().equals("TemplateCode")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        if(StringUtils.isEmpty(templateCode)){
            throw new AllowException("短信参数配置错误");
        }
        var templateParam =smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(o->o.getName().equals("TemplateParam")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        if(StringUtils.isEmpty(templateParam)){
            throw new AllowException("短信参数配置错误");
        }
        templateParam = templateParam.replace("vcode", vCode);
        //请求参数
        objs.put("PhoneNumbers", mobile);
        objs.put("SignName", signName);
        objs.put("TemplateCode", templateCode);
        objs.put("TemplateParam", templateParam);
        //配置参数
        objs.put("AccessKeyId", accessKeyId);
        //动态参数
        objs.put("SignatureNonce", guid);
        objs.put("Timestamp", timestamp);
        //固定参数
        objs.put("Format", "JSON");
        objs.put("Action", "SendSms");
        objs.put("RegionId", "cn-hangzhou");
        objs.put("SignatureMethod", "HMAC-SHA1");
        objs.put("SignatureVersion", "1.0");
        objs.put("Version", "2017-05-25");

        if (objs.containsKey("Signature"))
        {
            objs.remove("Signature");
        }
        String signHeader = "GET&%2F&";
        StringBuilder stringBuilder = new StringBuilder();

        for (Map.Entry<String, String> entry  : objs.entrySet()) {
            stringBuilder.append("&")
                    .append(AliUrlPOP(entry.getKey()))
                    .append("=")
                    .append(AliUrlPOP(entry.getValue()));
        }
        stringBuilder.delete(0,1);
        var signParams = stringBuilder.toString();
        var signStr = signHeader + AliUrlPOP(signParams);

        var sign = AliUrlPOP(AliSMSSign(signStr,MessageFormat.format("{0}&",accessSecret)));
        result.add(signParams);
        result.add(sign);
        return result;
    }
    private String AliUrlPOP(String s)
    {
        StringBuilder builder = new StringBuilder();
        for (char c : s.toCharArray()) {
            String encodedChar = URLEncoder.encode(String.valueOf(c), StandardCharsets.UTF_8)
                    .toUpperCase();

            if (encodedChar.length() > 1) {
                builder.append(encodedChar);
            } else {
                builder.append(c);
            }
        }
        s = builder.toString();
        s = s.replace("+", "%20");
        s = s.replace("*", "%2A");
        s = s.replace("%7E", "~");
        return s;
    }

    public  String AliSMSSign(String s, String accessSecret) throws NoSuchAlgorithmException, InvalidKeyException {
        Mac hmacSha1 = Mac.getInstance("HmacSHA1");
        SecretKeySpec secretKey = new SecretKeySpec(accessSecret.getBytes(StandardCharsets.UTF_8), "HmacSHA1");
        hmacSha1.init(secretKey);
        byte[] hashBytes = hmacSha1.doFinal(s.getBytes(StandardCharsets.UTF_8));
        return Base64.getEncoder().encodeToString(hashBytes);
    }
}
