package com.jd.mallcoo.cardvoucher.contract.dto.mp.donation;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券转赠记录页面 列表返回结果Model
 */
@Data
public class DonationPageListResponse {

    /**
     * 券转赠列表
     */
    @Schema(description = "券转赠列表")
    private List<DonationPageListModel> list;

    /**
     * 总数量
     */
    @Schema(description = "总数量")
    private long total;
}
