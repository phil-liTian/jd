package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 打卡任务
 */
public class ClockTask extends BaseGreenTask {
    /**
     * 任务跳转链接
     */
    @Field("LinkUrl")
    private LinkConfig linkUrl;

    /**
     * 打卡点位
     */
    private List<Checkpoint> checkpoints;
    /**
     * 打卡任务完成方式
     * 1：扫任意码完成任务，其他码继续发放码的奖励
     * 2：无顺序全部完成扫码完成任务
     * 3：按顺序扫码完成
     */
    private Integer checkType;
    /**
     * 奖励id
     */
    @Field("RewardId")
    private Long rewardId;

    public LinkConfig getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(LinkConfig linkUrl) {
        this.linkUrl = linkUrl;
    }

    public List<Checkpoint> getCheckpoints() {
        return checkpoints;
    }

    public void setCheckpoints(List<Checkpoint> checkpoints) {
        this.checkpoints = checkpoints;
    }

    public Integer getCheckType() {
        return checkType;
    }

    public void setCheckType(Integer checkType) {
        this.checkType = checkType;
    }

    public Long getRewardId() {
        return rewardId;
    }

    public void setRewardId(Long rewardId) {
        this.rewardId = rewardId;
    }

    public static class ClockTaskReward {
        /**
         * 打卡点信息
         */
        @Field("Checkpoint")
        private Checkpoint checkpoint;

        @Field("AllCheck")
        private Boolean allCheck;

        public Checkpoint getCheckpoint() {
            return checkpoint;
        }

        public void setCheckpoint(Checkpoint checkpoint) {
            this.checkpoint = checkpoint;
        }

        public Boolean getAllCheck() {
            return allCheck;
        }

        public void setAllCheck(Boolean allCheck) {
            this.allCheck = allCheck;
        }
    }
}
