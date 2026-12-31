package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYCarOwnerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYCarOwnerInfoRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYCarOwnerInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;


/**
 * @Autor： ygm
 * @date： 2022/1/19
 * @description：车主车辆数据层
 */
@Repository
public class WYCarOwnerInfoRepository extends BaseRepository<WYCarOwnerInfo>{


    public Pager<QryWYCarOwnerInfoRes> qryCarOwnerInfoPage(QryWYCarOwnerInfoPageReq req) {
        Criteria criteria = Criteria.where("IsDel").is(false);
        if (req.getMallID() != null) {
            criteria.and("MallID").is(req.getMallID());
        }
        if (!CollectionUtils.isEmpty(req.getMallIds())) {
            criteria.and("MallID").in(req.getMallIds());
        }
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if (StringUtils.isNotBlank(req.getCarOwnerName())) {
            criteria.and("CarOwnerName").is(req.getCarOwnerName());
        }
        if (StringUtils.isNotBlank(req.getCarOwnerPhone())) {
            criteria.and("CarOwnerPhone").is(req.getCarOwnerPhone());
        }
        if (req.getCarOwnerType() != null) {
            criteria.and("CarOwnerType").is(req.getCarOwnerType());
        }
        if (StringUtils.isNotBlank(req.getCarNum())) {
            criteria.and("CarNum").regex(".*" + req.getCarNum() + ".*");
        }
        if (req.getBindStatus() != null) {
            criteria.and("BindStatus").is(req.getBindStatus());
        }
        if (StringUtils.isNotBlank(req.getUnBindName())) {
            criteria.and("UnBindName").is(req.getUnBindName());
        }
        List<Criteria> criteriaList = new ArrayList<>();
        Criteria bindTime = null;
        if (StringUtils.isNotBlank(req.getBindTimeStart()) && StringUtils.isNotBlank(req.getBindTimeEnd())) {
            bindTime = Criteria.where("BindTime").gte(DateTimeUtil.parse(req.getBindTimeStart()))
                    .lt(DateTimeUtil.parse(req.getBindTimeEnd()));
        }
        if (bindTime != null) {
            criteriaList.add(bindTime);
        }
        Criteria unBindTime = null;
        if (StringUtils.isNotBlank(req.getUnBindTimeStart()) && StringUtils.isNotBlank(req.getUnBindTimeEnd())) {
            unBindTime = Criteria.where("UnBindTime").gte(DateTimeUtil.parse(req.getUnBindTimeStart()))
                    .lt(DateTimeUtil.parse(req.getUnBindTimeEnd()));
        }
        if (unBindTime != null) {
            criteriaList.add(unBindTime);
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            Criteria[] criteriaArr = new Criteria[criteriaList.size()];
            criteriaList.toArray(criteriaArr);
            criteria.andOperator(criteriaArr);
        }
        return getPageInfo(req.getPageIndex(), req.getPageSize(), criteria, QryWYCarOwnerInfoRes.class);
    }
}
