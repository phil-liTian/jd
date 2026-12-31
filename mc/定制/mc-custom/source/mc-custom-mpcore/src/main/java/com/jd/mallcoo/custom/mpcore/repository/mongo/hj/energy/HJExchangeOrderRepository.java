package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetExchangeOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.ExchangeOrderResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJExchangeDetail;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;


@Repository
public class HJExchangeOrderRepository extends BaseIDRepository<HJExchangeDetail> {


    public Pager<ExchangeOrderResponse> qryExchangeOrderListPage(GetExchangeOrderListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (StringUtils.isNotEmpty(req.getExchangeNo())) {
            criteria.and("ExchangeNo").is(req.getExchangeNo());
        }
        if (req.getExchangeType() != null && req.getExchangeType() > 0) {
            criteria.and("ExchangeType").is(req.getExchangeType());
        }
        if (StringUtils.isNotEmpty(req.getExchangeContent())) {
            criteria.and("ExchangeContent").regex(".*" + req.getExchangeContent() + ".*");
        }

        if (StringUtils.isNotEmpty(req.getUserMobile())) {
            Criteria mobileCriteria = Criteria.where("Mobile").is(req.getUserMobile());
            Criteria userIdCriteria;
            try {
                Long userId = Long.valueOf(req.getUserMobile());
                userIdCriteria = Criteria.where("UserId").is(userId);
            } catch (NumberFormatException e) {
                userIdCriteria = null;
            }
            if (userIdCriteria != null) {
                criteria.orOperator(userIdCriteria, mobileCriteria);
            } else {
                criteria.andOperator(mobileCriteria);
            }
        }
        if (req.getTimeStart() != null && req.getTimeEnd() != null) { //展示结束时间大于等于搜索开始时间
//            Criteria endTime = Criteria.where("ExchangeTime").gte(req.getTimeStart());
//            Criteria startTime = Criteria.where("ExchangeTime").lte(req.getTimeEnd());
//            criteria.andOperator(endTime, startTime);
            criteria.and("ExchangeTime").gte(req.getTimeStart()).lte(req.getTimeEnd());

        }

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        return getPage(req.getPageIndex(), req.getPageSize(), query, ExchangeOrderResponse.class, null);

//        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ExchangeOrderResponse.class, sortFunction, null);
    }


}
