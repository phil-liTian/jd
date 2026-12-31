package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class AppKeyDTO {

    /**
     * 主键ID
     */
    private long id;

    /**
     * 开发者ID
     */
    private long devId;

    /**
     * 私钥
     */
    private String privateKey;

    /**
     * 公钥
     */
    private String publicKey;

    /**
     * 消息体密钥类型 现在暂时只有一种，AES256
     * 0-AES256
     */
    private int bodyKeyType;

    /**
     * 消息体密钥
     */
    private String bodyKey;

    /**
     * 是否为临时有效
     */
    private boolean isTemporary;

    /**
     * 失效时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 废除人ID
     */
    private long annulId;

    /**
     * 废除人
     */
    private String annulName;

    /**
     * 废除时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    private LocalDateTime annulTime;

    private boolean showFlag;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public boolean getIsTemporary() {
        return isTemporary;
    }

    public void setIsTemporary(boolean temporary) {
        isTemporary = temporary;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public long getAnnulId() {
        return annulId;
    }

    public void setAnnulId(long annulId) {
        this.annulId = annulId;
    }

    public String getAnnulName() {
        return annulName;
    }

    public void setAnnulName(String annulName) {
        this.annulName = annulName;
    }

    public LocalDateTime getAnnulTime() {
        return annulTime;
    }

    public void setAnnulTime(LocalDateTime annulTime) {
        this.annulTime = annulTime;
    }

    public int getBodyKeyType() {
        return this.bodyKeyType;
    }

    public void setBodyKeyType(int bodyKeyType) {
        this.bodyKeyType = bodyKeyType;
    }

    public String getBodyKey() {
        return this.bodyKey;
    }

    public void setBodyKey(String bodyKey) {
        this.bodyKey = bodyKey;
    }

    public boolean getShowFlag() {
        return this.showFlag;
    }

    public void setShowFlag(boolean showFlag) {
        this.showFlag = showFlag;
    }
}
