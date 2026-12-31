package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.TuanResultModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

@Data
public class TuanListResultModel {

    /**
     * 团购列表
     */
    @Schema(description = "团购列表")
    @JsonProperty("Tuans")
    private List<TuanResultModel> tuans = new ArrayList<>();

    /**
     * 记录条数
     */
    @Schema(description = "记录条数")
    @JsonProperty("Count")
    private long count = 0;
}
