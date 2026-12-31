package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 首页数量统计请求
 * 用于 MallIndexController#getCount，入参采用小驼峰
 *
 * @author mallcoo
 */
@Data
@Schema(description = "首页数量统计请求")
public class MallIndexCountRequest implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @JsonProperty("mallId")
    @Schema(description = "商场ID", example = "10001")
    private Long mallId;

    /**
     * 类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购
     */
    @JsonProperty("type")
    @Schema(description = "类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购", example = "1")
    private Integer type;
}
