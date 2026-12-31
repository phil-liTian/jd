package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.BonusWrapper;
import com.jd.mallcoo.crm.mp.domain.BonusWrapperPageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.BonusMapper;
import com.jd.mallcoo.crm.pojo.Bonus;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class BonusRepository extends ServiceImpl<BonusMapper, Bonus> {

    @Resource
    private BonusMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(Bonus bonus) {
        return mapper.insert(bonus) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(Bonus bonus) {
        return mapper.updateById(bonus) == 1;
    }

    public Bonus selectBonusByUserIdBonusPoolId(Long groupId, Long bonusPoolId, Long userId) {
        return mapper.selectBonusByUserIdBonusPoolId(groupId, bonusPoolId, userId);
    }

    public long selectCountWrapperBonus(BonusWrapperPageQueryParam param) {
        return mapper.selectCountWrapperBonus(param);
    }

    public List<BonusWrapper> selectPageWrapperBonus(BonusWrapperPageQueryParam param) {
        List<BonusWrapper> list = mapper.selectPageWrapperBonus(param);
        list = list.stream().sorted(Comparator.comparing(BonusWrapper::getId).reversed()).collect(Collectors.toList());
        return list;
    }

    public List<Bonus> selectBonusByUserIds(Long groupId, List<Long> userIds) {
        return mapper.selectBonusByUserIds(groupId, userIds);
    }
}
