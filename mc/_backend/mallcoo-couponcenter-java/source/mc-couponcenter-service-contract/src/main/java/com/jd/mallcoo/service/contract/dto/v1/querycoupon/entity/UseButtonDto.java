package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券 使用按钮配置
 */
@ApiModel("券 使用按钮配置")
public class UseButtonDto {

    @ApiModelProperty(value = "券使用按钮动作类型", required = false, notes = "UseButtonType")
    private int UseButtonType;

    @ApiModelProperty(value = "券使用按钮url地址", required = false)
    private String UseButtonUrl;

    @ApiModelProperty(value = "券使用按钮名字", required = false)
    private String UseButtonName;

    public int getUseButtonType() {
        return UseButtonType;
    }

    public void setUseButtonType(int useButtonType) {
        UseButtonType = useButtonType;
    }

    public String getUseButtonUrl() {
        return UseButtonUrl;
    }

    public void setUseButtonUrl(String useButtonUrl) {
        UseButtonUrl = useButtonUrl;
    }

    public String getUseButtonName() {
        return UseButtonName;
    }

    public void setUseButtonName(String useButtonName) {
        UseButtonName = useButtonName;
    }
}
