package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 首页数据请求
 */
@Data
@Schema(description = "首页数据请求")
public class IndexDataRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购
     */
    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;
}
