package com.jdd.mallcoo.risk.control.mp.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2020-12-11
 */
@ApiModel
public class RiskBonusRuleWrapperDTO extends RiskBonusRuleDTO {
    /**
     * 商户名称列表
     */
    @ApiModelProperty(value = "商户名称列表")
    private List<String> shopNameList;
    /**
     * 业态名称列表
     */
    @ApiModelProperty(value = "业态名称列表")
    private List<String> categoryNameList;

    public List<String> getShopNameList() {
        return shopNameList;
    }

    public void setShopNameList(List<String> shopNameList) {
        this.shopNameList = shopNameList;
    }

    public List<String> getCategoryNameList() {
        return categoryNameList;
    }

    public void setCategoryNameList(List<String> categoryNameList) {
        this.categoryNameList = categoryNameList;
    }
}
