package com.jd.mallcoo.custom.mpcore.repository.mongo.xidigang;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.xidigang.XDGSettlementListRequest;
import com.jd.mallcoo.custom.mp.contract.response.xidigang.XDGSettlementListRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.settlement.XDGSettlement;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class XDGSettlementConfigRepository extends BaseRepository<XDGSettlement> {


    public Pager<XDGSettlementListRes> qrySettlementListPage(XDGSettlementListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (req.getStatus() != null && req.getStatus() > 0) {
            criteria.and("Status").is(req.getStatus());
        }
        if (StringUtils.isNotEmpty(req.getSettlementNo())) {
            criteria.and("SettlementNo").is(req.getSettlementNo());
        }
        if (StringUtils.isNotEmpty(req.getSettlementName())) {
            criteria.and("SettlementName").regex(".*" + req.getSettlementName() + ".*");
        }

        Criteria endTime = new Criteria();
        if (req.getTimeStart() != null) { //展示结束时间大于等于搜索开始时间
            endTime = Criteria.where("ConfirmDeadline").gte(req.getTimeStart());
        }
        Criteria startTime = new Criteria();
        if (req.getTimeEnd() != null) { //展示开始时间 小于【等于】 搜索结束时间
            startTime = Criteria.where("ConfirmDeadline").lte(req.getTimeEnd());
        }
        criteria.andOperator(endTime, startTime);

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, XDGSettlementListRes.class, "");
    }


}
