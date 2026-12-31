package com.jd.mallcoo.cardvoucher.entity.typehandler;

import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;

/**
 * MPPutInInfo 列表类型处理器
 * 适用于: MPPutInCouponRule.picmList
 */
public class MPPutInInfoListTypeHandler extends JsonObjectListTypeHandler<MPPutInInfo> {

    public MPPutInInfoListTypeHandler() {
        super(MPPutInInfo.class);
    }
}
