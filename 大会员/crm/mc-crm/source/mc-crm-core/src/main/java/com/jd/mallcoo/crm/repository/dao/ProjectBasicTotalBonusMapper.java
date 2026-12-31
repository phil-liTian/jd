package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.domain.ProjectBasicTotalBonusUpdateParam;
import com.jd.mallcoo.crm.domain.SurplusBonus;
import com.jd.mallcoo.crm.pojo.ProjectBasicTotalBonus;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * <p>
 * 用户商场基础可用总积分 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
public interface ProjectBasicTotalBonusMapper extends BaseMapper<ProjectBasicTotalBonus> {
    int updateOneMany(ProjectBasicTotalBonusUpdateParam updateParam);

    List<SurplusBonus> selectTotalSurplusBonus(@Param("bonusPoolId") Long bonusPoolId);
}
