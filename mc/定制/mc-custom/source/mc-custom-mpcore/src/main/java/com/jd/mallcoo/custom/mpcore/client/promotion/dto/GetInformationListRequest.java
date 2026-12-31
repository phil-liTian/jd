package com.jd.mallcoo.custom.mpcore.client.promotion.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-09-22
 */
public class GetInformationListRequest {
    public GetInformationListRequest() {
    }

    public GetInformationListRequest(long mallID, List<Long> promotionIDList) {
        MallID = mallID;
        PromotionIDList = promotionIDList;
    }

    /**
     * 商场ID
     */
    public long MallID ;

    /**
     *  (活动、优惠)ID
     */
    public List<Long> PromotionIDList ;
}
