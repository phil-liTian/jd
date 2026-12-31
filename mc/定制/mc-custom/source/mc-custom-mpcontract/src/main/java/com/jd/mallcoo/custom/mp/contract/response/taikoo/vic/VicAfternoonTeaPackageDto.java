package com.jd.mallcoo.custom.mp.contract.response.taikoo.vic;

import io.swagger.annotations.ApiModelProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/10/10 15:47
 * @Desc TODO
 */
public class VicAfternoonTeaPackageDto {
    /**
     * 套餐ID
     */
    @ApiModelProperty("套餐ID")
    private String packageId;

    /**
     * 套餐编码
     */
    @ApiModelProperty("套餐编码")
    private String packageCode;

    /**
     * 套餐名称
     */
    @ApiModelProperty("套餐名称")
    private String packageName;

    /**
     * 套餐描述
     */
    @ApiModelProperty("套餐描述")
    private String packageDescription;

    /**
     * 套餐图片
     */
    @ApiModelProperty("套餐图片")
    private String packageImage;

    /**
     * 下午茶套餐超出抵扣积分
     */
    @ApiModelProperty("下午茶套餐超出抵扣积分")
    private Integer exceedDeductPoints;

    /**
     * 套餐状态 (0:禁用, 1:启用)
     */
    @ApiModelProperty("套餐状态 (0:禁用, 1:启用)")
    private int status = 1;

    public String getPackageId() {
        return packageId;
    }

    public void setPackageId(String packageId) {
        this.packageId = packageId;
    }

    public String getPackageName() {
        return packageName;
    }

    public void setPackageName(String packageName) {
        this.packageName = packageName;
    }

    public String getPackageDescription() {
        return packageDescription;
    }

    public void setPackageDescription(String packageDescription) {
        this.packageDescription = packageDescription;
    }

    public String getPackageImage() {
        return packageImage;
    }

    public void setPackageImage(String packageImage) {
        this.packageImage = packageImage;
    }

    public Integer getExceedDeductPoints() {
        return exceedDeductPoints;
    }

    public void setExceedDeductPoints(Integer exceedDeductPoints) {
        this.exceedDeductPoints = exceedDeductPoints;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getPackageCode() {
        return packageCode;
    }

    public void setPackageCode(String packageCode) {
        this.packageCode = packageCode;
    }
}
