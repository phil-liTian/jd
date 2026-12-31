package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ThirdPartyVCodeListRequest;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 第三方券V2自定义SQL Mapper
 * <p>
 * countThirdPartyVCodeList / selectThirdPartyVCodePageList 的 SQL 定义在
 * resources/mapper/ThirdPartyVCodeV2SqlMapper.xml
 */
@Mapper
@DS(DynamicDsConst.COUPON_EXT)
public interface ThirdPartyVCodeV2SqlMapper extends BaseMapper<ThirdPartyVCode> {

    /**
     * 分页计数
     */
    long countThirdPartyVCodeList(@Param("req") ThirdPartyVCodeListRequest req);

    /**
     * 分页查询
     */
    List<ThirdPartyVCode> selectThirdPartyVCodePageList(@Param("req") ThirdPartyVCodeListRequest req,
                                                       @Param("offset") int offset,
                                                       @Param("pageSize") int pageSize);

}
