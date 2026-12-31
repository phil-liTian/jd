package com.jd.mallcoo.sms.center.service.core.supplier;

import com.alibaba.fastjson.JSON;
import com.google.common.base.Stopwatch;
import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;

import java.nio.charset.StandardCharsets;
import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.TimeUnit;

/**
 * @author liuxiaoqing45
 * @date 2025/12/22
 */
@Component("YiDongHttpsSupplier")
public class YiDongHttpsSupplier  extends DefaultSupplier {
    /**
     * 初始化参数
     */
    @Override
    public void  connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile){
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }

    /**
     * 获取参数
     *
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException {

       // List<String> param = new ArrayList<>();
        LocalDateTime time = LocalDateTime.now();
        var timestamp = DateTimeUtil.ToTimestampMs(time);
        List<SmsNonstandardArg> smsNonstandardArgs = smsSetting.getSmsNonstandard().getSmsNonstandardArgs();
        Map<String,String>  param=new HashMap<>();
        for (SmsNonstandardArg smsNonstandardArg : smsNonstandardArgs) {

            if (smsNonstandardArg.getName().equals("企业ID")) {
                param.put("ecName",smsSetting.getCompanyId());
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                    content = UrlHelper.urlEncode(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncode(content);
                }
                param.put("content",content);
            } else if (smsNonstandardArg.getName().equals("账号")) {
                param.put("apId",smsSetting.getUserId());
            } else if (smsNonstandardArg.getName().equals("签名编码")) {
                param.put("sign",smsNonstandardArg.getValue());
            } else if (smsNonstandardArg.getName().equals("手机号")) {
                param.put("mobiles",mobile);
            }else if (smsNonstandardArg.getName().equals("扩展码")) {
                param.put("addSerial",smsNonstandardArg.getValue());
            } else if (smsNonstandardArg.getName().equals("数字签名")) {
                String signStr =param.get("ecName") +param.get("apId")+ smsSetting.getPassword() + param.get("mobiles")+
                        param.get("content")+param.get("sign")+param.get("addSerial");
                param.put("mac",Md5Helper.StrToMd5AllToLower(signStr));
            }
        }
        String encode =Base64.getEncoder().encodeToString(JSON.toJSONString(param).getBytes(StandardCharsets.UTF_8));
        return Collections.singletonList(encode);
    }
    @Override
    public HttpReturn sendRequest(HttpHelper http, HttpReturn ret) {
        Stopwatch stopwatch = Stopwatch.createStarted();
        try {
            ret.setUrl(http.url);
            ret.setRequest(http.data);
            var response = http.sendWithCustomCipher();
            ret.setResponse(response);
        }catch (Exception ex) {
            ret.setSuccess(false);
            ret.setResponse(ex.getMessage());
            ret.setException(ex);
            ret.setHasException(true);
        } finally {
            stopwatch.stop();
            ret.setMills(stopwatch.elapsed(TimeUnit.MILLISECONDS));
        }
        return ret;
    }
}
