package com.jd.mallcoo.open.contract.mpapi.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * 投放信息[应用相关接口专用]
 */
public class AppCouponListDTO {

    @ApiModelProperty("投放ID")
    private Long picmId;

    @ApiModelProperty("券规则ID")
    private Long cvrId;

    @ApiModelProperty("券名称")
    private String couponName;

    @ApiModelProperty("券规则编号")
    private String couponRuleNo;

    @ApiModelProperty("卡券类型")
    private Integer couponType;

    @ApiModelProperty("投放库存")
    private Integer putInStoreCount;

    @ApiModelProperty("操作库存(库存增减)")
    private Integer operationCount;

    @ApiModelProperty("每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    @ApiModelProperty("是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    @ApiModelProperty("每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    @ApiModelProperty("是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    @ApiModelProperty("状态[详情页面返回值]")
    private String state;

    @ApiModelProperty("卡券类型名称[详情页面返回值]")
    private String couponTypeName;

    @ApiModelProperty("核销方[详情页面返回值]")
    private String verification;

    @ApiModelProperty("是否支持口令核销[详情页面返回值]")
    private String isPwdForVerify;

    @ApiModelProperty("每日最多领取数量剩余（输入数字正整数）[详情页面返回值]")
    private Integer edMaxGetOverplus;

    @ApiModelProperty("投放剩余库存[详情页面返回值]")
    private Integer putInStoreOverCount;

    @ApiModelProperty("库存总数")
    private Integer storeCount;

    @ApiModelProperty("剩余库存")
    private Integer storeOverCount;

    public Long getPicmId() {
        return picmId;
    }

    public void setPicmId(Long picmId) {
        this.picmId = picmId;
    }

    public Long getCvrId() {
        return cvrId;
    }

    public void setCvrId(Long cvrId) {
        this.cvrId = cvrId;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponRuleNo() {
        return couponRuleNo;
    }

    public void setCouponRuleNo(String couponRuleNo) {
        this.couponRuleNo = couponRuleNo;
    }

    public Integer getCouponType() {
        return couponType;
    }

    public void setCouponType(Integer couponType) {
        this.couponType = couponType;
    }

    public Integer getPutInStoreCount() {
        return putInStoreCount;
    }

    public void setPutInStoreCount(Integer putInStoreCount) {
        this.putInStoreCount = putInStoreCount;
    }

    public Integer getOperationCount() {
        return operationCount;
    }

    public void setOperationCount(Integer operationCount) {
        this.operationCount = operationCount;
    }

    public Integer getEpMaxGet() {
        return epMaxGet;
    }

    public void setEpMaxGet(Integer epMaxGet) {
        this.epMaxGet = epMaxGet;
    }

    public Boolean getIsEPMaxGetInfinite() {
        return isEPMaxGetInfinite;
    }

    public void setIsEPMaxGetInfinite(Boolean isEPMaxGetInfinite) {
        this.isEPMaxGetInfinite = isEPMaxGetInfinite;
    }

    public Integer getEdMaxGet() {
        return edMaxGet;
    }

    public void setEdMaxGet(Integer edMaxGet) {
        this.edMaxGet = edMaxGet;
    }

    public Boolean getIsEDMaxGetInfinite() {
        return isEDMaxGetInfinite;
    }

    public void setIsEDMaxGetInfinite(Boolean isEDMaxGetInfinite) {
        this.isEDMaxGetInfinite = isEDMaxGetInfinite;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getCouponTypeName() {
        return couponTypeName;
    }

    public void setCouponTypeName(String couponTypeName) {
        this.couponTypeName = couponTypeName;
    }

    public String getVerification() {
        return verification;
    }

    public void setVerification(String verification) {
        this.verification = verification;
    }

    public String getIsPwdForVerify() {
        return isPwdForVerify;
    }

    public void setIsPwdForVerify(String isPwdForVerify) {
        this.isPwdForVerify = isPwdForVerify;
    }

    public Integer getEdMaxGetOverplus() {
        return edMaxGetOverplus;
    }

    public void setEdMaxGetOverplus(Integer edMaxGetOverplus) {
        this.edMaxGetOverplus = edMaxGetOverplus;
    }

    public Integer getPutInStoreOverCount() {
        return putInStoreOverCount;
    }

    public void setPutInStoreOverCount(Integer putInStoreOverCount) {
        this.putInStoreOverCount = putInStoreOverCount;
    }

    public Integer getStoreCount() {
        return storeCount;
    }

    public void setStoreCount(Integer storeCount) {
        this.storeCount = storeCount;
    }

    public Integer getStoreOverCount() {
        return storeOverCount;
    }

    public void setStoreOverCount(Integer storeOverCount) {
        this.storeOverCount = storeOverCount;
    }
}
