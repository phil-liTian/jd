package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.model;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 创建转赠返回模型
 */
@Data
@Schema(description = "创建转赠返回模型")
public class CreateDonationModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 转赠编号
     */
    @Schema(description = "转赠编号")
    private String donationNo;
}
