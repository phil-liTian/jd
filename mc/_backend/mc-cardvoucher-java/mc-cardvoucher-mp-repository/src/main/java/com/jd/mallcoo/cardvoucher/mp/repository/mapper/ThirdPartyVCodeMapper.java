package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;

/**
 * 第三方VCode Mapper
 * <p>
 * 表 ThirdPartyVCode 位于 Coupon_Ext 库（couponext），
 * 与 ThirdPartyVCodeRepository 继承的 ExtCardVoucherBaseRepository(@DS COUPON_EXT) 保持一致。
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface ThirdPartyVCodeMapper extends BaseMapper<ThirdPartyVCode> {
}
