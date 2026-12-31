package com.jd.mallcoo.open.contract.mpapi.dto;

/**
 * @author zhangzhiheng19
 */
public class AppNotifyDTO {

    /**
     * 主键id
     */
    private long id;

    /**
     * 通知业务id
     */
    private long notifyId;

    /**
     * 通知Code
     */
    private String notifyCode;

    /**
     * 通知名称
     */
    private String notifyName;

    /**
     * 业务类别
     */
    private Integer bizId;

    /**
     * 回调通知url
     */
    private String notifyUrl;

    /**
     * 订阅状态 0-关闭 1-开启
     */
    private int status;

    /**
     * 文档id
     */
    private Long docId;

    public long getId() {
        return this.id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getNotifyId() {
        return this.notifyId;
    }

    public void setNotifyId(long notifyId) {
        this.notifyId = notifyId;
    }

    public String getNotifyUrl() {
        return this.notifyUrl;
    }

    public void setNotifyUrl(String notifyUrl) {
        this.notifyUrl = notifyUrl;
    }

    public int getStatus() {
        return this.status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getNotifyName() {
        return this.notifyName;
    }

    public void setNotifyName(String notifyName) {
        this.notifyName = notifyName;
    }

    public Integer getBizId() {
        return this.bizId;
    }

    public void setBizId(Integer bizId) {
        this.bizId = bizId;
    }

    public Long getDocId() {
        return this.docId;
    }

    public void setDocId(Long docId) {
        this.docId = docId;
    }

    public String getNotifyCode() {
        return this.notifyCode;
    }

    public void setNotifyCode(String notifyCode) {
        this.notifyCode = notifyCode;
    }
}
