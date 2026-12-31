package com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.NationalImportRecord;
import com.mongodb.ReadPreference;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025/9/8
 */
@Repository
public class NationalImportRecordRepository extends BaseRepository<NationalImportRecord> {


    /**
     * 判断手机号是否存在
     * @param mallId
     * @return
     */
    public NationalImportRecord getRecord(long mallId, String couponNo,String serialNo,String transactionType){
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("CouponNo").is(couponNo)
                    .and("SerialNo").is(serialNo)
                    .and("TransactionType").is(transactionType);
            mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
            return mongoTemplate.findOne(new Query(criteria), NationalImportRecord.class);
        }catch (Exception ex)
        {
            throw new BizException(0, "判断是否存在失败");
        }finally {
            mongoTemplate.setReadPreference(ReadPreference.secondaryPreferred());
        }
    }

    /**
     * 更新
     * @param record
     * @return
     */
    public void updateRecord(NationalImportRecord record){
        Criteria criteria = Criteria.where(DBConsts.ID).is(record.getId());
        Update update = new Update();
        update.set("AllAmount",record.getAllAmount());
        update.set("DiscountAmount",record.getDiscountAmount());
        update.set("PayAmount",record.getPayAmount());
        update.set("Time",record.getTime());
        update.set("CouponId",record.getCouponId());
        update.set("ConsumeMerchantNo",record.getConsumeMerchantNo());
        update.set(DBConsts.UPDATOR_ID,record.getUpdatorId());
        update.set(DBConsts.UPDATOR,record.getUpdator());
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());
         mongoTemplate.findAndModify
                (new Query(criteria), update, NationalImportRecord.class);
    }


    /**
     * 查询同一笔消费的所有记录
     * @return  返回值
     */
    public List<NationalImportRecord> getRecordList(long mallId, String serialNo, String transactionType){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("SerialNo").is(serialNo).and("TransactionType").is(transactionType);
        mongoTemplate.setReadPreference(ReadPreference.primaryPreferred());
        return mongoTemplate.find(new Query(criteria), NationalImportRecord.class);
    }

    /**
     * 更新历史的支付金额
     */
    public void updateRecordPayAmount(long mallId, List<Long> ids, String payAmount,String allAmount){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).in(ids);
        Update update = new Update();
        update.set("PayAmount",payAmount);
        update.set("AllAmount",allAmount);
        mongoTemplate.updateMulti(new Query(criteria), update,NationalImportRecord.class);
    }

    /**
     * 按照mallId删除数据
     */
    public void deleteRecordByMallId(long mallId){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId);
        mongoTemplate.remove(new Query(criteria),NationalImportRecord.class);
    }
}
