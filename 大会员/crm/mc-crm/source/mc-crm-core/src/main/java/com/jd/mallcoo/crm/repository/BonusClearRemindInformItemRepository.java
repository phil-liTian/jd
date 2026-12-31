package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInformItem;
import com.jd.mallcoo.crm.repository.dao.BonusClearRemindInformItemMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusClearRemindInformItemRepository {
    @Resource
    private BonusClearRemindInformItemMapper bonusClearRemindInformItemMapper;

    public List<BonusClearRemindInformItem> getBonusClearRemindInformItem(long bcriId) {
        LambdaQueryWrapper<BonusClearRemindInformItem> queryWrapper = new QueryWrapper<BonusClearRemindInformItem>().lambda();
        queryWrapper.eq(BonusClearRemindInformItem::getBcriId, bcriId)
                .eq(BonusClearRemindInformItem::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<BonusClearRemindInformItem> list = bonusClearRemindInformItemMapper.selectList(queryWrapper);
        return list;
    }
}
