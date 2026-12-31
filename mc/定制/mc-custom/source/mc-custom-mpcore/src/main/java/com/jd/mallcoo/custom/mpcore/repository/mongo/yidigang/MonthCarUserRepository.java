package com.jd.mallcoo.custom.mpcore.repository.mongo.yidigang;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.yidigang.QryMonthCarUserPageReq;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryMonthCarUserPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.MonthCarUser;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

import java.util.Calendar;

@Repository
public class MonthCarUserRepository extends BaseRepository<MonthCarUser> {

    public Pager<QryMonthCarUserPageRes> qryMonthCarUserPage(QryMonthCarUserPageReq req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getUserId() != null) {
            criteria.and("UserId").is(req.getUserId());
        }
        if(req.getBuildId()!=null){
            criteria.and("BuildId").is(req.getBuildId());
        }
        if (StringUtils.isNotEmpty(req.getPhone())) {
            criteria.and("Phone").is(req.getPhone());
        }
        if (StringUtils.isNotEmpty(req.getName())) {
            criteria.and("Name").regex(".*" + req.getName() + ".*");
        }
        if (StringUtils.isNotEmpty(req.getCompany())) {
            criteria.and("Company").regex(".*" + req.getCompany() + ".*");
        }
        if (req.getUserType() != null) {
            criteria.and("UserType").is(req.getUserType());
        }
        Criteria authTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getAuthTimeStart())) {
            authTime = Criteria.where("AuthTime").gte(DateTimeUtil.parse(req.getAuthTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getAuthTimeEnd())) {
            if(StringUtils.isEmpty(req.getAuthTimeStart())){
                authTime = Criteria.where("AuthTime").lt(DateTimeUtil.parse(req.getAuthTimeEnd()));
            }else{
                authTime.lt(DateTimeUtil.parse(req.getAuthTimeEnd()));
            }
        }
        criteria.andOperator(authTime);
        if (req.getUserStatus() != null) {
            criteria.and("UserStatus").is(req.getUserStatus());
        }
        if (StringUtils.isNotEmpty(req.getCarNum())) {
            criteria.orOperator(Criteria.where("CarNumOne").is(req.getCarNum()),
                    Criteria.where("CarNumTwo").is(req.getCarNum()));
        }
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, QryMonthCarUserPageRes.class);
    }
}
