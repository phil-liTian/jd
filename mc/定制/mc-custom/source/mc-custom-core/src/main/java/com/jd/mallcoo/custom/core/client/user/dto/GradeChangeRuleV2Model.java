package com.jd.mallcoo.custom.core.client.user.dto;

import java.util.List;

public class GradeChangeRuleV2Model {
    public Long MallID;
    public Long GradeType;
    public Long CurrentMemberCardConfigID;
    public String CurrentMemberCardConfigTitle;
    public Long PositionMemberCardConfigID;
    public String PositionMemberCardConfigTitle;
    public Long PositionCardLevel;
    public List<GradeChangeConditionModel> GradeConditionList;
}