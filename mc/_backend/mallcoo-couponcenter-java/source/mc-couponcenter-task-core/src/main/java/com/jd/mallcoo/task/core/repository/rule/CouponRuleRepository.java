package com.jd.mallcoo.task.core.repository.rule;

import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;
import java.util.Map;
import java.util.ArrayList;

/**
 * 券模板表 - 仓储
 */
@Repository
public class CouponRuleRepository extends CouponCenterBaseRepository<CouponRule, Long> {

    /**
     * 根据券模块的模板ID集合，获取其对应的券中心模板基本信息集合
     *
     * @param platformMap 券模块的模板ID和券模块类别映射
     * @return 券中心模板基本信息集合
     */
    public List<CouponRule> getListByPlatformIDs(Map<Integer, List<Long>> platformMap) {
        Query query = new Query();

        List<Criteria> orCriteriaList = new ArrayList<>();
        for (Map.Entry<Integer, List<Long>> entry : platformMap.entrySet()) {
            Criteria platformCriteria = Criteria.where("PlatformID").in(entry.getValue())
                    .and("PlatformType").is(entry.getKey());
            orCriteriaList.add(platformCriteria);
        }

        query.addCriteria(new Criteria().orOperator(orCriteriaList));
        
        return super.getList(query);
    }
}