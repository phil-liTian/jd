package com.jd.mallcoo.custom.mpcore.repository.mongo.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.xidigang.XDGCouponRecordDetailRequest;
import com.jd.mallcoo.custom.mp.contract.request.xidigang.XDGSettlementListRequest;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponMerchantListRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGCouponRecordDetailRes;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGCouponSettlementRecord;
import org.apache.commons.lang3.StringUtils;
import org.bson.Document;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.aggregation.Aggregation;
import org.springframework.data.mongodb.core.aggregation.AggregationOperation;
import org.springframework.data.mongodb.core.aggregation.AggregationResults;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 券核销结算记录 Repository
 * 
 * @author mallcoo
 * @date 2025-09-30
 */
@Repository
public class XDGCouponSettlementRecordRepository extends BaseRepository<XDGCouponSettlementRecord> {


    public Pager<XDGCouponRecordDetailRes> qryCouponSettlementPage(XDGCouponRecordDetailRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("SettlementId").is(req.getSettlementId());

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, XDGCouponRecordDetailRes.class, "");
    }

    /**
     * 根据 mallID 和 settlementId 查询券核销记录
     * 
     * @param mallId 商城ID
     * @param settlementId 结算单ID
     * @return 券核销记录列表
     */
    public List<XDGCouponSettlementRecord> queryByMallIdAndSettlementId(Long mallId, Long settlementId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId)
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
    
    /**
     * 查询券核销商户列表
     * 按商户维度聚合券核销记录
     * 
     * @param req 查询请求
     * @return 商户列表分页数据
     */
    public List<XDGCouponMerchantListRes> qryCouponMerchantPage(XDGCouponRecordDetailRequest req) {
        try {
            // 构建聚合管道
            List<AggregationOperation> operations = new ArrayList<>();
            
            // 匹配条件：指定商城ID和结算单ID
            operations.add(Aggregation.match(
                Criteria.where("MallID").is(req.getMallID())
                       .and("SettlementId").is(req.getSettlementId())
                       .and("IsDel").ne(true)
            ));
            
            // 按商户ID分组
            operations.add(Aggregation.group("ShopId")
                .first("SettlementId").as("settlementId")
                .first("SettlementNo").as("settlementNo")
                .first("ShopId").as("shopId")
                .first("ShopName").as("shopName")
                    .first("Status").as("status")
                    .first("ConfirmTime").as("confirmTime")
                    .first("ConfirmId").as("confirmId")
                    .first("ConfirmName").as("confirmName")
                    .first("MerchantRemark").as("merchantRemark")
                .count().as("couponTypeCount")
                .sum("VerificationCount").as("verificationTotalCount")
                .sum("CouponCostSum").as("couponCostTotalSum")
                .sum("CouponSubsidySum").as("couponSubsidyTotalSum")
            );
            
            // 排序
            operations.add(Aggregation.sort(Sort.Direction.ASC, DBConsts.ID));

            // 执行聚合查询
            Aggregation aggregation = Aggregation.newAggregation(operations);
            AggregationResults<XDGCouponMerchantListRes> results = mongoTemplate.aggregate(
                aggregation, XDGCouponSettlementRecord.class, XDGCouponMerchantListRes.class);
            
            // 获取总记录数
            List<AggregationOperation> countOperations = new ArrayList<>();
            countOperations.add(Aggregation.match(
                Criteria.where("MallID").is(req.getMallID())
                       .and("SettlementId").is(req.getSettlementId())
                       .and("IsDel").ne(true)
            ));
            countOperations.add(Aggregation.group("ShopId"));
            countOperations.add(Aggregation.count().as("count"));
            
            Aggregation countAggregation = Aggregation.newAggregation(countOperations);
            AggregationResults<Document> countResults = mongoTemplate.aggregate(
                countAggregation, XDGCouponSettlementRecord.class, Document.class);
            
            return results.getMappedResults();
        } catch (Exception e) {
            throw new BizException(0, "查询券核销商户列表失败：" + e.getMessage());
        }
    }
}