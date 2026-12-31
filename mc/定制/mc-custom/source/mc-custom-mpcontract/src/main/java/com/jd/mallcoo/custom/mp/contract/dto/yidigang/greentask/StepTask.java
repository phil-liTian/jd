package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

public class StepTask extends BaseGreenTask {
    /**
     * 步数要求
     */

    private Long stepLimit;

    public Long getStepLimit() {
        return stepLimit;
    }

    public void setStepLimit(Long stepLimit) {
        this.stepLimit = stepLimit;
    }

    @Override
    public String validate() {
        if(getGreenValue()==null||getGreenValue()<=0){
            return "奖励绿意值不能为空";
        }
        if(stepLimit==null||stepLimit<=0){
            return "步数要求不能为空";
        }
        return super.validate();
    }

    public static class StepTaskReward implements IGreenDetail {
        /**
         * 完成任务时的步数
         */

        public Long step;

        public Long getStep() {
            return step;
        }

        public void setStep(Long step) {
            this.step = step;
        }

        @Override
        public String Description() {
            return String.format("完成绿色步数%d步", step);
        }
    }
}
