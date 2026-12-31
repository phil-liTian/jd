package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.hjEnergy.PopConfirmByIDRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetTreeSaplingPopResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJLostArticleRegistrationRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTreeSaplingRewardRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class HJTreeSaplingRewardRepository extends BaseIDRepository<HJTreeSaplingRewardRecord> {

    public Pager<GetTreeSaplingPopResponse> qryRecordListPage(BaseUserIdRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserID").is(req.getUserId())
                .and("Status").is(0);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        //获取全部
        return getPage(0, 10, criteria, GetTreeSaplingPopResponse.class, sortFunction, null);
    }

    /**
     * 修改奖励弹框状态
     */
    public void modifyPopStatus(PopConfirmByIDRequest req){
        Criteria where = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("UserID").is(req.getUserId())
                .and("Status").is(0);
        if(req.getId() > 0){
            where.and(DBConsts.ID).is(req.getId());
        }
        Update update = new Update();
        update.set("Status",1);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        mongoTemplate.updateMulti(new Query(where), update, HJTreeSaplingRewardRecord.class);

    }

}
