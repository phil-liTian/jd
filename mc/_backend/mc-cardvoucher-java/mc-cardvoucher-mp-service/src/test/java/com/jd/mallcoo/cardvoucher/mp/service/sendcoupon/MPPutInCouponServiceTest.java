package com.jd.mallcoo.cardvoucher.mp.service.sendcoupon;

import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;
import org.junit.Test;

import java.util.List;

import static org.junit.Assert.assertEquals;

public class MPPutInCouponServiceTest {

    @Test
    public void calculateCouponCountMultipliesTargetsByPicmCount() {
        long targetCount = 10;
        List<MPPutInInfo> picmList = List.of(
                new MPPutInInfo(),
                new MPPutInInfo(),
                new MPPutInInfo()
        );

        int couponCount = MPPutInCouponService.calculateCouponCount(targetCount, picmList);

        assertEquals(30, couponCount);
    }
}
