package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-12
 */
@ApiModel
public class CrmReportFormsExportWrapperDTO extends CrmReportFormsExportDTO {
    /**
     * 积分池名称
     */
    @ApiModelProperty(value = "积分池名称")
    private String bonusPoolName;

    /**
     * 会员池名称
     */
    @ApiModelProperty(value = "会员池名称")
    private String memberPoolName;
    
    /**
     * 会员池ID
     */
    @ApiModelProperty(value = "会员池ID")
    private  Long memberPoolId;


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

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }
}
