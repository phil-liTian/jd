package com.jd.mallcoo.custom.core.repository.mongo.jlcf;

import com.jd.mallcoo.custom.core.repository.mongo.BaseStringRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jlcf.ShopInfoExt;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-05-06
 */
@Repository
public class ShopInfoExtRepository extends BaseStringRepository<ShopInfoExt> {

    /**
     * 获取商户的辅助信息
     * @param mallId
     * @return
     */
    public List<ShopInfoExt> getShopInfoExt(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                .and(DBConsts.IS_DEL).is(false);
        Query query = new Query(criteria);
        query.fields().include("ShopId","ShopCode","ShopCode_MC");
        return mongoTemplate.find(query,ShopInfoExt.class);
    }
}

