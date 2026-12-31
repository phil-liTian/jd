package com.jd.mallcoo.task.core.repository.coupon;

import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.task.core.repository.base.CouponExtBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 券生命周期 - 仓储
 */
@Repository
public class CouponLifeCycleRepository extends CouponExtBaseRepository<CouponLifeCycle, String> {

    /**
     * 根据传入ID获取一批生命周期数据【补全商场信息任务专用】
     *
     * @param maxID 最大ID
     * @param limit 每批次获取的数据量
     * @return 生命周期数据列表
     */
    public List<CouponLifeCycle> getListByMaxID(String maxID, int limit) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").gt(maxID));
        
        query.fields().include("_id")
                .include("OperatMallID")
                .include("OperatMallName");
        
        query.with(Sort.by(Sort.Direction.ASC, "_id"));
        query.limit(limit);
        
        return super.getList(query);
    }

    /**
     * 根据传入ID更新投放数据商场信息【补全商场信息任务专用】
     *
     * @param id 主键ID
     * @param mallName 商场名
     */
    public void updateMallInfo(String id, String mallName) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").is(id));
        
        Update update = new Update()
                .set("OperatMallName", mallName);
        
        super.updateOne(query, update);
    }
}