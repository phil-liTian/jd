package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "排号配置编辑响应")
public class ShopQueueUpConfigEditResponse extends ShopCateringConfigEditResponse {

    @Schema(description = "配置ID")
    private Long id;

    @Schema(description = "商户ID")
    private Long shopID;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "类型")
    private Integer type;


    @Schema(description = "默认人数列表")
    private List<Integer> defaultPeopleCount;
}
