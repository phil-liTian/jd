package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.GradeConditionShopEntity;
import com.jd.mallcoo.crm.pojo.GradeConditionShop;
import org.apache.ibatis.annotations.Param;

import java.util.List;

public interface GradeConditionShopMapper extends BaseMapper<GradeConditionShop> {
    List<GradeConditionShopEntity> GradeConditionShopList(@Param("gradeConditionId") Long gradeConditionId);

    List<GradeConditionShopEntity> GradeConditionShopList2(@Param("gradeConditionId") Long gradeConditionId);
}
