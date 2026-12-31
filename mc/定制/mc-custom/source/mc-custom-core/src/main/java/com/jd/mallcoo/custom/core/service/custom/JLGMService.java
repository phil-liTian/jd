package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserSNSInfoRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
public class JLGMService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;

    public Boolean UpdateVipOpenId(MQUserLogin request) {
        var userMallcardRequest = new BaseUserIdRequest() {{
            setMallID(request.MallID);
            setUserId(request.UserID);
        }};
        var user = getUserSNSInfo(userMallcardRequest, 3);
        var mallcard = getMallcard(userMallcardRequest, true);
        var respData = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("UpdateVipOpenId");
            setArgs(new ArrayList<>() {{
                add(mallcard.getRefID());
                add(user.WxMiniOpenID==null?user.OpenID:user.WxMiniOpenID);
            }});
        }});
        return respData.getCode() == 1;
    }
}
