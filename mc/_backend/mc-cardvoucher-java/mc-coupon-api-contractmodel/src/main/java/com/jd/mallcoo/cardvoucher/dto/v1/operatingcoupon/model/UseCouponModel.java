package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 券核销接口[返回结果]
 */
@Data
@Schema(description = "券核销接口[返回结果]")
public class UseCouponModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【已废弃，改用 NodeID；值同 NodeID】
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "【已废弃】商场ID，改用 NodeID；值同 NodeID")
    private Long mallID;

    /**
     * 核销方组织架构节点ID
     */
    @JsonProperty("NodeID")
    @Schema(description = "核销方组织架构节点ID")
    private Long nodeID;

    /**
     * 核销详情集合
     */
    @JsonProperty("UseInfoList")
    @Schema(description = "核销详情集合")
    private List<UseCoupon_Out> useInfoList;

    public UseCouponModel() {
        useInfoList = new ArrayList<>();
    }
}
