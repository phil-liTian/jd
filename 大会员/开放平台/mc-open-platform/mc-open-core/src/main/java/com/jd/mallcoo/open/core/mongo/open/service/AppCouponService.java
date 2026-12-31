package com.jd.mallcoo.open.core.mongo.open.service;


import com.jd.mallcoo.open.contract.mpapi.GetAppCouponPageRequest;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.repository.open.CouponPutInInfoRepository;
import com.jd.mallcoo.open.model.mongo.open.entity.CouponPutInInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;


@Service
public class AppCouponService {

    private static final int limit = 50;

    @Autowired
    private CouponPutInInfoRepository couponPutInInfoRepository;

    public BizResult<Pager<CouponPutInInfo>> getPageList(GetAppCouponPageRequest request) {
        Pager<CouponPutInInfo> pager = couponPutInInfoRepository.pageList(request);
        return BizResultBuilder.Success(pager);
    }
}
