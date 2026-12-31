package com.jd.paas.custom.mp.core.repository.mongo;

import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.mp.contract.request.CouponVerificationOrderListRequest;
import com.jd.paas.custom.mp.contract.response.dto.CouponVerificationOrderDto;
import com.jd.paas.custom.pojo.mongo.pos.CouponVerificationOrder;
import org.apache.commons.lang3.StringUtils;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Repository;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 17:35
 * @Desc 券核销管理Repository
 */
@Repository
public class CouponVerificationOrderRepository extends GrandJoyBaseRepository<CouponVerificationOrder, Long> {

    /**
     * 分页查询券核销管理列表
     * @param request
     * @return
     */
    public Pager<CouponVerificationOrderDto> couponVerificationOrderList(CouponVerificationOrderListRequest request) {
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId());
        
        if (StringUtils.isNotBlank(request.getMember())) {
            criteria.orOperator(Criteria.where("mobile").is(request.getMember()),Criteria.where("cardNo").is(request.getMember()));
        }
        
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria.and("orderNo").is(request.getOrderNo());
        }
        
        if (StringUtils.isNotBlank(request.getVerificationNo())) {
            criteria.and("verificationNo").is(request.getVerificationNo());
        }
        
        if (request.getShopId() != null) {
            criteria.and("shopId").is(request.getShopId());
        }
        
        if (request.getCreateStartTime() != null && request.getCreateEndTime() != null) {
            criteria.and("CreateTime").gte(request.getCreateStartTime())
                    .lte(request.getCreateEndTime());
        }
        
        if (request.getOrderStatus() != null) {
            criteria.and("orderStatus").is(request.getOrderStatus());
        }
        
        return getPageList(criteria, request, "UpdateTime", Sort.Direction.DESC, CouponVerificationOrderDto.class, null);
    }
}
