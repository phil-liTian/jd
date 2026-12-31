package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-21
 */
@ApiModel
public class BonusActionDTO {
    /**
     * 积分类型
     */
    @ApiModelProperty(value = "积分类型")
    private Integer code;
    /**
     * 描述
     */
    @ApiModelProperty(value = "描述")
    private String desc;

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }
}
