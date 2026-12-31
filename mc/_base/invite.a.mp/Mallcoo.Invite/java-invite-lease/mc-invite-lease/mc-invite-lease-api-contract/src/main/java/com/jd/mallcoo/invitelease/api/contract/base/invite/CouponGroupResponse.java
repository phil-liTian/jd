package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invitelease.api.contract.base.ResponseModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 获取券组返回值
 */
@Data
@Schema(description = "获取券组返回值")
class CouponGroupResponse extends ResponseModel<List<CardGroupModel>> {
    /**
     * 获取时领卡ID
     */
    @JsonProperty("ReceiveCardID")
    @Schema(description = "获取时领卡ID")
    private Long receiveCardID;
}