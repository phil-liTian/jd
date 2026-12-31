package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.yidigang.GetActivityTicketResponse;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.GetActivityTicketListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGActivityTicketConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class YDGActivityTicketConfigRepository extends BaseRepository<YDGActivityTicketConfig> {

    public Pager<GetActivityTicketResponse> qryActivityTicketPage(GetActivityTicketListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if(req.getActivityID()!= null){
            criteria.andOperator( new Criteria().orOperator(Criteria.where("TicketEventID").is(req.getActivityID()),Criteria.where("SignEventID").is(req.getActivityID())));
        }
        if(StringUtils.isNotEmpty(req.getActivityName())){
            criteria.andOperator( new Criteria().orOperator(Criteria.where("TicketEventTitle").regex(".*" + req.getActivityName()+ ".*"),Criteria.where("SignEventTitle").regex(".*" + req.getActivityName()+ ".*")));
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetActivityTicketResponse.class,"",null);
    }
}
