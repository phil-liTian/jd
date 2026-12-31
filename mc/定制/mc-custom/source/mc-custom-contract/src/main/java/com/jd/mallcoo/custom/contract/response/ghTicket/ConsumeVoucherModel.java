package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class ConsumeVoucherModel {

    /**
     * 电子票码
     */
    @ApiModelProperty(value = "电子票码")
    private String eticketNo;

    /**
     * 二维码地址
     */
    @ApiModelProperty(value = "二维码地址")
    private String eticketUrl;

    /**
     * 是否实名:0否 1:是
     */
    @ApiModelProperty(value = "是否实名:0否 1:是")
    private int realFlag;

    /**
     * 实名对应使用人姓名
     */
    @ApiModelProperty(value = "实名对应使用人姓名")
    private String name;

    /**
     * 实名对应使用人手机号码
     */
    @ApiModelProperty(value = "实名对应使用人手机号码")
    private String mobile;

    /**
     * 实名对应使用人证件号
     */
    @ApiModelProperty(value = "实名对应使用人证件号")
    private String certno;

    /**
     * 状态 0未使用 1已使用 2已冻结(退单中) 3已退
     */
    @ApiModelProperty(value = "状态 0未使用 1已使用 2已冻结(退单中) 3已退")
    private int status;

    public String getEticketNo() {
        return eticketNo;
    }

    public void setEticketNo(String eticketNo) {
        this.eticketNo = eticketNo;
    }

    public String getEticketUrl() {
        return eticketUrl;
    }

    public void setEticketUrl(String eticketUrl) {
        this.eticketUrl = eticketUrl;
    }

    public int getRealFlag() {
        return realFlag;
    }

    public void setRealFlag(int realFlag) {
        this.realFlag = realFlag;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCertno() {
        return certno;
    }

    public void setCertno(String certno) {
        this.certno = certno;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }
}
