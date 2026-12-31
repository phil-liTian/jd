package com.jd.mallcoo.cardvoucher.contract.dto.openapi.putincoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.util.ArrayList;
import java.util.List;

/**
 * [获取券模板与对应投放库存信息接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetPutInCouponRuleManageParam extends BaseParam {

    /**
     * 投放ID集合
     */
    @JsonProperty("PicmIDList")
    @Schema(description = "投放ID集合")
    private List<String> picmIDList;

    /**
     * 默认构造函数
     */
    public GetPutInCouponRuleManageParam() {
        this.picmIDList = new ArrayList<>();
    }
}
