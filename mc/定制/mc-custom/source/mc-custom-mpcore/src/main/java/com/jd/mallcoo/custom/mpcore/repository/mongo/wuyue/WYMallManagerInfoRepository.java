package com.jd.mallcoo.custom.mpcore.repository.mongo.wuyue;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.PagerV2;
import com.jd.mallcoo.custom.mp.contract.request.wuyue.QryWYMallManagerInfoPageReq;
import com.jd.mallcoo.custom.mp.contract.response.wuyue.QryWYMallManagerInfoRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYMallManageInfo;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;


/**
 * @Autor： ygm
 * @date： 2022/1/10
 * @description：商场管理数据层
 */
@Repository
public class WYMallManagerInfoRepository extends BaseRepository<WYMallManageInfo>{

    /**
     * 商场管理分页
     */
    public PagerV2<QryWYMallManagerInfoRes> qryMallManagerInfoPage(QryWYMallManagerInfoPageReq req) {
        Criteria criteria = Criteria.where("IsDel").is(false);
        if (StringUtils.isNotBlank(req.getMallName())) {
            criteria.and("MallName").is(req.getMallName());
        }
        if (req.getMallID() != null) {
            criteria.and("MallID").is(req.getMallID());
        }
        if (!CollectionUtils.isEmpty(req.getMallIds())) {
            criteria.and("MallID").in(req.getMallIds());
        }
        List<Criteria> criteriaList = new ArrayList<>();
        Criteria createTime = null;
        if (StringUtils.isNotBlank(req.getCreateTimeStart()) && StringUtils.isNotBlank(req.getCreateTimeEnd())) {
            createTime = Criteria.where("CreateTime").gte(DateTimeUtil.parse(req.getCreateTimeStart()))
                    .lt(DateTimeUtil.parse(req.getCreateTimeEnd()));
        }
        if (createTime != null) {
            criteriaList.add(createTime);
        }
        if (!CollectionUtils.isEmpty(criteriaList)) {
            Criteria[] criteriaArr = new Criteria[criteriaList.size()];
            criteriaList.toArray(criteriaArr);
            criteria.andOperator(criteriaArr);
        }
        return getPageInfoV2(req.getPageIndex(), req.getPageSize(), criteria, QryWYMallManagerInfoRes.class);
    }
}
