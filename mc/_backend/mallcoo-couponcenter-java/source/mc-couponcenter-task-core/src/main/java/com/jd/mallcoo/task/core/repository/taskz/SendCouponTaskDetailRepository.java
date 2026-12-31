package com.jd.mallcoo.task.core.repository.taskz;

import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.task.core.repository.base.CouponCenterBaseRepository;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 异步发券任务明细表 仓储
 */
@Repository
public class SendCouponTaskDetailRepository extends CouponCenterBaseRepository<SendCouponTaskDetail, String> {

    /**
     * 获取任务对应的任务明细集合
     *
     * @param sctID 任务主键ID
     * @return 任务明细集合
     */
    public List<SendCouponTaskDetail> getListByTask(String sctID) {
        Query query = new Query();
        query.addCriteria(Criteria.where("SCTID").is(sctID));
        
        return super.getList(query);
    }

    /**
     * 批量完成任务明细
     *
     * @param taskDetailList 任务明细集合
     */
    public void batchFinish(List<SendCouponTaskDetail> taskDetailList) {
        for (SendCouponTaskDetail taskDetail : taskDetailList) {
            Query query = new Query();
            query.addCriteria(Criteria.where("_id").is(taskDetail.getId()));
            
            Update update = new Update()
                    .set("CouponID", taskDetail.getCouponID())
                    .set("Code", taskDetail.getCode())
                    .set("CodeMsg", taskDetail.getCodeMsg());
            
            super.updateOne(query, update);
        }
    }

    /**
     * 获取一批需要清理的历史异步发券任务
     *
     * @param sctIDs 任务ID集合
     * @return 历史异步发券任务列表
     */
    public List<SendCouponTaskDetail> getBatchHistory(List<String> sctIDs) {
        Query query = new Query();
        query.addCriteria(Criteria.where("SCTID").in(sctIDs));
        
        return super.getList(query);
    }

    /**
     * 根据ID批量删除数据
     *
     * @param ids ID集合
     */
    public void deleteManyByIDs(List<String> ids) {
        Query query = new Query();
        query.addCriteria(Criteria.where("_id").in(ids));
        
        super.delete(query);
    }
}