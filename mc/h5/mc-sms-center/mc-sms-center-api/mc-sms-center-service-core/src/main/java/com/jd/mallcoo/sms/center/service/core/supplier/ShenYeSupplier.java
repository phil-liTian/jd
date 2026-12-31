package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.enums.SmsType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/9/16
 */
@Component("ShenYeSupplier")
public class ShenYeSupplier extends DefaultSupplier {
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
        var timestamp = DateTimeUtil.format(time,"yyyyMMdd");
        for (SmsNonstandardArg smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
            if (smsNonstandardArg.getName().equals("token")) {
                param.add(Md5Helper.StrToMd5AllToLower(smsSetting.getUserId() + smsSetting.getPassword() + "InsertSignDownSms" + timestamp));
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                    content = UrlHelper.urlEncode(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncode(content);
                }
                param.add(content);
            } else if (smsNonstandardArg.getName().equals("帐号")) {
                param.add(smsSetting.getUserId());
            }  else if (smsNonstandardArg.getName().equals("手机号")) {
                if(smsSetting.getSmsType()== SmsType.International){
                    param.add("00"+mobile);
                }else{
                    param.add(mobile);
                }
            } else if (smsNonstandardArg.getName().equals("验证码")) {
                param.add(getCode(content));
            }else {
                param.add(smsNonstandardArg.getValue());
            }
        }
        return param;
    }

}
