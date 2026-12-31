package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.car;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.car.GetMonthCarAuthListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjcar.MonthCarAuthResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.monthCard.HJMonthCarAgreementAuth;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * 月租车购买协议授权记录 Repository (MP端)
 */
@Repository
public class HJMonthCarAgreementAuthRepository extends BaseRepository<HJMonthCarAgreementAuth> {

    public Pager<MonthCarAuthResponse> qryAuthListPage(GetMonthCarAuthListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getMobile())) {
            criteria.and("Mobile").is(req.getMobile());
        }
        if (StringUtils.isNotEmpty(req.getCardNo())) {
            criteria.and("CardNo").is(req.getCardNo());
        }
        if (req.getUserID() != null) {
            criteria.and("UserID").is(req.getUserID());
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, MonthCarAuthResponse.class);
    }
}