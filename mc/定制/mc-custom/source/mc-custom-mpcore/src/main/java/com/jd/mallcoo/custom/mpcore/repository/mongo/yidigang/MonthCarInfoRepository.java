package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.common.enums.RightsStatusEnum;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryMonthCarInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarInfoPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.MonthCarInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class MonthCarInfoRepository extends BaseRepository<MonthCarInfo> {

    public Pager<QryMonthCarInfoPageRes> qryMonthCarInfoPage(QryMonthCarInfoPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getCarNum())) {
            criteria.and("CarNum").is(req.getCarNum());
        }
        if (req.getBindUser() != null) {
            criteria.and("BindUser").is(req.getBindUser());
        }
        if (StringUtils.isNotEmpty(req.getPhone())) {
            criteria.and("Phone").is(req.getPhone());
        }
        if (StringUtils.isNotEmpty(req.getUserName())) {
            criteria.and("UserName").regex(".*" + req.getUserName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getCompany())) {
            criteria.and("Company").regex(".*" + req.getCompany() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getOrderNum())) {
            criteria.and("OrderNum").is(req.getOrderNum());
        }
        Criteria relationTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getRelationTimeStart())) {
            relationTime = Criteria.where("RelationTime").gte(DateTimeUtil.parse(req.getRelationTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getRelationTimeEnd())) {
            if(StringUtils.isEmpty(req.getRelationTimeStart())){
                relationTime = Criteria.where("RelationTime").lt(DateTimeUtil.parse(req.getRelationTimeEnd()));
            }else{
                relationTime.lt(DateTimeUtil.parse(req.getRelationTimeEnd()));
            }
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
        criteria.andOperator(relationTime, effectTime, invalidTime);

        if(req.getUserType()!=null){
            criteria.and("UserType").is(req.getUserType());
        }
        if(req.getBuildId()!=null){
            criteria.and("BuildId").is(req.getBuildId());
        }
        if(req.getRightsStatus()!= null){

            switch (req.getRightsStatus()) {
                case 1:
                    criteria.and("InvalidTime").lt(LocalDateTime.now());
                    break;
                case 2:
                    criteria.and("EffectTime").gt(LocalDateTime.now());
                    break;
                case 3:
                    criteria.and("InvalidTime").gt(LocalDateTime.now()).and("EffectTime").lt(LocalDateTime.now());
                    break;
            }
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryMonthCarInfoPageRes.class);
    }
}
