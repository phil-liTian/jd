package com.jd.mallcoo.cardvoucher.ts.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon.*;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherInfoMapping {
    CardVoucherInfoMapping INSTANCE = getMapper(CardVoucherInfoMapping.class);

    SendNotifyInfo toSendInfo(CardVoucherInfoV2 info);
    ExpireNotifyInfo toExpirInfo(CardVoucherInfoV2 info);
    UseNotifyInfo toUseInfo(CardVoucherInfoV2 info);
    InvalidNotifyInfo toInvalidInfo(CardVoucherInfoV2 info);
    UseCancelNotifyInfo toCancelInfo(CardVoucherInfoV2 info);
}
