package com.jd.paas.custom.api.contract.response.experience;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
/**
 * 会员卡验证结果包装类
 */
public class CardValidationResult {
    private final ResultVO<ExperienceCardClaimDTO> errorResult;
    private final String cardName;

    public CardValidationResult(ResultVO<ExperienceCardClaimDTO> errorResult, String cardName) {
        this.errorResult = errorResult;
        this.cardName = cardName;
    }

    public ResultVO<ExperienceCardClaimDTO> getErrorResult() {
        return errorResult;
    }

    public String getCardName() {
        return cardName;
    }
}
