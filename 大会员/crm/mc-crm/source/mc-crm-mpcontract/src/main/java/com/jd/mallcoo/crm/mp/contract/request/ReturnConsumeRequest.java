package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.math.BigDecimal;

/**
 * 退货退积分请求参数
 *
 * @author YUANCENGMAN
 * @date 2020-09-19
 */
@ApiModel("退货退积分请求参数")
public class ReturnConsumeRequest {
    /**
     * 消费积分记录id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "消费积分记录id", required = true)
    private Long consBonusHistoryId;
    /**
     * 退的金额
     */
    @NotNull
    @Range(max = 999999999L)
    @ApiModelProperty(value = "退的金额", required = true)
    private BigDecimal returnAmount;
    /**
     * 差价金额
     */
    @NotNull
    @Range(max = 999999999L)
    @ApiModelProperty(value = "差价金额", required = true)
    private BigDecimal returnAmountDifference;
    /**
     * 是否已经补差价 0:否|1:是
     */
    @NotNull
    @InList(value = {0, 1})
    @ApiModelProperty(value = "是否已经补差价 0:否|1:是", required = true)
    private Integer isAmountDifference;

    /**
     * 备注
     */
    @Length(max = 250)
    @ApiModelProperty(value = "备注")
    private String remark;

    public Long getConsBonusHistoryId() {
        return consBonusHistoryId;
    }

    public void setConsBonusHistoryId(Long consBonusHistoryId) {
        this.consBonusHistoryId = consBonusHistoryId;
    }

    public BigDecimal getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(BigDecimal returnAmount) {
        this.returnAmount = returnAmount;
    }

    public BigDecimal getReturnAmountDifference() {
        return returnAmountDifference;
    }

    public void setReturnAmountDifference(BigDecimal returnAmountDifference) {
        this.returnAmountDifference = returnAmountDifference;
    }

    public Integer getIsAmountDifference() {
        return isAmountDifference;
    }

    public void setIsAmountDifference(Integer isAmountDifference) {
        this.isAmountDifference = isAmountDifference;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
