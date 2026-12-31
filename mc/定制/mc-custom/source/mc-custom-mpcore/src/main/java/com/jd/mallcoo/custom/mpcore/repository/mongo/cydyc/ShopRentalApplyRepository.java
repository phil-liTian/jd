package com.jd.mallcoo.custom.mpcore.repository.mongo.cydyc;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.cydyc.ShopRentalApplyRequest;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ShopRentalApplyResponse;
import com.jd.mallcoo.custom.mp.contract.response.yidigang.QryPayOrderInfoPageRes;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalApply;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.MongoTemplate;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

@Repository
public class ShopRentalApplyRepository extends BaseIDRepository<ShopRentalApply> {

    @Autowired
    private MongoTemplate mongoTemplate;

    public Pager<ShopRentalApplyResponse> qryShopRentalApplyPage(ShopRentalApplyRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallID());
        //关注类型  提交时间  品牌公司名称
        if (StringUtils.isNotEmpty(req.getCompanyName())) {
            criteria.and("CompanyName").regex(".*" + req.getCompanyName() + ".*");
        }
        if (req.getFollowType() != null) {
//            Criteria type = new Criteria();
//            criteria.where("FollowType").elemMatch(type.is(req.getFollowType()));
            criteria.and("FollowType").is(req.getFollowType());
        }
        Criteria createTime = new Criteria();
        if (StringUtils.isNotEmpty(req.getCreateTimeStart())) {
            createTime = Criteria.where("CreateTime").gte(DateTimeUtil.parse(req.getCreateTimeStart()));
        }
        if (StringUtils.isNotEmpty(req.getCreateTimeEnd())) {
            if(StringUtils.isEmpty(req.getCreateTimeStart())){
                createTime = Criteria.where("CreateTime").lt(DateTimeUtil.parse(req.getCreateTimeEnd()));
            }else{
                createTime.lt(DateTimeUtil.parse(req.getCreateTimeEnd()));
            }
        }
        criteria.andOperator(createTime);
        return getPage(req.getPageIndex(), req.getPageSize(), criteria, ShopRentalApplyResponse.class);
    }


}
