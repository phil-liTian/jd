package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 业态基础信息
 * @author gelian
 * @date 2020/9/9 10:01
 */
@ApiModel(value = "业态基础信息")
public class CategorySimple {
    /**
     * 业态Id
     */
    @ApiModelProperty(value = "业态Id")
    private Long id;

    /**
     * 业态名
     */
    @ApiModelProperty(value = "业态名")
    private String name;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
