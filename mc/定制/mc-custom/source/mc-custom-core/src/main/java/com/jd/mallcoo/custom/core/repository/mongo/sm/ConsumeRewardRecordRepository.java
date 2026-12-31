package com.jd.mallcoo.custom.core.repository.mongo.sm;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.core.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.sm.ConsumeRewardRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-09-26
 */
@Repository
public class ConsumeRewardRecordRepository extends BaseIDRepository<ConsumeRewardRecord> {
    /**
     * 获取奖励记录
     * @return
     */
    public ConsumeRewardRecord getConsumeRewardRecord(long mallId,long userId)
    {
        try {
            Criteria criteria = Criteria.where("MallID").is(mallId).and("UserID").is(userId).and("SendRewardSuccess").is(true);
            return mongoTemplate.findOne(new Query(criteria), ConsumeRewardRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0,"操作失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 删除奖励记录
     * @param mallId
     * @param userId
     * @param lotteryID
     * @param lotteryType
     * @return
     */
    public  ConsumeRewardRecord updateSendRewardSuccess(long mallId,long userId,long lotteryID,int lotteryType){
        var where = Criteria.where("MallID").is(mallId).and("UserID").is(userId)
                .and("SendRewardSuccess").is(true).and("LotteryID").is(lotteryID).and("LotteryType").is(lotteryType);
        Update update = new Update();
        update.set("SendRewardSuccess",false);
        update.set("Remarks","手动执行删除");
        return mongoTemplate.findAndModify(new  Query(where),update, ConsumeRewardRecord.class);

    }
}
