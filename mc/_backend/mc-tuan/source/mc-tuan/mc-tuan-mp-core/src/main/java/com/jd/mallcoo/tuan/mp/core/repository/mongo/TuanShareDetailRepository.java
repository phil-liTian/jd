package com.jd.mallcoo.tuan.mp.core.repository.mongo;


import com.jd.mallcoo.tuan.common.Pager;
import com.jd.mallcoo.tuan.mp.contract.request.ShareProfitListRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mongo.base.TuanBaseRepository;
import com.jd.mallcoo.tuan.pojo.mongo.TuanShareDetail;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.Collections;
import java.util.List;

@Repository
public class TuanShareDetailRepository extends TuanBaseRepository<TuanShareDetail, String> {

    public Pager<TuanShareDetail> getShareList(ShareProfitListRequest request) {
        Criteria criteria = Criteria.where("MallId").is(request.getMallID());

        if (StringUtils.isNotEmpty(request.getBeginOrderTime()) && StringUtils.isNotEmpty(request.getEndOrderTime())) {
            LocalDateTime beginOrderDateTime = LocalDateTime.parse(request.getBeginOrderTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            LocalDateTime endOrderDateTime = LocalDateTime.parse(request.getEndOrderTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OrderTime").gte(beginOrderDateTime).lte(endOrderDateTime);
        }
        else if (StringUtils.isNotEmpty(request.getBeginOrderTime()) && !StringUtils.isNotEmpty(request.getEndOrderTime())) {
            LocalDateTime beginOrderDateTime = LocalDateTime.parse(request.getBeginOrderTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OrderTime").gte(beginOrderDateTime);
        }
        else if (!StringUtils.isNotEmpty(request.getBeginOrderTime()) && StringUtils.isNotEmpty(request.getEndOrderTime())) {
            LocalDateTime endOrderDateTime = LocalDateTime.parse(request.getEndOrderTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("OrderTime").lte(endOrderDateTime);
        }

        if (StringUtils.isNotEmpty(request.getBeginPayTime()) && StringUtils.isNotEmpty(request.getEndPayTime())) {
            LocalDateTime beginPayDateTime = LocalDateTime.parse(request.getBeginPayTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            LocalDateTime endPayDateTime = LocalDateTime.parse(request.getEndPayTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("PayTime").gte(beginPayDateTime).lte(endPayDateTime);
        }else if (StringUtils.isNotEmpty(request.getBeginPayTime()) && !StringUtils.isNotEmpty(request.getEndPayTime())) {
            LocalDateTime beginPayDateTime = LocalDateTime.parse(request.getBeginPayTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("PayTime").gte(beginPayDateTime);
        }else if (!StringUtils.isNotEmpty(request.getBeginPayTime()) && StringUtils.isNotEmpty(request.getEndPayTime())) {
            LocalDateTime endPayDateTime = LocalDateTime.parse(request.getEndPayTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("PayTime").lte(endPayDateTime);
        }

        if (StringUtils.isNotEmpty(request.getBeginShareSuccessTime()) && StringUtils.isNotEmpty(request.getEndShareSuccessTime())) {
            LocalDateTime beginShareSuccessDateTime = LocalDateTime.parse(request.getBeginShareSuccessTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            LocalDateTime endShareSuccessDateTime = LocalDateTime.parse(request.getEndShareSuccessTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("ShareSuccessTime").gte(beginShareSuccessDateTime).lte(endShareSuccessDateTime);
        }else if (StringUtils.isNotEmpty(request.getBeginShareSuccessTime()) && !StringUtils.isNotEmpty(request.getEndShareSuccessTime())) {
            LocalDateTime beginShareSuccessDateTime = LocalDateTime.parse(request.getBeginShareSuccessTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("ShareSuccessTime").gte(beginShareSuccessDateTime);
        }else if (!StringUtils.isNotEmpty(request.getBeginShareSuccessTime()) && StringUtils.isNotEmpty(request.getEndShareSuccessTime())) {
            LocalDateTime endShareSuccessDateTime = LocalDateTime.parse(request.getEndShareSuccessTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria = criteria.and("ShareSuccessTime").lte(endShareSuccessDateTime);
        }

        if (StringUtils.isNotEmpty(request.getUserMobile())) {
            criteria = criteria.and("UserMobile").is(request.getUserMobile());
        }

        if (StringUtils.isNotEmpty(request.getUserId())) {
            criteria = criteria.and("UserId").is(Long.parseLong(request.getUserId()));
        }

        if (StringUtils.isNotEmpty(request.getTuanShareOrderId())) {
            criteria = criteria.and("TuanShareOrderId").is(request.getTuanShareOrderId());
        }

        if (StringUtils.isNotEmpty(request.getTuanOrderId())) {
            criteria = criteria.and("TuanOrderId").is(request.getTuanOrderId());
        }

        if (StringUtils.isNotEmpty(request.getTuanId())) {
            criteria = criteria.and("TuanId").is(Long.parseLong(request.getTuanId()));
        }

        if (request.getWithdrawStatus() != null && request.getWithdrawStatus() > 0) {
            criteria = criteria.and("WithdrawStatus").is(request.getWithdrawStatus());
        }

        if (request.getWithdrawStatus() != null && request.getWithdrawStatus() > 0) {
            criteria = criteria.and("CouponStatus").is(request.getCouponStatus());
        }

        if (request.getShareStatus() != null && request.getShareStatus() > 0) {
            criteria = criteria.and("ShareStatus").is(request.getShareStatus());
        }

        Query query = new Query(criteria);
        long count = count(query);
        if (count <= 0) {
            return new Pager<>(request.getPageIndex(), request.getPageSize(), count, Collections.emptyList());
        }

        query.with(Sort.by(Sort.Direction.DESC, ID));
        query.skip((long) (request.getPageIndex() - 1) * request.getPageSize()).limit(request.getPageSize());
        List<TuanShareDetail> list = getList(query);
        return new Pager<>(request.getPageIndex(), request.getPageSize(), count, list);
    }
}
