package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@ApiModel
public class CsTicketBonusDetailDTO extends CsTicketBonusDTO {

    /**
     * 项目名称
     */
    @ApiModelProperty(value = "项目名称")
    private String projectName;

    /**
     * 会员信息
     */
    @ApiModelProperty(value = "会员信息")
    private MemberSimpleDTO member;

    /**
     * 消费支付信息列表
     */
    @ApiModelProperty("消费支付信息列表")
    private List<ConsumePayDTO> consumePays;

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public MemberSimpleDTO getMember() {
        return member;
    }

    public void setMember(MemberSimpleDTO member) {
        this.member = member;
    }

    public List<ConsumePayDTO> getConsumePays() {
        return this.consumePays;
    }

    public void setConsumePays(List<ConsumePayDTO> consumePays) {
        this.consumePays = consumePays;
    }
}
