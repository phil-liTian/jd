package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * 新增升降级备注配置
 *
 * @author yuanchengman
 * @date 2023-02-13
 */
@ApiModel
public class AddUpdateGradeCommentConfigRequest {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    private Long id;
    /**
     * 会员池Id
     */
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 备注内容
     */
    @ApiModelProperty(value = "备注内容")
    @NotNull
    private String comment;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getComment() {
        return comment;
    }

    public void setComment(String comment) {
        this.comment = comment;
    }
}
