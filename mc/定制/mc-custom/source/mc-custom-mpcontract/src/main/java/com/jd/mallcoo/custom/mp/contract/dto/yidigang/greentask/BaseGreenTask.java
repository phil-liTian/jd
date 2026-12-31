package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;

import java.time.LocalDateTime;

public class BaseGreenTask implements ICustomValidate {

    /**
     * 完成任务奖励的绿意值
     */
    private Integer greenValue;

    public Integer getGreenValue() {
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    @Override
    public String validate() {
        return null;
    }
}
