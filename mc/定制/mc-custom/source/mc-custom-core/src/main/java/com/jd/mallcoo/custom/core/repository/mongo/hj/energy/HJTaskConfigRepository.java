package com.jd.mallcoo.custom.core.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskStatusEnum;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.contract.request.hjEnergy.GetTaskListRequest;
import com.jd.mallcoo.custom.contract.response.hjenergy.GetTaskListResponse;
import com.jd.mallcoo.custom.core.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJTaskConfig;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class HJTaskConfigRepository extends BaseRepository<HJTaskConfig> {

    public Pager<GetTaskListResponse> qryTaskConfigListPage(GetTaskListRequest req) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(req.getMallID()).and("TaskStatus").is(TaskStatusEnum.NORMAL.getCode());

        if (req.getTaskClassification() != null && req.getTaskClassification() > 0) {
            criteria.and("TaskClassification").is(req.getTaskClassification());
        }else{
            criteria.and("TaskClassification").ne(TaskClassificationEnum.HUIJU_OFFICE.getCode());
        }

        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, GetTaskListResponse.class, sortFunction, null);
    }
}
