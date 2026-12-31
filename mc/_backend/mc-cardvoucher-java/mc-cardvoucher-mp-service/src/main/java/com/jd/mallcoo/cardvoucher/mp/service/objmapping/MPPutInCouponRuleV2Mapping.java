package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.NodeDto;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface MPPutInCouponRuleV2Mapping {

    MPPutInCouponRuleV2Mapping INSTANCE = getMapper(MPPutInCouponRuleV2Mapping.class);
    List<CardVoucherRuleOrgDTO> toOrgDto(List<NodeDto> nodeList);


}
