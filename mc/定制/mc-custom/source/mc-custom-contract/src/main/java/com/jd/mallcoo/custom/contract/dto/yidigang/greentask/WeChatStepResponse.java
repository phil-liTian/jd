package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

public class WeChatStepResponse {
    private Long step;
    private Long todayGreenValue;
    private Long awaitGreenValue;

    public Long getStep() {
        return step;
    }

    public void setStep(Long step) {
        this.step = step;
    }

    public Long getTodayGreenValue() {
        return todayGreenValue;
    }

    public void setTodayGreenValue(Long todayGreenValue) {
        this.todayGreenValue = todayGreenValue;
    }

    public Long getAwaitGreenValue() {
        return awaitGreenValue;
    }

    public void setAwaitGreenValue(Long awaitGreenValue) {
        this.awaitGreenValue = awaitGreenValue;
    }
}
