package com.jd.mallcoo.service.contract.dto.v1.querycoupon.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据发券订单/券码集合，获取对应的券信息整合 入参
 */
@ApiModel("根据发券订单/券码集合，获取对应的券信息整合 入参")
public class GetInfoGroupParam {
    @ApiModelProperty(value = "商场ID【必填】", required = true)
    private long MallID;

    @ApiModelProperty(value = "用户ID【必填】", required = true)
    private long UserID;

    @ApiModelProperty(value = "三级渠道ID/发券订单ID【必填】", required = true)
    private List<String> BusinessIDList;

    @ApiModelProperty(value = "卡券模板编号（填入则 根据“BusinessIDList”来做二次过滤）【选填】", required = false)
    private String RuleNo;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }

    public List<String> getBusinessIDList() {
        return BusinessIDList;
    }

    public void setBusinessIDList(List<String> BusinessIDList) {
        this.BusinessIDList = BusinessIDList;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }
}
