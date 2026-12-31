package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

/**
 * @author liuxiaoqing45
 * @date 2022-01-13
 */
public class RelegationDetailedDto extends BaseDto {
    /**
     * 文件名
     */
    private String fileName;
    /**
     * 用户ID
     */
    private Long userId;
    /**
     * 手机号
     */
    private String mobile;
    /**
     * 是否成功
     */
    private boolean isSuccess;
    /**
     * 失败原因
     */
    private String failMessage;

    public String getFileName() {
        return fileName;
    }

    public void setFileName(String fileName) {
        this.fileName = fileName;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public boolean isSuccess() {
        return isSuccess;
    }

    public void setSuccess(boolean success) {
        isSuccess = success;
    }

    public String getFailMessage() {
        return failMessage;
    }

    public void setFailMessage(String failMessage) {
        this.failMessage = failMessage;
    }
}
