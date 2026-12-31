package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 项目及额外信息
 *
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
@ApiModel(value = "项目及额外信息")
public class ProjectWrapperDTO extends ProjectDTO {
    /**
     * 集团名称
     */
    @ApiModelProperty(value = "集团名称")
    private String groupName;
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;
    /**
     * 业务池名称
     */
    @ApiModelProperty(value = "业务池名称")
    private String bonusPoolName;

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }
}
