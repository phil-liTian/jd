package com.jd.mallcoo.invitelease.api.core.repository.mongo.lease;

import com.jd.mallcoo.invitelease.api.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseDateLimitType;
import com.jd.mallcoo.invitelease.common.enums.lease.LeaseOrderStatus;
import com.jd.mallcoo.invitelease.common.utils.TimeSpanUtil;
import com.jd.mallcoo.invitelease.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseItemInfo;
import com.jd.mallcoo.invitelease.pojo.mongo.lease.LeaseOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 物品租借订单仓储
 */
@Repository
public class LeaseOrderRepository extends BaseRepository<LeaseOrder, Long> {

    /**
     * 根据订单号修改状态
     * 对应 C# 代码：ChangeStatusByOrderNoAsync
     *
     * @param entity 订单实体
     */
    public void ChangeStatusByOrderNoAsync(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("Status", entity.getStatus())
                .set("UpdateTime", LocalDateTime.now())
                .set("Logs", entity.getLogs());
        if(StringUtils.isNotEmpty(entity.getLossRemark())){
           update.set("LossRemark", entity.getLossRemark());
        }

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 根据订单号修改使用费状态
     * 对应 C# 代码：ChangeUFStatusByOrderNoAsync
     *
     * @param entity 订单实体
     */
    public void ChangeUFStatusByOrderNoAsync(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("UFStatus", entity.getUfStatus())
                .set("UFUseBonus", entity.getUfUseBonus())
                .set("UFPayOrderID", null)
                .set("UpdateTime", LocalDateTime.now())
                .set("Logs", entity.getLogs());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 退款 - 更新状态为退款中，修改退款单号refundOrderID
     * 对应 C# 代码：Refund
     *
     * @param entity 订单实体
     */
    public void Refund(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("Status", LeaseOrderStatus.Refunding.getValue()) // Refunding = 5
                .set("refundOrderID", entity.getRefundOrderId())
                .set("UpdateTime", LocalDateTime.now())
                .set("RemandTime", entity.getRemandTime())
                .set("RefundTime", entity.getRefundTime())
                .set("Logs", entity.getLogs());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 退款失败 - 更新状态为退款失败，修改退款单号refundOrderID
     * 对应 C# 代码：RefundFaild
     *
     * @param entity 订单实体
     */
    public void RefundFaild(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("Status", LeaseOrderStatus.RefundFailed.getValue()) // RefundFailed = 6
                .set("refundOrderID", entity.getRefundOrderId())
                .set("UpdateTime", LocalDateTime.now())
                .set("Logs", entity.getLogs());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 获取待归还订单 - 按归还截止时间
     * 对应 C# 代码：GetWaitRemandList
     *
     * @param tagTimeStart 开始时间
     * @param tagTimeEnd 结束时间
     * @return 订单列表
     */
    public List<LeaseOrder> GetWaitRemandList(LocalDateTime tagTimeStart, LocalDateTime tagTimeEnd) {
        Criteria criteria = Criteria.where("Status").is(LeaseOrderStatus.WaitRemand.getValue())
                .and("RemandLimitTime").exists(true)
                .and("RemandLimitTime").gte(tagTimeStart)
                .lt(tagTimeEnd);

        Query query = new Query(criteria);
        return getMongoTemplate().find(query, LeaseOrder.class);
    }

    /**
     * 更新单个订单
     * 对应 C# 代码：UpdateOneAsync
     *
     * @param criteria 查询条件
     * @param update 更新内容
     */
    public void UpdateOneAsync(Criteria criteria, Update update) {
        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 根据条件查询单个订单
     * 对应 C# 代码：GetAsync
     *
     * @param criteria 查询条件
     * @return 订单实体
     */
    public LeaseOrder GetAsync(Criteria criteria) {
        return queryOne(criteria);
    }

    /**
     * 查找并更新
     * 对应 C# 代码：FindOneAndUpdateAsync
     *
     * @param criteria 查询条件
     * @param update 更新内容
     * @return 更新后的订单
     */
    public LeaseOrder FindOneAndUpdateAsync(Criteria criteria, Update update) {
        return getMongoTemplate().findAndModify(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 插入订单
     * 对应 C# 代码：InsertAsync
     *
     * @param leaseOrder 订单实体
     */
    public LeaseOrder InsertAsync(LeaseOrder leaseOrder) {
        return getMongoTemplate().insert(leaseOrder);
    }

    /**
     * 归还更新订单状态
     * 对应 C# 代码：RemandUpdateOrderStatusAsync
     *
     * @param entity 订单实体
     */
    public void RemandUpdateOrderStatusAsync(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("RemandTime", LocalDateTime.now())
                .set("Status", entity.getStatus())
                .set("RemandAddress", entity.getRemandAddress())
                .set("Logs", entity.getLogs());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 借出更新订单
     * 对应 C# 代码：LeaseByOrderNoAsync
     *
     * @param entity 订单实体
     */
    public void LeaseByOrderNoAsync(LeaseOrder entity) {
        LocalDateTime now = LocalDateTime.now();
        entity.setLeaseTime(now);

        // 计算限制归还时间
        java.time.Duration leaseTimeLimitDuration = TimeSpanUtil.parse(entity.getLeaseTimeLimit());
        if (entity.getDateLimitType() == LeaseDateLimitType.FixedTimeInterval.getValue()) { // FixedTimeInterval = 1
            if (leaseTimeLimitDuration != null) {
                entity.setRemandLimitTime(entity.getLeaseTime().toLocalDate().atStartOfDay().plusSeconds(leaseTimeLimitDuration.getSeconds()));
            }
        } else if (entity.getDateLimitType() == LeaseDateLimitType.EffectiveTime.getValue()) { // EffectiveTime = 2
            if (leaseTimeLimitDuration != null) {
                entity.setRemandLimitTime(entity.getLeaseTime().plusSeconds(leaseTimeLimitDuration.getSeconds()));
            }
        }

        entity.setUpdateTime(now);

        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("LeaseTime", entity.getLeaseTime())
                .set("Status", entity.getStatus())
                .set("UpdateTime", entity.getUpdateTime())
                .set("Logs", entity.getLogs())
                .set("RemandLimitTime", entity.getRemandLimitTime());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 归还更新订单
     * 对应 C# 代码：RemandByOrderNoAsync
     *
     * @param entity 订单实体
     */
    public void RemandByOrderNoAsync(LeaseOrder entity) {
        LocalDateTime now = LocalDateTime.now();
        entity.setRemandTime(now);
        entity.setUpdateTime(now);

        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo());

        Update update = new Update()
                .set("RemandTime", entity.getRemandTime())
                .set("refundOrderID", entity.getRefundOrderId())
                .set("Status", entity.getStatus())
                .set("UpdateTime", entity.getUpdateTime())
                .set("Logs", entity.getLogs());

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }

    /**
     * 根据条件获取订单列表
     * 对应 C# 代码：GetListAsync
     *
     * @param criteria 查询条件
     * @return 订单列表
     */
    public List<LeaseOrder> GetListAsync(Criteria criteria) {
        Query query = new Query(criteria);
        return getMongoTemplate().find(query, LeaseOrder.class);
    }

    public List<LeaseOrder> GetListAsync(Criteria criteria, int pageIndex, int pageSize) {
        Query query = new Query(criteria);

        // 按Rank降序，然后按ID降序
        query.with(Sort.by(Sort.Direction.DESC, "UpdateTime", DBConsts.ID));

        // 分页
        if (pageIndex > 0 && pageSize > 0) {
            query.skip((long) (pageIndex - 1) * pageSize);
            query.limit(pageSize);
        }

        return getMongoTemplate().find(query, LeaseOrder.class);
    }


    /**
     * 根据地址获取未完结订单列表
     * 对应 C# 代码：GetListByAddressAsync
     *
     * @param mallId 商城ID
     * @param lid 物品ID
     * @param addressId 地址ID
     * @return 订单列表
     */
    public List<LeaseOrder> GetListByAddressAsync(Long mallId, Long lid, String addressId) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("LID").is(lid);
        
        if (addressId != null && !addressId.isEmpty()) {
            criteria = criteria.and("ReceivekAddress.AddressId").is(addressId);
        }
        
        // Status > Close && Status < WaitUFPay && Status != Loss
        // Close = 1, WaitUFPay = 7, Loss = 8
        criteria = criteria.and("Status").gt(LeaseOrderStatus.Close.getValue())
                .and("Status").lt(LeaseOrderStatus.WaitUFPay.getValue())
                .and("Status").ne(LeaseOrderStatus.Loss.getValue());

        Query query = new Query(criteria);
        return getMongoTemplate().find(query, LeaseOrder.class);
    }

    /**
     * 更新订单
     * 对应 C# 代码：UpdateAsync
     *
     * @param entity 订单实体
     */
    public void UpdateAsync(LeaseOrder entity) {
        Criteria criteria = Criteria.where("MallID").is(entity.getMallId())
                .and("OrderNo").is(entity.getOrderNo())
                .and("UID").is(entity.getUid());

        Update update = new Update()
                .set("Status", entity.getStatus())
                .set("UpdateTime", entity.getUpdateTime())
                .set("Logs", entity.getLogs());
        if(StringUtils.isNotEmpty(entity.getRefundOrderId())){
            update.set("refundOrderID", entity.getRefundOrderId());
        }

        getMongoTemplate().updateFirst(new Query(criteria), update, LeaseOrder.class);
    }
}
