package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYPayOrderInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYPayOrderInfoRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYPayOrderInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：支付订单数据层
 */
@Repository
public class WYPayOrderInfoRepository extends BaseRepository<WYPayOrderInfo>{

    /**
     * 支付订单分页查询
     */
    public Pager<QryWYPayOrderInfoRes> qryWYPayOrderInfoPage(QryWYPayOrderInfoPageReq req) {
        Criteria criteria = Criteria.where("IsDel").is(false);
        if (req.getMallID() != null) {
            criteria.and("MallID").is(req.getMallID());
        }
        if (!CollectionUtils.isEmpty(req.getMallIds())) {
            criteria.and("MallID").in(req.getMallIds());
        }
        if (StringUtils.isNotBlank(req.getPayOrderNum())) {
            criteria.and("PayOrderNum").is(req.getPayOrderNum());
        }
        if (req.getPayStatus() != null) {
            criteria.and("PayStatus").is(req.getPayStatus());
        }
        if (StringUtils.isNotBlank(req.getFormId())) {
            criteria.and("FormId").is(req.getFormId());
        }
        if (StringUtils.isNotBlank(req.getCarNum())) {
            criteria.and("CarNum").is(req.getCarNum());
        }
        if (req.getPushStatus() != null) {
            criteria.and("PushStatus").is(req.getPushStatus());
        }
        List<Criteria> criteriaList = new ArrayList<>();
        Criteria payOrderTime = null;
        if (StringUtils.isNotBlank(req.getPayOrderTimeStart()) && StringUtils.isNotBlank(req.getPayOrderTimeEnd())) {
            payOrderTime = Criteria.where("PayOrderTime").gte(DateTimeUtil.parse(req.getPayOrderTimeStart()))
                    .lt(DateTimeUtil.parse(req.getPayOrderTimeEnd()));;
        }
        if (payOrderTime != null) {
            criteriaList.add(payOrderTime);
        }
        Criteria payTime = null;
        if (StringUtils.isNotBlank(req.getPayTimeStart()) && StringUtils.isNotBlank(req.getPayTimeEnd())) {
            payTime = Criteria.where("PayTime").gte(DateTimeUtil.parse(req.getPayTimeStart()))
                    .lt(DateTimeUtil.parse(req.getPayTimeEnd()));;
        }
        if (payTime != null) {
            criteriaList.add(payTime);
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            Criteria[] criteriaArr = new Criteria[criteriaList.size()];
            criteriaList.toArray(criteriaArr);
            criteria.andOperator(criteriaArr);
        }
        return getPageInfo(req.getPageIndex(), req.getPageSize(), criteria, QryWYPayOrderInfoRes.class);
    }
}
