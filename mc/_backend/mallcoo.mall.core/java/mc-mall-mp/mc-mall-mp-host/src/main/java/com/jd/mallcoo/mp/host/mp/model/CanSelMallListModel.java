package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 可选择的商场列表数据
 */
@Data
@Schema(description = "可选择的商场列表数据")
public class CanSelMallListModel {

    /**
     * 城市
     */
    @JsonProperty("City")
    @Schema(description = "城市")
    private String city;

    /**
     * 商场列表
     */
    @JsonProperty("MallList")
    @Schema(description = "商场列表")
    private List<MallSimpleViewModel> mallList;
}
