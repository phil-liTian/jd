package com.jd.mallcoo.custom.core.service.sendchannel.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 10:53
 * @desc : 发送结果
 */
public class SendResultDto {
    private boolean success;

    private String message;

    public boolean isSuccess() {
        return success;
    }

    public void setSuccess(boolean success) {
        this.success = success;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }
}
