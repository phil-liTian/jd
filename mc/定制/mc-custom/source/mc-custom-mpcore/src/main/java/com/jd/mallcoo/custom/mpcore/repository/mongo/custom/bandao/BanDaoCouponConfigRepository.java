package com.jd.mallcoo.custom.mpcore.repository.mongo.custom.bandao;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.bandao.CouponConfigListRequest;
import com.jd.mallcoo.custom.mp.contract.response.bandao.CouponConfigResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.bandao.BanDaoCouponConfig;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;
import org.springframework.util.StringUtils;

import java.util.List;

/**
 * 半岛酒店券配置Repository
 */
@Repository
public class BanDaoCouponConfigRepository extends BaseRepository<BanDaoCouponConfig> {

    /**
     * 根据ID查询券配置
     */
    public BanDaoCouponConfig queryById(Long id) {
        Criteria criteria = Criteria.where("_id").is(id);
        return queryOne(criteria);
    }

    /**
     * 根据商场ID和券配置ID查询
     */
    public BanDaoCouponConfig queryByMallIdAndId(Long mallId, Long id) {
        Criteria criteria = Criteria.where("MallID").is(mallId)
                .and("_id").is(id);
        return queryOne(criteria);
    }

    /**
     * 分页查询券配置列表
     */
    public Pager<CouponConfigResponse> getCouponConfigList(CouponConfigListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        
        // 券名称模糊查询
        if (StringUtils.hasText(request.getCouponName())) {
            criteria.and("CouponName").regex(request.getCouponName(), "i");
        }
        
        // 分类ID查询
        if (StringUtils.hasText(request.getCategoryId())) {
            criteria.and("ItemId").is(request.getCategoryId());
        }
        
        // 区域ID查询
        if (StringUtils.hasText(request.getRegionId())) {
            criteria.and("RegionId").is(request.getRegionId());
        }
        
        // 状态查询
        if (request.getStatus() != null) {
            criteria.and("Status").is(request.getStatus());
        }
        
        return getPage(request.getPageIndex(), request.getPageSize(), criteria, CouponConfigResponse.class);
    }

    /**
     * 根据券编号查询
     */
    public BanDaoCouponConfig queryByRuleNo(long mallId, String ruleNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RuleNo").is(ruleNo);
        return queryOne(criteria);
    }
    public BanDaoCouponConfig queryByRuleNo(long mallId, long cid, String ruleNo) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(mallId).and("RuleNo").is(ruleNo).and(DBConsts.ID).ne(cid);
        return queryOne(criteria);
    }

    /**
     * 根据商场ID查询所有券配置
     */
    public List<BanDaoCouponConfig> queryByMallId(Long mallId) {
        Criteria criteria = Criteria.where("MallID").is(mallId);
        return query(criteria);
    }

    /**
     * 批量删除券配置
     */
    public void batchDeleteByIds(List<Long> ids) {
        Criteria criteria = Criteria.where("_id").in(ids);
        Query query = new Query(criteria);
        mongoTemplate.remove(query, BanDaoCouponConfig.class);
    }

    /**
     * 根据分类ID查询券配置数量
     */
    public long countByCategoryId(String categoryId) {
        Criteria criteria = Criteria.where("CategoryId").is(categoryId);
        return count(criteria);
    }

    /**
     * 根据区域ID查询券配置数量
     */
    public long countByRegionId(String regionId) {
        Criteria criteria = Criteria.where("RegionId").is(regionId);
        return count(criteria);
    }
}