package com.jd.mallcoo.crm.mp.contract.response.dto;

import com.baomidou.mybatisplus.annotation.TableField;
import com.jd.mallcoo.crm.common.annotations.Desensitized;
import com.jd.mallcoo.crm.enums.SensitiveTypeEnum;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ReturnBonusHistoryDTO extends DTOBase {
    /**
     * 集团ID
     */
    @ApiModelProperty("集团ID")
    private Long groupId;

    /**
     * 积分池ID from businesspool id
     */
    @ApiModelProperty("积分池ID")
    private Long bonusPoolId;

    /**
     * 项目
     */
    @ApiModelProperty("项目")
    private Long projectId;

    /**
     * 用户ID from user id
     */
    @ApiModelProperty("用户ID")
    private Long userId;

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
     * 会员卡号
     */
    @ApiModelProperty("会员卡号")
    private String cardNo;

    /**
     * 用户手机号
     */
    @ApiModelProperty("用户手机号")
    @Desensitized(SensitiveTypeEnum.MOBILE_PHONE)
    private String mobile;

    /**
     * 商户编号
     */
    @ApiModelProperty("商户编号")
    private String shopCode;

    /**
     * 业态ID
     */
    @ApiModelProperty("业态ID")
    private Long commercialTypeId;

    /**
     * 业态名称
     */
    @ApiModelProperty("业态名称")
    private String commercialTypeName;

    /**
     * 消费金额
     */
    @ApiModelProperty("消费金额")
    private BigDecimal consumeAmount;

    /**
     * 交易时间
     */
    @ApiModelProperty("交易时间")
    private LocalDateTime tradeTime;

    /**
     * 退金额
     */
    @ApiModelProperty("退金额")
    private BigDecimal returnAmount;

    /**
     * 是否已经补差价 0:否|1:是
     */
    @ApiModelProperty("是否已经补差价 0:否|1:是")
    private Integer isAmountDifference;

    /**
     * 整单异步处理状态 0:未设置|1:处理中|2:成功|3:失败|
     */
    @ApiModelProperty("整单异步处理状态 0:未设置|1:处理中|2:成功|3:失败|")
    private String syncState;

    /**
     * 单据异常提示
     */
    @ApiModelProperty("单据异常提示")
    private String errMsg;

    /**
     * 退单创建时间
     */
    @ApiModelProperty("退单创建时间")
    private LocalDateTime orderStartTime;

    /**
     * 退单完成时间
     */
    @ApiModelProperty("退单完成时间")
    private LocalDateTime orderFinishTime;

    /**
     * 交易ID
     */
    @ApiModelProperty("交易ID")
    private String tradeId;

    /**
     * 交易流水号
     */
    @ApiModelProperty("交易流水号")
    private String tradeSerialNo;

    /**
     * 重试执行次数
     */
    @ApiModelProperty("重试执行次数")
    private Integer syncTimes;

    /**
     * 外部退货单号
     */
    @ApiModelProperty("外部退货单号")
    private String returnSerialNo;

    /**
     * 渠道 0:未设置|1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|
     */
    @ApiModelProperty("渠道 0:未设置|1:后台|2:开放接口|3:支付宝口碑|4:积分商城|5:天猫云Mall|6:微信商圈|")
    private Integer channel;

    /**
     * 第三方ID
     */
    @ApiModelProperty("第三方ID")
    private String thirdPartyId;

    /**
     * 第三方名称
     */
    @ApiModelProperty("第三方名称")
    private String thirdPartyName;

    /**
     * 当前退单ID
     */
    @ApiModelProperty("当前退单ID")
    private Long currentReturnId;

    /**
     * 消费积分表关联ID
     */
    @ApiModelProperty("消费积分表关联ID")
    private Long consBonusHistoryId;

    /**
     * 积分异步处理状态 0:未设置|1:处理中|2:成功|3:失败|
     */
    @ApiModelProperty("积分异步处理状态 0:未设置|1:处理中|2:成功|3:失败|")
    private String bonusSyncState;

    /**
     * 退积分异常状态码
     */
    @ApiModelProperty("退积分异常状态码")
    private Integer bonusErrCode;

    /**
     * 退积分异常提示
     */
    @ApiModelProperty("退积分异常提示")
    private String bonusErrMsg;

    /**
     * 扣除消费积分
     */
    @ApiModelProperty("扣除消费积分")
    private BigDecimal comsumeBonus;

    /**
     * 实际扣除积分
     */
    @ApiModelProperty("实际扣除积分")
    private BigDecimal realBonus;

    /**
     * 积分差值
     */
    @ApiModelProperty("积分差值")
    private BigDecimal bonusDifference;

    /**
     * 积分差价
     */
    @ApiModelProperty("积分差价")
    private BigDecimal bonusAmountDifference;

    /**
     * 是否需要补差价 0:否|1:是
     */
    @ApiModelProperty("是否需要补差价 0:否|1:是")
    private Integer isBonusNeedDifference;

    /**
     * 备注
     */
    @ApiModelProperty("备注")
    private String remark;

    /**
     * 退货退积分支付信息列表
     */
    @ApiModelProperty("退货退积分支付信息列表")
    private List<ReturnConsumePayDTO> returnConsumePays;

    /**
     * 当前卡等级ID
     */
    @ApiModelProperty("当前卡等级ID")
    private Long cardTypeId;

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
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

    public Long getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Long commercialTypeId) {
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

    public String getSyncState() {
        return syncState;
    }

    public void setSyncState(String syncState) {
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

    public String getBonusSyncState() {
        return bonusSyncState;
    }

    public void setBonusSyncState(String bonusSyncState) {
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

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ReturnConsumePayDTO> getReturnConsumePays() {
        return this.returnConsumePays;
    }

    public void setReturnConsumePays(List<ReturnConsumePayDTO> returnConsumePays) {
        this.returnConsumePays = returnConsumePays;
    }
}
