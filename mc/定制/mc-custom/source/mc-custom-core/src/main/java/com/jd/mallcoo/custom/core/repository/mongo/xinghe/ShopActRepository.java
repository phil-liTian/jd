package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.ShopAct;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
@Repository
public class ShopActRepository extends BaseRepository<ShopAct> {

    /**
     * 批量插入数据
     */
    public void batchInsert(List<ShopAct> list){
        mongoTemplate.insertAll(list);
    }
    /**
     * 批量删除
     */
    public void batchDelete(long mallId,long shopId){
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ShopId").is(shopId);
        mongoTemplate.remove(new Query(where),ShopAct.class);
    }
    /**
     * 获取数据
     * @return
     */
    public List<ShopAct> getList(long mallId,List<Long> shopIds,int type)
    {
        var endTime= LocalDateTime.now();
        var startTime=endTime.plusMinutes(-30);
        endTime=endTime.plusMinutes(1);
        var where = Criteria.where(DBConsts.MAll_ID).is(mallId).and("ShopId").in(shopIds).and("Type").is(type)
                .and(DBConsts.CREATE_TIME).gte(startTime).lt(endTime);
        return  mongoTemplate.find(new Query(where),ShopAct.class);
    }
}
