package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import lombok.Data;
import org.springframework.web.bind.annotation.RequestParam;

@Data
public class GetSelViewRequest {

    private CardVoucherRule cvr;
    private Long shopID;
    private Integer pageIndex;
    private Integer pageSize;
    private String type;
    private Integer platformType;
    private int blevelType;
    private String applyChannel;
    private Boolean isOnlyValidData = true;
}
