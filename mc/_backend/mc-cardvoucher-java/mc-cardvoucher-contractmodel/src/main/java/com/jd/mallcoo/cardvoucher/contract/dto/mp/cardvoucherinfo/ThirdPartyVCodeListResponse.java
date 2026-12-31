package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 第三方券V2分页查询响应
 * <p>
 * 采用 V2 分页响应结构（list + total），同时保留 pageIndex/pageSize 及
 * CVIList/CVRList 用于前端券名称/模板名称补全。
 */
@Data
@Schema(description = "第三方券V2分页查询响应")
public class ThirdPartyVCodeListResponse {

    @Schema(description = "第三方券列表")
    @JsonProperty("list")
    private List<ThirdPartyVCode> list;

    @Schema(description = "总条数")
    @JsonProperty("total")
    private long total;

    @Schema(description = "当前页码")
    @JsonProperty("pageIndex")
    private int pageIndex;

    @Schema(description = "每页数量")
    @JsonProperty("pageSize")
    private int pageSize;

    @Schema(description = "券明细集合（用于前端展示券名称等）")
    @JsonProperty("CVIList")
    private List<CardVoucherInfoV2> cviList;

    @Schema(description = "券模板集合（用于前端展示模板名称等）")
    @JsonProperty("CVRList")
    private List<CardVoucherRuleV2> cvrList;
}
