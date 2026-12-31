package com.jd.mallcoo.crm.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberStrong;
import com.jd.mallcoo.crm.contract.request.consume.SerialNumberWeak;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

public class ReturnConsumeForOpenRequest {
    /**
     * 强流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
     */
    public SerialNumberStrong serialNumberStrong;
    /**
     * 弱流水号方式 SerialNumberStrong和SerialNumberWeak选填一个
     */
    public SerialNumberWeak serialNumberWeak;
    /**
     * 用户ID
     */
    public long userId;
    /**
     * 用户外部编号
     */
    public String userRefId;
    /**
     * 退货金额
     */
    public BigDecimal returnAmount;
    /**
     * 消费积分记录关联Id
     */
    public long consumeBonusHistoryId;
    /**
     * 积分差价
     */
    public BigDecimal bonusAmountDifference;
    /**
     * 是否已经补差价
     */
    public boolean isAmountDifference;
    /**
     * 当前处理的退单ID
     */
    public long currentReturnId;
    /**
     * 修改人ID
     */
    public long updatorId;
    /**
     * 修改人
     */
    public String updator;
    /**
     * 外部退货单号
     */
    public String returnSerialNo;
    /**
     * 渠道(1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|7:买单|8:云闪付)
     */
    public int channel;
    /**
     * 第三方Id
     */
    public String thirdPartyId;
    /**
     * 第三方名称
     */
    public String thirdPartyName;
    /**
     * 备注
     */
    @JsonProperty("Remarks")
    public String remark;
    /**
     * 预计算
     */
    @JsonProperty("IsOnlyCheck")
    public Boolean onlyCheck;

    /**
     * 判断是否在需要补差价时允许退：true代表是，false代表不是
     */
    @JsonProperty("IsDifferenceReturn")
    public boolean isDifferenceReturn;

    /**
     * 支付明细
     */
    public List<ConsumePayCModel> consumePay;
}
