package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.enums.SmsSendTypeEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.DateTimeUtil;
import com.jd.mallcoo.sms.center.common.utils.GuidUtil;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.stereotype.Component;

import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-17
 */
@Component
@Qualifier("zhuTongSupplier")
public class ZhuTongSupplier extends DefaultSupplier{
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            http.setParameter(getSendRequestParameter(smsSetting,mobile,content));
        }catch (Exception ex){
            throw new AllowException("解析返回值失败：" + ex.getMessage());
        }
    }
    private List<String> getSendRequestParameter(SmsSetting smsSetting, String mobile, String content) throws NoSuchAlgorithmException {
        var uuid = GuidUtil.NewGuid();
        var timestamp =DateTimeUtil.ToTimestamp(LocalDateTime.now());
        var vCode = "";
        //验证码短信示例
        ///"尊敬的用户，您的验证码是xxxx，30分钟内有效。为保障账户安全，请勿泄露。";
        //提取验证码内容
        if (smsSetting.getSmsSendType()== SmsSendTypeEnum.VERIFY_SMS)
        {
            vCode = getCode(content);
        }
        var password=Md5Helper.StrToMd5AllToLower(smsSetting.getPassword());
        List<String> param = new ArrayList<>(Arrays.asList(
            smsSetting.getUserId(),
                Md5Helper.StrToMd5AllToLower((password+timestamp)),
            timestamp,
            mobile,
            content,
                vCode
                ));
        return param;
    }
}
