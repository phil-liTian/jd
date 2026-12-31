package com.jd.mallcoo.custom.contract.base;

import cn.hutool.core.util.StrUtil;

import java.util.Map;

public class SendMsgV2Request extends BaseMallIDRequest {

    private String Event;
    private Map<String, String> Parameters;

    private String CardNo;
    private String Mobile;


    public String getEvent() {
        return Event;
    }

    public void setEvent(String event) {
        Event = event;
    }

    public Map<String, String> getParameters() {
        return Parameters;
    }

    public void setParameters(Map<String, String> parameters) {
        Parameters = parameters;
    }

    public String getCardNo() {
        return CardNo;
    }

    public void setCardNo(String cardNo) {
        CardNo = cardNo;
    }

    public String getMobile() {
        return Mobile;
    }

    public void setMobile(String mobile) {
        Mobile = mobile;
    }

    @Override
    public String validate() {
        if (StrUtil.isBlank(CardNo) && StrUtil.isBlank(Mobile)) {
            return "会员卡号和手机号必填一个";
        }
        if (StrUtil.isBlank(Event)) {
            return "事件错误";
        }
        if (Parameters == null) {
            return "参数错误";
        }
        return super.validate();
    }
}
