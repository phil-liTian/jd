package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetExchangeInfoResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJExchangeDetail;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class HJExchangeOrderRepository extends BaseIDRepository<HJExchangeDetail> {


    public Pager<GetExchangeInfoResponse.ExchangeOrderModel> qryExchangeListPage(GetEnergyRankListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserId").is(req.getUserId()).and("ExchangeType").is(req.getExchangeType());

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetExchangeInfoResponse.ExchangeOrderModel.class, sortFunction, null);
    }

}
