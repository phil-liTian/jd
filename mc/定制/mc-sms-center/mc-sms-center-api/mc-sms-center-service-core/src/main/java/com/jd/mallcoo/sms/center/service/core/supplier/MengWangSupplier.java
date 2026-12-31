package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SMSInterfaceType;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.ExtendHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.nio.charset.Charset;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-17
 * 梦网平台
 */
@Component
@Qualifier("mengWangSupplier")
public class MengWangSupplier extends DefaultSupplier {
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
     * @return
     */
    public List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) {
        try {
            List<String> param = new ArrayList<>();
            LocalDateTime time = LocalDateTime.now();
            var timestamp = time.format(DateTimeFormatter.ofPattern("MMddHHmmss"));
            for (var smsNonstandardArg : smsSetting.getSmsNonstandard().getSmsNonstandardArgs()) {
                if (smsNonstandardArg.getName().equals("密码")) {
                    param.add(ExtendHelper.MD5Encrypt(MessageFormat.format("{0}00000000{1}{2}", smsSetting.getUserId(), smsSetting.getPassword(), timestamp), 32));
                } else if (smsNonstandardArg.getName().equals("短信内容")) {
                    if (StringUtils.isEmpty(smsSetting.getSmsNonstandard().getSmsContentTemplate())) {
                        param.add("");
                    } else {
                        content = MessageFormat.format(smsSetting.getSmsNonstandard().getSmsContentTemplate(), content);

                        if (!StringUtils.isEmpty(smsSetting.getSmsNonstandard().getContentEncoding())) {
                            content = ExtendHelper.getEncode(content, Charset.forName(smsSetting.getSmsNonstandard().getContentEncoding()));
                        } else if (smsSetting.getSmsNonstandard().getSmsInterfaceType() == SMSInterfaceType.HTTP_GET) {
                            content = ExtendHelper.getEncode(content, Charset.defaultCharset());
                        }
                        param.add(content);
                    }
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
        } catch (Exception ex) {
            throw new AllowException("初始化调用参数失败：" + ex.getMessage());
        }
    }
}
