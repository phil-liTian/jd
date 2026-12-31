package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 子集团基础信息DTO
 */
@Data
@Schema(description = "子集团基础信息DTO")
public class SubGroupBaseInfoModel {

    /**
     * 子集团ID
     */
    @JsonProperty("ID")
    @Schema(description = "子集团ID")
    private Long id;

    /**
     * 子集团名称
     */
    @JsonProperty("Name")
    @Schema(description = "子集团名称")
    private String name;

}
