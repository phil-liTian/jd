package com.jd.mallcoo.sms.center.service.core.supplier;

import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.encryptHelper.Md5Helper;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.core.Utils.HttpHelper;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

/**
 * @author liuxiaoqing45
 * @date 2023-12-20
 */
@Component("BeiJingGuoMaoSupplier")
public class BeiJingGuoMaoSupplier extends DefaultSupplier {
    /**
     * 创建链接
     *
     * @param smsSetting
     * @param mobile
     * @param content
     * @return
     */
    @Override
    public void connect(HttpHelper http, SmsSetting smsSetting, String content, String mobile) {
        try {
            super.connect(http, smsSetting, content, mobile);
            if (!CollectionUtils.isEmpty(http.parameter)) {
                http.parameter.set(5,
                        Md5Helper.StrToMd5AllToLower(
                                smsSetting.getUserId() +
                                        smsSetting.getPassword() +
                                        http.parameter.get(1) +
                                        http.parameter.get(4) +
                                        http.parameter.get(3)
                        ));
                http.data=http.data.replace("北京国贸身份验证hash", http.parameter.get(5));
            }
        }catch (Exception ex){
            throw new AllowException("解析请求值失败：" + ex.getMessage());
        }
    }
}
