package com.jd.mallcoo.custom.mpcore.client.thirdApi;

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

    public Long getMallID() {
        return MallID;
    }

    public void setMallID(Long mallID) {
        MallID = mallID;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    public List<String> getMobiles() {
        return Mobiles;
    }

    public void setMobiles(List<String> mobiles) {
        Mobiles = mobiles;
    }

    public String getMessage() {
        return Message;
    }

    public void setMessage(String message) {
        Message = message;
    }

    public Integer getE() {
        return e;
    }

    public void setE(Integer e) {
        this.e = e;
    }

    public String getSource() {
        return Source;
    }

    public void setSource(String source) {
        Source = source;
    }

    public Integer getSmsSendType() {
        return SmsSendType;
    }

    public void setSmsSendType(Integer smsSendType) {
        SmsSendType = smsSendType;
    }
}
