package com.jd.mallcoo.custom.core.repository.mongo.xinghe;

import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.PreUpgradeBlackCardRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2025-02-19
 */
@Repository
public class PreUpgradeBlackCardRecordRepository extends BaseIDRepository<PreUpgradeBlackCardRecord> {

    /**
     * 判断是不是可新增
     * @param groupId
     * @param cardNo
     * @return
     */
    public boolean existsPreUpgradeBlackCard(long groupId,String cardNo){
        Criteria criteria = Criteria.where("GroupId").is(groupId).and("Status").nin(-1,3)
                .and("CardNo").is(cardNo);
        Query query=new Query(criteria);
        return mongoTemplate.exists(query, PreUpgradeBlackCardRecord.class);
    }
}
