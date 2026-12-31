package com.jd.mallcoo.custom.mpcore.repository.mongo.shangjia;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.GetCancelListReq;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPlateNoListReq;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.CancelCouponRecordModelRes;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPlateNoRecordModelRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.SJCancelCouponRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class CancelCouponRecordRepository extends BaseRepository<SJCancelCouponRecord> {


    public Pager<CancelCouponRecordModelRes> qryCancelRecordPage(GetCancelListReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(StringUtils.isNotEmpty(req.getvCode())){
            criteria.and("VCode").is(req.getvCode());
        }
        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if(StringUtils.isNotEmpty(req.getCouponName())){
            criteria.and("CouponName").is(req.getCouponName());
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, CancelCouponRecordModelRes.class);
    }

}
