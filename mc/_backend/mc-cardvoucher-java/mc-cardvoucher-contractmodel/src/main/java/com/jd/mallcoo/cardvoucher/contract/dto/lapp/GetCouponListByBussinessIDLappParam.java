package com.jd.mallcoo.cardvoucher.contract.dto.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 事务ID查券接口
 */
@Data
@Schema(description = "事务ID查券接口参数")
public class GetCouponListByBussinessIDLappParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    @JsonProperty("UID")
    private Long uid;

    /**
     * 事务ID
     */
    @Schema(description = "事务ID")
    @JsonProperty("BussinessID")
    private String bussinessID;
}
