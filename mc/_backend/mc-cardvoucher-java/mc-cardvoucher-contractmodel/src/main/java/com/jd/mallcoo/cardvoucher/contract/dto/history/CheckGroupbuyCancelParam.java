package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 检查是否可以团购撤销接口参数
 */
@Data
public class CheckGroupbuyCancelParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 事务ID
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID")
    private String bussinessID;
}
