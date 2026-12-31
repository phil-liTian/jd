package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券发放渠道列表响应（含分页数据）
 */
@Data
@Schema(description = "券发放渠道列表响应")
public class PutInChannelListResponse {

    @Schema(description = "渠道列表")
    private List<PutInChannelListItemDTO> list;

    @Schema(description = "总数量")
    private long total;
}
