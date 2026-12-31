package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新增降级白名单
 *
 * @author yuanchengman
 * @date 2023-02-13
 */
@ApiModel
public class AddGradeWhiteRequest {
    /**
     * 会员池Id
     */
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 会员Id
     */
    @ApiModelProperty(value = "会员Id")
    private Long memberId;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Long getMemberId() {
        return memberId;
    }

    public void setMemberId(Long memberId) {
        this.memberId = memberId;
    }
}
