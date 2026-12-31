package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取按照子集团分组的商场集合
 */
@Data
@Schema(description = "获取按照子集团分组的商场集合")
public class GetMallListByGroupIDModel {

    /**
     * 商场集合
     */
    @JsonProperty("data")
    @Schema(description = "商场集合")
    private List<MallBaseInfoModel> data;

    /**
     * 集团集合
     */
    @JsonProperty("data2")
    @Schema(description = "集团集合")
    private List<SubGroupBaseInfoModel> data2;

}
