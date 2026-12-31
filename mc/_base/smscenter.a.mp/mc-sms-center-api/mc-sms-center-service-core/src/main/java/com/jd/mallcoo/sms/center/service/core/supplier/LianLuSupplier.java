package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.UrlHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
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
@Qualifier("lianLuSupplier")
public class LianLuSupplier extends DefaultSupplier {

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

        List<String> param = new ArrayList<>();
        LocalDateTime time = LocalDateTime.now();
        var timestamp = DateTimeUtil.ToTimestampMs(time);
        List<SmsNonstandardArg> smsNonstandardArgs = smsSetting.getSmsNonstandard().getSmsNonstandardArgs();
        for (SmsNonstandardArg smsNonstandardArg : smsNonstandardArgs) {

            if (smsNonstandardArg.getName().equals("企业ID")) {
                param.add(smsSetting.getCompanyId());
            } else if (smsNonstandardArg.getName().equals("短信内容")) {
                content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);
                if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                    content = UrlHelper.urlEncode(content, smsSetting.getSmsNonstandard().getContentEncoding());
                } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                    content = UrlHelper.urlEncode(content);
                }
                param.add(content);
            } else if (smsNonstandardArg.getName().equals("账号")) {
                param.add(smsSetting.getUserId());

            } else if (smsNonstandardArg.getName().equals("签名")) {
                param.add("【" + smsSetting.getSign() + "】");
            } else if (smsNonstandardArg.getName().equals("时间戳")) {
                param.add(timestamp);
            } else if (smsNonstandardArg.getName().equals("手机号")) {
                if (smsSetting.getSmsSendType() == SmsSendTypeEnum.MARKETING_SMS) {
                    param.add(JsonUtil.obj2String(mobile.split(",")));
                } else {
                    param.add(mobile);
                }
            } else if (smsNonstandardArg.getName().equals("数字签名")) {
                String signStr = "AppId=" + smsSetting.getUserId() + "&MchId=" + smsSetting.getCompanyId() + "&SignName=" + "【" + smsSetting.getSign() + "】" + "&SignType=" + "MD5" + "&TimeStamp=" + timestamp + "&Type=1&Version=" + "1.1.0" + "&key=" + smsSetting.getPassword();
                param.add(Md5Helper.StrToMd5AllToUpper(signStr));
            } else {
                param.add(smsNonstandardArg.getValue());
            }
        }
        return param;
    }
}
