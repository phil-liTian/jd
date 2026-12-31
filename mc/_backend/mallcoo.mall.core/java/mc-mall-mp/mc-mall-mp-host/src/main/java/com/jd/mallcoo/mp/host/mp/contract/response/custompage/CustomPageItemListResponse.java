package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 自定义页面项列表响应
 */
@Data
@Schema(description = "自定义页面项列表响应")
public class CustomPageItemListResponse {

    @Schema(description = "商场列表")
    private List<MallSimpleDto> mallList;

    /**
     * 商场简单信息DTO
     */
    @Data
    @Schema(description = "商场简单信息")
    public static class MallSimpleDto {
        @Schema(description = "商场ID")
        private Long id;

        @Schema(description = "商场名称")
        private String name;
    }
}
