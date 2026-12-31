package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 消费积分记录
 *
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@ApiModel("消费积分记录")
public class ConsBonusHistoryWrapperDTO {
    /**
     * 主键
     */
    @ApiModelProperty("主键")
    private Long id;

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
     * 会员池id
     */
    @ApiModelProperty("会员池id")
    private Long memberPoolId;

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
     * 订单总金额
     */
    @ApiModelProperty("订单总金额")
    private BigDecimal totalAmount;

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
     * 消费时间
     */
    @ApiModelProperty("消费时间")
    private LocalDateTime tradeTime;

    /**
     * 项目名称
     */
    @ApiModelProperty("项目名称")
    private String projectName;

    /**
     * 会员池名称
     */
    @ApiModelProperty("会员池名称")
    private String memberPoolName;

    /**
     * 积分池名称
     */
    @ApiModelProperty("积分池名称")
    private String bonusPoolName;

    /**
     * 创建时间
     */
    @ApiModelProperty("创建时间")
    private LocalDateTime createTime;

    /**
     * 当前处理的退单ID
     */
    @ApiModelProperty("当前处理的退单ID")
    private Long currentReturnId;
    /**
     * 消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|
     */
    @ApiModelProperty("消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评")
    private Integer consBonusOrigin;
    /**
     * 审核状态
     */
    @ApiModelProperty("审核状态，0:未配置|1:已关闭|2:已通过|3:待审核")
    private Integer auditStatus;

    /**
     * 积分计算详情
     */
    @ApiModelProperty("积分计算详情")
    private String bonusCalculateDetail;

    /**
     * 消费积分作废状态 0:未设置，1：正常，2：废弃
     */
    @ApiModelProperty("消费积分作废状态 0:未设置，1：正常，2：废弃")
    private Integer discardStatus;

    /**
     * 交易流水号
     */
    @ApiModelProperty(value = "交易流水号")
    private String tradeSerialNo;

    /**
     * 会员等级Id
     */
    @ApiModelProperty("会员等级Id")
    private Long cardTypeId;

    /**
     * 会员等级名称
     */
    @ApiModelProperty("会员等级名称")
    private String cardTypeTitle;

    /**
     * 支付方式
     */
    @ApiModelProperty("支付方式")
    private Integer payType;

    /**
     * 业态Id
     */
    @ApiModelProperty("业态Id")
    private Long commericalTypeId;

    /**
     * 业态名称
     */
    @ApiModelProperty("业态名称")
    private String commericalTypeName;

    /**
     * 设备Id
     */
    @ApiModelProperty("设备Id")
    private String deviceId;

    /**
     * 更新人Id
     */
    @ApiModelProperty("更新人Id")
    private Long updaterId;

    /**
     * 更新人名称
     */
    @ApiModelProperty("更新人名称")
    private String updater;


    /**
     * 备注
     */
    @ApiModelProperty("备注")
    private String cbgRemark;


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

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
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

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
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

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
    }

    public BigDecimal getRealBonus() {
        return realBonus;
    }

    public void setRealBonus(BigDecimal realBonus) {
        this.realBonus = realBonus;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Long getCurrentReturnId() {
        return currentReturnId;
    }

    public void setCurrentReturnId(Long currentReturnId) {
        this.currentReturnId = currentReturnId;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Integer getAuditStatus() {
        return auditStatus;
    }

    public void setAuditStatus(Integer auditStatus) {
        this.auditStatus = auditStatus;
    }

    public String getBonusCalculateDetail() {
        return bonusCalculateDetail;
    }

    public void setBonusCalculateDetail(String bonusCalculateDetail) {
        this.bonusCalculateDetail = bonusCalculateDetail;
    }

    public Integer getDiscardStatus() {
        return discardStatus;
    }

    public void setDiscardStatus(Integer discardStatus) {
        this.discardStatus = discardStatus;
    }

    public String getTradeSerialNo() {
        return tradeSerialNo;
    }

    public void setTradeSerialNo(String tradeSerialNo) {
        this.tradeSerialNo = tradeSerialNo;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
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

    public String getDeviceId() {
        return deviceId;
    }

    public void setDeviceId(String deviceId) {
        this.deviceId = deviceId;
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

    public String getCbgRemark() {
        return cbgRemark;
    }

    public void setCbgRemark(String cbgRemark) {
        this.cbgRemark = cbgRemark;
    }
}
