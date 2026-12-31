package com.jd.mallcoo.open.contract.service.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author zhangzhiheng19
 */
public class OpenAppDTO {

    /**
     * 项目ID
     */
    @JsonProperty("MallID")
    private Long mallId;


    /**
     * 应用ID
     */
    @JsonProperty("AppID")
    private String appId;


    /**
     * 开发者ID
     */
    @JsonProperty("DevID")
    private Long devId;


    /**
     * 开发者名称
     */
    @JsonProperty("DevName")
    private String devName;


    /**
     * 私钥（正在使用的）
     */
    @JsonProperty("PrivateKey")
    private String privateKey;


    /**
     * 公钥（正在使用的）
     */
    @JsonProperty("PublicKey")
    private String publicKey;


    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    @JsonProperty("ProjectID")
    private Long projectId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public Long getDevId() {
        return devId;
    }

    public void setDevId(Long devId) {
        this.devId = devId;
    }

    public String getDevName() {
        return devName;
    }

    public void setDevName(String devName) {
        this.devName = devName;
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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
