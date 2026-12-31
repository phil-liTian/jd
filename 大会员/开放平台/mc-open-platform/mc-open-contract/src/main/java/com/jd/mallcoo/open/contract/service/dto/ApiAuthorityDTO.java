package com.jd.mallcoo.open.contract.service.dto;

import java.util.List;

public class ApiAuthorityDTO {

    /**
     * 项目ID
     */
    private long mallId;

    /**
     * 集团ID
     */
    private long mallGroupId;

    /**
     * 应用ID
     */
    private String appId;

    /**
     * 应用名称
     */
    private String appName;

    /**
     * 开发者ID
     */
    private long devID;

    /**
     * 开发者名称
     */
    private String devName;

    /**
     * 第三方开发者logo
     */
    private String devLogo;

    /**
     * 私钥（正在使用的）
     */
    private String privateKey;

    /**
     * 公钥（正在使用的）
     */
    private String publicKey;

    /**
     * 集团ID（项目ID）SP_Mall.ProjectConfig.ID
     */
    private long projectId;

    /**
     * 组织类型  1集团  2项目  3内部
     */
    private int orgType;

    /**
     * 项目权限
     */
    private List<Long> mallIdList;

    /**
     * 接口地址
     */
    private String apiName;

    /**
     * 是否启用敏感信息检查
     */
    private boolean isCheckSensitiveInfo;


    /**
     * 禁止输出手机号码
     */
    private boolean disableOutputMobile;

    /**
     * 禁止输出地址
     */
    private boolean disableOutputAddress;

    /**
     * 禁止输出邮箱
     */
    private boolean disableOutputEmail;


    /**
     * 禁止输出微信号
     */
    private boolean disableOutputWXID;


    /**
     * 禁止输出QQ号码
     */
    private boolean disableOutputQQ;


    /**
     * 禁止输出车牌号码
     */
    private boolean disableOutputPlateNumber;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getAppId() {
        return appId;
    }

    public void setAppId(String appId) {
        this.appId = appId;
    }

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public long getDevID() {
        return devID;
    }

    public void setDevID(long devID) {
        this.devID = devID;
    }

    public String getDevName() {
        return devName;
    }

    public void setDevName(String devName) {
        this.devName = devName;
    }

    public String getDevLogo() {
        return devLogo;
    }

    public void setDevLogo(String devLogo) {
        this.devLogo = devLogo;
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

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public boolean getIsCheckSensitiveInfo() {
        return isCheckSensitiveInfo;
    }

    public void setIsCheckSensitiveInfo(boolean checkSensitiveInfo) {
        isCheckSensitiveInfo = checkSensitiveInfo;
    }

    public boolean getDisableOutputMobile() {
        return disableOutputMobile;
    }

    public void setDisableOutputMobile(boolean disableOutputMobile) {
        this.disableOutputMobile = disableOutputMobile;
    }

    public boolean getDisableOutputAddress() {
        return disableOutputAddress;
    }

    public void setDisableOutputAddress(boolean disableOutputAddress) {
        this.disableOutputAddress = disableOutputAddress;
    }

    public boolean getDisableOutputEmail() {
        return disableOutputEmail;
    }

    public void setDisableOutputEmail(boolean disableOutputEmail) {
        this.disableOutputEmail = disableOutputEmail;
    }

    public boolean getDisableOutputWXID() {
        return disableOutputWXID;
    }

    public void setDisableOutputWXID(boolean disableOutputWXID) {
        this.disableOutputWXID = disableOutputWXID;
    }

    public boolean getDisableOutputQQ() {
        return disableOutputQQ;
    }

    public void setDisableOutputQQ(boolean disableOutputQQ) {
        this.disableOutputQQ = disableOutputQQ;
    }

    public boolean getDisableOutputPlateNumber() {
        return disableOutputPlateNumber;
    }

    public void setDisableOutputPlateNumber(boolean disableOutputPlateNumber) {
        this.disableOutputPlateNumber = disableOutputPlateNumber;
    }

    public long getMallGroupId() {
        return mallGroupId;
    }

    public void setMallGroupId(long mallGroupId) {
        this.mallGroupId = mallGroupId;
    }

    public int getOrgType() {
        return orgType;
    }

    public void setOrgType(int orgType) {
        this.orgType = orgType;
    }

    public List<Long> getMallIdList() {
        return mallIdList;
    }

    public void setMallIdList(List<Long> mallIdList) {
        this.mallIdList = mallIdList;
    }
}
