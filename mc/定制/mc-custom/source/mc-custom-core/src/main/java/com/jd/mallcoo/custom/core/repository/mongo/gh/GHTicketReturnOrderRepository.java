package com.jd.mallcoo.custom.core.repository.mongo.gh;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetEnergyRankListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetUserEnergyResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketReturnOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyDetail;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class GHTicketReturnOrderRepository extends BaseIDRepository<GHTicketReturnOrder> {


}
