package com.jd.mallcoo.custom.mpcore.repository.mongo.hj.energy;

import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetCarbonListRequest;
import com.jd.mallcoo.custom.mp.contract.request.huiju.energy.GetEnergyDetailListRequest;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.CarbonDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.EnergyDetailResponse;
import com.jd.mallcoo.custom.mp.contract.response.hjenergy.UserEnergyResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJCarbonDetail;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;


@Repository
public class HJCarbonDetailRepository extends BaseIDRepository<HJCarbonDetail> {


    public Pager<CarbonDetailResponse> qryCarbonDetailListPage(GetCarbonListRequest req) {
        Criteria criteria = Criteria.where("MallID").is(req.getMallID());

        if (req.getTaskClassification() != null && req.getTaskClassification() > 0) {
            criteria.and("TaskClassification").is(req.getTaskClassification());
        }
        if (StringUtils.isNotEmpty(req.getRecordNo())) {
            criteria.and("TaskRecordNo").is(req.getRecordNo());
        }
        if (req.getGrantStatus() != null && req.getGrantStatus() > 0) {
            criteria.and("GrantStatus").is(req.getGrantStatus());
        }
        if (req.getTimeStart() != null && req.getTimeEnd() != null) {
            criteria.and(DBConsts.UPDATE_TIME).gte(req.getTimeStart()).lte(req.getTimeEnd());
        }

        List<Criteria> orConditions = new ArrayList<>();
        // 处理 TaskNo 的 OR 条件
        if (StringUtils.isNotEmpty(req.getTaskNo())) {
            orConditions.add(
                    new Criteria().orOperator(
                            Criteria.where("TaskName").regex(".*" + req.getTaskNo() + ".*"),
                            Criteria.where("TaskNo").is(req.getTaskNo())
                    )
            );
        }
        // 处理 UserMobile 的 OR 条件
        if (StringUtils.isNotEmpty(req.getUserMobile())) {
            try {
                Long userId = Long.parseLong(req.getUserMobile());
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("UserId").is(userId),
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            } catch (NumberFormatException e) {
                orConditions.add(
                        new Criteria().orOperator(
                                Criteria.where("Mobile").is(req.getUserMobile())
                        )
                );
            }
        }
        // 合并所有 OR 条件到主查询（AND 逻辑）
        if (!orConditions.isEmpty()) {
            criteria.andOperator(orConditions.toArray(new Criteria[0]));
        }

//        criteria.andOperator(taskOrCriteria, mobileOrCriteria);

        // 创建 Query 对象并设置 allowDiskUse
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        query.allowDiskUse(true);

        return getPage(req.getPageIndex(), req.getPageSize(), query, CarbonDetailResponse.class, null);


//        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
//        return getPage(req.getPageIndex(), req.getPageSize(), criteria, CarbonDetailResponse.class, sortFunction, null);
    }


}
