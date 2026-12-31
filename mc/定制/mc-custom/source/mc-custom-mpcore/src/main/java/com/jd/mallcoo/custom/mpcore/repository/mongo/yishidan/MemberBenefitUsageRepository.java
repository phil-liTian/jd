package com.jd.mallcoo.custom.mpcore.repository.mongo.yishidan;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.ParkPlateNoListReq;
import com.jd.mallcoo.custom.mp.contract.request.yishidan.GetMemberUsageRecordRequest;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.ParkPlateNoRecordModelRes;
import com.jd.mallcoo.custom.mp.contract.response.yishidan.MemberBenefitUsageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.TJYiShiDan.TJYSDMemberBenefitUsage;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class MemberBenefitUsageRepository extends BaseIDRepository<TJYSDMemberBenefitUsage> {


    public Pager<MemberBenefitUsageRes> qryMemberBenefitUsagePage(GetMemberUsageRecordRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID()).and("Status").is(1);

        if(StringUtils.isNotEmpty(req.getMobile())){
            criteria.and("Mobile").is(req.getMobile());
        }
        if(StringUtils.isNotEmpty(req.getCardNo())){
            criteria.and("CardNo").is(req.getCardNo());
        }
        if(req.getUserId() != null){
            criteria.and("UserId").is(req.getUserId());
        }
        // 添加时间查询
        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            criteria.and("UsageTime").gte(req.getTimeStart()).lte(req.getTimeEnd());
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, MemberBenefitUsageRes.class);
    }
}
