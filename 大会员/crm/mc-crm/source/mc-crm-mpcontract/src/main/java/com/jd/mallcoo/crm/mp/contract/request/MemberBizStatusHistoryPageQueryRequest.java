package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 会员冻结解冻列表参数
 *
 * @author YUANCHENGMAN
 * @date 2020-09-14
 */
@ApiModel("会员冻结解冻列表参数")
public class MemberBizStatusHistoryPageQueryRequest extends PageBaseRequest {
    /**
     * 会员id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "会员id", required = true)
    private Long memberId;

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
}
