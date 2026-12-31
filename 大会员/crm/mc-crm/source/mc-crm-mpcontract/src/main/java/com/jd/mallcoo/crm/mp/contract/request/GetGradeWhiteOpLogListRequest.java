package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 降级白名单移除记录
 *
 * @author yuanchengman
 * @date 2023-02-13
 */
@ApiModel
public class GetGradeWhiteOpLogListRequest extends PageBaseRequest {
    /**
     * 会员池Id
     */
    @NotNull
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 关键字（会员卡号、手机号）
     */
    @ApiModelProperty(value = "关键字（会员卡号、手机号）")
    private String keyword;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }
}
