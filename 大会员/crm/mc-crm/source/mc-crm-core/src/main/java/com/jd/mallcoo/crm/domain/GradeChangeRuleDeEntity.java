package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import com.jd.mallcoo.crm.pojo.GradeCondition;

import java.util.List;

public class GradeChangeRuleDeEntity extends GradeChangeRule {

    private List<GradeConditionDeEntity> gradeConditions;

    public List<GradeConditionDeEntity> getGradeConditions() {
        return gradeConditions;
    }

    public void setGradeConditions(List<GradeConditionDeEntity> gradeConditions) {
        this.gradeConditions = gradeConditions;
    }
}
