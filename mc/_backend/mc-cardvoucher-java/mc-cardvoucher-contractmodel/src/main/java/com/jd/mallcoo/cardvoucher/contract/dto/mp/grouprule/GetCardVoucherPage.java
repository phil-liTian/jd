package com.jd.mallcoo.cardvoucher.contract.dto.mp.grouprule;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class GetCardVoucherPage {

    private CardVoucherRule cvr;

    private int pageIndex;

    private int pageSize;

    @JsonProperty("isPWDVer")
    private boolean isPWDVer;

    @JsonProperty("isThirdVCode")
    private boolean isThirdVCode;

    @JsonProperty("isStock")
    private boolean isStock;

    private LocalDateTime createTimeBegin;

    private LocalDateTime createTimeEnd;

    private LocalDateTime updateTimeBegin;

    private LocalDateTime updateTimeEnd;
}
