package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusOrderUserBackroll;
import com.jd.mallcoo.crm.repository.dao.BonusOrderUserBackrollMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusOrderUserBackrollRepository extends ServiceImpl<BonusOrderUserBackrollMapper, BonusOrderUserBackroll> {
    @Resource
    private BonusOrderUserBackrollMapper bonusOrderUserBackrollMapper;

    public void insert(BonusOrderUserBackroll obj) {
        bonusOrderUserBackrollMapper.insert(obj);
    }

    public List<BonusOrderUserBackroll> getList(Long bonusPoolId) {
        LambdaQueryWrapper<BonusOrderUserBackroll> queryWrapper = new QueryWrapper<BonusOrderUserBackroll>().lambda();
        queryWrapper.gt(BonusOrderUserBackroll::getId, 0)
                .eq(BonusOrderUserBackroll::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (bonusPoolId != null) {
            queryWrapper.eq(BonusOrderUserBackroll::getBonusPoolId,bonusPoolId);
        }
        queryWrapper.orderByAsc(BonusOrderUserBackroll::getId);
        queryWrapper.last("limit 1000");
        //Page<BonusOrderUserBackroll> page = new Page<>(1, 200);
//        Page<BonusOrderUserBackroll> bonusOrderUserBackrollPage = bonusOrderUserBackrollMapper.selectPage(page, queryWrapper);
//        return bonusOrderUserBackrollPage.getRecords();
        List<BonusOrderUserBackroll> bonusOrderUserBackrolls = bonusOrderUserBackrollMapper.selectList(queryWrapper);
        return bonusOrderUserBackrolls;
    }

    public void deleteById(long id) {
        bonusOrderUserBackrollMapper.deleteById(id);
    }

}
