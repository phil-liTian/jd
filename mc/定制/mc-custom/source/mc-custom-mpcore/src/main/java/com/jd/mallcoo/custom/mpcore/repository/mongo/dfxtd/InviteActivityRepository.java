package com.jd.mallcoo.custom.mpcore.repository.mongo.dfxtd;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.dfxtd.GetInviteActivityListRequest;
import com.jd.mallcoo.custom.mp.contract.response.dfxtd.InviteActivityDtoResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd.DFXTDInviteActivity;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;


@Repository
public class InviteActivityRepository extends BaseRepository<DFXTDInviteActivity> {

    public Pager<InviteActivityDtoResponse> qryInviteActivityPage(GetInviteActivityListRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        if (StringUtils.isNotEmpty(req.getActivityTitle())) {
            criteria.and("Title").regex(".*" + req.getActivityTitle() + ".*");
        }

        if (req.getStartTime() != null && req.getEndTime() != null) {
            Criteria endTime = Criteria.where("EndTime").gte(req.getStartTime());
            Criteria startTime = Criteria.where("StartTime").lt(req.getEndTime());
            criteria.andOperator(endTime, startTime);
        }

        return getPage(req.getPageIndex(), req.getPageSize(), criteria, InviteActivityDtoResponse.class);
    }

}
