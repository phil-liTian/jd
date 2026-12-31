package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYApplicationFormInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYApplicationFormInfoRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYApplicationFormInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：申请单数据层
 */
@Repository
public class WYApplicationFormInfoRepository extends BaseRepository<WYApplicationFormInfo>{

    /**
     * 申请单分页查询
     */
    public Pager<QryWYApplicationFormInfoRes> qryApplicationFormInfoPage(QryWYApplicationFormInfoPageReq req) {
        Criteria criteria = Criteria.where("IsDel").is(false);
        if (req.getMallID() != null) {
            criteria.and("MallID").is(req.getMallID());
        }
        if (!CollectionUtils.isEmpty(req.getMallIds())) {
            criteria.and("MallID").in(req.getMallIds());
        }
        if (StringUtils.isNotBlank(req.getFormId())) {
            criteria.and("FormId").is(req.getFormId());
        }
        if (req.getFormType() != null) {
            criteria.and("FormType").is(req.getFormType());
        }
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (req.getExamineStatus() != null) {
            criteria.and("ExamineStatus").is(req.getExamineStatus());
        }
        if (StringUtils.isNotBlank(req.getExaminePerson())) {
            criteria.and("ExaminePerson").is(req.getExaminePerson());
        }
        if (StringUtils.isNotBlank(req.getUserGroup())) {
            criteria.and("UserGroup").is(req.getUserGroup());
        }
        if (StringUtils.isNotBlank(req.getMonthlyRule())) {
            criteria.and("MonthlyRule").is(req.getMonthlyRule());
        }
        if (req.getFormStatus() != null) {
            criteria.and("FormStatus").is(req.getFormStatus());
        }
        if (req.getFormStatus() == null) {
            criteria.and("FormStatus").ne(-1);
        }
        if (req.getPushStatus() != null) {
            criteria.and("PushStatus").is(req.getPushStatus());
        }
        if (StringUtils.isNotBlank(req.getCarNum())) {
            criteria.and("CarOwnerInfo.CarNum").regex(".*" + req.getCarNum() + ".*");
        }
        List<Criteria> criteriaList = new ArrayList<>();
        Criteria formOrderTime = null;
        if (StringUtils.isNotBlank(req.getFormOrderTimeStart()) && StringUtils.isNotBlank(req.getFormOrderTimeEnd())) {
            formOrderTime = Criteria.where("FormOrderTime").gte(DateTimeUtil.parse(req.getFormOrderTimeStart()))
                    .lt(DateTimeUtil.parse(req.getFormOrderTimeEnd()));
        }
        if (formOrderTime != null) {
            criteriaList.add(formOrderTime);
        }
        Criteria examineTime = null;
        if (StringUtils.isNotBlank(req.getExamineTimeStart())) {
            examineTime = Criteria.where("ExamineTime").gte(DateTimeUtil.parse(req.getExamineTimeStart()))
                    .lt(DateTimeUtil.parse(req.getExamineTimeEnd()));
        }
        if (examineTime != null) {
            criteriaList.add(examineTime);
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            Criteria[] criteriaArr = new Criteria[criteriaList.size()];
            criteriaList.toArray(criteriaArr);
            criteria.andOperator(criteriaArr);
        }
        return getPageInfoSortByStatus(req.getPageIndex(), req.getPageSize(), criteria, QryWYApplicationFormInfoRes.class);
    }
}
