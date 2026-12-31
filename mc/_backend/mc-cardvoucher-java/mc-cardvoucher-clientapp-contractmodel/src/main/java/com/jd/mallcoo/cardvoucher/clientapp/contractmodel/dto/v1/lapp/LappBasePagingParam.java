package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 带分页的基础参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class LappBasePagingParam extends LappBaseParam {

    /**
     * 数量【必传】
     */
    @JsonProperty("PageSize")
    @Schema(description = "数量【必传】")
    private Integer pageSize;

    /**
     * 当前页最小ID[因为是倒序](首页则填写0)【必传】
     */
    @JsonProperty("MinID")
    @Schema(description = "当前页最小ID[因为是倒序](首页则填写0)【必传】")
    private Long minID;

    /**
     * 默认构造函数
     */
    public LappBasePagingParam() {
        this.pageSize = 10;
        this.minID = 0L;
    }
}
