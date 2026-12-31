package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.domain.BonusClearDetailsSimple;
import com.jd.mallcoo.crm.mp.repository.dao.BonusClearDetailsMapper;
import com.jd.mallcoo.crm.pojo.BonusClearDetails;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

/**
 * @author yuanchengman
 * @date 2022-05-06
 */
@Repository
public class BonusClearDetailsRepository extends ServiceImpl<BonusClearDetailsMapper, BonusClearDetails> {
    @Autowired
    private BonusClearDetailsMapper mapper;

    public List<BonusClearDetailsSimple> getListByBonusHistoryUserId(Long bonusHistoryUserId) {
        return mapper.getListByBonusHistoryUserId(bonusHistoryUserId);
    }

    public List<BonusClearDetailsSimple> getListByBonusHistoryUserIds(List<Long> bonusHistoryUserIds) {
        if (CollUtil.isEmpty(bonusHistoryUserIds)) {
            return new ArrayList<>();
        }
        return mapper.getListByBonusHistoryUserIds(bonusHistoryUserIds);
    }
}
