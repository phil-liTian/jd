package com.jd.mallcoo.open.contract.openapi.pojo;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 开放平台公共参数
 */
public class BasicInfo {

    // 商场ID
    @JsonProperty("MallID")
    private Long mallID;

    // 集团ID
    @JsonProperty("MallGroupID")
    private Long mallGroupID;

    // 应用商场集合
    @JsonProperty("MallIDList")
    private List<Long> mallIDList;

    // 应用ID
    @JsonProperty("AppID")
    private String appID;

    // 应用ID
    @JsonProperty("AppName")
    private String appName;

    // 开发者ID
    @JsonProperty("DevID")
    private Long devID;

    // 开发者名称
    @JsonProperty("DevName")
    private String devName;

    // 私钥（正在使用的）
    @JsonProperty("PrivateKey")
    private String privateKey;

    // 公钥（正在使用的）
    @JsonProperty("PublicKey")
    private String publicKey;

    // 集团ID（项目ID）SP_Mall.ProjectConfig.ID
    @JsonProperty("ProjectID")
    private Long projectID;

    // 组织类型 1集团 2商场
    @JsonProperty("OrgType")
    private Integer orgType;

    // 接口地址
    @JsonProperty("APIName")
    private String apiName;

    // 日志追踪ID(第一次新增日志的主键ID)
    @JsonProperty("Mc_LogTraceID")
    private String mcLogTraceID;

    // 是否启用敏感信息检查
    @JsonProperty("IsCheckSensitiveInfo")
    private Boolean isCheckSensitiveInfo;

    // 禁止输出手机号码
    @JsonProperty("DisableOutputMobile")
    private Boolean disableOutputMobile;

    // 禁止输出地址
    @JsonProperty("DisableOutputAddress")
    private Boolean disableOutputAddress;

    // 禁止输出邮箱
    @JsonProperty("DisableOutputEmail")
    private Boolean disableOutputEmail;

    // 禁止输出微信号
    @JsonProperty("DisableOutputWXID")
    private Boolean disableOutputWXID;

    // 禁止输出QQ号码
    @JsonProperty("DisableOutputQQ")
    private Boolean disableOutputQQ;

    // 禁止输出车牌号码
    @JsonProperty("DisableOutputPlateNumber")
    private Boolean disableOutputPlateNumber;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public Long getMallGroupID() {
        return mallGroupID;
    }

    public void setMallGroupID(Long mallGroupID) {
        this.mallGroupID = mallGroupID;
    }

    public List<Long> getMallIDList() {
        return mallIDList;
    }

    public void setMallIDList(List<Long> mallIDList) {
        this.mallIDList = mallIDList;
    }

    public String getAppID() {
        return appID;
    }

    public void setAppID(String appID) {
        this.appID = appID;
    }

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public Long getDevID() {
        return devID;
    }

    public void setDevID(Long devID) {
        this.devID = devID;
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

    public Long getProjectID() {
        return projectID;
    }

    public void setProjectID(Long projectID) {
        this.projectID = projectID;
    }

    public Integer getOrgType() {
        return orgType;
    }

    public void setOrgType(Integer orgType) {
        this.orgType = orgType;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getMcLogTraceID() {
        return mcLogTraceID;
    }

    public void setMcLogTraceID(String mcLogTraceID) {
        this.mcLogTraceID = mcLogTraceID;
    }

    public Boolean getCheckSensitiveInfo() {
        return isCheckSensitiveInfo;
    }

    public void setCheckSensitiveInfo(Boolean checkSensitiveInfo) {
        isCheckSensitiveInfo = checkSensitiveInfo;
    }

    public Boolean getDisableOutputMobile() {
        return disableOutputMobile;
    }

    public void setDisableOutputMobile(Boolean disableOutputMobile) {
        this.disableOutputMobile = disableOutputMobile;
    }

    public Boolean getDisableOutputAddress() {
        return disableOutputAddress;
    }

    public void setDisableOutputAddress(Boolean disableOutputAddress) {
        this.disableOutputAddress = disableOutputAddress;
    }

    public Boolean getDisableOutputEmail() {
        return disableOutputEmail;
    }

    public void setDisableOutputEmail(Boolean disableOutputEmail) {
        this.disableOutputEmail = disableOutputEmail;
    }

    public Boolean getDisableOutputWXID() {
        return disableOutputWXID;
    }

    public void setDisableOutputWXID(Boolean disableOutputWXID) {
        this.disableOutputWXID = disableOutputWXID;
    }

    public Boolean getDisableOutputQQ() {
        return disableOutputQQ;
    }

    public void setDisableOutputQQ(Boolean disableOutputQQ) {
        this.disableOutputQQ = disableOutputQQ;
    }

    public Boolean getDisableOutputPlateNumber() {
        return disableOutputPlateNumber;
    }

    public void setDisableOutputPlateNumber(Boolean disableOutputPlateNumber) {
        this.disableOutputPlateNumber = disableOutputPlateNumber;
    }
}
