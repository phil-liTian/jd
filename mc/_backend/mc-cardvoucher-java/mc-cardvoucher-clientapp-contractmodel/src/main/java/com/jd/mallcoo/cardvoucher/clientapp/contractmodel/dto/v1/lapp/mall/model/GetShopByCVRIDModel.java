package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.coupon.model.NodeDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 出参
 */
@Data
public class GetShopByCVRIDModel {

    /**
     * 可核销方组织架构节点集合
     */
    @JsonProperty("UseNodeList")
    @Schema(description = "可核销方组织架构节点集合")
    private List<NodeDto> useNodeList;
}
