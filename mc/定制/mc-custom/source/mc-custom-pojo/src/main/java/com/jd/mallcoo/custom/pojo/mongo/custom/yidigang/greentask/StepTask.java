package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import org.springframework.data.mongodb.core.mapping.Field;

public class StepTask extends BaseGreenTask {
    /**
     * 步数要求
     */
    @Field("StepLimit")
    private Long stepLimit;

    public Long getStepLimit() {
        return stepLimit;
    }

    public void setStepLimit(Long stepLimit) {
        this.stepLimit = stepLimit;
    }

    public static class StepTaskReward{
        /**
         * 完成任务时的步数
         */
        @Field("Step")
        public Long step;

        public Long getStep() {
            return step;
        }

        public void setStep(Long step) {
            this.step = step;
        }
    }
}
