package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.fasterxml.jackson.annotation.JsonProperty;

public class NewBindCardPara extends XingHeBasePara{
    /**
     * 绑定卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 卡密码
     */
    @JsonProperty("CardPwd")
    private String cardPwd;

    /**
     * 类型
     */
    @JsonProperty("BindType")
    private String bindType;

    /**
     * 真实姓名
     */
    @JsonProperty("RealName")
    private String realName;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardPwd() {
        return cardPwd;
    }

    public void setCardPwd(String cardPwd) {
        this.cardPwd = cardPwd;
    }

    public String getBindType() {
        return bindType;
    }

    public void setBindType(String bindType) {
        this.bindType = bindType;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }
}
