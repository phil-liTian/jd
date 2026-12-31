package com.jd.mallcoo.cardvoucher.dto.v2.openapi.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 批量查询券码状态请求参数
 */
@Data
@Schema(description = "批量查询券码状态请求参数")
public class GetBatchUseStateByVCodeParam implements Serializable {

    private static final long serialVersionUID = 1L;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "券码列表")
    private List<String> vCodeList;
}
