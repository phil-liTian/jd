package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

public class CheckPointStep {
    @Field("StepId")
    private Long stepId;
    /**
     * 阶段开始时间
     */
    @Field("Begin")
    private LocalDateTime begin;
    /**
     * 阶段结束时间
     */
    @Field("End")
    private LocalDateTime end;
    /**
     * 打卡点位
     */
    @Field("Points")
    private List<Point> points;
    /**
     * 奖励id
     */
    @Field("RewardId")
    private Long rewardId;

    public Long getStepId() {
        return stepId;
    }

    public void setStepId(Long stepId) {
        this.stepId = stepId;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }

    public List<Point> getPoints() {
        return points;
    }

    public void setPoints(List<Point> points) {
        this.points = points;
    }

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }
}
