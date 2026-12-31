package com.jd.mallcoo.cardvoucher.dto.v2.openapi.model;

import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 批量查询券码状态返回模型
 */
@Data
@Schema(description = "批量查询券码状态返回模型")
public class GetBatchUseStateByVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "券码")
    private String vCode;

    @Schema(description = "使用状态")
    private UseCouponState useState;
}
