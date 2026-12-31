package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ConsBonusHistoryDTO extends DTOBase {

    /**
     * 集团ID from group id
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 积分池ID
     */
    @ApiModelProperty("积分池ID")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty("项目ID")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty("用户ID")
    private Long userId;

    /**
     * 用户手机号
     */
    @ApiModelProperty("用户手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 业务ID
     */
    @ApiModelProperty("业务ID")
    private String businessSourceId;

    /**
     * 业务参数
     */
    @ApiModelProperty("业务参数")
    private String businessSourceData;

    /**
     * 商户ID
     */
    @ApiModelProperty("商户ID")
    private Long shopId;

    /**
     * 商户名称
     */
    @ApiModelProperty("商户名称")
    private String shopName;

    /**
     * 商户编号
     */
    @ApiModelProperty("商户编号")
    private String shopCode;

    /**
     * 会员ID
     */
    @ApiModelProperty("会员ID")
    private Long memberId;

    /**
     * 会员卡号
     */
    @ApiModelProperty("会员卡号")
    private String cardNo;

    /**
     * 积分ID
     */
    @ApiModelProperty("积分ID")
    private Long bonusId;

    /**
     * 业态ID
     */
    @ApiModelProperty("业态ID")
    private Long commericalTypeId;

    /**
     * 业态名称
     */
    @ApiModelProperty("业态名称")
    private String commericalTypeName;

    /**
     * 消费金额
     */
    @ApiModelProperty("消费金额")
    private BigDecimal amount;

    /**
     * 实际消费金额
     */
    @ApiModelProperty("实际消费金额")
    private BigDecimal realAmount;

    /**
     * 已退消费金额
     */
    @ApiModelProperty("已退消费金额")
    private BigDecimal returnAmount;

    /**
     * 已退消费积分
     */
    @ApiModelProperty("已退消费积分")
    private BigDecimal returnBonus;

    /**
     * 退货单lock 0:否|1:是
     */
    @ApiModelProperty("退货单lock 0:否|1:是")
    private Integer returnLock;

    /**
     * 退单状态 0:未配置|1:未退单|2:退单中|3:退单完成|
     */
    @ApiModelProperty("退单状态 0:未配置|1:未退单|2:退单中|3:退单完成|")
    private Integer consRefundType;

    /**
     * 是否参与满赠 0:否|1:是
     */
    @ApiModelProperty("是否参与满赠 0:否|1:是")
    private Integer isJoinReturn;

    /**
     * 当前处理的退单ID 当前处理的退单ID
     */
    @ApiModelProperty("当前处理的退单ID 当前处理的退单ID")
    private Long currentReturnId;

    /**
     * 积分消费比例
     */
    @ApiModelProperty("积分消费比例")
    private BigDecimal scale;

    /**
     * 内部交易编号
     */
    @ApiModelProperty("内部交易编号")
    private String tradeId;

    /**
     * 交易单号
     */
    @ApiModelProperty("交易单号")
    private String tradeNo;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty("交易流水号（监听盒子生成的唯一的交易流水号）")
    private String tradeSerialNo;

    /**
     * 设备ID
     */
    @ApiModelProperty("设备ID")
    private String deviceId;

    /**
     * 交易时间
     */
    @ApiModelProperty("交易时间")
    private LocalDateTime tradeTime;

    /**
     * 消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|
     */
    @ApiModelProperty("消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|")
    private Integer consBonusOrigin;

    /**
     * 积分
     */
    @ApiModelProperty("积分")
    private BigDecimal bonus;

    /**
     * 实际积分
     */
    @ApiModelProperty("实际积分")
    private BigDecimal realBonus;

    /**
     * 描述
     */
    @ApiModelProperty("描述")
    private String cbgRemark;

    /**
     * 预留拓展字段
     */
    @ApiModelProperty("预留拓展字段")
    private String other;

    /**
     * 积分计算详情
     */
    @ApiModelProperty("积分计算详情")
    private String bonusCalculateDetail;

    /**
     * 审核状态 0:未配置|1:已关闭|2:已通过|3:待审核|
     */
    @ApiModelProperty("审核状态 0:未配置|1:已关闭|2:已通过|3:待审核|")
    private Integer auditStatus;

    /**
     * 当前卡等级ID
     */
    @ApiModelProperty("当前卡等级ID")
    private Long cardTypeId;

    /**
     * 当前卡等级名称
     */
    @ApiModelProperty("当前卡等级名称")
    private String cardTitle;

    /**
     * 消费积分作废状态 0:未设置，1：正常，2：废弃
     */
    @ApiModelProperty("消费积分作废状态 0:未设置，1：正常，2：废弃")
    private Integer discardStatus;

    /**
     * 作废时间
     */
    @ApiModelProperty("作废时间")
    private LocalDateTime discardTime;

    /**
     * 作废备注
     */
    @ApiModelProperty("作废备注")
    private String discardRemark;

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

    public Long getCommericalTypeId() {
        return commericalTypeId;
    }

    public void setCommericalTypeId(Long commericalTypeId) {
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

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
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
}
