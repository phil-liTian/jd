package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.PasswordUseModel;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoHistory;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherInfoMapping {

    CardVoucherInfoMapping INSTANCE = getMapper(CardVoucherInfoMapping.class);

    UseCoupon_Out toUseCouponOut(CardVoucherInfo cvi);

    UseCoupon_Out toUseCouponOut(CardVoucherInfoV2 cvi);

    PasswordUseModel toPasswordUseModel(CardVoucherInfo cvi);

    List<CardVoucherInfo> toInfoList(List<CardVoucherInfoHistory> list);

}
