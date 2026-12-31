package com.jd.mallcoo.sms.center.pojo.mongo;

import com.jd.mallcoo.sms.center.common.enums.SmsBalanceNoticeStatus;
import com.jd.mallcoo.sms.center.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.sms.center.pojo.mongo.base.MallInfo;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 */
@Document(collection = "SmsBalanceNotice")
public  class SmsBalanceNotice extends BaseEntity {
    /**
     * 提醒人姓名
     */
    @Field("NoticeUserName")
    private String noticeUserName ;
    /**
     * 提醒人邮箱
     */
    @Field("NoticeUserEmail")
    private String noticeUserEmail ;
    /**
     * 通知项目
     */
    @Field("NoticeMalls")
    private List<MallInfo> noticeMalls ;
    /**
     * 状态
     */
    @Field("Status")
    private SmsBalanceNoticeStatus status ;

    /**
     * 原始Id
     */
    @Field("OriginalId")
    private long originalId;

    public long getOriginalId() {
        return originalId;
    }

    public void setOriginalId(long originalId) {
        this.originalId = originalId;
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

    public List<MallInfo> getNoticeMalls() {
        return noticeMalls;
    }

    public void setNoticeMalls(List<MallInfo> noticeMalls) {
        this.noticeMalls = noticeMalls;
    }

    public SmsBalanceNoticeStatus getStatus() {
        return status;
    }

    public void setStatus(SmsBalanceNoticeStatus status) {
        this.status = status;
    }
}
