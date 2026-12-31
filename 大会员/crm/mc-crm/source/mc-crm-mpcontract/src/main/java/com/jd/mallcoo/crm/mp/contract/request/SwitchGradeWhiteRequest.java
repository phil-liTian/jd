package com.jd.mallcoo.crm.mp.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2023-02-14
 */
@ApiModel
public class SwitchGradeWhiteRequest {
    /**
     * 会员池Id
     */
    @NotNull
    @ApiModelProperty(value = "会员池Id")
    private Long memberPoolId;

    /**
     * 是否开启降级白名单：0:否|1:是
     */
    @NotNull
    @ApiModelProperty(value = "是否开启降级白名单：0:否|1:是")
    private Integer isGradeWhiteList;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public Integer getIsGradeWhiteList() {
        return isGradeWhiteList;
    }

    public void setIsGradeWhiteList(Integer isGradeWhiteList) {
        this.isGradeWhiteList = isGradeWhiteList;
    }
}
