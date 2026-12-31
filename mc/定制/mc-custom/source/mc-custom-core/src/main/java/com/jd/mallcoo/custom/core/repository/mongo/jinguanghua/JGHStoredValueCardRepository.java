package com.jd.mallcoo.custom.core.repository.mongo.jinguanghua;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredValueCard;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class JGHStoredValueCardRepository extends BaseRepository<JGHStoredValueCard> {



    public JGHStoredValueCard changeSalesCount(long id,int count)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id).and("SalesCount").gte(-count);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("SalesCount",count);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query,update,options,JGHStoredValueCard.class);
    }


}
