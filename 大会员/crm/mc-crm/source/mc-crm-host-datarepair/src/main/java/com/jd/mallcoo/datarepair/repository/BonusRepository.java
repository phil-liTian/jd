package com.jd.mallcoo.datarepair.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.datarepair.repository.mapper.BonusMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2023-01-03
 */
@Repository
public class BonusRepository extends ServiceImpl<BonusMapper, Bonus> {
    @Autowired
    private BonusMapper mapper;

    public List<Bonus> getByPoolIdUserId(Long bonusPoolId, Long userId) {
        LambdaQueryWrapper<Bonus> queryWrapper = new LambdaQueryWrapper<Bonus>()
                .eq(Bonus::getBonusPoolId, bonusPoolId)
                .eq(Bonus::getUserId, userId);

        return super.list(queryWrapper);
    }

    /**
     * 逻辑删除
     *
     * @param id
     */
    public void removeById(Long id) {
        super.removeById(id);
    }
}
