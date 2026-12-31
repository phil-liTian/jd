package com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.lifecycle.entity.GetListByIDOrVCode_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 根据券ID或VCode获取其对应的所有生命周期的列表 出参
 */
@Data
@Schema(description = "根据券ID或VCode获取其对应的所有生命周期的列表出参")
public class GetListByIDOrVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 实体集合
     */
    @JsonProperty("GetListByIDOrVCodeList")
    @Schema(description = "实体集合")
    private List<GetListByIDOrVCode_Out> getListByIDOrVCodeList;
}
