package com.jd.mallcoo.task.core.repository.rule;


import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.task.core.repository.base.CouponBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 投放表 - 仓储
 */
@Repository
public class PutInCouponManageRepository extends CouponBaseRepository<PutInCouponManage, Long> {

    /**
     * 根据传入ID获取一批投放数据
     *
     * @param maxID 最大ID
     * @param limit 每批次获取的数据量
     * @return 投放数据列表
     */
    public List<PutInCouponManage> getListByMaxID(long maxID, int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").gt(maxID));
        
        query.fields().include("_id")
                .include("MallID")
                .include("MallName");
        
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 根据传入ID更新投放数据商场信息【补全商场信息任务专用】
     *
     * @param id 投放主键ID
     * @param mallName 商场名
     */
    public void updateMallInfo(long id, String mallName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        Update update = new Update()
                .set("MallName", mallName);
        
        super.updateOne(query, update);
    }

    /**
     * 获取指定券模板所有正常的投放PICID集合
     *
     * @param ruleID 券模板ID
     * @return 投放PICID集合
     */
    public List<PutInCouponManage> getPicListByRule(long ruleID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("CouponCenterRuleID").is(ruleID)
                .and("State").ne(State.Deleted.getCode()));
        
        query.fields().include("_id").include("PICID");
        
        return super.getList(query);
    }
}