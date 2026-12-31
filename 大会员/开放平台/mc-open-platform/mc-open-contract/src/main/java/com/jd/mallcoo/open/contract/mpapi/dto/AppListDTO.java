package com.jd.mallcoo.open.contract.mpapi.dto;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;

/**
 * @author zhangzhiheng19
 */
public class AppListDTO {

    /**
     * 主键ID
     */
    private String id;

    /**
     * 应用名称
     */
    private String name;

    /**
     * 私钥
     */
    private String privateKey;

    /**
     * 公钥
     */
    private String publicKey;

    /**
     * 组织类型  1集团  2项目  3内部
     */
    private int orgType;

    /**
     * 项目ID
     */
    private Long mallId;

    /**
     * 项目名称
     */
    private String mallName;

    /**
     * 集团ID
     */
    private Long mallGroupId;

    /**
     * 集团名称
     */
    private String mallGroupName;

    /**
     * 开发者ID
     */
    private long devId;

    /**
     * 开发者名称
     */
    private String devName;

    /**
     * 是否永久有效
     */
    private boolean isPerpetual;

    /**
     * 应用有效开始时间[IsPerpetual等于false时有效]
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    private LocalDateTime beginTime;

    /**
     * 应用有效结束时间[IsPerpetual等于false时有效]
     */
    @JsonFormat(pattern = "yyyy-MM-dd", timezone = "GMT+8")
    private LocalDateTime endTime;

    /**
     * 状态
     */
    private int state;

    @JsonProperty("ValidateString")
    private String validateString;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime createTime;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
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

    public int getOrgType() {
        return orgType;
    }

    public void setOrgType(int orgType) {
        this.orgType = orgType;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public Long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(Long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public String getMallGroupName() {
        return mallGroupName;
    }

    public void setMallGroupName(String mallGroupName) {
        this.mallGroupName = mallGroupName;
    }

    public long getDevId() {
        return devId;
    }

    public void setDevId(long devId) {
        this.devId = devId;
    }

    public String getDevName() {
        return devName;
    }

    public void setDevName(String devName) {
        this.devName = devName;
    }

    public boolean getIsPerpetual() {
        return isPerpetual;
    }

    public void setIsPerpetual(boolean perpetual) {
        isPerpetual = perpetual;
    }

    public LocalDateTime getBeginTime() {
        return beginTime;
    }

    public void setBeginTime(LocalDateTime beginTime) {
        this.beginTime = beginTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getValidateString() {
        return validateString;
    }

    public void setValidateString(String validateString) {
        this.validateString = validateString;
    }
}
