package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.Billboard;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
@Repository
public class BillboardRepository extends BaseRepository<Billboard> {

    /**
     * 获取榜单
     * @return
     */
    public List<Billboard> getShoppingMallList(long mallId)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(1).and(DBConsts.IS_DEL).is(false);
        Query query=new Query(criteria);
        query.fields().include(DBConsts.ID,"Name");
        query.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list=mongoTemplate.find(query, Billboard.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return   list;
    }

    /**
     * 获取详情
     * @return
     */
    public Billboard getShoppingMallList(long mallId, long id){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("Status").is(1)
                .and(DBConsts.IS_DEL).is(false).and(DBConsts.ID).is(id);
        Query query=new Query(criteria);
        return mongoTemplate.findOne(query, Billboard.class);
    }
}
