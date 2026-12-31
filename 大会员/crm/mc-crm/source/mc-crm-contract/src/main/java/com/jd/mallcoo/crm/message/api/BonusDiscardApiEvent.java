package com.jd.mallcoo.crm.message.api;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.common.encode.UrlEncode;

/**
 * 积分作废 API 事件
 *
 * @author yuanchengman
 * @date 2021-03-15
 */
public class BonusDiscardApiEvent extends BaseApiMsg {
    /**
     * 积分申请单号
     */
    @JsonProperty("RefID")
    private String refId;
    /**
     * 积分类型
     */
    @JsonProperty("BonusAction")
    private int bonusAction;
    /**
     * 作废原因（注：中文需编码，编码格式为：UTF-8）
     */
    @JsonProperty("Desc")
    @UrlEncode
    private String remark;
    /**
     * 会员Id
     */
    @JsonProperty("CardRefID")
    private String userId;

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public int getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(int bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }
}
