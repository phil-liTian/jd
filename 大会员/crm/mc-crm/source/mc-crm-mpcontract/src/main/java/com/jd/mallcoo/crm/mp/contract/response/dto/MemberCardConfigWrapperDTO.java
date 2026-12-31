package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 会员等级配置包装信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-11
 */
@ApiModel("会员等级配置包装信息")
public class MemberCardConfigWrapperDTO {
    /**
     * 会员池id
     */
    @ApiModelProperty(value = "会员池id")
    private Long memberPoolId;
    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;
    /**
     * 会员等级配置列表
     */
    @ApiModelProperty(value = "会员等级配置列表")
    private List<MemberCardConfigSimpleDTO> memberCardConfigs;

    public Long getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(Long memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public List<MemberCardConfigSimpleDTO> getMemberCardConfigs() {
        return memberCardConfigs;
    }

    public void setMemberCardConfigs(List<MemberCardConfigSimpleDTO> memberCardConfigs) {
        this.memberCardConfigs = memberCardConfigs;
    }
}
