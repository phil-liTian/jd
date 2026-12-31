package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 * ZSSMS
 */
@Component
@Qualifier("zssmsSupplier")
public class ZSSMSSupplier  extends DefaultSupplier{
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) {
        var time = LocalDateTime.now();
        var appId = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(s -> s.getName().equals("ZS_AppID")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        var callerId = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(s -> s.getName().equals("ZS_CallerID")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        var secret = smsSetting.getSmsNonstandard().getSmsNonstandardArgs().stream().filter(s -> s.getName().equals("ZS_Secret")).findFirst().orElse(new SmsNonstandardArg()).getValue();
        var code = getCode(content);
        var signList =new ArrayList<> (Arrays.asList(DateTimeUtil.ToTimestamp(time),DateTimeUtil.ToTimestamp(time),appId,callerId,secret));
        Collections.sort(signList);
        var sign = SHAHelper.SHAEncrypt(String.join("", signList));
        return new ArrayList<>(Arrays.asList(appId,callerId,sign,DateTimeUtil.ToTimestamp(time),DateTimeUtil.ToTimestamp(time),mobile,code));
    }
}
