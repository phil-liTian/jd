package com.jd.mallcoo.custom.core.repository.mongo.gh;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GreenConventionShop;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.Collection;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-14
 */
@Repository
public class GHGreenConventionShopRepository extends BaseIDRepository<GreenConventionShop> {


    /**
     * 判断是否存在
     * @param mallId
     * @param shopCode
     * @return
     */
    public boolean existsShopCode(long mallId,String shopCode){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ShopCode").is(shopCode);
        return mongoTemplate.exists(new Query(criteria), GreenConventionShop.class);
    }

    /**
     * 批量添加
     * @param shops
     * @return
     */
    public Collection<GreenConventionShop> batchAdd(List<GreenConventionShop> shops){
        return mongoTemplate.insertAll(shops);
    }

    /**
     * 更新状态
     * @return
     */
    public GreenConventionShop updateStatus(long mallId,String shopCode,int status){
        Criteria criteria =Criteria.where(DBConsts.MAll_ID).is(mallId).and("ShopCode").is(shopCode);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("Status", status);
        update.set("UpdateTime", LocalDateTime.now());
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query, update, options, GreenConventionShop.class);
    }

    /**
     * 获取商户信息
     * @return
     */
    public GreenConventionShop getShop(long mallId,long shopId){
        return mongoTemplate.findOne(new Query( Criteria.where(DBConsts.MAll_ID).is(mallId).and("ShopId").is(shopId)), GreenConventionShop.class);
    }
}
