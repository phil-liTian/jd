package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2024/3/14 16:38
 * @desc : 不动产信息
 */
public class RealPropertyRentInfo {
    /**
     * 不动产地址
     */
    @Field("realPropertyAddress")
    private String realPropertyAddress;

    /**
     * 不动产详细地址
     */
    @Field("detailAddress")
    private String detailAddress;

    /**
     * 跨地市标识
     */
    @Field("跨地市标识")
    private String crossCityFlag;

    /**
     * 产权证书号
     */
    @Field("产权证书号")
    private String certificateNumber;

    /**
     * 备注字段1
     */
    @Field("备注字段1")
    private String remark1;
    /**
     * 备注字段2
     */
    @Field("备注字段2")
    private String remark2;

    /**
     * 备注字段3
     */
    @Field("备注字段3")
    private String remark3;

    /**
     * 单位
     */
    private String unit;

    /**
     * 不动产数量
     */
    private String num;

    /**
     * 获取实际物业地址
     *
     * @return 实际物业地址
     */
    public String getRealPropertyAddress() {
        return realPropertyAddress;
    }

    /**
     * 设置实际物业地址
     *
     * @param realPropertyAddress 实际物业地址
     */
    public void setRealPropertyAddress(String realPropertyAddress) {
        this.realPropertyAddress = realPropertyAddress;
    }

    /**
     * 获取详细地址
     *
     * @return 详细地址
     */
    public String getDetailAddress() {
        return detailAddress;
    }

    /**
     * 设置详细地址
     *
     * @param detailAddress 详细地址
     */
    public void setDetailAddress(String detailAddress) {
        this.detailAddress = detailAddress;
    }

    /**
     * 获取跨城市标志
     *
     * @return 跨城市标志
     */
    public String getCrossCityFlag() {
        return crossCityFlag;
    }

    /**
     * 设置跨城市标志
     *
     * @param crossCityFlag 跨城市标志
     */
    public void setCrossCityFlag(String crossCityFlag) {
        this.crossCityFlag = crossCityFlag;
    }

    /**
     * 获取证书编号
     *
     * @return 证书编号
     */
    public String getCertificateNumber() {
        return certificateNumber;
    }

    /**
     * 设置证书编号
     *
     * @param certificateNumber 证书编号
     */
    public void setCertificateNumber(String certificateNumber) {
        this.certificateNumber = certificateNumber;
    }

    /**
     * 获取备注1
     *
     * @return 备注1
     */
    public String getRemark1() {
        return remark1;
    }

    /**
     * 设置备注1
     *
     * @param remark1 备注1
     */
    public void setRemark1(String remark1) {
        this.remark1 = remark1;
    }

    /**
     * 获取备注2
     *
     * @return 备注2
     */
    public String getRemark2() {
        return remark2;
    }

    /**
     * 设置备注2
     *
     * @param remark2 备注2
     */
    public void setRemark2(String remark2) {
        this.remark2 = remark2;
    }

    /**
     * 获取备注3
     *
     * @return 备注3
     */
    public String getRemark3() {
        return remark3;
    }

    /**
     * 设置备注3
     *
     * @param remark3 备注3
     */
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