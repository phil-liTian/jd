package com.jd.mallcoo.custom.core.repository.mongo.suning;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.MemberTradeRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.suning.TuanRefundCoupon;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author : penghaiqing3
 * @date : 2024/6/11 16:07
 * @desc : 文件描述
 */
@Repository
public class TuanRefundCouponRepository extends BaseIDRepository<TuanRefundCoupon> {

    public List<TuanRefundCoupon> getUnSyncCoupons(LocalDateTime minTime) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("isSync").is(false)
                .and("expiredTime").gt(minTime);
        Query query = new Query(criteria);
        query.limit(10);
        query.with(Sort.by(Sort.Direction.ASC, DBConsts.UPDATE_TIME));
        return query(query);
    }

    public void saveOrUpdate(TuanRefundCoupon refundCoupon) {
        if(refundCoupon.getId()>0)
        {
            Map<String, Object> fields = new HashMap<>();
            fields.put("isSync",refundCoupon.getSync());
            fields.put(DBConsts.UPDATE_TIME, LocalDateTime.now());
            updateFieldsById(refundCoupon.getId(),fields);
        }
        else{
            saveEntity(refundCoupon);
        }
    }

    public TuanRefundCoupon getSyncRefundCoupon(Long userID, String bussinessID, String vCode) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false)
                .and("userId").is(userID)
                .and("bussinessID").is(bussinessID)
                .and("vCode").is(vCode);
        return queryOne(criteria);
    }
}
