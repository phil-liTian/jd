package com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc;

//import com.jd.mallcoo.custom.mp.contract.request.cydyc.ShopRentalGlobalConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.henglong.BonusConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.BonusConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ShopRentalConfigRepository extends BaseRepository<ShopRentalConfig> {

//    public ShopRentalConfig getRentalGlobalConfig(ShopRentalGlobalConfigRequest request) {
//        Criteria criteria = Criteria.where("MallID").is(request.getMallID()).and("ShopRentalType").is(0).and("IsDel").is(false);
//        Query query = new Query();
//        query.addCriteria(criteria);
//        return mongoTemplate.findOne(query, ShopRentalConfig.class);
//    }


}
