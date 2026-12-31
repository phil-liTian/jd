package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 备用字段
 */
@ApiModel("备用字段")
public class RemarkNodeShow_Out {

    @ApiModelProperty(value = "原始字段名", required = false)
    private String OriginalName;

    @ApiModelProperty(value = "原始字段值", required = false)
    private String OriginalValue;

    @ApiModelProperty(value = "描述字段名", required = false)
    private String DescName;

    @ApiModelProperty(value = "描述字段值", required = false)
    private String DescValue;

    @ApiModelProperty(value = "是否展示在页面上（true：展示，false：展示）", required = false)
    private boolean IsShowOnPage;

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

    public boolean getIsShowOnPage() {
        return IsShowOnPage;
    }

    public void setIsShowOnPage(boolean isShowOnPage) {
        IsShowOnPage = isShowOnPage;
    }
}
