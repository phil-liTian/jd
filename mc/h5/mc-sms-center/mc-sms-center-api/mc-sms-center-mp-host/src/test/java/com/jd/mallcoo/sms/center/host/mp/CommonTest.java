package com.jd.mallcoo.sms.center.host.mp;

import com.jd.mallcoo.sms.center.mp.contract.request.EnumConfigRequest;
import com.jd.mallcoo.sms.center.mp.core.service.CommonService;
import org.junit.Assert;
import org.junit.Test;

/**
 * @author lxq
 * @date 2023-05-19
 */
public class CommonTest {
    @Test
    public void getEnumConfig(){
        EnumConfigRequest request =new EnumConfigRequest();
        request.setClassName("SmsSendTypeEnum,SMSInterfaceType");
        CommonService commonService=new CommonService();
        var result=commonService.getEnumDataDict(request);
        Assert.assertNotNull(result.getBizCode()==1);
    }
}
