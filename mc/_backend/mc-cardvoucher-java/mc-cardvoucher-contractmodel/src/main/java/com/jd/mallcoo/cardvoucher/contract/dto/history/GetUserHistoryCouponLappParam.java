package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取商场下用户历史券数据【C端接口】
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetUserHistoryCouponLappParam extends BaseParam {

    /**
     * 用户ID
     */
    @JsonProperty("uid")
    @Schema(description = "用户ID")
    private Long uid;

    /**
     * 每页显示的数量
     */
    @JsonProperty("pageSize")
    @Schema(description = "每页显示的数量")
    private Integer pageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)
     */
    @JsonProperty("minID")
    @Schema(description = "当前页最小ID[因为是倒序](首页则填写0)")
    private Long minID;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    public GetUserHistoryCouponLappParam() {
        this.pageSize = 10;
        this.minID = 0L;
    }
}
