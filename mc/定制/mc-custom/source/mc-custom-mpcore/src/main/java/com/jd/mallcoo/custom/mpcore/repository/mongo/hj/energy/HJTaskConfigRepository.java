package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetTaskListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.TaskConfigResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTaskConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class HJTaskConfigRepository extends BaseRepository<HJTaskConfig> {


    public Pager<TaskConfigResponse> qryTaskConfigListPage(GetTaskListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getTaskClassification() != null && req.getTaskClassification() > 0) {
            criteria.and("TaskClassification").is(req.getTaskClassification());
        }

        if (req.getTaskForm() != null && req.getTaskForm() > 0) {
            criteria.and("taskForm").is(req.getTaskForm());
        }

        if (req.getTaskType() != null && req.getTaskType() > 0) {
            criteria.and("TaskType").is(req.getTaskType());
        }

        if (req.getStatus() != null && req.getStatus() > 0) {
            if(req.getStatus() == 1){
                criteria.and("TaskStatus").is(1);
            }else{
                criteria.and("TaskStatus").is(2);
            }
        }else{
            criteria.and("TaskStatus").ne(3);
        }
        if (StringUtils.isNotEmpty(req.getTaskNo())) {
            Criteria title = Criteria.where("TaskName").regex(".*" + req.getTaskNo() + ".*");
            Criteria taskNo = Criteria.where("TaskNo").is(req.getTaskNo());
            criteria.orOperator(title, taskNo);
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, TaskConfigResponse.class, sortFunction, null);
    }


}
