package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetEnergyRankListRequest extends BasePageRequest {

    @ApiModelProperty(value = "用户id")
    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    @ApiModelProperty(value = "兑换类型：1：兑换树苗 3：兑换积分")
    private Integer exchangeType;

    public Integer getExchangeType() {
        return exchangeType;
    }

    public void setExchangeType(Integer exchangeType) {
        this.exchangeType = exchangeType;
    }


    @ApiModelProperty(value = "类型：0:全部 1：收入 2：支出")
    private int type;

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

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
