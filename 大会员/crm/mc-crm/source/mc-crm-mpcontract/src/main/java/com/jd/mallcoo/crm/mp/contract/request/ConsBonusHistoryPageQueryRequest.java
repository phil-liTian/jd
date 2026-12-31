package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费积分记录查询参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
@ApiModel("消费积分记录查询参数")
public class ConsBonusHistoryPageQueryRequest extends PageBaseRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 会员池id
     */
    @Min(0)
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;
    /**
     * 会员id
     */
    @ApiModelProperty(value = "会员id")
    private Long memberId;
    /**
     * 商户id集合
     */
    @ApiModelProperty(value = "商户id集合")
    private List<Long> shopIds;
    /**
     * 起始交易时间
     */
    @ApiModelProperty(value = "起始交易时间")
    private LocalDateTime tradeTimeStart;
    /**
     * 截止交易时间
     */
    @ApiModelProperty(value = "截止交易时间")
    private LocalDateTime tradeTimeEnd;
    /**
     * 会员卡号
     */
    @Length(max = 20)
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;
    /**
     * 手机号
     */
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号")
    private String mobile;
    /**
     * 起始录入时间
     */
    @ApiModelProperty(value = "起始录入时间")
    private LocalDateTime createTimeStart;
    /**
     * 截止录入时间
     */
    @ApiModelProperty(value = "截止录入时间")
    private LocalDateTime createTimeEnd;
    /**
     * 消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM|7:口碑|8:平安付|9:点评|10:天猫云MALL|11:微信商圈|12:积分商城|13:买单|14:云闪付
     */
    //@InList(value = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9})
    @ApiModelProperty("消费积分来源 0:未配置|1:posbox|2:扫码积分|3:客服台积分|4:拍照积分|5:pos机|6:线下CRM" +
            "|7:口碑|8:平安付|9:点评|10:天猫云MALL|11:微信商圈|12:积分商城|13:买单|14:云闪付")
    private Integer consBonusOrigin;
    /**
     * 积分池id
     */
    @ApiModelProperty(value = "积分池id")
    private Long bonusPoolId;

    /**
     * 交易流水号
     */
    @ApiModelProperty(value = "交易流水号")
    private String tradeSerialNo;

    /**
     * 会员等级Id
     */
    @ApiModelProperty(value = "会员等级Id")
    private Long cardTypeId;

    /**
     * 积分金额最小值
     */
    @ApiModelProperty(value = "积分金额最小值")
    private BigDecimal amountStart;

    /**
     * 积分金额最大值
     */
    @ApiModelProperty(value = "积分金额最大值")
    private BigDecimal amountEnd;

    /**
     * 支付方式
     */
    @ApiModelProperty(value = "支付方式")
    private Integer payType;

    /**
     * 积分状态 1：正常，2：已作废，3：异常已通过，4：异常已关闭，5：异常待处理
     */
    @ApiModelProperty(value = "积分状态 1：正常，2：已作废，3：异常已通过，4：异常已关闭，5：异常待处理")
    private Integer status;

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

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }

    public LocalDateTime getTradeTimeStart() {
        return tradeTimeStart;
    }

    public void setTradeTimeStart(LocalDateTime tradeTimeStart) {
        this.tradeTimeStart = tradeTimeStart;
    }

    public LocalDateTime getTradeTimeEnd() {
        return tradeTimeEnd;
    }

    public void setTradeTimeEnd(LocalDateTime tradeTimeEnd) {
        this.tradeTimeEnd = tradeTimeEnd;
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

    public LocalDateTime getCreateTimeStart() {
        return createTimeStart;
    }

    public void setCreateTimeStart(LocalDateTime createTimeStart) {
        this.createTimeStart = createTimeStart;
    }

    public LocalDateTime getCreateTimeEnd() {
        return createTimeEnd;
    }

    public void setCreateTimeEnd(LocalDateTime createTimeEnd) {
        this.createTimeEnd = createTimeEnd;
    }

    public Integer getConsBonusOrigin() {
        return consBonusOrigin;
    }

    public void setConsBonusOrigin(Integer consBonusOrigin) {
        this.consBonusOrigin = consBonusOrigin;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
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

    public BigDecimal getAmountStart() {
        return amountStart;
    }

    public void setAmountStart(BigDecimal amountStart) {
        this.amountStart = amountStart;
    }

    public BigDecimal getAmountEnd() {
        return amountEnd;
    }

    public void setAmountEnd(BigDecimal amountEnd) {
        this.amountEnd = amountEnd;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
