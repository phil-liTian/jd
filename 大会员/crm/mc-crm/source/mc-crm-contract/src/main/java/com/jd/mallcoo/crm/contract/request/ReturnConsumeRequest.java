package com.jd.mallcoo.crm.contract.request;

import com.jd.mallcoo.crm.contract.request.consume.ConsumePayCModel;

import javax.validation.constraints.Min;
import java.math.BigDecimal;
import java.util.List;

public class ReturnConsumeRequest {
    public ReturnConsumeRequest() {
        this.channel = 1;
    }

    @Min(1)
    public long projectId;
    /**
     * 用户ID
     */
    @Min(1)
    public long userId;
    /**
     * 退货金额
     */
    public BigDecimal returnAmount;
    /**
     * 交易ID
     */
    public String tradeId;
    /**
     * 消费积分记录关联ID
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
    public Integer channel;
    /**
     * 第三方ID
     */
    public String thirdPartyId;
    /**
     * 第三方名称
     */
    public String thirdPartyName;
    /**
     * 备注
     */
    public String remark;
    /**
     * 预计算
     */
    public boolean onlyCheck;
    /**
     * 判断是否在需要补差价时允许退：true代表是，false代表不是
     */
    public boolean isDifferenceReturn;


    /**
     * 支付明细
     */
    public List<ConsumePayCModel> consumePay;
}
