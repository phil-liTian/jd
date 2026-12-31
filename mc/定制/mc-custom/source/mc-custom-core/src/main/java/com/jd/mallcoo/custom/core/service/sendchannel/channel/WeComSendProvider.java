package com.jd.mallcoo.custom.core.service.sendchannel.channel;
import com.jd.mallcoo.custom.common.enums.message.MsgTypeEnum;
import com.jd.mallcoo.custom.core.client.dto.BaseResponseModel;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.TextDto;
import com.google.common.collect.Lists;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.TextCardDto;

import com.jd.mallcoo.custom.core.client.enterprisewx.ClientEnterpriseWx;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.WeComResponseModel;
import com.jd.mallcoo.custom.core.client.enterprisewx.dto.WecomSendRequest;
import com.jd.mallcoo.custom.core.service.sendchannel.ISendProvider;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendParamDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.SendResultDto;
import com.jd.mallcoo.custom.core.service.sendchannel.dto.TemplateDto;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Optional;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 10:56
 * @desc : 文件描述
 */
@Service("SendProvider_1")
public class WeComSendProvider implements ISendProvider {
    @Autowired
    private ClientEnterpriseWx clientEnterpriseWx;
    @Override
    public String parameterCheck(String input) {
        return input;
    }

    @Override
    public SendResultDto send(SendParamDto sendParam) {
        SendResultDto sendResultDto = new SendResultDto();
        sendResultDto.setSuccess(true);

        WecomSendRequest wecomSendRequest = new WecomSendRequest();
        wecomSendRequest.setMallId(sendParam.getMallId());
        TemplateDto template = sendParam.getTemplate();

        if(template.getMsgType() == MsgTypeEnum.Card.getCode()){
            wecomSendRequest.setMsgType("textcard");
            TextCardDto textCardDto = new TextCardDto();
            textCardDto.setDescription(template.getContent());
            textCardDto.setTitle(template.getTitle());
            textCardDto.setUrl(template.getUrl());
            wecomSendRequest.setTextCard(textCardDto);
        }
        else{
            wecomSendRequest.setMsgType("text");
            TextDto textDto = new TextDto();
            textDto.setContent(template.getContent());
            wecomSendRequest.setText(textDto);
        }
        ArrayList<String> toUsers = new ArrayList<>();
        toUsers.add(sendParam.getReceiver().getReceiverId());
        wecomSendRequest.setToUsers(toUsers);
        try {
            BaseResponseModel<WeComResponseModel> send_res = clientEnterpriseWx.Send(wecomSendRequest);
            if(send_res.getCode() != 1 || send_res.getData().getCode() != 1){
                sendResultDto.setSuccess(false);
                if(StringUtils.isNotBlank(send_res.getMessage()))
                    sendResultDto.setMessage(send_res.getMessage());
                else{
                    sendResultDto.setMessage(send_res.getData().getMessage());
                }
            }
        } catch (Exception e) {
            sendResultDto.setSuccess(false);
            sendResultDto.setMessage(e.getMessage());
        }
        return sendResultDto;
    }
}
