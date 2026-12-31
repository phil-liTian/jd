package com.jd.mallcoo.service.inner.contract.v1.taskz.model;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("规则变更通知MQ模型")
public class RuleChangeNotifyMqModel {

    @ApiModelProperty(value = "集团ID（集团券有值）", required = false)
    private long GroupID;

    @ApiModelProperty(value = "商场ID（商场中的券有值）", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long RuleID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String RuleNo;

    @ApiModelProperty(value = "券平台类别", required = false)
    private int PlatformType;

    @ApiModelProperty(value = "所有投放业务PICID集合（如果没有值，则表示该券模板没有在任何一个业务投放过）", required = false)
    private List<Long> PICIDList;

    @ApiModelProperty(value = "变更时间", required = false)
    private LocalDateTime ChangeTime;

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

    public long getRuleID() {
        return RuleID;
    }

    public void setRuleID(long RuleID) {
        this.RuleID = RuleID;
    }

    public String getRuleNo() {
        return RuleNo;
    }

    public void setRuleNo(String RuleNo) {
        this.RuleNo = RuleNo;
    }

    public int getPlatformType() {
        return PlatformType;
    }

    public void setPlatformType(int PlatformType) {
        this.PlatformType = PlatformType;
    }

    public List<Long> getPICIDList() {
        return PICIDList;
    }

    public void setPICIDList(List<Long> PICIDList) {
        this.PICIDList = PICIDList;
    }

    public LocalDateTime getChangeTime() {
        return ChangeTime;
    }

    public void setChangeTime(LocalDateTime ChangeTime) {
        this.ChangeTime = ChangeTime;
    }
}
