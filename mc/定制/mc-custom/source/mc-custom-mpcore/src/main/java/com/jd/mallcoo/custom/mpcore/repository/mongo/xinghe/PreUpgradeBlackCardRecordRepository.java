package com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe;

import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.PreUpgradeBlackCardRecord;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
@Repository
public class PreUpgradeBlackCardRecordRepository extends BaseIDRepository<PreUpgradeBlackCardRecord> {

    public PreUpgradeBlackCardRecord updateStatus(long id, int status, String remarks,ConciseOperateLog operateLog,String cardTypeNameAfter,Long cardTypeIdAfter){
        Criteria criteria = Criteria.where(DBConsts.ID).is(id);
        Update update = new Update();
        update.set("Status",status);
        update.set("Remarks",remarks);
        update.push("OperateInfoList",operateLog);
        if(!StringUtils.isEmpty(cardTypeNameAfter)){
            update.set("CardTypeNameAfter",cardTypeNameAfter);
        }
        if(cardTypeIdAfter!=null&&cardTypeIdAfter!=0){
            update.set("CardTypeIdAfter",cardTypeIdAfter);
        }
        return mongoTemplate.findAndModify
                (new Query(criteria), update, PreUpgradeBlackCardRecord.class);
    }

    public void deleteStatus(long groupId){
        Criteria criteria = Criteria.where("GroupId").is(groupId);
        Update update = new Update();
        update.set("Status",-1);
        mongoTemplate.updateMulti(new Query(criteria), update, PreUpgradeBlackCardRecord.class);
    }
}
