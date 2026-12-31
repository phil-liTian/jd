package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetCouponListByBusinessIDs_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.Map;
import java.util.List;

/**
 * 根据事务ID集合获取对应的卡券集合 出参
 */
@ApiModel("根据事务ID集合获取对应的卡券集合 出参")
public class GetCouponListByBusinessIDsModel {

    @ApiModelProperty(value = "实体集合 Key：BusinessID，Value：其对应的券信息集合", required = false)
    private Map<String, List<GetCouponListByBusinessIDs_Out>> GetCouponListByBusinessIDsDic;

    public Map<String, List<GetCouponListByBusinessIDs_Out>> getGetCouponListByBusinessIDsDic() {
        return GetCouponListByBusinessIDsDic;
    }

    public void setGetCouponListByBusinessIDsDic(Map<String, List<GetCouponListByBusinessIDs_Out>> getCouponListByBusinessIDsDic) {
        GetCouponListByBusinessIDsDic = getCouponListByBusinessIDsDic;
    }
}
