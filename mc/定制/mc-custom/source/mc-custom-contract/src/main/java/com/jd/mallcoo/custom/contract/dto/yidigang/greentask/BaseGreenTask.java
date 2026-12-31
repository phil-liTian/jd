package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

public class BaseGreenTask {
    private Long waitGreenValue;
    private Long greenValue;
    private Integer status;

    public Long getWaitGreenValue() {
        return waitGreenValue;
    }

    public void setWaitGreenValue(Long waitGreenValue) {
        this.waitGreenValue = waitGreenValue;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getGreenValue() {
        if(greenValue==null){
            greenValue=0L;
        }
        return greenValue;
    }

    public void setGreenValue(Long greenValue) {
        this.greenValue = greenValue;
    }
}
