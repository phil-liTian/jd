package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.ShopRentalApplyRequest;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.GetReceiveAggregationRequest;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalApplyResponse;
import com.jd.mallcoo.custom.mp.contract.response.huiju.ServiceAggregationResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceAggregation;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ServiceAggregationRepository extends BaseRepository<HJServiceAggregation> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public HJServiceAggregation getServiceAggregationByID(long id) {
        /**
         * 根据id查询配置信息
         */
        HJServiceAggregation entity = HJServiceAggregation.CreateEntity(HJServiceAggregation.class);
        entity.setId(id);
        return queryById(entity);
    }


    public HJServiceAggregation getBonusConfigByMallID(BonusConfigRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query();
        query.addCriteria(criteria);
        return mongoTemplate.findOne(query, HJServiceAggregation.class);
    }



    public Pager<ServiceAggregationResponse> qryServiceAggregationPage(GetReceiveAggregationRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getTitle())) {
            criteria.and("Title").regex(".*" + req.getTitle() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ServiceAggregationResponse.class, "Rank");
    }



}
