package com.jd.mallcoo.custom.core.repository.mongo.sanlitun;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooMemberSynchronize;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class TaikooMemberSynchronizeRepository extends BaseIDRepository<TaikooMemberSynchronize> {
    public TaikooMemberSynchronize queryMemberSyncByUserId(long uid) {
        Criteria criteria = Criteria.where("UserID").is(uid);
        return queryOne(criteria);
    }
}
