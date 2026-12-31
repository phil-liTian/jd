package com.jd.mallcoo.tuan.task.core.repository.mongo;


import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.service.contract.dto.GetTuanListRequest;
import com.jd.mallcoo.tuan.task.core.repository.mongo.base.TuanBaseRepository;
import org.springframework.data.domain.Sort;
import org.springframework.data.domain.Sort.Direction;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.ObjectUtils;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.regex.Pattern;

@Repository
public class TuanRepository extends TuanBaseRepository<TuanOffer, Long> {

    public List<TuanOffer> getTuanListByIds(List<Long> tuanIds) {
        Criteria criteria = Criteria.where(ID).in(tuanIds);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, ID));
        return getList(query);
    }

    public void increSaled(Long id, Integer saled) {
        if (id < 0 || saled <= 0) {
            return;
        }
        Criteria criteria = Criteria.where(ID).is(id);
        Update update = new Update().inc("Saled", saled);
        updateOne(Query.query(criteria), update);
    }

    public TuanOffer getTuan(long mallId, Long id) {
        Criteria criteria = Criteria.where(MallId).is(mallId)
                .and(ID).is(id);
        Query query = new Query(criteria);
        return get(query);
    }

    public void increStock(long id, int stock) {
        if (id < 0 || stock <= 0) {
            return;
        }
        Criteria criteria = Criteria.where(ID).is(id);
        Query query = new Query(criteria);
        Update update = new Update().inc("Stock", stock);
        updateOne(query, update);
    }

    public List<TuanOffer> getTuanListByModel(GetTuanListRequest request, int pageIndex, int limit) {
        Criteria criteria = Criteria.where(MallId).is(request.getMallId());
        criteria.and(Status).ne(BizStatusEnum.DELETED.getCode());

        if (!ObjectUtils.isEmpty(request.getBeginTime())) {
            LocalDateTime beginTime = LocalDateTime.parse(request.getBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("BeginTime").gte(beginTime);
        }
        if (!ObjectUtils.isEmpty(request.getEndTime())) {
            LocalDateTime endTime = LocalDateTime.parse(request.getEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("EndTime").lte(endTime);
        }
        if (!ObjectUtils.isEmpty(request.getShowBeginTime())) {
            LocalDateTime showBeginTime = LocalDateTime.parse(request.getShowBeginTime() + " 00:00:00", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("ShowBeginTime").gte(showBeginTime);
        }
        if (!ObjectUtils.isEmpty(request.getShowEndTime())) {
            LocalDateTime showEndTime = LocalDateTime.parse(request.getShowEndTime() + " 23:59:59", DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss"));
            criteria.and("ShowEndTime").lte(showEndTime);
        }
        if (!ObjectUtils.isEmpty(request.getKeyword())) {
            Pattern pattern = Pattern.compile(Pattern.quote(request.getKeyword()), Pattern.CASE_INSENSITIVE);
            criteria.and("Name").regex(pattern);
        }
        if (request.getId() != null && request.getId() > 0) {
            criteria.and(ID).is(request.getId());
        }
        if (request.getCategory() != null && request.getCategory() > 0) {
            criteria.and("CategoryId").is(request.getCategory());
        }
        if (request.getType() != null && request.getType() > 0) {
            criteria.and("Type").is(request.getType());
        }
        if (request.getEnableShareProfit() != null) {
            if (request.getEnableShareProfit()) {
                criteria.and("EnableShareProfit").is(request.getEnableShareProfit());
            } else {
                Criteria enableShareProfitCriteria = new Criteria().orOperator(
                        Criteria.where("EnableShareProfit").exists(false),
                        Criteria.where("EnableShareProfit").is(null),
                        Criteria.where("EnableShareProfit").is(request.getEnableShareProfit())
                );
                criteria.andOperator(enableShareProfitCriteria);
            }
        }
        Query query = new Query(criteria);
        query.with(Sort.by(Direction.ASC, ID));
        query.skip((long) (pageIndex - 1) * limit).limit(limit);

        return getList(query);
    }

    /**
     * 查询商场下包含了券规则的团购集合
     */
    public List<TuanOffer> getListByCouponRuleId(Long mallId, Long ruleId) {
        Criteria criteria = Criteria.where("MallId").is(mallId)
                .and("IsUseScope").is(true)
                .and("IsOpenScope").is(true)
                .and("CouponRuleIdList").in(ruleId)
                .orOperator(
                        Criteria.where("Status").is(BizStatusEnum.FROZEN.getCode()),
                        Criteria.where("Status").is(BizStatusEnum.NORMAL.getCode())
                );
        Query query = new Query(criteria);
        return getList(query);
    }

    /**
     * 同步修改团购券适用方数据数据
     */
    public void modifyTuanCoupon(TuanOffer tuanOffer) {
        Criteria criteria = Criteria.where(ID).is(tuanOffer.getId());
        Query query = new Query(criteria);
        Update update = new Update()
                .set("CouponRuleIdList", tuanOffer.getCouponRuleIdList())
                .set("ScopeType", tuanOffer.getScopeType())
                .set("TuanCoupons", tuanOffer.getTuanCoupons())
                .set("ShopIDList", tuanOffer.getShopIdList());
        updateOne(query, update);
    }
}
