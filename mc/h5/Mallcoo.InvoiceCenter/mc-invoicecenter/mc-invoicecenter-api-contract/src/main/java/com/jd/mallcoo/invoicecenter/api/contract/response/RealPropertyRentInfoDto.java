package com.jd.mallcoo.invoicecenter.api.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2024/3/26 11:43
 * @desc : 文件描述
 */
public class RealPropertyRentInfoDto {
    /**
     * 不动产地址
     */
    private String realPropertyAddress;

    /**
     * 不动产详细地址
     */
    private String detailAddress;

    /**
     * 跨地市标识
     */
    private String crossCityFlag;

    /**
     * 产权证书号
     */
    private String certificateNumber;

    /**
     * 单位
     */
    private String unit;

    /**
     * 备注字段1
     */
    private String remark1;
    /**
     * 备注字段2
     */
    private String remark2;

    /**
     * 备注字段3
     */
    private String remark3;

    /**
     * 不动产数量
     */
    private String num;

    public String getRealPropertyAddress() {
        return realPropertyAddress;
    }

    public void setRealPropertyAddress(String realPropertyAddress) {
        this.realPropertyAddress = realPropertyAddress;
    }

    public String getDetailAddress() {
        return detailAddress;
    }

    public void setDetailAddress(String detailAddress) {
        this.detailAddress = detailAddress;
    }

    public String getCrossCityFlag() {
        return crossCityFlag;
    }

    public void setCrossCityFlag(String crossCityFlag) {
        this.crossCityFlag = crossCityFlag;
    }

    public String getCertificateNumber() {
        return certificateNumber;
    }

    public void setCertificateNumber(String certificateNumber) {
        this.certificateNumber = certificateNumber;
    }

    public String getRemark1() {
        return remark1;
    }

    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    public String getRemark2() {
        return remark2;
    }

    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    public String getRemark3() {
        return remark3;
    }

    public void setRemark3(String remark3) {
        this.remark3 = remark3;
    }

    public String getUnit() {
        return unit;
    }

    public void setUnit(String unit) {
        this.unit = unit;
    }

    public String getNum() {
        return num;
    }

    public void setNum(String num) {
        this.num = num;
    }
}
