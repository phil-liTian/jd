package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.MallQA;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 用户商场QA列表视图响应
 * 对应 .NET: UserMallQAListView ViewBag
 *
 * @author mallcoo
 */
@Data
@Schema(description = "用户商场QA列表视图响应")
public class UserMallQAListViewResponse {

    @JsonProperty("MallQAList")
    @Schema(description = "反馈列表")
    private List<MallQA> mallQAList;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private PagerDto pager;

    @JsonProperty("LabList")
    @Schema(description = "标签列表")
    private List<MallLabelDto> labList;
}
