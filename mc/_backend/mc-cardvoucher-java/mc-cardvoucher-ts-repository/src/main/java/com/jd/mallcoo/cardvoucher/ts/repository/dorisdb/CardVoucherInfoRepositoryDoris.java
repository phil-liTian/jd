package com.jd.mallcoo.cardvoucher.ts.repository.dorisdb;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import org.apache.ibatis.annotations.Delete;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Mapper;

import java.util.List;

/**
 * 券明细表查询 - Doris仓储
 * 对应 C#: CardVoucherInfoRepository_Doris
 * <p>
 * 注意: 此Repository用于Doris数据库操作，通过MyBatis进行SQL查询
 */
//@Mapper
//public interface CardVoucherInfoRepositoryDoris {
//
//    /**
//     * 删除一批指定ID的券数据文档
//     *
//     * @param couponIds 券ID集合
//     * @return 影响的行数
//     */
//    @Delete("<script>" +
//            "DELETE FROM cardvoucher_info WHERE id IN " +
//            "<foreach collection='couponIds' item='id' open='(' separator=',' close=')'>" +
//            "#{id}" +
//            "</foreach>" +
//            "</script>")
//    int deleteByIds(@Param("couponIds") List<Long> couponIds);
//}
