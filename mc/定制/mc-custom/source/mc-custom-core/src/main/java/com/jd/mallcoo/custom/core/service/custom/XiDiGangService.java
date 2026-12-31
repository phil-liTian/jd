package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.request.xidigang.ConfirmStatusRequest;
import com.jd.mallcoo.custom.contract.request.xidigang.GetSettlementByShopIdRequest;
import com.jd.mallcoo.custom.contract.request.xidigang.GetSettlementDetailRequest;
import com.jd.mallcoo.custom.contract.response.xidigang.XDGCouponRecordDetailRes;
import com.jd.mallcoo.custom.contract.response.xidigang.XDGSettlementDetailRes;
import com.jd.mallcoo.custom.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.core.repository.mongo.xidigang.XDGCouponSettlementRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xidigang.XDGSettlementConfigRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGCouponSettlementRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGSettlement;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

@Service
public class XiDiGangService extends ServiceBase {

    @Autowired
    private XDGSettlementConfigRepository xdgSettlementConfigRepository;

    @Autowired
    private XDGCouponSettlementRecordRepository xdgCouponSettlementRecordRepository;

    //region OA API
    
    /**
     * 根据商户ID查询结算单列表
     * 1. 根据mallID和shopID在XDGCouponSettlementRecord表中查询相应数据
     * 2. 获取对应的settlementId
     * 3. 通过settlementId查询XDGSettlement表，获取结算单列表
     * 4. 根据确认截止时间排序
     */
    public List<XDGSettlementListRes> getSettlementByShopId(GetSettlementByShopIdRequest request) {
        try {
            // 1. 根据mallID和shopID在XDGCouponSettlementRecord表中查询相应数据
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("ShopId").is(request.getShopId());
            
            // 查询该商户的所有结算记录
            List<XDGCouponSettlementRecord> records = xdgCouponSettlementRecordRepository.query(criteria);
            if (records.isEmpty()) {
                return null;
            }
            
            // 2. 提取所有不重复的settlementId
            List<Long> settlementIds = records.stream()
                    .map(XDGCouponSettlementRecord::getSettlementId)
                    .distinct()
                    .collect(Collectors.toList());
            
            // 3. 通过settlementId查询XDGSettlement表，获取结算单列表
            Criteria settlementCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and(DBConsts.ID).in(settlementIds)
                    .and("IsDel").ne(true);
            
            // 4. 根据确认截止时间排序（降序）
            List<XDGSettlement> settlementList = xdgSettlementConfigRepository.query(settlementCriteria, q -> q.with(Sort.by(Sort.Direction.DESC, "ConfirmDeadline")));
            if(settlementList.isEmpty()){
                return null;
            }

            for (XDGSettlement settlement : settlementList) {
                 XDGCouponSettlementRecord firstRecord = records.stream().filter(x -> x.getSettlementId() == settlement.getId()).findFirst().orElse(null);
                 if(firstRecord != null){
                     settlement.setStatus(firstRecord.getStatus());
                 }else{
                     settlement.setStatus(0);
                 }
            }

            return ModelConverterUtil.toVos(settlementList, XDGSettlementListRes.class);
            
        } catch (Exception e) {
            throw new RuntimeException("查询商户结算单列表失败", e);
        }
    }


    /**
     * 获取结算单详情
     * 1. 根据入参settlementId获取结算单详情
     * 2. 根据settlementId和shopId获取券核销记录
     *
     * @param request 查询请求参数
     * @return 结算单详情响应
     */
    public XDGSettlementDetailRes settlementDetail(GetSettlementDetailRequest request) {
        try {

            // 1. 根据settlementId查询结算单详情
            Criteria settlementCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and(DBConsts.ID).is(request.getSettlementId())
                    .and("IsDel").ne(true);
            
            XDGSettlement settlement = xdgSettlementConfigRepository.queryOne(settlementCriteria);
            if (settlement == null) {
                return null;
            }

            // 2. 根据settlementId和shopId查询券核销记录
            Criteria recordCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("SettlementId").is(request.getSettlementId())
                    .and("ShopId").is(request.getShopId())
                    .and("IsDel").ne(true);
            
            List<XDGCouponSettlementRecord> records = xdgCouponSettlementRecordRepository.query(recordCriteria);
            
            if (records.isEmpty()) {
                return null;
            }
            
            // 3. 构建响应对象
            XDGSettlementDetailRes response = new XDGSettlementDetailRes();
            response.setSettlementNo(settlement.getSettlementNo());
            response.setSettlementName(settlement.getSettlementName());
            response.setStatus(settlement.getStatus());
            response.setConfirmDeadline(settlement.getConfirmDeadline());
            
            // 4. 设置商户确认状态和备注
            // 注意：状态是按 SettlementId + ShopId 维度管理的，所以所有记录的状态应该是一致的
            // 如果有记录，取第一条记录的状态和备注
            if (!records.isEmpty()) {
                XDGCouponSettlementRecord firstRecord = records.get(0);
                response.setStatus(firstRecord.getStatus());
                response.setMerchantRemark(firstRecord.getMerchantRemark());
            } else {
                // 如果没有记录，默认为待确认状态
                response.setStatus(0);
            }
            
            // 5. 转换券核销记录列表
            List<XDGCouponRecordDetailRes> recordDetailList = ModelConverterUtil.toVos(records, XDGCouponRecordDetailRes.class);
            response.setCouponRecordDetailList(recordDetailList);
            return response;
            
        } catch (Exception e) {
            logger.warn("查询结算单详情失败", e);
            throw new RuntimeException("查询结算单详情失败", e);
        }
    }

    /**
     * 确认结算单状态
     * 将符合mallID、settlementId、shopId的券核销数据，变更状态，时间、确认人、备注等信息
     *
     * @param request 确认状态请求参数
     * @return 操作是否成功
     */
    public Boolean confirmStatus(ConfirmStatusRequest request) {
        try {
            // 1. 查询符合条件的券核销记录
            Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                    .and("SettlementId").is(request.getSettlementId())
                    .and("ShopId").is(request.getShopId())
                    .and("IsDel").ne(true);
            
            List<XDGCouponSettlementRecord> records = xdgCouponSettlementRecordRepository.query(criteria);
            
            if (records.isEmpty()) {
                return false;
            }
            List<Long> idList = records.stream().map(x -> x.getId()).collect(Collectors.toList());
            // 2. 批量更新券核销记录状态
            // 执行批量更新
            xdgCouponSettlementRecordRepository.updateStatus(idList, request.getUpdatorID(), request.getUpdator(), request.getRemark());

            return true;
            
        } catch (Exception e) {
            logger.warn("确认结算单状态失败", e);
            throw new RuntimeException("确认结算单状态失败", e);
        }
    }

    //endregion

    //region 定时任务
    /**
     * 结算单截止处理定时任务
     * 每晚执行以下操作：
     * 1. 查询XDGSettlement表中ConfirmDeadline到达已截止时间且Status为1的数据，状态更新为2
     * 2. 将第一步处理的数据的mallID和ID，用来查询处理XDGCouponSettlementRecord表中对应的记录，状态更新为2
     */
    public Boolean settlementJob() {
        CompletableFuture.runAsync(() -> {
            try {
                logger.info("开始执行结算单截止处理定时任务");
                
                // 1. 处理XDGSettlement表 - 查询已截止的结算单并获取需要处理的记录
                List<XDGSettlement> expiredSettlements = getExpiredSettlements();
                logger.info("查询到已截止的结算单数量: {}", expiredSettlements.size());
                
                if (expiredSettlements.isEmpty()) {
                    logger.info("没有需要处理的已截止结算单，任务结束");
                    return;
                }
                
                // 批量更新XDGSettlement状态为2
                int settlementUpdatedCount = updateSettlementsStatus(expiredSettlements);
                logger.info("XDGSettlement表状态更新完成，更新记录数: {}", settlementUpdatedCount);
                
                // 2. 使用第一步的结果处理XDGCouponSettlementRecord表
                updateRelatedSettlementRecords(expiredSettlements);
            } catch (Exception e) {
                logger.warn("结算单截止处理定时任务执行失败", e);
            }
        });

        return true;
    }

    /**
     * 查询已过截止时间且状态为1的结算单
     * @return 已过期的结算单列表
     */
    private List<XDGSettlement> getExpiredSettlements() {
        try {
            LocalDateTime now = LocalDateTime.now();
            
            // 构建查询条件：截止时间小于等于当前时间 且 状态为1(已推送) 且 未删除
            Criteria criteria = Criteria.where("ConfirmDeadline").lte(now)
                    .and("Status").is(1)
                    .and("IsDel").ne(true);
            
            List<XDGSettlement> expiredSettlements = xdgSettlementConfigRepository.query(criteria);
            
            logger.info("查询已过期结算单，查询条件：ConfirmDeadline <= {}, Status = 1，查询结果数量: {}",
                now, expiredSettlements.size());
                
            return expiredSettlements;
            
        } catch (Exception e) {
            logger.warn("查询已过截止时间的结算单失败", e);
            return List.of();
        }
    }

    /**
     * 批量更新结算单状态为已截止(2)
     * @param settlements 需要更新的结算单列表
     * @return 成功更新的记录数
     */
    private int updateSettlementsStatus(List<XDGSettlement> settlements) {
        int updateCount = 0;
        LocalDateTime now = LocalDateTime.now();
        
        try {
            for (XDGSettlement settlement : settlements) {
                XDGSettlement dbEntity = settlement.CreateEntity();
                // 更新状态为2(已截止)
                dbEntity.setStatus(2);
                dbEntity.setUpdateTime(now);
                // 保存更新
                XDGSettlement updated = xdgSettlementConfigRepository.saveEntity(dbEntity);
                if (updated != null) {
                    updateCount++;
                    logger.debug("成功更新结算单状态，ID: {}, MallID: {}, SettlementNo: {}",
                        settlement.getId(), settlement.getMallid(), settlement.getSettlementNo());
                }
            }
            
            logger.info("批量更新结算单状态完成，成功更新: {}/{}", updateCount, settlements.size());
            
        } catch (Exception e) {
            logger.warn("批量更新结算单状态失败", e);
        }
        
        return updateCount;
    }

    /**
     * 根据已截止的结算单信息，更新对应的券核销记录状态
     * @param expiredSettlements 已截止的结算单列表
     * @return 成功更新的记录数
     */
    private void updateRelatedSettlementRecords(List<XDGSettlement> expiredSettlements) {
        try {
            for (XDGSettlement settlement : expiredSettlements) {
                Long mallId = settlement.getMallid();
                Long settlementId = settlement.getId();
                
                // 批量更新该结算单下状态为0的券核销记录为状态2
                xdgCouponSettlementRecordRepository.batchUpdateStatusByMallIdAndSettlementId(
                    mallId, settlementId, 2, 0L, "SYSTEM_JOB");
            }

        } catch (Exception e) {
            logger.warn("批量更新券核销记录状态失败", e);
        }
    }

    //endregion
}
