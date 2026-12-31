package com.jd.mallcoo.custom.core.repository.mongo.xidigang;

import com.jd.mallcoo.custom.contract.request.hjEnergy.PopConfirmByIDRequest;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTreeSaplingRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGCouponSettlementRecord;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 券核销结算记录 Repository
 * 
 * @author mallcoo
 * @date 2025-09-30
 */
@Repository
public class XDGCouponSettlementRecordRepository extends BaseRepository<XDGCouponSettlementRecord> {

    /**
     * 根据 mallID 和 settlementId 查询券核销记录
     * 
     * @param mallId 商城ID
     * @param settlementId 结算单ID
     * @return 券核销记录列表
     */
    public List<XDGCouponSettlementRecord> queryByMallIdAndSettlementId(Long mallId, Long settlementId) {
        Criteria criteria = Criteria.where("mallid").is(mallId)
                .and("SettlementId").is(settlementId)
                .and("IsDel").ne(true);
        
        return query(criteria);
    }

    /**
     * 批量更新券核销记录状态
     * 
     * @param mallId 商城ID
     * @param settlementId 结算单ID
     * @param status 新状态值 (2: 已作废)
     * @return 更新是否成功
     */
    public Boolean batchUpdateStatusByMallIdAndSettlementId(Long mallId, Long settlementId, Integer status, Long updatorId , String updator) {
        try {
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
                    .and("SettlementId").is(settlementId)
                    .and("IsDel").ne(true);
            
            Query query = new Query(criteria);
            
            Update update = new Update()
                    .set("Status", status)
                    .set("UpdateTime", LocalDateTime.now())
                    .set("UpdatorID", updatorId)
                    .set("Updator", updator);
            
            mongoTemplate.updateMulti(query, update, XDGCouponSettlementRecord.class);
            return true;
        } catch (Exception e) {
            return false;
        }
    }

    /**
     * 统计指定条件下的记录数量
     * 
     * @param mallId 商城ID
     * @param settlementId 结算单ID
     * @return 记录数量
     */
    public long countByMallIdAndSettlementId(Long mallId, Long settlementId) {
        Criteria criteria = Criteria.where("mallid").is(mallId)
                .and("SettlementId").is(settlementId)
                .and("IsDel").ne(true);
        
        return count(criteria);
    }

    public void updateStatus(List<Long> idList, Long updatorId, String updator, String remarks) {
        Criteria where = Criteria.where(DBConsts.ID).in(idList);

        Update update = new Update();
        update.set("Status", 1);
        update.set("ConfirmTime", LocalDateTime.now());
        update.set("ConfirmId", updatorId);
        update.set("ConfirmName", updator);
        update.set("MerchantRemark", remarks);
        update.set(DBConsts.UPDATE_TIME, LocalDateTime.now());

        mongoTemplate.updateMulti(new Query(where), update, XDGCouponSettlementRecord.class);

    }

}