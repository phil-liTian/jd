package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
@Component
@Qualifier("kuaiJiaYiSupplier")
public class KuaiJiaYiSupplier extends DefaultSupplier {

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
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException {
        List<String> param =new ArrayList<>();
        LocalDateTime time = LocalDateTime.now();
        var timestamp = DateTimeUtil.format(time,"MMddHHmmss");
        for (SmsNonstandardArg smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
            if (smsNonstandardArg.getName().equals("密码")) {
                param.add(Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + smsSetting.getPassword() + "00000000" + timestamp));
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                if (!smsSetting.getSmsNonstandard().getContentEncoding().isBlank()) {
                    content = UrlHelper.urlEncode(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncode(content);
                }
                param.add(content);
            } else if (smsNonstandardArg.getName().equals("账号")) {
                param.add(smsSetting.getUserId());
            } else if (smsNonstandardArg.getName().equals("时间戳")) {
                param.add(timestamp);
            } else if (smsNonstandardArg.getName().equals("手机号")) {
                param.add(mobile);
            } else {
                param.add(smsNonstandardArg.getValue());
            }
        }
        return param;
    }
}
