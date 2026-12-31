package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.domain.BonusClearRuleWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import com.jd.mallcoo.crm.repository.dao.BonusClearRuleMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.temporal.ChronoUnit;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class BonusClearRuleRepository {
    @Resource
    private BonusClearRuleMapper bonusClearRuleMapper;


    //region 查询清零规则集合
    /**
     * 查询清零规则集合
     * @param bonusPoolId
     * @param currentTime1
     * @return
     */
    public List<BonusClearRule> getListAsync(long bonusPoolId, LocalDateTime currentTime1) {
        LambdaQueryWrapper<BonusClearRule> queryWrapper = new QueryWrapper<BonusClearRule>().lambda();
        queryWrapper.eq(BonusClearRule::getBonusPoolId, bonusPoolId)
                .eq(BonusClearRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByAsc(BonusClearRule::getClearTime);
        List<BonusClearRule> bonusClearRuleList = bonusClearRuleMapper.selectList(queryWrapper);
        LocalDateTime dtcurrentTime = LocalDateTime.now();
        LocalDateTime currentTime = dtcurrentTime.toLocalDate().atTime(0, 0, 0);
        //当前时间
        if (currentTime1 != null) {
            dtcurrentTime = currentTime1;
            currentTime = currentTime1.toLocalDate().atTime(0, 0, 0);
        }

        List<BonusClearRule> res = new ArrayList<>();
        if (bonusClearRuleList != null && bonusClearRuleList.size() > 0) {
            for (BonusClearRule bonusClearRuleObj : bonusClearRuleList) {
                var myValue = (int) bonusClearRuleObj.getClearYear();
                for (int i = 0; i <= myValue; i++) {
                    LocalDateTime dt2 = currentTime.plusYears(i);
                    var myBonusClearRule = SetBonusClearRule(bonusClearRuleObj, dt2);
                    res.add(myBonusClearRule);
                }
            }
        }
        LocalDateTime finalDtcurrentTime = dtcurrentTime;
        res = res.stream().filter(f -> f.getClearTime().isAfter(finalDtcurrentTime.plus(-1, ChronoUnit.MILLIS))).sorted(Comparator.comparing(BonusClearRule::getClearTime)).collect(Collectors.toList());
        return res;
    }
    //endregion

    //region 计算清零时间
    /**
     * 计算清零时间
     * @param t1
     * @param currentTime
     * @return
     */
    private BonusClearRule SetBonusClearRule(BonusClearRule t1, LocalDateTime currentTime)
    {
        BonusClearRule t = new BonusClearRule();

        //region t 赋值
        t.setBonusPoolId (t1.getBonusPoolId());
        t.setClearTime (t1.getClearTime());
        t.setClearEndTime (t1.getClearEndTime());
        t.setClearYear (t1.getClearYear());
        t.setId (t1.getId());
        t.setCreateTime (t1.getCreateTime());
        t.setGroupId (t1.getGroupId());
        t.setUpVersion(t1.getUpVersion());
        t.setBizStatus (t1.getBizStatus());
        t.setCreater (t1.getCreater());
        t.setCreaterId (t1.getCreaterId());
        t.setUpdateTime (t1.getUpdateTime());
        t.setUpdater (t1.getUpdater());
        t.setUpdaterId (t1.getUpdaterId());
        //endregion

        int days = t.getClearTime().getDayOfMonth();
        if (t.getClearTime().getMonth().getValue() == 2 && t.getClearTime().getDayOfMonth() == 29)
        {
            if ((currentTime.getYear() % 4 == 0 && currentTime.getYear() % 100 != 0) || currentTime.getYear() % 400 == 0)
            {

            }
            else
            {
                days = 28;
            }
        }

        LocalDateTime date =LocalDateTime.of(currentTime.getYear(),t.getClearTime().getMonth().getValue(),days,0,0,0); //new DateTime(currentTime.Year, t.ClearTime.Month, days);
        days = t.getClearTime().getDayOfMonth();
        t.setClearTime(date.toLocalDate().atTime(0,0,0));

        var endDays = t.getClearEndTime().getDayOfMonth();
        if (t.getClearEndTime().getMonth().getValue() == 2 && t.getClearEndTime().getDayOfMonth() == 29)
        {
            if (((t.getClearTime().getYear() - ((int) t.getClearYear()-1)) % 4 == 0 && (t.getClearTime().getYear() - ((int) t.getClearYear()-1)) % 100 != 0) || (t.getClearTime().getYear() - ((int) t.getClearYear()-1)) % 400 == 0)
            {

            }
            else
            {
                endDays = 28;
            }
        }

        t.setClearEndTime(LocalDateTime.of((t.getClearTime().getYear() - ((int) t.getClearYear()-1)), t.getClearEndTime().getMonth().getValue(), endDays,0,0,0));

        return t;
    }

    public List<BonusClearRuleWrapper> selectListBybusinessPoolId(Long groupId, Long projectId, Long bonusPoolId) {
        return bonusClearRuleMapper.selectListBybusinessPoolId(groupId, projectId, bonusPoolId);
    }

    //endregion
}
