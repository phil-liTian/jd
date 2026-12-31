package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 会员详情
 *
 * @author YUANCHENGMAN
 * @date 2020-09-11
 */
@ApiModel("会员详情")
public class MemberDetailDTO extends MemberDTO {
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;
    /**
     * 开卡来源项目名称
     */
    @ApiModelProperty(value = "开卡来源项目名称")
    private String projectName;

    /**
     * 可用积分
     */
    private String bonus;


    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getBonus() {
        return bonus;
    }

    public void setBonus(String bonus) {
        this.bonus = bonus;
    }
}
