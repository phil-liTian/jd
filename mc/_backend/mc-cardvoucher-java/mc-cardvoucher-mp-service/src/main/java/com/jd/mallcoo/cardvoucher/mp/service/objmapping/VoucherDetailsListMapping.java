package com.jd.mallcoo.cardvoucher.mp.service.objmapping;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.GetCouponInfoPageRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
import org.mapstruct.Mapper;

import static org.mapstruct.factory.Mappers.getMapper;

@Mapper
public interface VoucherDetailsListMapping {
    VoucherDetailsListMapping INSTANCE = getMapper(VoucherDetailsListMapping.class);

    VoucherDetailsListView toViewModel(GetCouponInfoPageRequest request);
}
