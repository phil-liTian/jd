package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 绿色积分变更记录
 * @author liuxiaoqing45
 * @date 2022-08-04
 */
@Document(collection = "XTDGreenIntegralChangeRecord")
public class GreenIntegralChangeRecord extends BaseIDEntity {
    /**
     * 商场名称
     */
    @Field(value = "MallName")
    private String mallName;
    /**
     * 集团ID
     */
    @Field(value = "GroupId")
    private Long groupId;
    /**
     * 用户ID
     */
    @Field(value = "UserId")
    private long userId;
    /**
     * 会员卡号
     */
    @Field(value = "CardNo")
    private String cardNo;
    /**
     * 手机号
     */
    @Field(value = "Mobile")
    private String mobile;
    /**
     * 积分类型
     * 1：消费绿心，
     * 2：iTiandi积分兑换，
     * 3:公益捐赠
     *4:任务奖励
     * 5:礼品兑换
     * 6：活动扣减
     */
    @Field(value = "Type")
    private Integer type;
    /**
     * 积分
     */
    @Field(value = "Integral")
    private long integral;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;
    /**
     * 状态
     * -2:回滚
     * -1:失败
     * 0:正在处理
     * 1:正常积分
     */
    @Field(value = "Status")
    private Integer status;
    /**
     * 原因
     */
    @Field(value = "Reason")
    private String reason;
    /**
     * 外部ID
     */
    @Field(value = "RefId")
    private String refId;
    /**
     * 回滚原因
     */
    @Field(value = "RollBackRemarks")
    private String rollBackRemarks;
    /**
     * 积分时间
     */
    @Field(value = "TradeTime")
    private LocalDateTime tradeTime;
    /**
     * 人工调整明细
     */
    @Field(value = "ManualOperate")
    private OperateLog manualOperate;

    public OperateLog getManualOperate() {
        return manualOperate;
    }

    public void setManualOperate(OperateLog manualOperate) {
        this.manualOperate = manualOperate;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public String getRollBackRemarks() {
        return rollBackRemarks;
    }

    public void setRollBackRemarks(String rollBackRemarks) {
        this.rollBackRemarks = rollBackRemarks;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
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

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getIntegral() {
        return integral;
    }

    public void setIntegral(long integral) {
        this.integral = integral;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getReason() {
        return reason;
    }

    public void setReason(String reason) {
        this.reason = reason;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
}
