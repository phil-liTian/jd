package com.jd.mallcoo.tuan.service.contract.dto;

public class DesensitizationModel {

    /**
     * 姓名
     */
    private boolean isSName = false;

    /**
     * 身份证
     */
    private boolean isSIdCardNumber = false;

    /**
     * 手机号
     */
    private boolean isSMobile = false;

    /**
     * 地址
     */
    private boolean isSHomeAddress = false;

    /**
     * Email
     */
    private boolean isSEmail = false;

    /**
     * 车牌
     */
    private boolean isSCarNumber = false;

    /**
     * 昵称
     */
    private boolean isNickName = false;

    public boolean getIsSName() {
        return isSName;
    }

    public void setIsSName(boolean isSName) {
        this.isSName = isSName;
    }

    public boolean getIsSIdCardNumber() {
        return isSIdCardNumber;
    }

    public void setIsSIdCardNumber(boolean isSIdCardNumber) {
        this.isSIdCardNumber = isSIdCardNumber;
    }

    public boolean getIsSMobile() {
        return isSMobile;
    }

    public void setIsSMobile(boolean isSMobile) {
        this.isSMobile = isSMobile;
    }

    public boolean getIsSHomeAddress() {
        return isSHomeAddress;
    }

    public void setIsSHomeAddress(boolean isSHomeAddress) {
        this.isSHomeAddress = isSHomeAddress;
    }

    public boolean getIsSEmail() {
        return isSEmail;
    }

    public void setIsSEmail(boolean isSEmail) {
        this.isSEmail = isSEmail;
    }

    public boolean getIsSCarNumber() {
        return isSCarNumber;
    }

    public void setIsSCarNumber(boolean isSCarNumber) {
        this.isSCarNumber = isSCarNumber;
    }

    public boolean getIsNickName() {
        return isNickName;
    }

    public void setIsNickName(boolean isNickName) {
        this.isNickName = isNickName;
    }

    public DesensitizationModel() {
    }

    public DesensitizationModel(boolean isSName, boolean isSIdCardNumber, boolean isSMobile, boolean isSHomeAddress, boolean isSEmail, boolean isSCarNumber, boolean isNickName) {
        this.isSName = isSName;
        this.isSIdCardNumber = isSIdCardNumber;
        this.isSMobile = isSMobile;
        this.isSHomeAddress = isSHomeAddress;
        this.isSEmail = isSEmail;
        this.isSCarNumber = isSCarNumber;
        this.isNickName = isNickName;
    }
}