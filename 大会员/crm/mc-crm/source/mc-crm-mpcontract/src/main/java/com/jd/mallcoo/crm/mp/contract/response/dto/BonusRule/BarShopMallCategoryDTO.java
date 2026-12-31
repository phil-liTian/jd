package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.util.List;

/**
 * 商场业态集合
 * @author gelian
 * @date 2020/9/10 19:31
 */
@ApiModel(value = "商场业态集合")
public class BarShopMallCategoryDTO {
    /**
     * 商场倍率
     */
    @ApiModelProperty(value = "商场倍率")
    private BigDecimal multiple;

    /**
     * 业态或者商场ID
     */
    @ApiModelProperty(value = "业态或者商场ID")
    private List<Long> iDList;

    public BigDecimal getMultiple() {
        return multiple;
    }

    public void setMultiple(BigDecimal multiple) {
        this.multiple = multiple;
    }

    public List<Long> getiDList() {
        return iDList;
    }

    public void setiDList(List<Long> iDList) {
        this.iDList = iDList;
    }
}
