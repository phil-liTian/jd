package com.jd.mallcoo.custom.mpcore.repository.mongo.receipt;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.receipt.ReceiptListPageRequest;
import com.jd.mallcoo.custom.mp.contract.response.receipt.ReceiptListResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.receipt.ConsumptionReceipt;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 消费小票Repository
 */
@Repository
public class ConsumptionReceiptRepository extends BaseRepository<ConsumptionReceipt> {


    public Pager<ReceiptListResponse> getReceiptList(ReceiptListPageRequest request) {

        Criteria criteria = getCriteria(request);

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        return getPage(request.getPageIndex(),request.getPageSize(), criteria, ReceiptListResponse.class, sortFunction, null);
    }

    public BigDecimal getReceiptAmount(ReceiptListPageRequest request) {

        Criteria criteria = getCriteria(request);
        long totalCount = count(criteria);
        if(totalCount > 1000){
            return null;
        }
        List<ConsumptionReceipt> receiptList = query(criteria);
        
        if (receiptList == null || receiptList.isEmpty()) {
            return BigDecimal.ZERO;
        }
        
        long totalAmountLong = receiptList.stream()
                .filter(receipt -> receipt.getConsumptionAmountLong() != null)
                .mapToLong(ConsumptionReceipt::getConsumptionAmountLong)
                .sum();
        
        // 将分转换为元（除以100）
        return new BigDecimal(totalAmountLong).divide(new BigDecimal(100), 2, BigDecimal.ROUND_HALF_UP);
    }

    public Criteria getCriteria(ReceiptListPageRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        // 会员卡号查询
        if (StringUtils.isNotBlank(request.getCardNo())) {
            criteria.and("cardNo").is(request.getCardNo());
        }
        // 手机号查询
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        // 活动名称模糊查询
        if (StringUtils.isNotBlank(request.getReceiptActivityName())) {
            criteria.and("receiptActivityName").regex(request.getReceiptActivityName(), "i");
        }

        //礼宾台
        if(request.getConciergeId() != null && request.getConciergeId() > 0) {
            criteria.and("conciergeId").is(request.getConciergeId());
        }
        //小票活动
        if(request.getClassifyId() != null && request.getClassifyId() > 0) {
            criteria.and("classifyId").is(request.getClassifyId());
        }

        // 消费时间范围查询
        if (request.getConsumptionStartTime() != null && request.getConsumptionEndTime() != null) {
            criteria.and("consumptionTime").gte(request.getConsumptionStartTime()).lte(request.getConsumptionEndTime());
        } else if (request.getConsumptionStartTime() != null) {
            criteria.and("consumptionTime").gte(request.getConsumptionStartTime());
        } else if (request.getConsumptionEndTime() != null) {
            criteria.and("consumptionTime").lte(request.getConsumptionEndTime());
        }
        // 录入时间范围查询
        if (request.getCreateStartTime() != null && request.getCreateEndTime() != null) {
            criteria.and(DBConsts.CREATE_TIME).gte(request.getCreateStartTime()).lte(request.getCreateEndTime());
        } else if (request.getCreateStartTime() != null) {
            criteria.and(DBConsts.CREATE_TIME).gte(request.getCreateStartTime());
        } else if (request.getCreateEndTime() != null) {
            criteria.and(DBConsts.CREATE_TIME).lte(request.getCreateEndTime());
        }

        if (request.getConsumptionAmountMin() != null && request.getConsumptionAmountMax() != null) {
            criteria.and("consumptionAmountLong").gte(request.getConsumptionAmountMin() * 100).lte(request.getConsumptionAmountMax() * 100);
        } else if (request.getConsumptionAmountMin() != null) {
            criteria.and("consumptionAmountLong").gte(request.getConsumptionAmountMin() * 100);
        } else if (request.getConsumptionAmountMax() != null) {
            criteria.and("consumptionAmountLong").lte(request.getConsumptionAmountMax() * 100);
        }

        // 消费店铺查询
        if (StringUtils.isNotBlank(request.getConsumptionStoreName())) {
            criteria.and("consumptionStoreName").regex(request.getConsumptionStoreName(), "i");
        }
        // 是否积分查询
        if (request.getIsBonus() != null) {
            criteria.and("isBonus").is(request.getIsBonus());
        }
        // 是否定金单查询
        if (request.getIsDepositForm() != null) {
            criteria.and("isDepositForm").is(request.getIsDepositForm());
        }
        // 自领/代领类型查询
        if (request.getReceiveType() != null && request.getReceiveType() > 0) {
            criteria.and("receiveType").is(request.getReceiveType());
        }
        // 营销状态查询
        if (request.getStatus() != null && request.getStatus() >= 0) {
            if(request.getStatus() == 2){
                //todo 2025-12-10 营销失败查询 修改为 2,3 状态
                criteria.and("status").in(2,3);
            }else {
                criteria.and("status").is(request.getStatus());
            }
        }
        return criteria;
    }


    /**
     * 根据小票基本信息查询所有相关记录（用于一次性校验重复性）
     * 基于：消费时间+消费金额+店铺ID 查询所有相关小票；若流水号非空则同时匹配流水号
     *
     * @deprecated 判重逻辑已升级为 findReceiptsByThreeFields，由 ReceiptDuplicationValidator 统一处理 TSN 组合规则
     */
    @Deprecated
    public List<ConsumptionReceipt> findAllReceiptsByBasicFields(
            Long mallID, LocalDateTime consumptionTime,
            BigDecimal consumptionAmount, Long consumptionStoreId,
            String transactionSerialNumber) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("consumptionTime").is(consumptionTime)
                .and("consumptionAmount").is(consumptionAmount)
                .and("consumptionStoreId").is(consumptionStoreId);
        if (transactionSerialNumber != null && !transactionSerialNumber.isEmpty()) {
            criteria.and("transactionSerialNumber").is(transactionSerialNumber);
        }
        return query(criteria, true);
    }

    /**
     * 仅按三要素（消费时间+消费金额+店铺ID）查询候选小票，不过滤 transactionSerialNumber。
     * 配合 ReceiptDuplicationValidator 使用，由 Service 层决策 TSN 组合场景下的判重结果。
     */
    public List<ConsumptionReceipt> findReceiptsByThreeFields(
            Long mallID, LocalDateTime consumptionTime,
            BigDecimal consumptionAmount, Long consumptionStoreId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("consumptionTime").is(consumptionTime)
                .and("consumptionAmount").is(consumptionAmount)
                .and("consumptionStoreId").is(consumptionStoreId);
        return query(criteria, true);
    }

    /**
     * 按三要素查询已积分的小票候选集，配合 ReceiptDuplicationValidator.isSameReceipt 使用，
     * 确保积分防重与小票判重的 TSN 组合规则保持一致。
     */
    public List<ConsumptionReceipt> findBonusReceiptCandidates(Long mallID, LocalDateTime consumptionTime,
                                                               BigDecimal consumptionAmount, Long consumptionStoreId) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallID)
                .and("consumptionTime").is(consumptionTime)
                .and("consumptionAmount").is(consumptionAmount)
                .and("consumptionStoreId").is(consumptionStoreId)
                .and("bonusStatus").is(1);
        return query(criteria, true);
    }

    /**
     * 根据ID列表和商场ID批量查询消费小票
     */
    public List<ConsumptionReceipt> findByIdsAndMallId(List<Long> ids, Long mallID) {
        Criteria criteria = Criteria.where(DBConsts.ID).in(ids)
                .and(DBConsts.MAll_ID).is(mallID);
        return query(criteria, true);
    }

    /**
     * 统计指定活动和录入ID下的小票数量
     */
    public long countByReceiptActivityIdAndEnterId(Long receiptActivityId, String enterId, Long mallID, Long receiptId) {
        Criteria criteria = Criteria.where("receiptActivityId").is(receiptActivityId)
                .and("enterId").is(enterId)
                .and(DBConsts.MAll_ID).is(mallID);
        if(receiptId != null && receiptId > 0){
            criteria.and(DBConsts.ID).ne(receiptId);
        }
        return count(criteria);
    }

    /**
     * 根据小票活动ID和录入ID批量查询消费小票
     */
    public List<ConsumptionReceipt> findByActivityIdAndEnterId(Long mallID, Long receiptActivityId, String enterId) {
        Criteria criteria = Criteria.where("receiptActivityId").is(receiptActivityId)
                .and("enterId").is(enterId)
                .and(DBConsts.MAll_ID).is(mallID);
        return query(criteria, true);
    }

    /**
     * 根据交易id查询消费小票
     */
    public List<ConsumptionReceipt> findByDataHash(String transactionSerialNumber,String enterId) {
//        Criteria criteria = Criteria.where("dataHash").is(transactionSerialNumber).and("enterId").is(enterId);
        Criteria criteria = Criteria.where("enterId").is(enterId);
        return query(criteria, true);
    }

    /**
     * 查找指定活动和批次的主小票
     */
    public ConsumptionReceipt findMasterReceiptByActivity(Long receiptActivityId, String enterId, Long mallID) {
        Criteria criteria = Criteria.where("receiptActivityId").is(receiptActivityId)
                .and("enterId").is(enterId)
                .and(DBConsts.MAll_ID).is(mallID)
                .and("hasMasterReceipt").is(true);
        return queryOne(criteria, true);
    }

}