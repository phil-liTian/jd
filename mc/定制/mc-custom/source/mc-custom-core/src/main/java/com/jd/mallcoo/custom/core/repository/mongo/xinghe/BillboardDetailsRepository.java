package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.BillboardDetails;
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
public class BillboardDetailsRepository extends BaseRepository<BillboardDetails> {

    public List<BillboardDetails> getList(long mallId, long listId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false)
                .and("ListId").is(listId);
        Query query=new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var list=mongoTemplate.find(query, BillboardDetails.class);
        if(CollectionUtils.isEmpty(list)){
            return  new ArrayList<>();
        }
        return   list;
    }
}
