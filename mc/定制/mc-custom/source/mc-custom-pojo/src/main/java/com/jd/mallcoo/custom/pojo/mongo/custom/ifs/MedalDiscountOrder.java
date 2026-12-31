package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-06-30
 * 勋章折扣订单
 */
@Document(collection = "IFSMedalDiscountOrder")
public class MedalDiscountOrder extends BaseIDEntity {
    /**
     * 模块
     * 1：活动
     * 2:积分换礼
     */
    @Field("Module")
    private int  module;
    /**
     * 订单号
     */
    @Field("OrderNo")
    private String orderNo;
    /**
     * 规则ID
     */
    @Field("RuleId")
    private long ruleId;
    /**
     * 规则名称
     */
    @Field("RuleName")
    private String ruleName;
    /**
     * 业务ID
     */
    @Field("BusinessId")
    private long businessId;
    /**
     * 业务标题
     */
    @Field("BusinessTitle")
    private String  businessTitle;
    /**
     *业务订单ID
     */
    @Field("BusinessOrderNo")
    private String businessOrderNo;
    /**
     * 勋章折扣详情
     */
    @Field("MedalDiscounts")
    private List<MedalDiscount> medalDiscounts;

    /**
     * 总共抵扣
     */
    @Field("AllBonus")
    private  long allBonus;
    /**
     * 积分
     */
    @Field("Bonus")
    private long bonus;
    /**
     * 折扣积分
     */
    @Field("DisCountBonus")
    private long disCountBonus;
    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field("CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;
    /**
     * 状态
     * 1：正常
     * -1：撤销
     */
    @Field("Status")
    private Integer status;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;
    /**
     * 外部ID
     */
    @Field(value = "RefId")
    private  String refId;
    /**
     * 优惠ID
     */
    @Field(value = "RightId")
    private String rightId;

    public long getAllBonus() {
        return allBonus;
    }

    public void setAllBonus(long allBonus) {
        this.allBonus = allBonus;
    }

    public String getRightId() {
        return rightId;
    }

    public void setRightId(String rightId) {
        this.rightId = rightId;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public long getRuleId() {
        return ruleId;
    }

    public void setRuleId(long ruleId) {
        this.ruleId = ruleId;
    }

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public int getModule() {
        return module;
    }

    public void setModule(int module) {
        this.module = module;
    }

    public long getBusinessId() {
        return businessId;
    }

    public void setBusinessId(long businessId) {
        this.businessId = businessId;
    }

    public String getBusinessTitle() {
        return businessTitle;
    }

    public void setBusinessTitle(String businessTitle) {
        this.businessTitle = businessTitle;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public List<MedalDiscount> getMedalDiscounts() {
        return medalDiscounts;
    }

    public void setMedalDiscounts(List<MedalDiscount> medalDiscounts) {
        this.medalDiscounts = medalDiscounts;
    }

    public long getBonus() {
        return bonus;
    }

    public void setBonus(long bonus) {
        this.bonus = bonus;
    }

    public long getDisCountBonus() {
        return disCountBonus;
    }

    public void setDisCountBonus(long disCountBonus) {
        this.disCountBonus = disCountBonus;
    }
}
