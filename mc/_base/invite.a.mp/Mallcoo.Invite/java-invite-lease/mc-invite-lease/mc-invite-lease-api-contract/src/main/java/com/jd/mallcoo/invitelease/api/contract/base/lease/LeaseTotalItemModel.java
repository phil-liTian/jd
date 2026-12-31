package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

@Data
@Schema(description = "租借物品总数模型")
public class LeaseTotalItemModel {

    @JsonProperty("TotalCount")
    @Schema(description = "总数量")
    private Long totalCount;

    @JsonProperty("LeaseItems")
    @Schema(description = "租借物品列表")
    private List<LeaseItemModel> leaseItems;
}