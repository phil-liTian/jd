package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.base.UserRequestBase;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.List;

/**
 * 订单列表查询请求参数
 */
@EqualsAndHashCode(callSuper = true)
@Data
public class OrderListParam extends UserRequestBase {

    /**
     * 查询数量
     */
    @JsonProperty("Count")
    @Schema(description = "查询数量")
    private Integer count;

    /**
     * 最后一次返回的ID
     */
    @JsonProperty("PreviousID")
    @Schema(description = "最后一次返回的ID")
    private String previousID;

    /**
     * 分类ID列表
     */
    @JsonProperty("CategoryIDs")
    @Schema(description = "分类ID列表")
    private List<Long> categoryIDs;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNO")
    @Schema(description = "会员卡号")
    private String cardNO;

    /**
     * 订单状态
     */
    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private String orderStatus;
}
