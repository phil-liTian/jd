package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoDetailPageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoDetailRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoDetail;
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
public class TaskInfoDetailRepository extends BaseRepository<SHJLTaskInfoDetail> {

    public Pager<QryTaskInfoDetailRes> qryTaskInfoDetailPage(QryTaskInfoDetailPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getTaskId() != null) {
            criteria.and("TaskId").is(req.getTaskId());
        }
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (StringUtils.isNotBlank(req.getTaskImplement())) {
            criteria.and("TaskImplement").is(req.getTaskImplement());
        }
        if (req.getExamineStatus() != null) {
            criteria.and("ExamineStatus").is(req.getExamineStatus());
        }
        if (!CollectionUtils.isEmpty(req.getUserIds())) {
            criteria.and("UserId").in(req.getUserIds());
        }
        criteria.and("dataIsImport").is(Boolean.TRUE);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryTaskInfoDetailRes.class);
    }

    public Boolean updateList(List<Long> ids, SHJLTaskInfoDetail shjlTaskInfoDetail) {
        if (CollectionUtils.isEmpty(ids)) {
            throw new BizException(-1, "批量更新查询信息不能为空");
        }
        if (shjlTaskInfoDetail == null) {
            throw new BizException(-1, "批量更新信息不能为空");
        }
        Query query = new Query();
        Criteria criteria = Criteria.where("id").in(ids);
        query.addCriteria(criteria);
        Update update = new Update();
        if (shjlTaskInfoDetail.getExamineStatus() != null) {
            update.set("ExamineStatus", shjlTaskInfoDetail.getExamineStatus());
        }
        if (shjlTaskInfoDetail.getExamineResult() != null) {
            update.set("ExamineResult", shjlTaskInfoDetail.getExamineResult());
        }
        if (StringUtils.isNotBlank(shjlTaskInfoDetail.getExamineReason())) {
            update.set("ExamineReason", shjlTaskInfoDetail.getExamineReason());
        }
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        mongoTemplate.updateMulti(query, update, SHJLTaskInfoDetail.class);
        return true;
    }
}
