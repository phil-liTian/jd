package com.jd.mallcoo.custom.core.service.comm;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.SendMsgRequest;
import com.jd.mallcoo.custom.contract.base.SendMsgV2Request;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetUserRequest;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

@Service
public class MessageService extends ServiceBase {

    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private ClientUser clientUser;

    public Boolean sendMsg(SendMsgRequest request) {
        var userid = 0L;
        if (request.getCardNo() != null) {
            var mallcardData = clientUser.getMallCard(new GetMallCardRequest() {{
                setMallID(request.getMallID());
                setCardNO(request.getCardNo());
            }});
            if (mallcardData.getCode() == 1) {
                userid = mallcardData.getData().getUID();
            }
        }
        if (userid == 0) {
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
            if (userData.getCode() == 1) {
                userid = userData.getData().getID();
            }
        }
        if (userid == 0) {
            throw new BizException(0, "未找到用户");
        }
        var sendRequest = new SendMessageRequest();
        sendRequest.Module = "custombusiness";
        sendRequest.Event = request.getEvent();
        sendRequest.Parameters = request.getParameters();
        sendRequest.MallId = request.getMallID();
        var userAuth = new UserAuth();
        userAuth.UserId = userid;
        userAuth.UserType = 1;
        sendRequest.UserAuth = userAuth;
        var data = messageCenterClient.sendMessage(sendRequest);
        return data.getCode() == 1;
    }


    public Boolean sendMsgV2(SendMsgV2Request request) {
        var userid = 0L;
        if (request.getCardNo() != null) {
            var mallcardData = clientUser.getMallCard(new GetMallCardRequest() {{
                setMallID(request.getMallID());
                setCardNO(request.getCardNo());
            }});
            if (mallcardData.getCode() == 1) {
                userid = mallcardData.getData().getUID();
            }
        }
        if (userid == 0) {
            var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), 0));
            if (userData.getCode() == 1) {
                userid = userData.getData().getID();
            }
        }
        if (userid == 0) {
            throw new BizException(0, "未找到用户");
        }
        var sendRequest = new SendMessageRequest();
        sendRequest.Module = "custombusiness";
        sendRequest.Event = request.getEvent();
        sendRequest.Parameters = request.getParameters();
        sendRequest.MallId = request.getMallID();
        var userAuth = new UserAuth();
        userAuth.UserId = userid;
        userAuth.UserType = 1;
        sendRequest.UserAuth = userAuth;
        var data = messageCenterClient.sendMessage(sendRequest);
        return data.getCode() == 1;
    }
}
