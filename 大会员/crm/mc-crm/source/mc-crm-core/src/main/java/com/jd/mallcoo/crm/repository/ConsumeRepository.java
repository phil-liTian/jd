package com.jd.mallcoo.crm.repository;

import cn.hutool.core.collection.CollUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.DiscardStatusEnum;
import com.jd.mallcoo.crm.pojo.ConsBonusHistory;
import com.jd.mallcoo.crm.pojo.Consume;
import com.jd.mallcoo.crm.repository.dao.ConsBonusHistoryMapper;
import com.jd.mallcoo.crm.repository.dao.ConsumeMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.Objects;
import java.util.Optional;
import java.util.stream.Collectors;

@Repository
public class ConsumeRepository extends ServiceImpl<ConsumeMapper, Consume> {
    @Resource
    private ConsumeMapper consumeMapper;
    @Resource
    private ConsBonusHistoryMapper consBonusHistoryMapper;

    public List<Consume> getListByTradeIDs(Long pid, List<String> consumerefidlist) {
        LambdaQueryWrapper<Consume> queryWrapper = new QueryWrapper<Consume>().lambda();
        queryWrapper.eq(Consume::getProjectId, pid)
                .in(Consume::getTradeId, consumerefidlist)
                .eq(Consume::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .eq(Consume::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return consumeMapper.selectList(queryWrapper);
    }

    public Consume GetOneByShopIdRefID(Long projectID, Long shopID, String refID) {
        List<Consume> consumes = consumeMapper.GetOneByShopIdRefID(projectID, shopID, refID);
        if (CollUtil.isEmpty(consumes)) {
            return null;
        }

        return getConsumeWithAuditStatus(projectID, consumes);
    }

    private Consume getConsumeWithAuditStatus(Long projectID, List<Consume> consumes) {
        List<String> tradeIds = consumes.stream().map(Consume::getTradeId).collect(Collectors.toList());
        if (CollUtil.isEmpty(tradeIds)) {
            return null;
        }
        ConsBonusHistory consBonusHistory = consBonusHistoryMapper.selectOneByTradeIds(projectID, tradeIds);
        if (consBonusHistory == null) {
            return null;
        }
        String tradeId = consBonusHistory.getTradeId();
        Optional<Consume> consumeOpt = consumes.stream().filter(t -> Objects.equals(t.getTradeId(), tradeId)).findFirst();
        return consumeOpt.orElse(null);
    }

    public boolean updateOne(Consume consume) {

        return consumeMapper.updateById(consume) == 1;
    }

    public boolean insertOne(Consume consume) {
        return consumeMapper.insert(consume) == 1;
    }

    public Consume GetConsumeByShopId(Long projectID, Long shopID, String tradeNo) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopId(projectID, shopID, tradeNo);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopCode(Long projectID, String shopCode, String tradeNo) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopCode(projectID, shopCode, tradeNo);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopIdAndAmount(Long projectID, Long shopID, BigDecimal amount, LocalDateTime tradeTime) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopIdAndAmount(projectID, shopID, amount, tradeTime);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopCodeAndAmount(Long projectID, String shopCode, BigDecimal amount, LocalDateTime tradeTime) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopCodeAndAmount(projectID, shopCode, amount, tradeTime);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopIdOrShopCodeAndAmountAndDviceId(Long projectID, Long shopId, String shopCode, BigDecimal amount, LocalDateTime tradeTime, String deviceId) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopIdOrShopCodeAndAmountAndDviceId(projectID, shopId, shopCode, amount, tradeTime, deviceId);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopIdAndAmountAndDviceId(Long projectID, Long shopID, BigDecimal amount, LocalDateTime tradeTime, String deviceId) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopIdAndAmountAndDviceId(projectID, shopID, amount, tradeTime, deviceId);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopCodeAndAmountAndDviceId(Long projectID, String shopCode, BigDecimal amount, LocalDateTime tradeTime, String deviceId) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopCodeAndAmountAndDviceId(projectID, shopCode, amount, tradeTime, deviceId);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopIdAndAmountAndTradeSerialNo(Long projectID, Long shopID, BigDecimal amount, LocalDateTime tradeTime, String tradeSerialNo) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopIdAndAmountAndTradeSerialNo(projectID, shopID, amount, tradeTime, tradeSerialNo);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopCodeAndAmountAndTradeSerialNo(Long projectID, String shopCode, BigDecimal amount, LocalDateTime tradeTime, String tradeSerialNo) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopCodeAndAmountAndTradeSerialNo(projectID, shopCode, amount, tradeTime, tradeSerialNo);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopIdAndAmountAndConsBonusOriginAndUserId(Long projectID, Long shopID, BigDecimal amount, LocalDateTime tradeTime, Integer consBonusOrigin, Long userId) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopIdAndAmountAndConsBonusOriginAndUserId(projectID, shopID, amount, tradeTime, consBonusOrigin, userId);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public Consume GetConsumeByShopCodeAndAmountAndConsBonusOriginAndUserId(Long projectID, String shopCode, BigDecimal amount, LocalDateTime tradeTime, Integer consBonusOrigin, Long userId) {
        List<Consume> consumes = consumeMapper.GetConsumeByShopCodeAndAmountAndConsBonusOriginAndUserId(projectID, shopCode, amount, tradeTime, consBonusOrigin, userId);
        return getConsumeWithAuditStatus(projectID, consumes);
    }

    public List<Consume> getConsumeList(Long shopId, BigDecimal amount, Integer channel, LocalDateTime tradeStartTime, LocalDateTime tradeEndTime) {
        LambdaQueryWrapper<Consume> query = new LambdaQueryWrapper<Consume>()
                .eq(Consume::getShopId, shopId)
                .eq(Consume::getAmount, amount)
                .eq(Consume::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .ne(Consume::getConsBonusorigin, channel)
                .ge(Consume::getTradeTime, tradeStartTime)
                .lt(Consume::getTradeTime, tradeEndTime);

        return consumeMapper.selectList(query);
    }


    /**
     * 获取消费-根据ProjectID&&TradeID
     *
     * @param projectId
     * @param tradeId
     * @param statusEnum
     * @return
     */
    public Consume getConsumeByProjectIDAndTradeID(Long projectId, String tradeId, BizStatusEnum statusEnum) {
        LambdaQueryWrapper<Consume> queryWrapper = new QueryWrapper<Consume>().lambda();
        queryWrapper.eq(Consume::getProjectId, projectId)
                .eq(Consume::getTradeId, tradeId)
                .eq(Consume::getBizStatus, statusEnum.getCode())
                .eq(Consume::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .last("limit 1");
        return consumeMapper.selectOne(queryWrapper);
    }

    public Consume selectByProjectIdTradeId(Long groupId, Long projectId, String tradeId) {
        LambdaQueryWrapper<Consume> queryWrapper = new QueryWrapper<Consume>().lambda();
        queryWrapper
                .eq(Consume::getGroupId, groupId)
                .eq(Consume::getProjectId, projectId)
                .eq(Consume::getTradeId, tradeId)
                .eq(Consume::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(Consume::getDiscardStatus, DiscardStatusEnum.UN_DISCARD.getCode())
                .last("limit 1");
        return consumeMapper.selectOne(queryWrapper);
    }
}
