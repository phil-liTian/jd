package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import com.jd.mallcoo.tuan.service.contract.dto.ShareProfitListQueryModel;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.domain.Sort.Direction;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;

@Repository
public class TuanShareDetailRepository extends TuanBaseRepository<TuanShareDetail, String> {

    @Autowired
    private MongoTemplate mongoTemplate;

    @Autowired
    private MongoTemplate mongoTemplatePrimary;
    /**
     * 根据订单号获取分账明细列表
     * @param mallId 商场ID
     * @param tuanOrderId 团购订单ID
     * @param isNeedPrimary 是否读取主库
     * @return 分账明细列表
     */
    public List<TuanShareDetail> getListByTuanOrderId(long mallId, String tuanOrderId, boolean isNeedPrimary) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanOrderId").is(tuanOrderId);
        Query query = new Query(criteria);

        if (!isNeedPrimary) {
            return mongoTemplate.find(query, TuanShareDetail.class);
        }
        return mongoTemplatePrimary.find(query, TuanShareDetail.class);
    }

    public List<TuanShareDetail> getOrderDetailsByQueryModel(ShareProfitListQueryModel model, int pageIndex, int limit) {
        Criteria criteria = Criteria.where("MallId").is(model.getMallId());

        if (!StringUtils.isEmpty(model.getBeginOrderTime())) {
            LocalDateTime beginOrderTime = LocalDateTime.parse(model.getBeginOrderTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OrderTime").gte(beginOrderTime);
        }
        if (!StringUtils.isEmpty(model.getEndOrderTime())) {
            LocalDateTime endOrderTime = LocalDateTime.parse(model.getEndOrderTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OrderTime").lte(endOrderTime);
        }
        if (!StringUtils.isEmpty(model.getBeginPayTime())) {
            LocalDateTime beginPayTime = LocalDateTime.parse(model.getBeginPayTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("PayTime").gte(beginPayTime);
        }
        if (!StringUtils.isEmpty(model.getEndPayTime())) {
            LocalDateTime endPayTime = LocalDateTime.parse(model.getEndPayTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("PayTime").lte(endPayTime);
        }
        if (!StringUtils.isEmpty(model.getBeginShareSuccessTime())) {
            LocalDateTime beginShareSuccessTime = LocalDateTime.parse(model.getBeginShareSuccessTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("ShareSuccessTime").gte(beginShareSuccessTime);
        }
        if (!StringUtils.isEmpty(model.getEndShareSuccessTime())) {
            LocalDateTime endShareSuccessTime = LocalDateTime.parse(model.getEndShareSuccessTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("ShareSuccessTime").lte(endShareSuccessTime);
        }
        if (!StringUtils.isEmpty(model.getUserMobile())) {
            criteria = criteria.and("UserMobile").is(model.getUserMobile());
        }
        if (!StringUtils.isEmpty(model.getUserId())) {
            criteria = criteria.and("UserId").is(Long.parseLong(model.getUserId()));
        }
        if (!StringUtils.isEmpty(model.getTuanShareOrderId())) {
            criteria = criteria.and("TuanShareOrderId").is(model.getTuanShareOrderId());
        }
        if (!StringUtils.isEmpty(model.getTuanOrderId())) {
            criteria = criteria.and("TuanOrderId").is(model.getTuanOrderId());
        }
        if (model.getTuanId() != null && model.getTuanId() > 0) {
            criteria = criteria.and("TuanId").is(model.getTuanId());
        }
        if (model.getWithdrawStatus() != null && model.getWithdrawStatus() > 0) {
            criteria = criteria.and("WithdrawStatus").is(model.getWithdrawStatus());
        }
        if (model.getCouponStatus() != null && model.getCouponStatus() > 0) {
            criteria = criteria.and("CouponStatus").is(model.getCouponStatus());
        }
        if (model.getShareStatus() != null && model.getShareStatus() > 0) {
            criteria = criteria.and("ShareStatus").is(model.getShareStatus());
        }

        Query query = new Query(criteria);
        query.with(Sort.by(Direction.ASC, ID));
        query.skip((long) pageIndex * limit).limit(limit);

        return getList(query);
    }

    /**
     * 根据团购分账单号获取分账明细
     */
    public TuanShareDetail getByTuanShareOrderId(Long mallId, String tuanShareOrderId) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("TuanShareOrderId").is(tuanShareOrderId);
        Query query = new Query(criteria);
        return get(query);
    }
}
