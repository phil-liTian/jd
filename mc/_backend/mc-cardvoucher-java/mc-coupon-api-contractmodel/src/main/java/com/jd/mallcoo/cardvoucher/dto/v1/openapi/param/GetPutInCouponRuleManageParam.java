package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * [获取券模板与对应投放库存信息接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取券模板与对应投放库存信息接口参数")
public class GetPutInCouponRuleManageParam extends com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 投放ID集合
     */
    @Schema(description = "投放ID集合")
    @JsonProperty("PicmIDList")
    private List<String> picmIDList;

    /**
     * 默认构造函数
     */
    public GetPutInCouponRuleManageParam() {
        this.picmIDList = new ArrayList<>();
    }
}
