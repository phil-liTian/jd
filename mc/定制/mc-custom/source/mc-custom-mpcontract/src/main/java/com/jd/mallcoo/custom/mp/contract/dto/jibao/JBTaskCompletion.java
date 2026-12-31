package com.jd.mallcoo.custom.mp.contract.dto.jibao;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

public class JBTaskCompletion extends BaseDto {
    /**
     * 用户id
     */
    private Long userId;

    /**
     * 日期(yyyy-MM-dd)
     */
    private String date;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getDate() {
        return date;
    }

    public void setDate(String date) {
        this.date = date;
    }
}
