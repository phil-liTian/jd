package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.BonusClearDetailsSimple;
import com.jd.mallcoo.crm.pojo.BonusClearDetails;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-05-06
 */
public interface BonusClearDetailsMapper extends BaseMapper<BonusClearDetails> {
    List<BonusClearDetailsSimple> getListByBonusHistoryUserId(@Param("bonusHistoryUserId") Long bonusHistoryUserId);

    List<BonusClearDetailsSimple> getListByBonusHistoryUserIds(@Param("bonusHistoryUserIds")List<Long> bonusHistoryUserIds);
}
