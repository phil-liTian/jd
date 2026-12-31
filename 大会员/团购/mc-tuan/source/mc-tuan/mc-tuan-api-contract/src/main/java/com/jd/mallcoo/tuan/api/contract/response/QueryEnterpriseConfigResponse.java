package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.ChannelExtendInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询企业配置返回参数
 */
@Data
public class QueryEnterpriseConfigResponse {

    /**
     * 配置Id
     */
    @Schema(description = "配置Id")
    @JsonProperty("BusinessConfigId")
    private Long businessConfigId;

    /**
     * 业务码
     */
    @Schema(description = "业务码")
    @JsonProperty("BusinessCode")
    private Integer businessCode;

    /**
     * 扩展信息
     */
    @Schema(description = "扩展信息")
    @JsonProperty("Extend")
    private ChannelExtendInfo extend;
}
