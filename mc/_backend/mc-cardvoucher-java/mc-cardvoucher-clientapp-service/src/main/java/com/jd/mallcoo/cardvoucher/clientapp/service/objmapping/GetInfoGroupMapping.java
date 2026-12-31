package com.jd.mallcoo.cardvoucher.clientapp.service.objmapping;

import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetInfoGroupCoupon_Out;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetInfoGroupResponse;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.GetInfoGroupCoupon;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetInfoGroupModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.coupon.model.NodeDto;
import org.mapstruct.Mapper;

import java.util.List;

@Mapper(componentModel = "spring")
public interface GetInfoGroupMapping {

    GetInfoGroupModel toModel(GetInfoGroupResponse src);

    List<GetInfoGroupModel> toModelList(List<GetInfoGroupResponse> src);

    GetInfoGroupCoupon toCoupon(GetInfoGroupCoupon_Out src);

    NodeDto toNode(CardVoucherRuleOrgDTO src);
}
