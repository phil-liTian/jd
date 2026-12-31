package com.jd.mallcoo.custom.mpcore.repository.mongo.henglong;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.GetRewardListRequest;
import com.jd.mallcoo.custom.mp.contract.response.henglong.GetRewardListRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.HLRewardInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:07
 */
@Repository
public class RewardInfoRepository extends BaseRepository<HLRewardInfo> {


    public Pager<GetRewardListRes> qryRewardPage(GetRewardListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getRewardName())) {
            criteria.and("RewardName").regex(".*" + req.getRewardName() + ".*");
        }
        if(req.getRewardType() != null){
            criteria.and("RewardType").is(req.getRewardType());
        }
        if(req.getStatusCode() != null){
            switch (req.getStatusCode()){
                case 100000001:
                case 100000002:
                    criteria.and("StatusCode").is(req.getStatusCode());
                    criteria.and("CrmSyncStatus").is(1);
                    break;
                case 100000003:
                    criteria.and("CrmSyncStatus").is(2);
                    break;
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetRewardListRes.class, "UpdateTime");
    }

    /**
     * 更新 crmSyncCode
     * @param
     * @return
     */
    public boolean updateCRMRewardInfo(long mallId, long id, Integer crmSyncCode, Integer statusCode) {
        Update update = new Update();
        if(crmSyncCode != null){
            update.set("CrmSyncStatus", crmSyncCode);
        }
        if(statusCode != null){
            update.set("StatusCode", statusCode);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateFirst(query, update, HLRewardInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateRewardCoupon(long mallId, long id, long putInID) {
        Update update = new Update();
        if(putInID > 0){
            update.set("CouponInfo.PutID", putInID);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true));
        var updateResult = mongoTemplate.updateFirst(query, update, HLRewardInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

    public boolean updateRewardInfo(long mallId, long id, Integer numberChange) {
         return updateRewardInfo(mallId,id,numberChange,null);
    }

    public boolean updateRewardInfo(long mallId, long id, Integer numberChange, Integer statusCode) {
        Update update = new Update();
        if(numberChange != null){
            update.inc("InventoryQuantity", numberChange);//变动数量
        }
        if(statusCode != null){
            update.set("CrmSyncStatus", statusCode);
        }
        // 检查是否设置了更新字段
        if (update.getUpdateObject().isEmpty()) {
            // 未设置更新字段
            return false;
        }
        Query query = new Query(Criteria.where(DBConsts.MAll_ID).is(mallId).and(DBConsts.ID).is(id)
                .and(DBConsts.IS_DEL).ne(true).and("InventoryQuantity").gte(-numberChange));//奖赏数量 大于变动数量
        var updateResult = mongoTemplate.updateFirst(query, update, HLRewardInfo.class);
        return updateResult.getModifiedCount() > 0;
    }

}
