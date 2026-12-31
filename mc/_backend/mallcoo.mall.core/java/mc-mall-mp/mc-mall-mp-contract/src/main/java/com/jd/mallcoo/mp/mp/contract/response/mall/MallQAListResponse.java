package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 反馈列表响应DTO
 * 对应 .NET MallController.MallQAListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "反馈列表响应")
public class MallQAListResponse {

    @JsonProperty("MallQAList")
    @Schema(description = "反馈列表")
    private List<MallQADto> mallQAList;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;

    @JsonProperty("LabList")
    @Schema(description = "标签列表")
    private List<MallLabelDto> labList;
}
