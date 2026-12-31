package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2023-02-14
 */
@ApiModel
public class SwitchGradeCommentRequest {
    /**
     * 会员池Id
     */
    @NotNull
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 是否开启升降级备注配置：0:否|1:是
     */
    @NotNull
    @ApiModelProperty(value = "是否开启升降级备注配置：0:否|1:是")
    private Integer isOpenGradeComment;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getIsOpenGradeComment() {
        return isOpenGradeComment;
    }

    public void setIsOpenGradeComment(Integer isOpenGradeComment) {
        this.isOpenGradeComment = isOpenGradeComment;
    }
}
