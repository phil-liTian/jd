package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetMyEnergyRankRequest extends BaseUserIdRequest {


    @ApiModelProperty(value = "是否办公楼会员")
    private boolean officeMember;

    public boolean isOfficeMember() {
        return officeMember;
    }

    public void setOfficeMember(boolean officeMember) {
        this.officeMember = officeMember;
    }


    @ApiModelProperty(value = "是否办公楼会员季度绿能排行")
    private boolean officeMemberQuarterly;

    public boolean isOfficeMemberQuarterly() {
        return officeMemberQuarterly;
    }

    public void setOfficeMemberQuarterly(boolean officeMemberQuarterly) {
        this.officeMemberQuarterly = officeMemberQuarterly;
    }
}
