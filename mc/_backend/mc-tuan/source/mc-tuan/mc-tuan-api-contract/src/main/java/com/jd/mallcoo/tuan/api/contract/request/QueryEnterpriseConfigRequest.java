package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询企微配置参数
 */
@Data
public class QueryEnterpriseConfigRequest {

    /**
     * 商场编号
     */
    @Schema(description = "商场编号")
    @JsonProperty("MallId")
    private Long mallId;

    /**
     * 团购编号
     */
    @Schema(description = "团购编号")
    @JsonProperty("TuanId")
    private Long tuanId;

    /**
     * 页面位置
     */
    @Schema(description = "页面位置")
    @JsonProperty("PageLocation")
    private Integer pageLocation;

    /**
     * 渠道，微信传1
     */
    @Schema(description = "渠道，微信传1")
    @JsonProperty("Channel")
    private Integer channel;

    /**
     * 数据来源
     */
    @Schema(description = "数据来源")
    @JsonProperty("DataSource")
    private Integer dataSource;
}
