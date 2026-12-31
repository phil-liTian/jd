package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.DiscardStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusHistoryWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.ConsBonusHistoryMapper;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.pojo.Consume;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-24
 */
@Repository
public class ConsBonusHistoryRepository extends ServiceImpl<ConsBonusHistoryMapper, ConsBonusHistory> {

    @Resource
    private ConsBonusHistoryMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ConsBonusHistory consBonusHistory) {
        return mapper.insert(consBonusHistory) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(ConsBonusHistory consBonusHistory) {
        return mapper.updateById(consBonusHistory) == 1;
    }

    public long selectWrapperCount(ConsBonusHistoryPageQueryParam param) {
        return mapper.selectWrapperCount(param);
    }

    public List<ConsBonusHistoryWrapper> selectWrapperList(ConsBonusHistoryPageQueryParam param) {
        return mapper.selectWrapperList(param);
    }

    public ConsBonusHistory selectById(Long id) {
        return mapper.selectById(id);
    }

    public ConsBonusHistory selectOneByTradeId(Long groupId, Long projectId, String tradeId) {
        return mapper.selectOneByTradeId(groupId, projectId, tradeId);
    }


    public List<ConsBonusHistory> getProjectIdTradeIds(Long projectId, List<String> tradeIds) {
        if (CollectionUtils.isEmpty(tradeIds)) {
            return new ArrayList<>();
        }
        LambdaQueryWrapper<ConsBonusHistory> queryWrapper = new QueryWrapper<ConsBonusHistory>().lambda();
        queryWrapper.eq(ConsBonusHistory::getProjectId, projectId)
                .in(ConsBonusHistory::getTradeId, tradeIds)
                .eq(ConsBonusHistory::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(ConsBonusHistory::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode());
        queryWrapper.select(ConsBonusHistory::getId,
                ConsBonusHistory::getBonus,
                ConsBonusHistory::getShopName,
                ConsBonusHistory::getUserId,
                ConsBonusHistory::getTradeId,
                ConsBonusHistory::getShopId,
                ConsBonusHistory::getCommericalTypeId,
                ConsBonusHistory::getCommericalTypeName,
                ConsBonusHistory::getTradeTime,
                ConsBonusHistory::getAmount,
                ConsBonusHistory::getTradeSerialNo,
                ConsBonusHistory::getProjectId);

        var list = mapper.selectList(queryWrapper);
        return list;
    }
}
