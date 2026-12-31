package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券明细V2分页查询响应
 */
@Data
@Schema(description = "券明细V2分页查询响应")
public class CardVoucherInfoV2ListResponse {

    @Schema(description = "券明细列表")
    private List<CardVoucherInfoV2ListItemDTO> list;

    @Schema(description = "总数量")
    private long total;
}
