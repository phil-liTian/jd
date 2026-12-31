package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;


import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;

import java.util.List;

/**
 * 打卡任务
 */
public class ClockTask extends BaseGreenTask {
    /**
     * 任务跳转链接
     */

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

    private Long rewardId;

    @Override
    public String validate() {
//        if(linkUrl==null){
//            return "请选择链接";
//        }
        if(checkpoints==null|| checkpoints.isEmpty()){
            return "请配置打卡点位";
        }

        if(checkType==null|| checkType<=0||checkType>3){
            return "完成任务方式错误";
        }
//        if(rewardId==null||rewardId==0){
//            return "完成任务奖励不能为空";
//        }
//        if(getGreenValue()==null||getGreenValue()==0){
//            return "完成任务奖励绿意值不能为空";
//        }
        return super.validate();
    }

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

    public static class ClockTaskReward implements IGreenDetail {
        /**
         * 打卡点信息
         */

        private Checkpoint checkpoint;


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

        @Override
        public String Description() {
            if (allCheck != null && allCheck) {
                return "完成打卡任务";
            } else {
                return String.format("完成打卡点【%s】打卡",checkpoint.getPointName());
            }
        }
    }
}
