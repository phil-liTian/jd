package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-03-04
 */
@ApiModel("消费积分作废请求")
public class DiscardConsBonusHistoryRequest {
    /**
     * 消费积分记录id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "消费积分记录id", required = true)
    private Long id;

    /**
     * 会员等级id
     */
    @ApiModelProperty(value = "会员等级id")
    private Long memberCardConfigId;

    /**
     * 作废原因
     */
    @Length(max = 200)
    @ApiModelProperty(value = "作废原因")
    private String discardRemark;

    @NotNull
    @ApiModelProperty(value = "操作人id", required = true)
    private Long operatorId;

    @NotBlank
    @ApiModelProperty(value = "操作人姓名", required = true)
    private String operatorName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(Long memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }

    public String getDiscardRemark() {
        return discardRemark;
    }

    public void setDiscardRemark(String discardRemark) {
        this.discardRemark = discardRemark;
    }

    public Long getOperatorId() {
        return operatorId;
    }

    public void setOperatorId(Long operatorId) {
        this.operatorId = operatorId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }
}
