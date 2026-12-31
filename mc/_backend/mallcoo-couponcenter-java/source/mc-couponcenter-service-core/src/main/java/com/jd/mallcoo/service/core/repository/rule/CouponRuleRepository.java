package com.jd.mallcoo.service.core.repository.rule;

import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.data.domain.Sort;

import java.util.List;

/**
 * 券模板表 - 仓储
 */
@Repository
public class CouponRuleRepository extends CouponCenterBaseRepository<CouponRule, Long> {

    /**
     * 新增/编辑券模板数据（存在就修改，不存在就新增）
     *
     * @param rule 券模板实体
     * @return
     */
    public CouponRule addOrUpdate(CouponRule rule) {
        // 没有则新增，有则修改
        Query query = new Query(Criteria.where("PlatformID").is(rule.getPlatformID())
                .and("PlatformType").is(rule.getPlatformType()));
        CouponRule data = super.get(query);
        if (data == null) {
            data = rule;
            try {
                insert(data);
            } catch (Exception ex) {   // 如果报错，则表示数据已存在，触发了唯一索引，所以再获取一次
                data = super.get(query);
            }
            return data;
        }

        query.addCriteria(Criteria.where("_id").is(data.getId()));
        Update update = new Update()
                .set("Name", rule.getName())
                .set("Subtitle", rule.getSubtitle())
                .set("Type", rule.getType());
        return super.findOneAndUpdate(query, update);
    }

    /**
     * 根据券模块的模板ID集合，获取其对应的券中心模板基本信息集合
     *
     * @param mallID 商场ID
     * @return
     */
    public List<CouponRule> getListByPlatformIDs(long mallID, List<Integer> platformTypes, List<Long> platformIDs) {
        Criteria criteria = new Criteria();
        for (int i = 0; i < platformTypes.size(); i++) {
            criteria.orOperator(
                    Criteria.where("MallID").is(mallID)
                            .and("PlatformID").in(platformIDs.get(i))
                            .and("PlatformType").is(platformTypes.get(i))
            );
        }
        Query query = new Query(criteria);
        return super.getList(query);
    }

    /**
     * 支持根据券名称模糊查询券核销统计列表【获取券核销统计列表 接口专用】
     *
     * @param mallID 商场ID
     * @param name   券模板名称关键字
     * @return
     */
    public List<CouponRule> getListByLikeName(long mallID, String name) {
        Query query = new Query(Criteria.where("MallID").is(mallID));
        if (name != null && !name.isEmpty()) {
            query.addCriteria(Criteria.where("Name").regex(name));
        }
        return super.getList(query);
    }

    /**
     * 根据ID集合和商场，获取对应的券模板信息集合
     * @param ids
     * @param mallID
     * @return
     */
    public List<CouponRule> getListByIDsAndMall(List<Long> ids, long mallID) {
        Query query = new Query(Criteria.where("MallID").is(mallID).and("_id").in(ids));
        return super.getList(query);
    }

    /**
     * 根据ID集合，获取其对应的券模板信息集合
     *
     * @param ids 主键ID集合
     * @return
     */
    public List<CouponRule> getListByIDs(List<Long> ids) {
        return super.getList(new Query(Criteria.where("_id").in(ids)));
    }

    /**
     * 根据ID获取其对应的卡券模板信息
     *
     * @param id 主键ID
     * @return
     */
    public CouponRule getByID(long id) {
        return super.get(new Query(Criteria.where("_id").is(id)));
    }

    /**
     * 根据ID获取其对应的卡券模板信息
     *
     * @param mallID 商场ID
     * @param id     主键ID
     * @return
     */
    public CouponRule getByID(long mallID, long id) {
        return super.get(new Query(Criteria.where("MallID").is(mallID).and("_id").is(id)));
    }

    /**
     * 根据券模板编号获取其对应的卡券模板信息
     *
     * @param mallId 商场ID
     * @param ruleNo 券模板编号
     * @return
     */
    public CouponRule getByRuleNo(long mallId, String ruleNo) {
        return super.get(new Query(Criteria.where("MallID").is(mallId).and("RuleNo").is(ruleNo)));
    }

    /**
     * 根据券模板编号或者ID集合，获取其对应的券中心模板信息集合（ID/编号 二选一）
     *
     * @param mallID     商场ID
     * @param ruleIDList 券模板ID
     * @param ruleNoList 券模板编号集合
     * @return
     */
    public List<CouponRule> getListByIDsOrNos(long mallID, List<Long> ruleIDList, List<String> ruleNoList) {
        Criteria criteria = Criteria.where("MallID").is(mallID);
        if (ruleIDList != null && !ruleIDList.isEmpty()) {
            criteria.and("_id").in(ruleIDList);
        }
        if (ruleNoList != null && !ruleNoList.isEmpty()) {
            criteria.and("RuleNo").in(ruleNoList);
        }
        return super.getList(new Query(criteria));
    }
    /**
     * 根据券ID获取券模板基本信息（用于统计）
     *
     * @param id 券模板ID
     * @return 券模板
     */
    public CouponRule getByIDForStatistics(long id) {
        Query query = new Query(Criteria.where("_id").is(id));
        query.fields().include("_id", "Name", "Subtitle", "Type");
        return super.get(query);
    }

    /**
     * 根据商场ID和券名称模糊查询券模板列表（用于发券统计）
     *
     * @param mallID 商场ID
     * @param name   券名称关键字
     * @return 券模板列表
     */
    public List<CouponRule> getListByMallIDAndNameLike(long mallID, String name) {
        Query query = new Query(Criteria.where("MallID").is(mallID));
        if (name != null && !name.trim().isEmpty()) {
            query.addCriteria(Criteria.where("Name").regex(name));
        }
        query.fields().include("_id", "Name", "Subtitle", "Type");
        return super.getList(query);
    }

    /**
     * 根据券ID集合和商场ID获取券模板列表（用于发券统计）
     *
     * @param ids    券ID集合
     * @param mallID 商场ID
     * @return 券模板列表
     */
    public List<CouponRule> getListByIDsAndMallID(List<Long> ids, long mallID) {
        Query query = new Query(Criteria.where("_id").in(ids).and("MallID").is(mallID));
        query.fields().include("_id", "Name", "Subtitle", "Type");
        return super.getList(query);
    }
}


