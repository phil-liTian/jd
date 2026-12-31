package com.jd.mallcoo.crm.mp.contract.response.dto.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 外部系统条件限制
 * @author gelian
 * @date 2020/9/10 19:30
 */
@ApiModel(value = "外部系统条件限制")
public class ExternalSystemDTO {
    /**
     * 外部系统类型，1|猫酷BI系统
     */
    @ApiModelProperty(value = "外部系统类型，1|猫酷BI系统")
    private Integer externalSystemType;

    /**
     * 标签
     */
    @ApiModelProperty(value = "标签")
    private List<String> externalTag;

    public Integer getExternalSystemType() {
        return externalSystemType;
    }

    public void setExternalSystemType(Integer externalSystemType) {
        this.externalSystemType = externalSystemType;
    }

    public List<String> getExternalTag() {
        return externalTag;
    }

    public void setExternalTag(List<String> externalTag) {
        this.externalTag = externalTag;
    }
}
