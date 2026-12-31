package com.jd.mallcoo.custom.contract.dto.hj;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

public class CreateReveiveInfoOrderRequest extends BaseUserIdRequest {
    /**
     * 数据id
     */
    private  Long reveiveInfoId;
    /**
     * 会员卡id
     */
    private  Long cardTypeID;
    /**
     * 0：积分
     * 1：金额
     */
    private Integer quotaType;
    /**
     * 份数
     */
    private  Integer count;
    /**
     * 额总数
     */
    private Double total;
    /**
     * 联系人
     */
    private String contacts;
    /**
     * 联系人电话
     */
    private String telephone;

    private String callbackUrl;

    public String getCallbackUrl() {
        return callbackUrl;
    }

    public void setCallbackUrl(String callbackUrl) {
        this.callbackUrl = callbackUrl;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public Double getTotal() {
        return total;
    }

    public void setTotal(Double total) {
        this.total = total;
    }

    public Long getReveiveInfoId() {
        return reveiveInfoId;
    }

    public void setReveiveInfoId(Long reveiveInfoId) {
        this.reveiveInfoId = reveiveInfoId;
    }

    public Long getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Long cardTypeID) {
        this.cardTypeID = cardTypeID;
    }


    public Integer getQuotaType() {
        return quotaType;
    }

    public void setQuotaType(Integer quotaType) {
        this.quotaType = quotaType;
    }

    public String getContacts() {
        return contacts;
    }

    public void setContacts(String contacts) {
        this.contacts = contacts;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }
}
