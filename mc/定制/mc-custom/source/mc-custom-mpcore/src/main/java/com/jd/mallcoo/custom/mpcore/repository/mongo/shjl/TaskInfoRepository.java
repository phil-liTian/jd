package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class TaskInfoRepository extends BaseRepository<SHJLTaskInfo> {

    public Pager<QryTaskInfoRes> qryTaskInfoPage(QryTaskInfoPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getTaskId() != null) {
            criteria.and("TaskId").is(req.getTaskId());
        }
        if (StringUtils.isNotBlank(req.getTaskName())) {
            criteria.and("TaskName").regex(".*" + req.getTaskName() + ".*");
        }
        if (req.getExamineStatus() != null) {
            criteria.and("ExamineStatus").is(req.getExamineStatus());
        }
        if (req.getSettlementStatus() != null) {
            criteria.and("SettlementStatus").is(req.getSettlementStatus());
        }
        if (StringUtils.isNotBlank(req.getSettlementName())) {
            criteria.and("SettlementName").regex(".*" + req.getSettlementName() + ".*");
        }
        if (StringUtils.isNotBlank(req.getTaskImplement())) {
            criteria.and("TaskImplement").is(req.getTaskImplement());
        }
        criteria.and("DataIsShow").is(true);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryTaskInfoRes.class);
    }
}
