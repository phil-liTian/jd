package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;



/**
 * 助力分享任务
 */
public class ShareTask extends BaseGreenTask {

    /**
     * 每次助力奖励绿意值
     */
    
    private Integer assistance;

    /**
     * 分享奖励次数上限
     */
    
    private Integer shareLimit;

    /**
     * 助力奖励次数上限
     */
    
    private Integer assistanceLimit;
    private ShareTaskReward reward;

    public ShareTaskReward getReward() {
        return reward;
    }

    public void setReward(ShareTaskReward reward) {
        this.reward = reward;
    }

    public Integer getAssistance() {
        return assistance;
    }

    public void setAssistance(Integer assistance) {
        this.assistance = assistance;
    }

    public Integer getShareLimit() {
        return shareLimit;
    }

    public void setShareLimit(Integer shareLimit) {
        this.shareLimit = shareLimit;
    }

    public Integer getAssistanceLimit() {
        return assistanceLimit;
    }

    public void setAssistanceLimit(Integer assistanceLimit) {
        this.assistanceLimit = assistanceLimit;
    }

    public static class ShareTaskReward{

        private Long recipient;
        private Integer done;
        private Long toDayGreenValue;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }

        public Integer getDone() {
            return done;
        }

        public void setDone(Integer done) {
            this.done = done;
        }

        public Long getToDayGreenValue() {
            return toDayGreenValue;
        }

        public void setToDayGreenValue(Long toDayGreenValue) {
            this.toDayGreenValue = toDayGreenValue;
        }
    }
}
