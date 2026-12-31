package com.jd.mallcoo.custom.core.repository.mongo.zhonghai;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghai.OwnerRewardRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.FindAndModifyOptions;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-04-30
 */
@Repository
public class OwnerRewardRecordRepository extends BaseIDRepository<OwnerRewardRecord> {

    /**
     * 获取未领取的记录
     * @param roomId
     * @return
     */
    public OwnerRewardRecord getOwnerRewardRecord(String roomId,int status){
        Criteria criteria = Criteria.where("RoomId").is(roomId).and("Status").is(status);
        Query query= new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
        query.with(sort);
        return mongoTemplate.findOne(query,OwnerRewardRecord.class);
    }

    /**
     *
     * @param roomId
     * @return
     */
    public List<OwnerRewardRecord> getOwnerRewardRecords(List<String> roomId,int status){
        Criteria criteria = Criteria.where("RoomId").in(roomId).and("Status").is(status);
        Query query= new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
        query.with(sort);
        return mongoTemplate.find(query,OwnerRewardRecord.class);
    }

    /**
     *
     * @param roomId
     * @return
     */
    public boolean exists(String roomId,int status){
        Criteria criteria = Criteria.where("RoomId").is(roomId).and("Status").is(status);
        Query query= new Query(criteria);
        Sort sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
        query.with(sort);
        return mongoTemplate.exists(query,OwnerRewardRecord.class);
    }


    /**
     * 更新注销相关时间
     * @return
     */
    public OwnerRewardRecord updateStatus(long id, int status, String remarks) {
        Criteria where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status", status);
        if(!StringUtils.isEmpty(remarks)){
            update.set("Remarks", remarks);
        }
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, options,OwnerRewardRecord.class);
    }

    /**
     * 更新注销相关时间
     * @return
     */
    public OwnerRewardRecord updateTagStatus(long id, String tagId, String tagRemarks) {
        Criteria where = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("TagId", tagId);
        update.set("TagRemarks", tagRemarks);
        FindAndModifyOptions options = new FindAndModifyOptions();
        options.returnNew(true);
        return mongoTemplate.findAndModify(new Query(where),update, options,OwnerRewardRecord.class);
    }
}