package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.core.annotation.Screening;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
public class JialeService extends ServiceBase {

    @Screening("batchCreate")
    public Boolean MQOpenOrBindingMallCard(MQOpenOrBindingMallCardModel request) {
        var user = getCurrUser(new BaseUserIdRequest() {{
            setMallID(request.getMallID());
            setUserId(request.getUID());
        }});
        String name = user.getUserName();
        if (name == null || name.isEmpty()) {
            name = user.getNickName();
        }
        String finalName = name;
        var batchCreateResp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("batchCreate");
            setArgs(new ArrayList<>() {{
                add(finalName);
                add(request.getMobile());
                add(DateTimeUtil.getLocalDateTimeToStr(request.getTime_CreateTime(), null));
            }});
        }});
        return batchCreateResp.success();
    }
}
