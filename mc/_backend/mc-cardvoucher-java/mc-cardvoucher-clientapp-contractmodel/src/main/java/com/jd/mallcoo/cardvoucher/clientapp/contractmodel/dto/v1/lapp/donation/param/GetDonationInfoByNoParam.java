package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.donation.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取指定转赠信息 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetDonationInfoByNoParam extends LappBaseParam {

    /**
     * 转赠标识号【必填】
     */
    @JsonProperty("DonationNo")
    @Schema(description = "转赠标识号【必填】")
    private String donationNo;
}
