package com.jd.mallcoo.custom.core.repository.mongo.xtd.bindcar;

import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDBrilliantMemberRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.bindcar.XTDBindCar;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2026-03-30
 */
@Repository
public class XTDBindCarRepository extends BaseRepository<XTDBindCar> {

    /**
     * 批量更新
     * @param groupId
     * @param userId
     */
    public void updateBatchUnBind(long groupId,long userId,long mallId){
        Criteria criteria = Criteria.where("GroupId").is(groupId).and("UserId").is(userId).and("IsBind").is(true);
        Query query = new Query(criteria);
        Update update = new Update();
        update.set("UnBindTime",LocalDateTime.now());
        update.set("UnBindMallId", mallId);
        update.set("UnBindType", 5);
        update.set("IsBind", false);
        update.set("UnBindOperatorId",0);
        update.set("UnBindOperator", "等级变更");
        update.set("UnBindRemarks", "等级变更");
        FindAndModifyOptions options = FindAndModifyOptions.options()
                .returnNew(true).upsert(false);
        mongoTemplate.updateMulti(query,update, XTDBindCar.class);

    }
}
