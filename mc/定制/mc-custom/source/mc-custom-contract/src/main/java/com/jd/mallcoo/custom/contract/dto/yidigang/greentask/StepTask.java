package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;



public class StepTask extends BaseGreenTask {
    /**
     * 步数要求
     */
    
    private Long stepLimit;

    private StepTaskReward reward;

    public StepTaskReward getReward() {
        return reward;
    }

    public void setReward(StepTaskReward reward) {
        this.reward = reward;
    }

    public Long getStepLimit() {
        return stepLimit;
    }

    public void setStepLimit(Long stepLimit) {
        this.stepLimit = stepLimit;
    }

    public static class StepTaskReward{

        private Long recipient;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }
    }
}
