package com.jd.mallcoo.service.contract.dto.v1.rule.param;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 获取投放的券模板基本信息列表 入参
 */
@ApiModel("获取投放的券模板基本信息列表 入参")
public class GetRuleByPutIDsParam {

    @ApiModelProperty(value = "集团ID【集团业务必填，否则请勿传入】", required = true)
    private long GroupID;

    @ApiModelProperty(value = "商场ID【商场业务必填，集团业务请勿传入】", required = true)
    private long MallID;

    @ApiModelProperty(value = "投放ID集合【必填】", required = true)
    private List<Long> PICMIDList;

    @ApiModelProperty(value = "用户ID【选填，传入要领券的用户ID，接口会返回该用户在相关限制下的已领取数量】", required = false)
    private long UserID;

    public long getGroupID() {
        return GroupID;
    }

    public void setGroupID(long GroupID) {
        this.GroupID = GroupID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public List<Long> getPICMIDList() {
        return PICMIDList;
    }

    public void setPICMIDList(List<Long> PICMIDList) {
        this.PICMIDList = PICMIDList;
    }

    public long getUserID() {
        return UserID;
    }

    public void setUserID(long UserID) {
        this.UserID = UserID;
    }
}
