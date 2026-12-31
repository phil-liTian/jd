package com.jd.mallcoo.custom.mpcore.repository.mongo.shjl;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shjl.QryTaskInfoToPeoplePageReq;
import com.jd.mallcoo.custom.mp.contract.response.shjl.QryTaskInfoToPeopleRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.shjl.SHJLTaskInfoToPeople;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public class TaskInfoToPeopleRepository extends BaseRepository<SHJLTaskInfoToPeople> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<QryTaskInfoToPeopleRes> qryTaskInfoToPeoplePage(QryTaskInfoToPeoplePageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotBlank(req.getClerkName())) {
            criteria.and("ClerkName").regex(".*" + req.getClerkName() + ".*");
        }
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (StringUtils.isNotBlank(req.getStoreName())) {
            criteria.and("StoreName").regex(".*" + req.getStoreName() + ".*");
        }
        if (req.getExamineStatus() != null) {
            criteria.and("ExamineStatus").is(req.getExamineStatus());
        }
        if (req.getTaskId() != null) {
            criteria.and("TaskId").is(req.getTaskId());
        }
        if (StringUtils.isNotBlank(req.getTaskName())) {
            criteria.and("TaskName").regex(".*" + req.getTaskName() + ".*");
        }
        if (req.getSettlementStatus() != null) {
            criteria.and("settlementStatus").is(req.getSettlementStatus());
        }
        if (StringUtils.isNotBlank(req.getSettlementName())) {
            criteria.and("SettlementName").regex(".*" + req.getSettlementName() + ".*");
        }
        if (StringUtils.isNotBlank(req.getTaskImplement())) {
            criteria.and("TaskImplement").is(req.getTaskImplement());
        }
        if (!CollectionUtils.isEmpty(req.getIds())) {
            criteria.and("_id").in(req.getIds());
        }
        criteria.and("DataIsShow").is(true);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryTaskInfoToPeopleRes.class);
    }

    public Boolean updateList(List<Long> ids, SHJLTaskInfoToPeople shjlTaskInfoToPeopleUp) {
        if (CollectionUtils.isEmpty(ids)) {
            throw new BizException(-1, "批量更新查询信息不能为空");
        }
        if (shjlTaskInfoToPeopleUp == null) {
            throw new BizException(-1, "批量更新信息不能为空");
        }
        Query query = new Query();
        Criteria criteria = Criteria.where("id").in(ids);
        query.addCriteria(criteria);
        Update update = new Update();
        if (shjlTaskInfoToPeopleUp.getSettlementStatus() != null) {
            update.set("settlementStatus", shjlTaskInfoToPeopleUp.getSettlementStatus());
        }
        if (StringUtils.isNotBlank(shjlTaskInfoToPeopleUp.getSettlementName())) {
            update.set("SettlementName", shjlTaskInfoToPeopleUp.getSettlementName());
        }
        if (shjlTaskInfoToPeopleUp.getSettlementTime() != null) {
            update.set("SettlementTime", shjlTaskInfoToPeopleUp.getSettlementTime());
        }
        if (shjlTaskInfoToPeopleUp.getExamineStatus() != null) {
            update.set("ExamineStatus", shjlTaskInfoToPeopleUp.getExamineStatus());
        }
        if (StringUtils.isNotBlank(shjlTaskInfoToPeopleUp.getExamineName())) {
            update.set("ExamineName", shjlTaskInfoToPeopleUp.getExamineName());
        }
        if (shjlTaskInfoToPeopleUp.getExamineTime() != null) {
            update.set("ExamineTime", shjlTaskInfoToPeopleUp.getExamineTime());
        }
        if (StringUtils.isNotBlank(shjlTaskInfoToPeopleUp.getExamineReason())) {
            update.set("ExamineReason", shjlTaskInfoToPeopleUp.getExamineReason());
        }
        if (shjlTaskInfoToPeopleUp.getExamineResult() != null) {
            update.set("ExamineResult", shjlTaskInfoToPeopleUp.getExamineResult());
        }
        update.set("UpdateTime", LocalDateTime.now());
        update.set("Updator", AuthContextUtil.getCurrentUser().getName());
        update.set("UpdatorID", AuthContextUtil.getCurrentUser().getId());
        mongoTemplate.updateMulti(query, update, SHJLTaskInfoToPeople.class);
        return true;
    }
}
