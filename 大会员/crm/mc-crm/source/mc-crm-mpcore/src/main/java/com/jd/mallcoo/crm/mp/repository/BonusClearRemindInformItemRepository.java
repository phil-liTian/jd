package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusClearRemindInformItemMapper;
import com.jd.mallcoo.crm.mp.repository.dao.BonusClearRemindInformMapper;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInformItem;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class BonusClearRemindInformItemRepository extends ServiceImpl<BonusClearRemindInformItemMapper,BonusClearRemindInformItem> {
    @Resource
    private BonusClearRemindInformItemMapper bonusClearRemindInformItemMapper;


    public List<BonusClearRemindInformItem> getBonusClearRemindInformItem(long bcriId) {
        LambdaQueryWrapper<BonusClearRemindInformItem> queryWrapper = new QueryWrapper<BonusClearRemindInformItem>().lambda();
        queryWrapper.eq(BonusClearRemindInformItem::getBcriId, bcriId)
                .eq(BonusClearRemindInformItem::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<BonusClearRemindInformItem> list = bonusClearRemindInformItemMapper.selectList(queryWrapper);
        return list;
    }

    public void delete(long bcriId) {
        LambdaQueryWrapper<BonusClearRemindInformItem> queryWrapper = new QueryWrapper<BonusClearRemindInformItem>().lambda();
        queryWrapper.eq(BonusClearRemindInformItem::getBcriId, bcriId);
        bonusClearRemindInformItemMapper.delete(queryWrapper);
    }
}