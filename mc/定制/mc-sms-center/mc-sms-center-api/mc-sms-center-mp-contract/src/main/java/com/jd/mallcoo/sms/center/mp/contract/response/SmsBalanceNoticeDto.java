package com.jd.mallcoo.sms.center.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonSerialize;
import com.jd.mallcoo.sms.center.common.annotation.JsonEnum;
import com.jd.mallcoo.sms.center.common.enums.SmsBalanceNoticeStatus;
import com.jd.mallcoo.sms.center.common.serialize.MyObjectSerialize;
import com.jd.mallcoo.sms.center.mp.contract.base.BaseDTO;
import com.jd.mallcoo.sms.center.mp.contract.request.NoticeMallRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
@JsonSerialize(using = MyObjectSerialize.class)
public class SmsBalanceNoticeDto extends BaseDTO {
    /**
     * 主键
     */
    @JsonProperty("Id")
    private long id;
    /**
     * 提醒人姓名
     */
    @JsonProperty("NoticeUserName")
    private String noticeUserName ;
    /**
     * 提醒人邮箱
     */
    @JsonProperty("NoticeUserEmail")
    private String noticeUserEmail ;
    /**
     * 通知商场
     */
    @JsonProperty("NoticeMalls")
    private List<NoticeMallRequest> noticeMalls ;
    /**
     * 状态
     */
    @JsonProperty("Status")
    @JsonEnum
    private SmsBalanceNoticeStatus status ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getNoticeUserName() {
        return noticeUserName;
    }

    public void setNoticeUserName(String noticeUserName) {
        this.noticeUserName = noticeUserName;
    }

    public String getNoticeUserEmail() {
        return noticeUserEmail;
    }

    public void setNoticeUserEmail(String noticeUserEmail) {
        this.noticeUserEmail = noticeUserEmail;
    }

    public List<NoticeMallRequest> getNoticeMalls() {
        return noticeMalls;
    }

    public void setNoticeMalls(List<NoticeMallRequest> noticeMalls) {
        this.noticeMalls = noticeMalls;
    }

    public SmsBalanceNoticeStatus getStatus() {
        return status;
    }

    public void setStatus(SmsBalanceNoticeStatus status) {
        this.status = status;
    }
}
