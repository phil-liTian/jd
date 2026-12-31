package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 备用字段
 */
@ApiModel("备用字段")
public class RemarkNode {

    /**
     * 原始字段名
     */
    @ApiModelProperty(value = "原始字段名", required = false)
    private String OriginalName;

    /**
     * 原始字段值
     */
    @ApiModelProperty(value = "原始字段值", required = false)
    private String OriginalValue;

    /**
     * 描述字段名
     */
    @ApiModelProperty(value = "描述字段名", required = false)
    private String DescName;

    /**
     * 描述字段值
     */
    @ApiModelProperty(value = "描述字段值", required = false)
    private String DescValue;

    public String getOriginalName() {
        return OriginalName;
    }

    public void setOriginalName(String originalName) {
        OriginalName = originalName;
    }

    public String getOriginalValue() {
        return OriginalValue;
    }

    public void setOriginalValue(String originalValue) {
        OriginalValue = originalValue;
    }

    public String getDescName() {
        return DescName;
    }

    public void setDescName(String descName) {
        DescName = descName;
    }

    public String getDescValue() {
        return DescValue;
    }

    public void setDescValue(String descValue) {
        DescValue = descValue;
    }
}
