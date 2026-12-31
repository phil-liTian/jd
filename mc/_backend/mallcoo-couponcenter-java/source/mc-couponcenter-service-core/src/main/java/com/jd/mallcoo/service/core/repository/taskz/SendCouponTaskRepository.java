package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 异步发券任务表 仓储
 */
@Repository
public class SendCouponTaskRepository extends CouponCenterBaseRepository<SendCouponTask, String> {

    /**
     * 获取一批发券信息对应的发券结果
     *
     * @param ids
     * @return List<SendCouponTask>
     */
    public List<SendCouponTask> getByUniqueList(List<String> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        query.fields().include("_id", "SendState");

        return super.getList(query);
    }
}
