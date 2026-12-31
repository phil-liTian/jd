package com.jd.mallcoo.open.repository.open.ext;

import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.model.mongo.open.ext.entity.ThirdPartyShopCode;
import com.jd.mallcoo.open.repository.base.OpenExtBaseMongoRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

@Repository
public class ThirdPartyShopCodeRepository extends OpenExtBaseMongoRepository<ThirdPartyShopCode, Long> {

    public ThirdPartyShopCode getByMallIdAndDevIdAndThirdPartyCode(Long mallId, Long devId, String thirdPartyCode) {

        Criteria criteria = Criteria.where("Status").ne(StatusEnum.Deleted.getCode());

        if (mallId != null) {
            criteria.and("MallID").is(mallId);
        }

        if (devId != null) {
            criteria.and("DevID").is(devId);
        }

        if (thirdPartyCode != null) {
            criteria.and("ThirdPartyCode").is(thirdPartyCode);
        }

        Query query = new Query(criteria);
        return get(query);
    }

}
