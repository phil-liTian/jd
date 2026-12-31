package com.jd.mallcoo.custom.contract.response.xtd;

import io.swagger.annotations.ApiModelProperty;

public class QueryLTMemberInfoResponse {

    @ApiModelProperty(value = "直客通会员id")
    private String memberId;

    @ApiModelProperty("会员手机号")
    private String memberMobile;

    @ApiModelProperty("直客通会员等级")
    private String memberLevel;

    @ApiModelProperty(value = "会员名称")
    private String memberName;

    public String getMemberId() {
        return memberId;
    }

    public void setMemberId(String memberId) {
        this.memberId = memberId;
    }

    public String getMemberMobile() {
        return memberMobile;
    }

    public void setMemberMobile(String memberMobile) {
        this.memberMobile = memberMobile;
    }

    public String getMemberLevel() {
        return memberLevel;
    }

    public void setMemberLevel(String memberLevel) {
        this.memberLevel = memberLevel;
    }

    public String getMemberName() {
        return memberName;
    }

    public void setMemberName(String memberName) {
        this.memberName = memberName;
    }
}
