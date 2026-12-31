package com.jd.mallcoo.custom.contract.dto.tianhuan.greenactive;



import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.dto.rewardcenter.RewardConfig;

import java.time.LocalDateTime;
import java.util.List;

public class CheckPointStep {

    private Long stepId;
    /**
     * 阶段开始时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    /**
     * 阶段结束时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;
    /**
     * 打卡点位
     */
    
    private List<Point> points;
    /**
     * 奖励id
     */

    private RewardConfig rewardConfig;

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

    public RewardConfig getRewardConfig() {
        return rewardConfig;
    }

    public void setRewardConfig(RewardConfig rewardConfig) {
        this.rewardConfig = rewardConfig;
    }

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }
}
