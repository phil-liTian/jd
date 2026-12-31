package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.BillboardDetails;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-11-02
 */
@Repository
public class BillboardDetailsRepository extends BaseRepository<BillboardDetails> {
    /**
     * 更新
     * @return
     */
    public BillboardDetails update(BillboardDetails model){
        Criteria criteria = Criteria.where(DBConsts.ID).is(model.getId());
        Update update = new Update();
        update.set("LowerLabel",model.getLowerLabel());
        update.set("UpperLabel",model.getUpperLabel());
        update.set("Rank",model.getRank());
        update.set(DBConsts.UPDATOR_ID,model.getUpdatorId());
        update.set(DBConsts.UPDATOR,model.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, BillboardDetails.class);
    }

    /**
     * 变更状态
     * @return
     */
    public BillboardDetails updateStatus(UpdateStatusRequest request){
        if(request.getStatus()!=-1){
            return  null;
        }
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        Update update = new Update();
        var currentUser= AuthContextUtil.getCurrentUser();
        if(request.getStatus()==-1) {
            update.set(DBConsts.IS_DEL, true);
        }
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, BillboardDetails.class);
    }
}
