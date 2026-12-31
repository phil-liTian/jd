package com.jd.mallcoo.cardvoucher.coupon.api.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.repository.mysql.DynamicDsConst;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * 券模板V2 自定义 SQL Mapper（表关联查询）
 * <p>
 * countGetRules / selectPageGetRules 的 SQL 定义在
 * resources/mapper/CardVoucherRuleV2Mapper.xml
 */
@Mapper
@DS(DynamicDsConst.COUPON)
public interface CardVoucherRuleV2Mapper extends BaseMapper<CardVoucherRuleV2> {

    /**
     * 分页计数 —— 通过 NodeIDList 关联 CardVoucherRuleOrg 可发放方筛选
     *
     * @param req       查询参数
     * @param typeCodes 券类型编码集合
     * @return 总数
     */
    long countGetRules(@Param("req") GetRulesParam req, @Param("typeCodes") List<Integer> typeCodes);

    /**
     * 分页查询 —— 通过 NodeIDList 关联 CardVoucherRuleOrg 可发放方筛选
     *
     * @param req       查询参数
     * @param typeCodes 券类型编码集合
     * @param offset    偏移量
     * @param pageSize   每页大小
     * @return 券模板V2列表
     */
    List<CardVoucherRuleV2> selectPageGetRules(@Param("req") GetRulesParam req,
                                                @Param("typeCodes") List<Integer> typeCodes,
                                                @Param("offset") int offset,
                                                @Param("pageSize") int pageSize);
}
