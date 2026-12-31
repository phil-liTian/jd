package com.jd.mallcoo.custom.core.repository.mongo.yidigang;

import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.yidigang.GetProductListRequest;
import com.jd.mallcoo.custom.contract.dto.yidigang.SelectProductResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGActivityTicketConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class YDGActivityTicketConfigRepository extends BaseRepository<YDGActivityTicketConfig> {


    public Pager<SelectProductResponse> qrySelectProductPage(GetProductListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);
        if(req.getType()!= null){
            switch (req.getType()) {
                case 1:
                    criteria.and("StarProductsTag").is(true);
                    break;
                case 2:
                    criteria.and("NewSeasonTag").is(true);
                    break;
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, SelectProductResponse.class,"Rank",null);
    }
}
