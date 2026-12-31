package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * @author wangchongfei
 * @date 2023-11-23
 */
@ApiModel
public class GetGradeCommentConfigListRequest extends  PageBaseRequest {

    /**
     * groupId
     */
    @NotNull
    @ApiModelProperty(value = "groupId")
    private Long groupId;

    /**
     * 会员池Id
     */
    @NotNull
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;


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


}
