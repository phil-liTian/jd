package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 因要和卡片返回一样，所以直接继承卡片实体，然后做新增字段
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class GetMarketListByIdListItem extends GetConsumeCardListModel {

    /**
     * 状态[-1、删除；0、禁用；1、启用]
     */
    @Schema(description = "状态[-1、删除；0、禁用；1、启用]")
    @JsonProperty("Status")
    private Integer status;

    /**
     * [3、团购；4、拼团；5、秒杀]
     */
    @Schema(description = "[3、团购；4、拼团；5、秒杀]")
    @JsonProperty("ShowMarketType")
    private Integer showMarketType;
}
