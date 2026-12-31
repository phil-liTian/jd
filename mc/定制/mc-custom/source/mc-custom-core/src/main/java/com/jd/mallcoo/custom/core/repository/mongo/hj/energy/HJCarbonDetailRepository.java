package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.enums.hj.CarbonDetailStatusEnum;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetCarbonResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJCarbonDetail;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class HJCarbonDetailRepository extends BaseIDRepository<HJCarbonDetail> {


    public Pager<GetCarbonResponse.CarbonDetailModel> qryUserCarbonListPage(GetEnergyRankListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserId").is(req.getUserId())
                .and("GrantStatus").is(CarbonDetailStatusEnum.SUCCESS.getCode());

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetCarbonResponse.CarbonDetailModel.class, sortFunction, null);
    }

}
