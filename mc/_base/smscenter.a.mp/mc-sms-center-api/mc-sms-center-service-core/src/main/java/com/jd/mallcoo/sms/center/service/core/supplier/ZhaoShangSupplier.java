package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.SHAHelper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsNonstandardArg;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
@Component("ZhaoShangSupplier")
public class ZhaoShangSupplier extends DefaultSupplier{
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
        LocalDateTime nowTime = LocalDateTime.now();
        var timestamp = DateTimeUtil.ToTimestampMs(nowTime);
        var params=content.split(",");
        List<SmsNonstandardArg> smsNonstandardArgs = smsSetting.getSmsNonstandard().getSmsNonstandardArgs();
        for (SmsNonstandardArg smsNonstandardArg : smsNonstandardArgs) {
            switch (smsNonstandardArg.getName()) {
                case "HSSJ_Sign_Common":
                    var configs = smsNonstandardArg.getValue().split("_");
                    if (configs.length != 3)
                        param.add("");
                    else {
                        var signList = new ArrayList<>(Arrays.asList(DateTimeUtil.ToTimestamp(nowTime),
                                DateTimeUtil.ToTimestamp(nowTime),
                                configs[0],
                                configs[1],
                                configs[2]));

                        Collections.sort(signList);
                        param.add(SHAHelper.SHAEncrypt(String.join("", signList)));
                    }
                    break;
                case "HSSJ_Nonce":
                    param.add(DateTimeUtil.ToTimestamp(nowTime));
                    break;
                case "HSSJ_Content":
                    param.add(getCode(content));
                    break;
                case "参数一"://真正时间戳，精确到秒
                    param.add(params[0]);
                    break;
                case "参数二"://真正时间戳，精确到秒
                    param.add(params[1]);
                    break;
                case "手机号":
                    param.add(mobile);
                    break;
                default:
                    param.add(smsNonstandardArg.getValue());
            }
        }
        return param;
    }
}
