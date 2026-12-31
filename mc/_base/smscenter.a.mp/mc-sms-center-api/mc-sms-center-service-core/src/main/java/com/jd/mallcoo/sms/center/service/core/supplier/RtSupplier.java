package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Base64;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * 软通动力
 */
@Component
@Qualifier("rtSupplier")
public class RtSupplier extends DefaultSupplier{

    @Override
    public void  connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile){
        try {
            http.setParameter(getSendRequestParameter(http,smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    private List<String> getSendRequestParameter(HttpHelper http,SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException {
        var uuid = GuidUtil.NewGuid();
        var timestamp = DateTimeUtil.format(LocalDateTime.now(),"yyyy-MM-dd'T'HH:mm:ss'Z'");
        var send_content = "";
        ///"尊敬的用户，您的验证码是xxxx，30分钟内有效。为保障账户安全，请勿泄露。";
        //提取验证码内容
        if (smsSetting.getSmsSendType() == SmsSendTypeEnum.VERIFY_SMS)
        {
            var vCode =getCode(content);
            send_content = "[\""+vCode+"\"]";
        }
        else if (smsSetting.getSmsSendType()  == SmsSendTypeEnum.MARKETING_SMS || smsSetting.getSmsSendType()  == SmsSendTypeEnum.SINGLE_MARKETING_SMS)// 营销短信
        {
            send_content = "[\""+content+"\"]";
        }
        // 生成header
        var passwordDigest = buildWSSEHeader(uuid+timestamp+smsSetting.getPassword());
        var XWSSE = "UsernameToken Username=\""+smsSetting.getUserId()+"\",PasswordDigest=\""+passwordDigest+"\",Nonce=\""+uuid+"\",Created=\""+timestamp+"\"";
        var authorization = "WSSE realm=\"SDP\",profile=\"UsernameToken\",type=\"Appkey\"";
        http.headers=Arrays.asList("Authorization:"+ UrlHelper.urlEncode(authorization),"X-WSSE:"+UrlHelper.urlEncode(XWSSE));
        content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
        return new ArrayList<>(Arrays.asList(
                smsSetting.getSmsNonstandard().getSmsNonstandardArgs().get(0).getValue(),
                mobile,
                smsSetting.getSmsNonstandard().getSmsNonstandardArgs().get(2).getValue(),
                UrlHelper.urlEncode(send_content),
                UrlHelper.urlEncode(content)
        ));
    }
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
}
