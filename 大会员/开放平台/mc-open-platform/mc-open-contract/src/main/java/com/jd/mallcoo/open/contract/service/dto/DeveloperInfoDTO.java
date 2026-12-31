package com.jd.mallcoo.open.contract.service.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author zhangzhiheng19
 */
public class DeveloperInfoDTO {

    /**
     * 开发者id
     */
    @ApiModelProperty("开发者id")
    private long id;

    /**
     * 第三方名称
     */
    @ApiModelProperty("第三方名称")
    private String name;

    /**
     * 第三方简介
     */
    @ApiModelProperty("第三方简介")
    private String desc;

    /**
     * 对接人手机号码
     */
    @ApiModelProperty("对接人手机号码")
    private String phoneNumber;

    /**
     * 对接人真实姓名
     */
    @ApiModelProperty("对接人真实姓名")
    private String realName;

    /**
     * 邮箱
     */
    @ApiModelProperty("邮箱")
    private String email;

    /**
     * 状态 1-启用 0-冻结
     */
    @ApiModelProperty("状态 1-启用 0-冻结")
    private int state;

    /**
     * 是否启用敏感信息检查
     */
    @ApiModelProperty("是否启用敏感信息检查")
    private boolean isCheckSensitiveInfo;

    /**
     * 禁止输出手机号码
     */
    @ApiModelProperty("禁止输出手机号码")
    private boolean disableOutputMobile;

    /**
     * 禁止输出地址
     */
    @ApiModelProperty("禁止输出地址")
    private boolean disableOutputAddress;

    /**
     * 禁止输出邮箱
     */
    @ApiModelProperty("禁止输出邮箱")
    private boolean disableOutputEmail;

    /**
     * 禁止输出微信号
     */
    @ApiModelProperty("禁止输出微信号")
    private boolean disableOutputWXID;

    /**
     * 禁止输出QQ号码
     */
    @ApiModelProperty("禁止输出QQ号码")
    private boolean disableOutputQQ;

    /**
     * 禁止输出车牌号码
     */
    @ApiModelProperty("禁止输出车牌号码")
    private boolean disableOutputPlateNumber;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getPhoneNumber() {
        return phoneNumber;
    }

    public void setPhoneNumber(String phoneNumber) {
        this.phoneNumber = phoneNumber;
    }

    public String getRealName() {
        return realName;
    }

    public void setRealName(String realName) {
        this.realName = realName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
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
}
