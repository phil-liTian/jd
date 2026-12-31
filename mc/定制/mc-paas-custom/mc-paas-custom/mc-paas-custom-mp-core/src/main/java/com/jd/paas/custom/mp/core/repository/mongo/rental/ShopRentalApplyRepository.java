package com.jd.paas.custom.mp.core.repository.mongo.rental;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.common.utils.DateTimeUtil;
import com.jd.paas.custom.mp.contract.request.rental.ShopRentalApplyRequest;
import com.jd.paas.custom.mp.contract.response.rental.ShopRentalApplyResponse;
import com.jd.paas.custom.mp.core.repository.mongo.GrandJoyBaseRepository;
import com.jd.paas.custom.pojo.mongo.rental.ShopRentalApply;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/3/14 13:54
 * @Desc TODO
 */
@Repository
public class ShopRentalApplyRepository extends GrandJoyBaseRepository<ShopRentalApply, Long> {
    public Pager<ShopRentalApplyResponse> qryShopRentalApplyPage(ShopRentalApplyRequest req) {

        Criteria criteria = Criteria.where("MallID").is(req.getMallId());
        //关注类型  提交时间  品牌公司名称
        if (StringUtils.isNotEmpty(req.getCompanyName())) {
            criteria.and("CompanyName").regex(".*" + req.getCompanyName() + ".*");
        }
        if (req.getFollowType() != null) {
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
        return getPageList(criteria, req, DBConst.ID, Sort.Direction.DESC, ShopRentalApplyResponse.class,null);
    }
}
