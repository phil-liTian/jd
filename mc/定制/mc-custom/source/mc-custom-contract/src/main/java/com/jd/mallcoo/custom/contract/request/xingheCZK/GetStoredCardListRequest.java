package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetStoredCardListRequest extends BasePageRequest {

    @ApiModelProperty(value = "卡类别：0-全部 , 1-COCO提货款 , 2-品类提货款")
    private Integer cardType;

    @ApiModelProperty(value = "综合排序[权重]：1-升序 , 2-降序")
    private Integer rankSort;

    @ApiModelProperty(value = "面值排序：1-升序 , 2-降序")
    private Integer amountSort;


    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public Integer getRankSort() {
        return rankSort;
    }

    public void setRankSort(Integer rankSort) {
        this.rankSort = rankSort;
    }

    public Integer getAmountSort() {
        return amountSort;
    }

    public void setAmountSort(Integer amountSort) {
        this.amountSort = amountSort;
    }
}
