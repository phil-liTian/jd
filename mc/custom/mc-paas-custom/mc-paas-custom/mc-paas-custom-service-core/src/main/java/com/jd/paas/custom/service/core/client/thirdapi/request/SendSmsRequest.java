package com.jd.paas.custom.service.core.client.thirdapi.request;

import java.util.List;

public class SendSmsRequest {
    public SendSmsRequest(){

    }
    public SendSmsRequest(Long mallID, String mobile, List<String> mobiles, String message, Integer e, String source, Integer smsSendType) {
        MallID = mallID;
        Mobile = mobile;
        Mobiles = mobiles;
        Message = message;
        this.e = e;
        Source = source;
        SmsSendType = smsSendType;
    }

    public Long MallID;
    public String Mobile;
    public List<String> Mobiles;
    public String Message;
    public Integer e;
    public String Source;
    public Integer SmsSendType;
}
