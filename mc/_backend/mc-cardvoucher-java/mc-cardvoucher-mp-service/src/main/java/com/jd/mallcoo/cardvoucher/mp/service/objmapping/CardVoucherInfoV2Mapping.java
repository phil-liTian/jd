package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListItemDTO;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherInfoV2Mapping {
    CardVoucherInfoV2Mapping INSTANCE = getMapper(CardVoucherInfoV2Mapping.class);

    @Mapping(target = "thirdPartyChannelID1", source = "thirdPartyID")
    @Mapping(target = "thirdPartyChannelID2", source = "thirdPartyItemID")
    @Mapping(target = "thirdPartyChannelID3", source = "bussinessID")
    @Mapping(target = "thirdPartyChannelID4", source = "traceID")
    @Mapping(target = "sendSource",           source = "sendChannel")
    @Mapping(target = "useSource",            source = "verificationSource")
    @Mapping(target = "sendNodeName",         expression = "java(String.valueOf(entity.getSendNodeName()))")
    // 以下字段来自 CouponAffiliateV2 / CardVoucherRuleOrg，由 Service 负责补充赋值
    @Mapping(target = "singleCosts",    ignore = true)
    @Mapping(target = "subsidy",        ignore = true)
    @Mapping(target = "useInfo",        ignore = true)
    @Mapping(target = "donationCount",  ignore = true)
    @Mapping(target = "availableTime",  ignore = true)
    @Mapping(target = "useChannels",    ignore = true)
    @Mapping(target = "sendChannels",   ignore = true)
    @Mapping(target = "sendOrgs",       ignore = true)
    @Mapping(target = "verifyOrgs",     ignore = true)
    @Mapping(target = "tprNo",          ignore = true)
    @Mapping(target = "tprCustomParam", ignore = true)
    CardVoucherInfoV2ListItemDTO toListItem(CardVoucherInfoV2 entity);
}
