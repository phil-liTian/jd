package com.jd.mallcoo.cardvoucher.mp.repository.mapper;

import com.baomidou.dynamic.datasource.annotation.DS;
import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import org.apache.ibatis.annotations.Mapper;
import org.apache.ibatis.annotations.Param;
import org.apache.ibatis.annotations.Update;

import java.util.List;

/**
 * 券模板自定义 SQL Mapper（表关联查询）
 * <p>
 * countWithJoin / selectPageWithJoin 的 SQL 定义在
 * resources/mapper/CardVoucherRuleV2SqlMapper.xml
 */
@Mapper
public interface CardVoucherRuleV2SqlMapper extends BaseMapper<CardVoucherRuleV2> {

    /**
     * JOIN 分页计数 —— 支持按可发放方/可核销方组织节点筛选
     */
    long countWithJoin(@Param("req") com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListRequest req);

    /**
     * JOIN 分页查询 —— 支持按可发放方/可核销方组织节点筛选
     */
    List<CardVoucherRuleV2> selectPageWithJoin(@Param("req") com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleV2ListRequest req,
                                               @Param("offset") int offset,
                                               @Param("pageSize") int pageSize);

    /**
     * 原子新增库存：StoreOverCount 和 StoreCount 同时增加
     *
     * @return 影响行数（0 表示 RuleNo 不存在）
     */
    @Update("UPDATE coupon.CardVoucherRuleV2 SET StoreOverCount = StoreOverCount + #{quantity}, " +
            "StoreCount = StoreCount + #{quantity}, UpdateTime = NOW() " +
            "WHERE RuleNo = #{ruleNo}")
    int addStock(@Param("ruleNo") String ruleNo, @Param("quantity") int quantity);

    /**
     * 原子减少库存：WHERE 条件保证 StoreOverCount 不会小于 0
     *
     * @return 影响行数（0 表示 RuleNo 不存在或可用库存不足）
     */
    @Update("UPDATE coupon.CardVoucherRuleV2 SET StoreOverCount = StoreOverCount - #{quantity}, " +
            "StoreCount = StoreCount - #{quantity}, UpdateTime = NOW() " +
            "WHERE RuleNo = #{ruleNo} AND StoreOverCount >= #{quantity}")
    int reduceStock(@Param("ruleNo") String ruleNo, @Param("quantity") int quantity);
}