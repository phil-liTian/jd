package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-19
 */
public class BonusHistoryUserAuditDTO extends DTOBase {
    /**
     * 集团ID from group id
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 积分池ID
     */
    @ApiModelProperty(value = "积分池ID")
    private Long bonusPoolId;

    /**
     * 项目ID from project id
     */
    @ApiModelProperty(value = "项目ID")
    private Long projectId;
    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String pjName;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty(value = "用户ID")
    private Long userId;

    /**
     * 商户ID
     */
    @ApiModelProperty(value = "商户ID")
    private Long shopId;

    /**
     * 会员ID
     */
    @ApiModelProperty(value = "会员ID")
    private Long memberId;

    /**
     * 积分ID
     */
    @ApiModelProperty(value = "积分ID")
    private Long bonusId;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 用户手机号
     */
    @ApiModelProperty(value = "用户手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 积分时间
     */
    @ApiModelProperty(value = "积分时间")
    private LocalDateTime bonusTime;

    /**
     * 外部单号
     */
    @ApiModelProperty(value = "外部单号")
    private String refid;

    /**
     * 积分动作
     */
    @ApiModelProperty(value = "积分动作")
    private Integer bonusAction;

    /**
     * 动作名称
     */
    @ApiModelProperty(value = "动作名称")
    private String actionName;

    /**
     * 应得积分
     */
    @ApiModelProperty(value = "应得积分")
    private BigDecimal desiredBonus;

    /**
     * 变更积分
     */
    @ApiModelProperty(value = "变更积分")
    private BigDecimal bonus;

    /**
     * 实际积分
     */
    @ApiModelProperty(value = "实际积分")
    private BigDecimal realBonus;

    /**
     * 审核状态 0:未设置|1:已通过|2:已关闭|3:待审核|
     */
    @ApiModelProperty(value = "审核状态 0:未设置|1:已通过|2:已关闭|3:待审核")
    private Integer auditStatus;

    /**
     * 审核人
     */
    @ApiModelProperty(value = "审核人")
    private String auditor;

    /**
     * 审核人ID
     */
    @ApiModelProperty(value = "审核人ID")
    private Long auditorId;

    /**
     * 审核时间
     */
    @ApiModelProperty(value = "审核时间")
    private LocalDateTime auditTime;

    /**
     * 审核备注
     */
    @ApiModelProperty(value = "审核备注")
    private String auditRemark;

    /**
     * 超上限原因
     */
    @ApiModelProperty(value = "超上限原因")
    private String exceedLimitReason;

    /**
     * 审核通过后自增长Inex
     */
    @ApiModelProperty(value = "审核通过后自增长Inex")
    private Long auditIndex;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称")
    private String shopName;

    /**
     * 业态名称
     */
    @ApiModelProperty(value = "业态名称")
    private String commericalTypeName;

    /**
     * 消费金额
     */
    @ApiModelProperty(value = "消费金额")
    private BigDecimal amount;

    /**
     * 交易流水号（监听盒子生成的唯一的交易流水号）
     */
    @ApiModelProperty(value = "交易流水号（监听盒子生成的唯一的交易流水号）")
    private String tradeSerialNo;

    /**
     * 交易时间
     */
    @ApiModelProperty(value = "交易时间")
    private LocalDateTime tradeTime;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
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

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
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

    public String getPjName() {
        return pjName;
    }

    public void setPjName(String pjName) {
        this.pjName = pjName;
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

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public Long getBonusId() {
        return bonusId;
    }

    public void setBonusId(Long bonusId) {
        this.bonusId = bonusId;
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

    public LocalDateTime getBonusTime() {
        return bonusTime;
    }

    public void setBonusTime(LocalDateTime bonusTime) {
        this.bonusTime = bonusTime;
    }

    public String getRefid() {
        return refid;
    }

    public void setRefid(String refid) {
        this.refid = refid;
    }

    public Integer getBonusAction() {
        return bonusAction;
    }

    public void setBonusAction(Integer bonusAction) {
        this.bonusAction = bonusAction;
    }

    public String getActionName() {
        return actionName;
    }

    public void setActionName(String actionName) {
        this.actionName = actionName;
    }

    public BigDecimal getDesiredBonus() {
        return desiredBonus;
    }

    public void setDesiredBonus(BigDecimal desiredBonus) {
        this.desiredBonus = desiredBonus;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getAuditor() {
        return auditor;
    }

    public void setAuditor(String auditor) {
        this.auditor = auditor;
    }

    public Long getAuditorId() {
        return auditorId;
    }

    public void setAuditorId(Long auditorId) {
        this.auditorId = auditorId;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }

    public String getExceedLimitReason() {
        return exceedLimitReason;
    }

    public void setExceedLimitReason(String exceedLimitReason) {
        this.exceedLimitReason = exceedLimitReason;
    }

    public Long getAuditIndex() {
        return auditIndex;
    }

    public void setAuditIndex(Long auditIndex) {
        this.auditIndex = auditIndex;
    }
}
