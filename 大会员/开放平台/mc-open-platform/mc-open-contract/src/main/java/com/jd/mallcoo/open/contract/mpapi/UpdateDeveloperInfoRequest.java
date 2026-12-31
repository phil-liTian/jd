package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class UpdateDeveloperInfoRequest {

    /**
     * 主键
     */
    @NotNull
    private Long id;

    /**
     * 第三方名称
     */
    @NotNull
    private String name;

    /**
     * 第三方简介
     */
    @NotNull
    private String desc;

    /**
     * 对接人手机号码
     */
    private String phoneNumber;

    /**
     * 对接人真实姓名
     */
    private String realName;

    /**
     * 邮箱
     */
    @NotNull
    private String email;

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

    /**
     * 关联角色id列表
     */
    private List<Long> roleIdList;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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

    public boolean getIsCheckSensitiveInfo() {
        return isCheckSensitiveInfo;
    }

    public void setIsCheckSensitiveInfo(boolean checkSensitiveInfo) {
        this.isCheckSensitiveInfo = checkSensitiveInfo;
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

    public List<Long> getRoleIdList() {
        return roleIdList;
    }

    public void setRoleIdList(List<Long> roleIdList) {
        this.roleIdList = roleIdList;
    }
}
