package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.BonusActionStatEnum;
import com.jd.mallcoo.crm.pojo.BonusActionStatistics;
import com.jd.mallcoo.crm.repository.dao.BonusActionStatisticsMapper;
import net.sf.jsqlparser.statement.select.Limit;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class BonusActionStatRepository {
    @Resource
    private BonusActionStatisticsMapper mapper;

    public int updateBonus(Long id, BigDecimal bonus) {
        BonusActionStatistics entity = new BonusActionStatistics();
        entity.setStatBonus(bonus);
        entity.setId(id);
        return mapper.updateById(entity);
    }

    public int updateBonusAndIncCount(Long id, BigDecimal bonus, Integer count) {
        return mapper.updateBonusAndIncCount(id, bonus, count);
    }

    public int incBonusAndIncCount(Long id, BigDecimal inc_bonus, Integer inc_count) {
        return mapper.incBonusAndIncCount(id, inc_bonus, inc_count);
    }

    public BonusActionStatistics getProjectUserStat(Long userId, Long projectId, BonusActionEnum bonusAction,
                                                    LocalDate statDate, BonusActionStatEnum statEnum) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getUserId, userId)
                .eq(BonusActionStatistics::getProjectId, projectId)
                .eq(BonusActionStatistics::getBonusAction, bonusAction)
                .eq(BonusActionStatistics::getStatDate, statDate)
                .eq(BonusActionStatistics::getStatisticType, statEnum)
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }


    public BonusActionStatistics getShopIdAndProjectId(Long shopId, Long projectId, LocalDate statDate) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getShopId, shopId)
                .eq(BonusActionStatistics::getProjectId, projectId)
                .eq(BonusActionStatistics::getStatDate, statDate)
                .eq(BonusActionStatistics::getStatisticType, BonusActionStatEnum.SHOP_DAY);
        List<BonusActionStatistics> list = mapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }

    public BonusActionStatistics getShopUserStat(Long userId, Long projectId, Long shopId, LocalDate statDate, BonusActionStatEnum statEnum) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getUserId, userId)
                .eq(BonusActionStatistics::getShopId, shopId)
                .eq(BonusActionStatistics::getProjectId, projectId)
                .eq(BonusActionStatistics::getStatDate, statDate)
                .eq(BonusActionStatistics::getStatisticType, statEnum);
        List<BonusActionStatistics> list = mapper.selectList(queryWrapper);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }

    public List<BonusActionStatistics> GetProjectDateStaticList(long projectID, LocalDateTime bonusTime) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getProjectId, projectID)
                .eq(BonusActionStatistics::getStatDate, bonusTime.toLocalDate())
                .eq(BonusActionStatistics::getStatisticType, BonusActionStatEnum.PROJECT_ALL.getCode())
                .eq(BonusActionStatistics::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(queryWrapper);
    }

    public BonusActionStatistics GetProjectDateStatic(long projectID, BonusActionEnum bonusActionEnum, LocalDateTime bonusTime) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getProjectId, projectID)
                .eq(BonusActionStatistics::getStatDate, bonusTime.toLocalDate())
                .eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode())
                .eq(BonusActionStatistics::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public BonusActionStatistics GetProjectUserDateStatic(long userID, long projectID, BonusActionEnum bonusActionEnum, LocalDateTime bonusTime) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper.eq(BonusActionStatistics::getUserId, userID)
                .eq(BonusActionStatistics::getProjectId, projectID)
                .eq(BonusActionStatistics::getStatDate, bonusTime.toLocalDate())
                .eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode())
                .eq(BonusActionStatistics::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public BonusActionStatistics GetBonusActionStatic(long projectID, long shopID, long userID, LocalDate bonusTime, BonusActionStatEnum bonusActionStatEnum, BonusActionEnum bonusActionEnum) {
        LambdaQueryWrapper<BonusActionStatistics> queryWrapper = new QueryWrapper<BonusActionStatistics>().lambda();
        queryWrapper = queryWrapper.eq(BonusActionStatistics::getProjectId, projectID)
                .eq(BonusActionStatistics::getStatDate, bonusTime)
                .eq(BonusActionStatistics::getStatisticType, bonusActionStatEnum.getCode())
                .eq(BonusActionStatistics::getBizStatus, BizStatusEnum.NORMAL.getCode());

        switch (bonusActionStatEnum) {
            //商场全部统计
            case PROJECT_ALL:
                break;
            //商场日统计
            case PROJECT_DAY:
                //queryWrapper=queryWrapper.eq(BonusActionStatistics::getStatisticType, bonusActionStatEnum);
                break;
            //商场用户日统计
            case PROJECT_USER_DAY:
                queryWrapper = queryWrapper.eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode());
                //项目用户月统计
            case PROJECT_USER_MONTH:
                queryWrapper = queryWrapper.eq(BonusActionStatistics::getUserId, userID).eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode());
                break;
            //商户日统计
            case SHOP_DAY:
                queryWrapper = queryWrapper.eq(BonusActionStatistics::getShopId, shopID).eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode());
                break;
            //商户用户日统计
            case SHOP_USER_DAY:
                //商户用户月统计
            case SHOP_USER_MONTH:
                queryWrapper = queryWrapper.eq(BonusActionStatistics::getShopId, shopID)
                        .eq(BonusActionStatistics::getUserId, userID).eq(BonusActionStatistics::getBonusAction, bonusActionEnum.getCode());
                break;
            default:
                return null;

        }
        queryWrapper.last("limit 1");
        return mapper.selectOne(queryWrapper);
    }

    public boolean insert(BonusActionStatistics model) {
        return mapper.insert(model) == 1;
    }
}
