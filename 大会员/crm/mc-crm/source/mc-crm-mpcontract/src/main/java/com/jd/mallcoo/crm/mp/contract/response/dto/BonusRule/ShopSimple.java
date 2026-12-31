package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户基础信息
 * @author gelian
 * @date 2020/9/9 10:02
 */
@ApiModel(value = "商户基础信息")
public class ShopSimple {
    /**
     * 商户Id
     */
    @ApiModelProperty(value = "业态Id")
    private Long id;

    /**
     * 商户名
     */
    @ApiModelProperty(value = "业态名")
    private String name;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
