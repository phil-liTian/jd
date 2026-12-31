package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskStatisticsPageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskStatisticsRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoToPeople;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskStatistics;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class TaskStatisticsRepository extends BaseRepository<SHJLTaskStatistics> {

    public Pager<QryTaskStatisticsRes> qryTaskStatisticsPage(QryTaskStatisticsPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (StringUtils.isNotBlank(req.getClerkName())) {
            criteria.and("ClerkName").regex(".*" + req.getClerkName() + ".*");
        }
        if (StringUtils.isNotBlank(req.getTaskName())) {
            criteria.and("TaskName").regex(".*" + req.getTaskName() + ".*");
        }
        if (req.getTaskId() != null) {
            criteria.and("TaskId").is(req.getTaskId());
        }
        if (req.getTaskStatus() != null) {
            criteria.and("TaskStatus").is(req.getTaskStatus());
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryTaskStatisticsRes.class);
    }

    public Boolean updateByTaskIds(List<Long> taskIds, SHJLTaskStatistics shjlTaskStatistics) {
        if (CollectionUtils.isEmpty(taskIds)) {
            throw new BizException(-1, "查询信息不能为空");
        }
        if (shjlTaskStatistics == null) {
            throw new BizException(-1, "更新信息不能为空");
        }
        Query query = new Query();
        Criteria criteria = Criteria.where("TaskId").in(taskIds);
        query.addCriteria(criteria);
        Update update = new Update();
        if (shjlTaskStatistics.getTaskStatus() != null) {
            update.set("TaskStatus", shjlTaskStatistics.getTaskStatus());
        }
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        mongoTemplate.updateMulti(query, update, SHJLTaskStatistics.class);
        return true;
    }
}
