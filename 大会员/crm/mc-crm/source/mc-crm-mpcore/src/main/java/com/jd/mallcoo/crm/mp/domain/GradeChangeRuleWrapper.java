package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.GradeChangeRule;

import java.util.List;

/**
 * 升降级规则封装类，包含升降级条件
 *
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public class GradeChangeRuleWrapper extends GradeChangeRule {
    /**
     * 升降级条件列表
     */
    private List<GradeConditionSimple> gradeConditions;

    public List<GradeConditionSimple> getGradeConditions() {
        return gradeConditions;
    }

    public void setGradeConditions(List<GradeConditionSimple> gradeConditions) {
        this.gradeConditions = gradeConditions;
    }
}
