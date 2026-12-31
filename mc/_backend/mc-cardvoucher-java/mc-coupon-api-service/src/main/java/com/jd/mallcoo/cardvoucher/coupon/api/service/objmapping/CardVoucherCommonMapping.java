package com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping;

import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.Remark_Node;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.RemarkNode;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import org.mapstruct.Mapper;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface CardVoucherCommonMapping {
    CardVoucherCommonMapping INSTANCE = getMapper(CardVoucherCommonMapping.class);

    SendCouponModel toSendCouponModel(SendCoupon_UserInfo item);
    SendCouponModel toSendCouponModel(CardVoucherInfo item);
    List<RemarkNode> toRemarkNode(List<Remark_Node> items);
}
