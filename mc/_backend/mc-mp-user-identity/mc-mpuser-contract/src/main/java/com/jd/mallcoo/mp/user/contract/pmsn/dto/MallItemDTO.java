package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 商场条目 DTO
 */
@Data
public class MallItemDTO {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @JsonProperty("MallName")
    private String mallName;
}
