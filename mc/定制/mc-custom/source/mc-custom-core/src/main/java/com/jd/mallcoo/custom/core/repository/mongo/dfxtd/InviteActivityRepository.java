package com.jd.mallcoo.custom.core.repository.mongo.dfxtd;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.xingheCZK.XHStoredValueCard;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

@Repository
public class InviteActivityRepository extends BaseRepository<DFXTDInviteActivity>{

    public Pager<InviteActivityDtoResponse> qryInviteActivityPage(BasePageRequest req){
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);

        ISortFunction sortFunction = q -> q.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, InviteActivityDtoResponse.class, sortFunction, null);
    }


    public DFXTDInviteActivity incJoinCount(long id)
    {
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update();
        update.inc("JoinCount", 1);
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        return mongoTemplate.findAndModify(query, update, options, DFXTDInviteActivity.class);
    }
}
