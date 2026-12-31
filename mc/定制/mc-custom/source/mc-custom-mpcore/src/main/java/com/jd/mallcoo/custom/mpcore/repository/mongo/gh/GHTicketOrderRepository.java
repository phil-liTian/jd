package com.jd.mallcoo.custom.mpcore.repository.mongo.gh;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.gh.GetOrderListRequest;
import com.jd.mallcoo.custom.mp.contract.response.gh.GetOrderListRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;


@Repository
public class GHTicketOrderRepository extends BaseIDRepository<GHTicketOrder> {


    public Pager<GetOrderListRes> qryOrderPage(GetOrderListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        List<Criteria> criteriaList=new ArrayList<>();

        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteriaList.add(Criteria.where("Mobile").is(req.getMobile()));
        }
        if(req.getStatus() != null){
            if(req.getStatus() == 1){
                criteriaList.add(Criteria.where("Status").is(1));
            }else if(req.getStatus() == 2){
                criteriaList.add(Criteria.where("Status").is(2));
            }else{
                criteriaList.add(Criteria.where("Status").ne(1));
            }
        }

        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            criteriaList.add(Criteria.where("UpdateTime").gte(req.getTimeStart()).lt(req.getTimeEnd()));
        }

        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetOrderListRes.class, "UpdateTime");
    }


}
