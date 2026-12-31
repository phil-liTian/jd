package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.Billboard;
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
public class BillboardRepository extends BaseRepository<Billboard> {

    /**
     * 更新
     * @return
     */
    public Billboard update(Billboard model){
        Criteria criteria = Criteria.where(DBConsts.ID).is(model.getId());
        Update update = new Update();
        update.set("Name",model.getName());
        update.set("Rank",model.getRank());
        update.set(DBConsts.UPDATOR_ID,model.getUpdatorId());
        update.set(DBConsts.UPDATOR,model.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, Billboard.class);
    }

    /**
     * 变更状态
     * @return
     */
    public Billboard updateStatus(UpdateStatusRequest request){
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and(DBConsts.IS_DEL).is(false);
        if(request.getStatus()!=-1){
            criteria=criteria.and("Status").ne(request.getStatus());
        }
        Update update = new Update();
        var currentUser= AuthContextUtil.getCurrentUser();
        if(request.getStatus()==-1){
            update.set(DBConsts.IS_DEL,true);
        }else{
            update.set("Status",request.getStatus());
        }
        update.set(DBConsts.UPDATOR_ID,currentUser.getId());
        update.set(DBConsts.UPDATOR,currentUser.getName());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
        return mongoTemplate.findAndModify
                (new Query(criteria), update, Billboard.class);
    }

    /**
     * 获取正常榜单的数量
     * @return
     */
    public long getBillboardCount(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.IS_DEL).is(false).and("Status").is(1);
        return mongoTemplate.count(new Query(criteria),Billboard.class);
    }
}
