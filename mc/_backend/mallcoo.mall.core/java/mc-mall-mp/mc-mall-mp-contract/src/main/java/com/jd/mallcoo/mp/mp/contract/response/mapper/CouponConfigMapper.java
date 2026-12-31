package com.jd.mallcoo.mp.mp.contract.response.mapper;

import com.jd.mallcoo.mp.common.client.coupon.dto.request.OperatingCouponConfigRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponConfigModel;
import org.mapstruct.Mapper;
import org.mapstruct.factory.Mappers;

/**
 * CouponConfigModel 转 OperatingCouponConfigRequest Mapper
 */
@Mapper
public interface CouponConfigMapper {

    CouponConfigMapper INSTANCE = Mappers.getMapper(CouponConfigMapper.class);

    /**
     * CouponConfigModel 转 OperatingCouponConfigRequest
     */
    OperatingCouponConfigRequest toRequest(CouponConfigModel model);
}