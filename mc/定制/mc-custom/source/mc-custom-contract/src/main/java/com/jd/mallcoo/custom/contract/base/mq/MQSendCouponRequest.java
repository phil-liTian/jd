package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQSendCouponRequest implements ICustomValidate {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    public Long MallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    public Long UserID;

    /**
     * 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
     */
    @JsonProperty("VCode")
    public String VCode;
    /**
     * 券规则编号
     */
    @JsonProperty("RuleNo")
    public String RuleNo;

    /**
     * 券投放渠道枚举
     */
    @JsonProperty("ChannelEnumValue")
    public Integer ChannelEnumValue;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    public String ThirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    public String ThirdPartyItemID;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    public String BussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    public String TraceID;


    /**
     * 卡券规则ID
     */
    @JsonProperty("CardVoucherRuleID")
    public Long CardVoucherRuleID;
    /**
     * 发放时间
     */
    @JsonProperty("SendTime")
    public String SendTime;
    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    public String Name;
    /**
     * 卡券类型
     */
    @JsonProperty("Type")
    public Integer Type;
    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    public String EnableTime;
    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    public String OverdueTime;
    /**
     * 单张成本[元]
     */
    @JsonProperty("SingleCosts")
    public double SingleCosts;
    /**
     * 单张补贴
     */
    @JsonProperty("Subsidy")
    public double Subsidy;


    @Override
    public String validate() {
        return null;
    }
}
