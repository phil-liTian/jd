package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.MallTag;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场商户标签列表响应DTO
 * 对应 .NET MallController.MallTagListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场商户标签列表响应")
public class MallTagListViewResponse {

    @JsonProperty("List")
    @Schema(description = "标签列表")
    private List<MallTag> list;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;
}
