package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskConfigPageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskConfigPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskConfig;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class TaskConfigRepository extends BaseRepository<SHJLTaskConfig> {

    //分页
    public Pager<QryTaskConfigPageRes> qryTaskConfigPage(QryTaskConfigPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getId() != null) {
            criteria.and("id").is(req.getId());
        }
        if (req.getTaskNameType() != null) {
            criteria.and("TaskNameType").is(req.getTaskNameType());
        }
        if (req.getTaskStatus() != null) {
            criteria.and("TaskEnableStatus").is(req.getTaskStatus());
        }
        if (StringUtils.isNotBlank(req.getTaskName())) {
            criteria.and("TaskName").regex(".*" + req.getTaskName() + ".*");
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryTaskConfigPageRes.class);
    }
}
