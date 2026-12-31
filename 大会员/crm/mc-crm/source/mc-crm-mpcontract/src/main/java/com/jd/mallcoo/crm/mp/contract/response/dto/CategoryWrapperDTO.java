package com.jd.mallcoo.crm.mp.contract.response.dto;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-29
 */
public class CategoryWrapperDTO extends CategoryDTO {
    /**
     * 父级业态名称
     */
    @ApiModelProperty(value = "父级业态名称")
    private String parentName;

    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
    }
}
