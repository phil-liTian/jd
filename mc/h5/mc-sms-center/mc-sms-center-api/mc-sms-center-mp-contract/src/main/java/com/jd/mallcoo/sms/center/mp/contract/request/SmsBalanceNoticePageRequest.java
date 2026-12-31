package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.sms.center.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class SmsBalanceNoticePageRequest extends BasePageRequest {
    /**
     * 提醒人姓名
     */
    @JsonProperty("NoticeUserName")
    private String noticeUserName ;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status ;

    public String getNoticeUserName() {
        return noticeUserName;
    }

    public void setNoticeUserName(String noticeUserName) {
        this.noticeUserName = noticeUserName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
