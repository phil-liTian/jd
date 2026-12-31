package com.jd.mallcoo.task.core.repository.coupon;

import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.task.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.domain.Sort;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券附属规则表仓储
 */
@Repository
public class CouponAffiliateRepository extends CouponExtBaseRepository<CouponAffiliate, String> {

    /**
     * 根据传入主键ID(ObjectId)分页获取一批数据，返回所有字段
     *
     * @param pageID 上一批次的最大ObjectId字符串（为空则从最早开始）
     * @param maxID 最大ID（为空则不限制）
     * @param limit 本批次获取的数据量
     * @return 券附属规则列表
     */
    public List<CouponAffiliate> getListByPageIDFlush(String pageID, String maxID, int limit) {
        Query query = new Query();
        
        // 当pageID有值时要大于pageID
        if (pageID != null && !pageID.isEmpty()) {
            query.addCriteria(Criteria.where("_id").gt(pageID));
        }
        
        // 当maxID有值时要小于maxID
        if (maxID != null && !maxID.isEmpty()) {
            query.addCriteria(Criteria.where("_id").lt(maxID));
        }
        
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 根据CouponID集合获取对应的一批数据
     *
     * @param couponIds CouponID集合
     * @return 匹配的券附属规则列表
     */
    public List<CouponAffiliate> getListByCouponIdsFlush(List<Long> couponIds) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CouponID").in(couponIds));
        
        return super.getList(query);
    }
}