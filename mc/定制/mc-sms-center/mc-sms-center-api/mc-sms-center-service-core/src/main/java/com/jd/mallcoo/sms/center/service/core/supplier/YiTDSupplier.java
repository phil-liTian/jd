package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.stereotype.Component;

import java.util.ArrayList;
import java.util.Arrays;

/**
 * @author liuxiaoqing45
 * @date 2024-01-03
 */
@Component("YiTDSupplier")
public class YiTDSupplier extends  DefaultSupplier{
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            super.connect(http, smsSetting, content, mobile);
            http.headers=new ArrayList<>(Arrays.asList("userid:"+smsSetting.getCompanyId(),"account:"+smsSetting.getUserId(),"password:"+ Md5Helper.StrToMd5AllToLower(smsSetting.getPassword())));
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }
}
