package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherInfoV2ListRequest;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 券明细V2自定义SQL Mapper
 * <p>
 * countInfoV2List / selectInfoV2PageList 的 SQL 定义在
 * resources/mapper/CardVoucherInfoV2SqlMapper.xml
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface CardVoucherInfoV2SqlMapper extends BaseMapper<CardVoucherInfoV2> {

    /**
     * 分页计数
     */
    long countInfoV2List(@Param("req") CardVoucherInfoV2ListRequest req);

    /**
     * 分页查询
     */
    List<CardVoucherInfoV2> selectInfoV2PageList(@Param("req") CardVoucherInfoV2ListRequest req,
                                                  @Param("offset") int offset,
                                                  @Param("pageSize") int pageSize);

}
