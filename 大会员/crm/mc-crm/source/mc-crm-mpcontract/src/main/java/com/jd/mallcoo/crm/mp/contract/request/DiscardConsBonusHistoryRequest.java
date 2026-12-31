package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 消费积分记录作废请求
 *
 * @author yuanchengman
 * @date 2021-03-01
 */
@ApiModel("消费积分记录作废请求")
public class DiscardConsBonusHistoryRequest {
    /**
     * 消费积分记录id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "消费积分记录id", required = true)
    private Long id;

    /**
     * 会员id
     */
    @Min(1)
    @ApiModelProperty(value = "会员id")
    private Long memberId;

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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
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
}
