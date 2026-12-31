package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据ID查询营销活动列表
 */
@Data
public class GetActivityListByIdsRequest {

    /**
     * 需要查询的ActivityID集合【必填】
     */
    @Schema(description = "需要查询的ActivityID集合【必填】")
    @JsonProperty("ActivityIDs")
    private List<Long> activityIDs;

    /**
     * 是否展示团购列表
     */
    @Schema(description = "是否展示团购列表")
    @JsonProperty("IsShowTuans")
    private boolean isShowTuans;

    /**
     * 商场Id
     */
    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    /**
     *
     */
    public GetActivityListByIdsRequest() {
        isShowTuans = true;
    }
}
