package com.jd.paas.custom.task.core.service;

import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.paas.custom.common.utils.JsonUtil;
import com.jd.paas.custom.task.core.client.cydyc.CYDYCClient;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityNotifyRequest;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityTicketNotifyRequest;
import com.jd.paas.custom.task.core.client.cydyc.dto.CYDYCMQActivityTicketRefundNotifyRequest;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


@Service
@Slf4j
public class CYDYCService {

    @Autowired
    protected CYDYCClient client;

    public void activitySignNotify(String message) {
        log.info("activitySignNotify:"+message);
        CYDYCMQActivityTicketNotifyRequest request = JsonUtil.string2Obj(message, CYDYCMQActivityTicketNotifyRequest.class);
        if(request == null)
        {
            return;
        }
        client.activitySignNotify(request);
    }


    public void activityCancelNotify(String message) {
        log.info("activityCancelNotify:"+message);
        CYDYCMQActivityTicketRefundNotifyRequest  request = JsonUtil.string2Obj(message, CYDYCMQActivityTicketRefundNotifyRequest.class);
        if(request == null)
            return;
        client.activityCancelNotify(request);
    }


    public void activityNotify(String message) {
        log.info("activityNotify:"+message);
        CYDYCMQActivityNotifyRequest  request = JsonUtil.string2Obj(message, CYDYCMQActivityNotifyRequest.class);
        if(request == null)
            return;
        client.activityNotify(request);
    }
}
