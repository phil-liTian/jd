package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 客服台积分新增参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-19
 */
@ApiModel("客服台积分新增参数")
public class CsTicketBonusInsertRequest {
    /**
     * 客服台积分id
     */
    @NotNull(groups = Update.class)
    @Min(value = 1, groups = Update.class)
    @ApiModelProperty(value = "客服台积分id")
    private Long id;
    /**
     * 项目id
     */
    @NotNull(groups = {Insert.class, Update.class})
    @Min(value = 1, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 用户id
     */
    @NotNull(groups = {Insert.class, Update.class})
    @Min(value = 1, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 会员id
     */
    @NotNull(groups = {Insert.class, Update.class})
    @Min(value = 1, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "会员id", required = true)
    private Long memberId;
    /**
     * 商户id
     */
    @NotNull(groups = {Insert.class, Update.class})
    @Min(value = 1, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "商户id", required = true)
    private Long shopId;
    /**
     * 消费金额
     */
    @NotNull(groups = {Insert.class, Update.class})
    @Range(min = 0, max = 999999999, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "消费金额", required = true)
    private BigDecimal amount;
    /**
     * 消费时间
     */
    @NotNull(groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "消费时间", required = true)
    private LocalDateTime tradeTime;
    /**
     * 交易流水号
     */
    @Length(max = 50, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "交易流水号")
    private String tradeSerialNo;
    /**
     * pos机号
     */
    @Length(max = 50, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "pos机号")
    private String deviceId;
    /**
     * 备注
     */
    @Length(max = 150, groups = {Insert.class, Update.class})
    @ApiModelProperty(value = "备注")
    private String remark;

    @ApiModelProperty(value = "支付明细")
    private List<ConsumePayMPModel> consumePay;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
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

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public LocalDateTime getTradeTime() {
        return tradeTime;
    }

    public void setTradeTime(LocalDateTime tradeTime) {
        this.tradeTime = tradeTime;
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

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public List<ConsumePayMPModel> getConsumePay() {
        return this.consumePay;
    }

    public void setConsumePay(List<ConsumePayMPModel> consumePay) {
        this.consumePay = consumePay;
    }

    public interface Insert {
    }

    public interface Update {
    }
}
