package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBasePagingParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * [我的券包列表页面]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class MyCouponListParam extends LappBasePagingParam {

    /**
     * 用户ID【必传】
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID【必传】")
    private Long userID;

    /**
     * 使用状态（单券状态）1: 正常状态的券 2: 非正常状态的券【必传】
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）1: 正常状态的券 2: 非正常状态的券【必传】")
    private Long useState;

    /**
     * 分类下的历史券
     */
    @JsonProperty("_UseState")
    @Schema(description = "分类下的历史券")
    private Long useStateInternal;

    /**
     * 状态【必传】
     *
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态【必传】")
    private Integer state;

    /**
     * 券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "券类型")
    private Integer type;

    /**
     * 领取状态【必传】
     *
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("ReceiveState")
    @Schema(description = "领取状态【必传】")
    private Integer receiveState;

    /**
     * 过期时间[开始]
     */
    @JsonProperty("VerdueTimeBegin")
    @Schema(description = "过期时间[开始]")
    @JsonDeserialize(using = com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime verdueTimeBegin;

    /**
     * 过期时间[结束]
     */
    @JsonProperty("VerdueTimeEnd")
    @Schema(description = "过期时间[结束]")
    @JsonDeserialize(using = com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime verdueTimeEnd;
}
