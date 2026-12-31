package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import lombok.Data;

@Data
public class AddCardVoucherRequest {

    private CardVoucherRule cvr;

    private SysfunctionResModel sysResInfo;

    @JsonProperty("isJoinShopApply")
    private boolean isJoinShopApply;


}
