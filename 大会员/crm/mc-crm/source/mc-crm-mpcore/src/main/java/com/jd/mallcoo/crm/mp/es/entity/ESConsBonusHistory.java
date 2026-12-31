package com.jd.mallcoo.crm.mp.es.entity;

import org.springframework.data.annotation.Id;
import org.springframework.data.elasticsearch.annotations.Document;
import org.springframework.data.elasticsearch.annotations.Field;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2023-01-06
 */
@Document(indexName = "crm_saas.cons_bonus_history")
public class ESConsBonusHistory {
    /**
     * 主键
     */
    @Id
    @Field(value = "id")
    private Long id;

    /**
     * 集团ID from group id
     */
    @Field("group_id")
    private Long groupId;

    /**
     * 积分池ID
     */
    @Field("bonus_pool_id")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @Field("project_id")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @Field("user_id")
    private Long userId;

    /**
     * 用户手机号
     */
    @Field("mobile")
    private String mobile;

    /**
     * 业务ID
     */
    @Field("business_source_id")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @Field("business_source_data")
    private String businessSourceData;

    /**
     * 商户ID
     */
    @Field("shop_id")
    private Long shopId;

    /**
     * 商户名称
     */
    @Field("shop_name")
    private String shopName;

    /**
     * 商户编号
     */
    @Field("shop_code")
    private String shopCode;

    /**
     * 会员ID
     */
    @Field("member_id")
    private Long memberId;

    /**
     * 会员卡号
     */
    @Field("card_no")
    private String cardNo;

    /**
     * 积分ID
     */
    @Field("bonus_id")
    private Long bonusId;

    /**
     * 业态ID
     */
    @Field("commerical_type_id")
    private Integer commericalTypeId;

    /**
     * 业态名称
     */
    @Field("commerical_type_name")
    private String commericalTypeName;

    /**
     * 消费金额
     */
    @Field("amount")
    private BigDecimal amount;

    /**
     * 实际消费金额
     */
    @Field("real_amount")
    private BigDecimal realAmount;

    /**
     * 已退消费金额
     */
    @Field("return_amount")
    private BigDecimal returnAmount;

    /**
     * 已退消费积分
     */
    @Field("return_bonus")
    private BigDecimal returnBonus;

    /**
     * 退货单lock 0:否|1:是
     */
    @Field("return_lock")
    private Integer returnLock;

    /**
     * 退单状态 0:未配置|1:未退单|2:退单中|3:退单完成|
     */
    @Field("cons_refund_type")
    private Integer consRefundType;

    /**
     * 是否参与满赠 0:否|1:是
     */
    @Field("is_join_return")
    private Integer isJoinReturn;

    /**
     * 当前处理的退单ID 当前处理的退单ID
     */
    @Field("current_return_id")
    private Long currentReturnId;

    /**
     * 积分消费比例
     */
    @Field("scale")
    private BigDecimal scale;

    /**
     * 内部交易编号
     */
    @Field("trade_id")
    private String tradeId;

    /**
     * 交易单号
     */
    @Field("trade_no")
    private String tradeNo;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @Field("trade_serial_no")
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    @Field("device_id")
    private String deviceId;

    /**
     * 交易时间
     */
    @Field("trade_time")
    private LocalDateTime tradeTime;

    /**
     * 消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|
     */
    @Field("cons_bonus_origin")
    private Integer consBonusOrigin;

    /**
     * 积分
     */
    @Field("bonus")
    private BigDecimal bonus;

    /**
     * 实际积分
     */
    @Field("real_bonus")
    private BigDecimal realBonus;

    /**
     * 描述
     */
    @Field("cbg_remark")
    private String cbgRemark;

    /**
     * 预留拓展字段
     */
    @Field("other")
    private String other;

    /**
     * 积分计算详情
     */
    @Field("bonus_calculate_detail")
    private String bonusCalculateDetail;

    /**
     * 审核状态
     */
    @Field("audit_status")
    private Integer auditStatus;

    /**
     * 消费积分作废状态 0:未设置，1：正常，2：废弃
     */
    @Field("discard_status")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @Field("discard_time")
    private LocalDateTime discardTime;

    /**
     * 作废备注
     */
    @Field("discard_remark")
    private String discardRemark;

    /**
     * 当前卡等级ID
     */
    @Field("card_type_id")
    private Long cardTypeId;

    /**
     * 创建人ID
     */
    @Field("creater_id")
    private Long createrId;

    /**
     * 创建人
     */
    @Field("creater")
    private String creater;

    /**
     * 创建时间
     */
    @Field("create_time")
    private LocalDateTime createTime;

    /**
     * 更新人ID
     */
    @Field("updater_id")
    private Long updaterId;

    /**
     * 更新人
     */
    @Field("updater")
    private String updater;

    /**
     * 更新时间
     */
    @Field(value = "update_time")
    private LocalDateTime updateTime;

    /**
     * 逻辑状态 0:未设置|1:正常|2:冻结|3:逻辑删除
     */
    @Field("biz_status")
    private Integer bizStatus;

    /**
     * 是否删除 0:否|1:是
     */
    @Field("is_delete")
    private Integer isDelete;

    /**
     * 会员池ID
     */
    @Field("member_pool_id")
    private Long memberPoolId;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBusinessSourceId() {
        return businessSourceId;
    }

    public void setBusinessSourceId(String businessSourceId) {
        this.businessSourceId = businessSourceId;
    }

    public String getBusinessSourceData() {
        return businessSourceData;
    }

    public void setBusinessSourceData(String businessSourceData) {
        this.businessSourceData = businessSourceData;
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

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
    }

    public Integer getCommericalTypeId() {
        return commericalTypeId;
    }

    public void setCommericalTypeId(Integer commericalTypeId) {
        this.commericalTypeId = commericalTypeId;
    }

    public String getCommericalTypeName() {
        return commericalTypeName;
    }

    public void setCommericalTypeName(String commericalTypeName) {
        this.commericalTypeName = commericalTypeName;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public BigDecimal getRealAmount() {
        return realAmount;
    }

    public void setRealAmount(BigDecimal realAmount) {
        this.realAmount = realAmount;
    }

    public BigDecimal getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(BigDecimal returnAmount) {
        this.returnAmount = returnAmount;
    }

    public BigDecimal getReturnBonus() {
        return returnBonus;
    }

    public void setReturnBonus(BigDecimal returnBonus) {
        this.returnBonus = returnBonus;
    }

    public Integer getReturnLock() {
        return returnLock;
    }

    public void setReturnLock(Integer returnLock) {
        this.returnLock = returnLock;
    }

    public Integer getConsRefundType() {
        return consRefundType;
    }

    public void setConsRefundType(Integer consRefundType) {
        this.consRefundType = consRefundType;
    }

    public Integer getIsJoinReturn() {
        return isJoinReturn;
    }

    public void setIsJoinReturn(Integer isJoinReturn) {
        this.isJoinReturn = isJoinReturn;
    }

    public Long getCurrentReturnId() {
        return currentReturnId;
    }

    public void setCurrentReturnId(Long currentReturnId) {
        this.currentReturnId = currentReturnId;
    }

    public BigDecimal getScale() {
        return scale;
    }

    public void setScale(BigDecimal scale) {
        this.scale = scale;
    }

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public String getTradeNo() {
        return tradeNo;
    }

    public void setTradeNo(String tradeNo) {
        this.tradeNo = tradeNo;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public String getCbgRemark() {
        return cbgRemark;
    }

    public void setCbgRemark(String cbgRemark) {
        this.cbgRemark = cbgRemark;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }

    public String getBonusCalculateDetail() {
        return bonusCalculateDetail;
    }

    public void setBonusCalculateDetail(String bonusCalculateDetail) {
        this.bonusCalculateDetail = bonusCalculateDetail;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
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

    public String getDiscardRemark() {
        return discardRemark;
    }

    public void setDiscardRemark(String discardRemark) {
        this.discardRemark = discardRemark;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }
}
