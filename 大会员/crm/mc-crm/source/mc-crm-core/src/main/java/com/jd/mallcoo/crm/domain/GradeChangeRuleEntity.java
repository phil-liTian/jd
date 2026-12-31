package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import com.jd.mallcoo.crm.pojo.GradeCondition;

import java.util.List;

/**
 * @author zzc
 */
public class GradeChangeRuleEntity extends GradeChangeRule {

    private List<GradeCondition> gradeConditions;

    public List<GradeCondition> getGradeConditions() {
        return gradeConditions;
    }

    public void setGradeConditions(List<GradeCondition> gradeConditions) {
        this.gradeConditions = gradeConditions;
    }
}
