package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-03-31
 */
public class GradeMarginConditionModel {
    //
    // 摘要:
    //     目标会员卡名称
    @JsonProperty("MemberCardName")
    private String memberCardName ;

    //
    // 摘要:
    //     目标会员卡ID
    @JsonProperty("MemberCardID")
    private long memberCardID ;

    //
    // 摘要:
    //     当前会员卡ID
    @JsonProperty("CurrentMemberCardID")
    private long currentMemberCardID ;

    //
    // 摘要:
    //     当前会员卡名称
    @JsonProperty("CurrentMemberCardName")
    private String currentMemberCardName ;

    //
    // 摘要:
    //     升级会员卡条件集合
    @JsonProperty("GradeConditionList")
    private List<GradeConditionModel> gradeConditionList ;

    public static  class  GradeConditionModel{
        //
        // 摘要:
        //     升级条件值
        @JsonProperty("ConditionValue")
        private double conditionValue ;

        //
        // 摘要:
        //     当前已获得值
        @JsonProperty("CurrentConditionValue")
        private double currentConditionValue;

        //
        // 摘要:
        //     升级条件总值
        @JsonProperty("ConditionSumValue")
        private double conditionSumValue ;

        //
        // 摘要:
        //     进度值（360）
        @JsonProperty("ProgressRate")
        private double progressRate;

        //
        // 摘要:
        //     升级时间条件
        @JsonProperty("UpGradeTimeCondition")
        private int upGradeTimeCondition ;

        //
        // 摘要:
        //     升级条件
        @JsonProperty("UpGradeCondition")
        private int upGradeCondition;

        @JsonProperty("GradeYearCondition")
        private int gradeYearCondition ;

        public double getConditionValue() {
            return conditionValue;
        }

        public void setConditionValue(double conditionValue) {
            this.conditionValue = conditionValue;
        }

        public double getCurrentConditionValue() {
            return currentConditionValue;
        }

        public void setCurrentConditionValue(double currentConditionValue) {
            this.currentConditionValue = currentConditionValue;
        }

        public double getConditionSumValue() {
            return conditionSumValue;
        }

        public void setConditionSumValue(double conditionSumValue) {
            this.conditionSumValue = conditionSumValue;
        }

        public double getProgressRate() {
            return progressRate;
        }

        public void setProgressRate(double progressRate) {
            this.progressRate = progressRate;
        }

        public int getUpGradeTimeCondition() {
            return upGradeTimeCondition;
        }

        public void setUpGradeTimeCondition(int upGradeTimeCondition) {
            this.upGradeTimeCondition = upGradeTimeCondition;
        }

        public int getUpGradeCondition() {
            return upGradeCondition;
        }

        public void setUpGradeCondition(int upGradeCondition) {
            this.upGradeCondition = upGradeCondition;
        }

        public int getGradeYearCondition() {
            return gradeYearCondition;
        }

        public void setGradeYearCondition(int gradeYearCondition) {
            this.gradeYearCondition = gradeYearCondition;
        }
    }

    public String getMemberCardName() {
        return memberCardName;
    }

    public void setMemberCardName(String memberCardName) {
        this.memberCardName = memberCardName;
    }

    public long getMemberCardID() {
        return memberCardID;
    }

    public void setMemberCardID(long memberCardID) {
        this.memberCardID = memberCardID;
    }

    public long getCurrentMemberCardID() {
        return currentMemberCardID;
    }

    public void setCurrentMemberCardID(long currentMemberCardID) {
        this.currentMemberCardID = currentMemberCardID;
    }

    public String getCurrentMemberCardName() {
        return currentMemberCardName;
    }

    public void setCurrentMemberCardName(String currentMemberCardName) {
        this.currentMemberCardName = currentMemberCardName;
    }

    public List<GradeConditionModel> getGradeConditionList() {
        return gradeConditionList;
    }

    public void setGradeConditionList(List<GradeConditionModel> gradeConditionList) {
        this.gradeConditionList = gradeConditionList;
    }
}
