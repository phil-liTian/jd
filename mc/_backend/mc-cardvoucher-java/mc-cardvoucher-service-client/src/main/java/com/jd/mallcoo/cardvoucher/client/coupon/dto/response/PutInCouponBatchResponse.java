package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.PutInEntity;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.HashMap;
import java.util.Map;

/**
 * 批量投放优惠券响应
 */
@Data
@Accessors(chain = true)
public class PutInCouponBatchResponse {

    /**
     * 单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
     */
    private Map<String, PutInEntity> itemResult;
    
    /**
     * 失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
     */
    private String failKey;
    
    /**
     * 构造函数
     */
    public PutInCouponBatchResponse() {
        this.itemResult = new HashMap<>();
    }
}