package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;
import com.jd.mallcoo.crm.enums.SyncStateEnum;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * <p>
 * 退货退积分记录单
 * </p>
 *
 * @author zzc
 * @since 2020-09-16
 * 查询索引：group_id + biz_status + project_id
 *         group_id + biz_status + cons_bonus_history_id
 *         group_id + biz_status + current_return_id
 */
@TableName("return_bonus_history")
public class ReturnBonusHistory implements Serializable {

    private static final long serialVersionUID = 1L;

    public ReturnBonusHistory() {
        syncState = SyncStateEnum.PROCESSING.getCode();
        bonusSyncState = SyncStateEnum.PROCESSING.getCode();
        orderStartTime = LocalDateTime.now();
    }

    /**
     * 主键
     */
    @TableId(value = "id", type = IdType.AUTO)
    private Long id;

    /**
     * 集团ID
     */
    @TableField("group_id")
    private Long groupId;

    /**
     * 会员池id
     */
    @TableField("member_pool_id")
    private Long memberPoolId;

    /**
     * 积分池ID from businesspool id
     */
    @TableField("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目
     */
    @TableField("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @TableField("user_id")
    private Long userId;

    /**
     * 商户ID
     */
    @TableField("shop_id")
    private Long shopId;

    /**
     * 商户名称
     */
    @TableField("shop_name")
    private String shopName;

    /**
     * 会员卡号
     */
    @TableField("card_no")
    private String cardNo;

    /**
     * 用户手机号
     */
    @TableField("mobile")
    private String mobile;

    /**
     * 商户编号
     */
    @TableField("shop_code")
    private String shopCode;

    /**
     * 业态ID
     */
    @TableField("commercial_type_id")
    private Integer commercialTypeId;

    /**
     * 业态名称
     */
    @TableField("commercial_type_name")
    private String commercialTypeName;

    /**
     * 消费金额
     */
    @TableField("consume_amount")
    private BigDecimal consumeAmount;

    /**
     * 交易时间
     */
    @TableField("trade_time")
    private LocalDateTime tradeTime;

    /**
     * 退金额
     */
    @TableField("return_amount")
    private BigDecimal returnAmount;

    /**
     * 是否已经补差价 0:否|1:是
     */
    @TableField("is_amount_difference")
    private Integer isAmountDifference;

    /**
     * 整单异步处理状态 0:未设置|1:处理中|2:成功|3:失败|
     */
    @TableField("sync_state")
    private Integer syncState;

    /**
     * 单据异常提示
     */
    @TableField("err_msg")
    private String errMsg;

    /**
     * 退单创建时间
     */
    @TableField("order_start_time")
    private LocalDateTime orderStartTime;

    /**
     * 退单完成时间
     */
    @TableField("order_finish_time")
    private LocalDateTime orderFinishTime;

    /**
     * 交易ID
     */
    @TableField("trade_id")
    private String tradeId;

    /**
     * 交易流水号
     */
    @TableField("trade_serial_no")
    private String tradeSerialNo;

    /**
     * 重试执行次数
     */
    @TableField("sync_times")
    private Integer syncTimes;

    /**
     * 外部退货单号
     */
    @TableField("return_serial_no")
    private String returnSerialNo;

    /**
     * 渠道 0:未设置|1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|7:买单|8:云闪付商圈| 9:AI识别拍照积分|14:云闪付支付
     */
    @TableField("channel")
    private Integer channel;

    /**
     * 第三方ID
     */
    @TableField("third_party_id")
    private String thirdPartyId;

    /**
     * 第三方名称
     */
    @TableField("third_party_name")
    private String thirdPartyName;

    /**
     * 当前退单ID
     */
    @TableField("current_return_id")
    private Long currentReturnId;

    /**
     * 消费积分表关联ID
     */
    @TableField("cons_bonus_history_id")
    private Long consBonusHistoryId;

    /**
     * 积分异步处理状态 0:未设置|1:处理中|2:成功|3:失败|
     */
    @TableField("bonus_sync_state")
    private Integer bonusSyncState;

    /**
     * 退积分异常状态码
     */
    @TableField("bonus_err_code")
    private Integer bonusErrCode;

    /**
     * 退积分异常提示
     */
    @TableField("bonus_err_msg")
    private String bonusErrMsg;

    /**
     * 扣除消费积分
     */
    @TableField("comsume_bonus")
    private BigDecimal comsumeBonus;

    /**
     * 实际扣除积分
     */
    @TableField("real_bonus")
    private BigDecimal realBonus;

    /**
     * 积分差值
     */
    @TableField("bonus_difference")
    private BigDecimal bonusDifference;

    /**
     * 积分差价
     */
    @TableField("bonus_amount_difference")
    private BigDecimal bonusAmountDifference;

    /**
     * 是否需要补差价 0:否|1:是
     */
    @TableField("is_bonus_need_difference")
    private Integer isBonusNeedDifference;

    /**
     * 作废状态
     */
    @TableField("discard_status")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @TableField("discard_time")
    private LocalDateTime discardTime;

    /**
     * 备注
     */
    @TableField("remark")
    private String remark;

    /**
     * 创建人ID
     */
    @TableField("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @TableField("creater")
    private String creater;

    /**
     * 创建时间
     */
    @TableField("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @TableField("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @TableField("updater")
    private String updater;

    /**
     * 更新时间
     */
    @TableField(value = "update_time", updateStrategy = FieldStrategy.NEVER)
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @TableField("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @TableField("is_delete")
    private Integer isDelete;

    /**
     * 当前卡等级ID
     */
    @TableField("card_type_id")
    private Long cardTypeId;

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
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

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Integer getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Integer commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public BigDecimal getConsumeAmount() {
        return consumeAmount;
    }

    public void setConsumeAmount(BigDecimal consumeAmount) {
        this.consumeAmount = consumeAmount;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public BigDecimal getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(BigDecimal returnAmount) {
        this.returnAmount = returnAmount;
    }

    public Integer getIsAmountDifference() {
        return isAmountDifference;
    }

    public void setIsAmountDifference(Integer isAmountDifference) {
        this.isAmountDifference = isAmountDifference;
    }

    public Integer getSyncState() {
        return syncState;
    }

    public void setSyncState(Integer syncState) {
        this.syncState = syncState;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }

    public LocalDateTime getOrderStartTime() {
        return orderStartTime;
    }

    public void setOrderStartTime(LocalDateTime orderStartTime) {
        this.orderStartTime = orderStartTime;
    }

    public LocalDateTime getOrderFinishTime() {
        return orderFinishTime;
    }

    public void setOrderFinishTime(LocalDateTime orderFinishTime) {
        this.orderFinishTime = orderFinishTime;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public Integer getSyncTimes() {
        return syncTimes;
    }

    public void setSyncTimes(Integer syncTimes) {
        this.syncTimes = syncTimes;
    }

    public String getReturnSerialNo() {
        return returnSerialNo;
    }

    public void setReturnSerialNo(String returnSerialNo) {
        this.returnSerialNo = returnSerialNo;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }

    public String getThirdPartyId() {
        return thirdPartyId;
    }

    public void setThirdPartyId(String thirdPartyId) {
        this.thirdPartyId = thirdPartyId;
    }

    public String getThirdPartyName() {
        return thirdPartyName;
    }

    public void setThirdPartyName(String thirdPartyName) {
        this.thirdPartyName = thirdPartyName;
    }

    public Long getCurrentReturnId() {
        return currentReturnId;
    }

    public void setCurrentReturnId(Long currentReturnId) {
        this.currentReturnId = currentReturnId;
    }

    public Long getConsBonusHistoryId() {
        return consBonusHistoryId;
    }

    public void setConsBonusHistoryId(Long consBonusHistoryId) {
        this.consBonusHistoryId = consBonusHistoryId;
    }

    public Integer getBonusSyncState() {
        return bonusSyncState;
    }

    public void setBonusSyncState(Integer bonusSyncState) {
        this.bonusSyncState = bonusSyncState;
    }

    public Integer getBonusErrCode() {
        return bonusErrCode;
    }

    public void setBonusErrCode(Integer bonusErrCode) {
        this.bonusErrCode = bonusErrCode;
    }

    public String getBonusErrMsg() {
        return bonusErrMsg;
    }

    public void setBonusErrMsg(String bonusErrMsg) {
        this.bonusErrMsg = bonusErrMsg;
    }

    public BigDecimal getComsumeBonus() {
        return comsumeBonus;
    }

    public void setComsumeBonus(BigDecimal comsumeBonus) {
        this.comsumeBonus = comsumeBonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public BigDecimal getBonusDifference() {
        return bonusDifference;
    }

    public void setBonusDifference(BigDecimal bonusDifference) {
        this.bonusDifference = bonusDifference;
    }

    public BigDecimal getBonusAmountDifference() {
        return bonusAmountDifference;
    }

    public void setBonusAmountDifference(BigDecimal bonusAmountDifference) {
        this.bonusAmountDifference = bonusAmountDifference;
    }

    public Integer getIsBonusNeedDifference() {
        return isBonusNeedDifference;
    }

    public void setIsBonusNeedDifference(Integer isBonusNeedDifference) {
        this.isBonusNeedDifference = isBonusNeedDifference;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public LocalDateTime getDiscardTime() {
        return discardTime;
    }

    public void setDiscardTime(LocalDateTime discardTime) {
        this.discardTime = discardTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public Long getCreaterId() {
        return createrId;
    }

    public void setCreaterId(Long createrId) {
        this.createrId = createrId;
    }

    public String getCreater() {
        return creater;
    }

    public void setCreater(String creater) {
        this.creater = creater;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getUpdaterId() {
        return updaterId;
    }

    public void setUpdaterId(Long updaterId) {
        this.updaterId = updaterId;
    }

    public String getUpdater() {
        return updater;
    }

    public void setUpdater(String updater) {
        this.updater = updater;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public Integer getIsDelete() {
        return isDelete;
    }

    public void setIsDelete(Integer isDelete) {
        this.isDelete = isDelete;
    }

    @Override
    public String toString() {
        return "ReturnBonusHistory{" +
                "id=" + id +
                ", groupId=" + groupId +
                ", bonusPoolId=" + bonusPoolId +
                ", projectId=" + projectId +
                ", userId=" + userId +
                ", shopId=" + shopId +
                ", shopName=" + shopName +
                ", cardNo=" + cardNo +
                ", mobile=" + mobile +
                ", shopCode=" + shopCode +
                ", commercialTypeId=" + commercialTypeId +
                ", commercialTypeName=" + commercialTypeName +
                ", consumeAmount=" + consumeAmount +
                ", tradeTime=" + tradeTime +
                ", returnAmount=" + returnAmount +
                ", isAmountDifference=" + isAmountDifference +
                ", syncState=" + syncState +
                ", errMsg=" + errMsg +
                ", orderStartTime=" + orderStartTime +
                ", orderFinishTime=" + orderFinishTime +
                ", tradeId=" + tradeId +
                ", tradeSerialNo=" + tradeSerialNo +
                ", syncTimes=" + syncTimes +
                ", returnSerialNo=" + returnSerialNo +
                ", channel=" + channel +
                ", thirdPartyId=" + thirdPartyId +
                ", thirdPartyName=" + thirdPartyName +
                ", currentReturnId=" + currentReturnId +
                ", consBonusHistoryId=" + consBonusHistoryId +
                ", bonusSyncState=" + bonusSyncState +
                ", bonusErrCode=" + bonusErrCode +
                ", bonusErrMsg=" + bonusErrMsg +
                ", comsumeBonus=" + comsumeBonus +
                ", realBonus=" + realBonus +
                ", bonusDifference=" + bonusDifference +
                ", bonusAmountDifference=" + bonusAmountDifference +
                ", isBonusNeedDifference=" + isBonusNeedDifference +
                ", discardStatus=" + discardStatus +
                ", discardTime=" + discardTime +
                ", remark=" + remark +
                ", createrId=" + createrId +
                ", creater=" + creater +
                ", createTime=" + createTime +
                ", updaterId=" + updaterId +
                ", updater=" + updater +
                ", updateTime=" + updateTime +
                ", bizStatus=" + bizStatus +
                ", isDelete=" + isDelete +
                ", cardTypeId=" + cardTypeId +
                "}";
    }
}
