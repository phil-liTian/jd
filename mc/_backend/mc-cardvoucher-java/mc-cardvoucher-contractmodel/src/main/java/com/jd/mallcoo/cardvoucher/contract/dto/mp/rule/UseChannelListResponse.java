package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 投放渠道列表响应（含分页数据）
 */
@Data
@Schema(description = "投放渠道列表响应")
public class UseChannelListResponse {

    @Schema(description = "渠道列表")
    private List<UseChannelListItemDTO> list;

    @Schema(description = "总数量")
    private long total;
}
