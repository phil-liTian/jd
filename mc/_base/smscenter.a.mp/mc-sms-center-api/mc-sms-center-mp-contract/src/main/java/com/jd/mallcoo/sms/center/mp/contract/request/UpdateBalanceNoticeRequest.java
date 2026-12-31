package com.jd.mallcoo.sms.center.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-24
 */
public class UpdateBalanceNoticeRequest {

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
     * 通知项目
     */
    @JsonProperty("NoticeMalls")
    private List<NoticeMallRequest> noticeMalls ;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status ;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
