package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 获取消费活动积分的其他条件集合返回体DTO
 * @author liangjuntang
 */
@ApiModel(value = "获取消费活动积分的其他条件集合返回体DTO")
public class ConsumeActivityBonusOtherConditionDTO {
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

    /***
     * 外部系统类型: 1|猫酷BI系统, 2|猫酷IMS规则
     */
    @ApiModelProperty(value = "外部系统类型: 1|猫酷BI系统, 2|猫酷IMS规则")
    private Integer externalSystemType;

    /***
     * 外部系统标签
     */
    @ApiModelProperty(value = "外部系统标签")
    private List<String> externalTag;
}
