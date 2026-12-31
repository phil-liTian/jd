package com.jd.mallcoo.service.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.service.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 异步发券任务明细表 仓储
 */
@Repository
public class SendCouponTaskDetailRepository extends CouponCenterBaseRepository<SendCouponTaskDetail, String> {

    /**
     * 获取一批发券信息对应的发券结果
     *
     * @param userIDs  用户ID集合
     * @param traceIDs 追踪ID集合
     * @return List<SendCouponTaskDetail>
     */
    public List<SendCouponTaskDetail> getByUniqueList(List<Long> userIDs, List<String> traceIDs) {
        Query query = new Query();
        query.addCriteria(Criteria.where("UserID").in(userIDs).and("TraceID").in(traceIDs));

        return super.getList(query);
    }
}
