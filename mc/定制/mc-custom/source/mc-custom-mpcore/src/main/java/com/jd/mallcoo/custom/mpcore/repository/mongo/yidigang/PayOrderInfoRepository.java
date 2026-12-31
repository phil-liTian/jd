package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryPayOrderInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarUserPageRes;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryPayOrderInfoPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.GlobalConfig;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.PayOrderInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class PayOrderInfoRepository extends BaseRepository<PayOrderInfo> {

    public Pager<QryPayOrderInfoPageRes> qryPayOrderInfoPage(QryPayOrderInfoPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getOrderNum())) {
            criteria.and("OrderNum").is(req.getOrderNum());
        }
        if(req.getBuildId()!=null){
            criteria.and("BuildId").is(req.getBuildId());
        }
        if (StringUtils.isNotEmpty(req.getMemberCard())) {
            criteria.and("MemberCard").is(req.getMemberCard());
        }
        if (StringUtils.isNotEmpty(req.getPhone())) {
            criteria.and("Phone").is(req.getPhone());
        }
        if (StringUtils.isNotEmpty(req.getCarNum())) {
            criteria.orOperator(Criteria.where("CarNumOne").is(req.getCarNum()),
                    Criteria.where("CarNumTwo").is(req.getCarNum()));
        }
        if (req.getPriceType() != null) {
            criteria.and("PriceType").is(req.getPriceType());
        }
        Criteria effectTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getEffectTimeStart())) {
            effectTime = Criteria.where("EffectTime").gte(DateTimeUtil.parse(req.getEffectTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getEffectTimeEnd())) {
            if(StringUtils.isEmpty(req.getEffectTimeStart())){
                effectTime = Criteria.where("EffectTime").lt(DateTimeUtil.parse(req.getEffectTimeEnd()));
            }else{
                effectTime.lt(DateTimeUtil.parse(req.getEffectTimeEnd()));
            }
        }
        Criteria invalidTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getInvalidTimeStart())) {
            invalidTime = Criteria.where("InvalidTime").gte(DateTimeUtil.parse(req.getInvalidTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getInvalidTimeEnd())) {
            if(StringUtils.isEmpty(req.getInvalidTimeStart())){
                invalidTime = Criteria.where("InvalidTime").lt(DateTimeUtil.parse(req.getInvalidTimeEnd()));
            }else{
                invalidTime.lt(DateTimeUtil.parse(req.getInvalidTimeEnd()));
            }
        }
        if (req.getPayType() != null) {
            criteria.and("PayType").is(req.getPayType());
        }
        Criteria payTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getPayTimeStart())) {
            payTime = Criteria.where("PayTime").gte(DateTimeUtil.parse(req.getPayTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getPayTimeEnd() )) {
            if(StringUtils.isEmpty(req.getPayTimeStart())){
                payTime = Criteria.where("PayTime").lt(DateTimeUtil.parse(req.getPayTimeEnd()));
            }else{
                payTime.lt(DateTimeUtil.parse(req.getPayTimeEnd()));
            }
        }
        if (req.getPayStatus() != null) {
            criteria.and("PayStatus").is(req.getPayStatus());
        }
        Criteria carNumChangeTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getCarNumChangeTimeStart())) {
            carNumChangeTime = Criteria.where("CarNumChangeTime").gte(DateTimeUtil.parse(req.getCarNumChangeTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getCarNumChangeTimeEnd())) {
            if(StringUtils.isEmpty(req.getCarNumChangeTimeStart())){
                carNumChangeTime = Criteria.where("CarNumChangeTime").lt(DateTimeUtil.parse(req.getCarNumChangeTimeEnd()));
            }else{
                carNumChangeTime.lt(DateTimeUtil.parse(req.getCarNumChangeTimeEnd()));
            }
        }
        criteria.andOperator(effectTime, invalidTime, payTime, carNumChangeTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryPayOrderInfoPageRes.class);
    }
}
