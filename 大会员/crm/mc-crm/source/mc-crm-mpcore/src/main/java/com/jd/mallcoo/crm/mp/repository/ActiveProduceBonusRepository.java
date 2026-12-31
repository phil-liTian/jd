package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ActiveProduceBonusMapper;
import com.jd.mallcoo.crm.pojo.ActiveProduceBonus;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ActiveProduceBonusRepository extends ServiceImpl<ActiveProduceBonusMapper, ActiveProduceBonus> {
    @Resource
    private ActiveProduceBonusMapper mapper;

    public ActiveProduceBonus getOneByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId) {
        QueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ActiveProduceBonus::getExpireTime)
                .select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getExpireTime)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public List<ActiveProduceBonus> getListByPoolIdAndUserIdOrderByExpirTime(Long bonusPoolId, Long userId, LocalDateTime myActiveExpireTime) {
        QueryWrapper<ActiveProduceBonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(ActiveProduceBonus::getBonusPoolId, bonusPoolId)
                .eq(ActiveProduceBonus::getUserId, userId)
                .eq(ActiveProduceBonus::getExpireTime, myActiveExpireTime)
                .eq(ActiveProduceBonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(ActiveProduceBonus::getExpireTime)
                .select(ActiveProduceBonus::getSurplusBonus, ActiveProduceBonus::getExpireTime);
        return mapper.selectList(queryWrapper);
    }
}
