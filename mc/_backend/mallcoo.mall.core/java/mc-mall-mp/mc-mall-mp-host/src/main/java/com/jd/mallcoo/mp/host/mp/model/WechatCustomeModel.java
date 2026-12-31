package com.jd.mallcoo.mp.host.mp.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 企微客服查询返回数据
 */
@Data
@Schema(description = "企微客服查询返回数据")
public class WechatCustomeModel {

    @JsonProperty("Id")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("KfAttribute")
    @Schema(description = "客服属性")
    private Integer kfAttribute;

    @JsonProperty("KfType")
    @Schema(description = "客服类型")
    private Integer kfType;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("Remark")
    @Schema(description = "备注")
    private String remark;

    @JsonProperty("Scene")
    @Schema(description = "场景")
    private List<Integer> scene;

    @JsonProperty("ShopId")
    @Schema(description = "店铺ID")
    private Integer shopId;

    @JsonProperty("ShopName")
    @Schema(description = "店铺名称")
    private String shopName;
}
