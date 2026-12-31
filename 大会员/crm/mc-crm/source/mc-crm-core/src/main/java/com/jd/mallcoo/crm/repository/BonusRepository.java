package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.domain.BonusNotSumBonusEntity;
import com.jd.mallcoo.crm.domain.UserBonusUserInfoEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.Bonus;
import com.jd.mallcoo.crm.pojo.Member;
import com.jd.mallcoo.crm.pojo.ProjectExpireBonus;
import com.jd.mallcoo.crm.repository.dao.BonusMapper;
import org.apache.ibatis.annotations.Param;
import org.springframework.stereotype.Repository;
import org.springframework.transaction.annotation.Transactional;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class BonusRepository extends ServiceImpl<BonusMapper, Bonus> {
    @Resource
    private BonusMapper bonusMapper;

    /**
     * 积分查询
     *
     * @param groupId
     * @param bonusPoolId
     * @param userId
     * @return
     */
    public Bonus getBonus(long groupId, long bonusPoolId, long userId) {
        QueryWrapper<Bonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(Bonus::getGroupId, groupId)
                .eq(Bonus::getBonusPoolId, bonusPoolId)
                .eq(Bonus::getUserId, userId)
                .eq(Bonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return bonusMapper.selectOne(queryWrapper);
    }

    /**
     * 积分查询
     *
     * @param bonusPoolId
     * @param userId
     * @return
     */
    public Bonus getUserBonus(long bonusPoolId, long userId) {
        QueryWrapper<Bonus> queryWrapper = new QueryWrapper<>();
        queryWrapper.lambda()
                .eq(Bonus::getBonusPoolId, bonusPoolId)
                .eq(Bonus::getUserId, userId)
                .eq(Bonus::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return bonusMapper.selectOne(queryWrapper);
    }

    /**
     * 积分查询
     *
     * @param bonusId
     * @return
     */
    public Bonus getBonusById(long bonusId) {
        return bonusMapper.selectById(bonusId);
    }

    /**
     * 积分更新
     *
     * @param bonus
     * @return
     */
//    public int updateBonusById(Bonus bonus) {
//        return bonusMapper.updateById(bonus);
//    }
    public Boolean addOne(Bonus bonus) {
        return bonusMapper.insert(bonus) == 1;
    }

    public Bonus selectBonusByUserIdBonusPoolId(Long groupId, Long bonusPoolId, Long userId) {
        return bonusMapper.selectBonusByUserIdBonusPoolId(groupId, bonusPoolId, userId);
    }

    @Transactional(rollbackFor = Exception.class)
    public boolean updateMemberBonus(Long groupId, Long bonusPoolId, Long userId, BigDecimal bonusClear, LocalDateTime currentTime) {
        Bonus bonusObj = bonusMapper.selectBonusByUserIdBonusPoolId(groupId, bonusPoolId, userId);
        if (bonusObj == null) {
            return false;
        }
        if (bonusObj.getBonus().compareTo(bonusClear) == -1) {
            return false;
        }
//        var myBonus = bonusObj.getBonus().subtract(bonusClear);
//        bonusObj.setBonus(myBonus);
//        bonusObj.setUpdateTime(currentTime);

        var res = bonusMapper.updateBonus(bonusObj.getId(), new BigDecimal("-" + bonusClear.toString()), null);
        if ((res > 0)) {
            return true;
        } else {
            return false;
        }
    }

    /**
     * 修改积分
     *
     * @param id
     * @param bonus
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public int updateBonus(Long id, BigDecimal bonus, BigDecimal lowerLimit) {
        return bonusMapper.updateBonus(id, bonus, lowerLimit);
    }

    /**
     * 修改积分和总积分
     *
     * @param id
     * @param bonus
     * @param totalBonus
     * @return
     */
    //@Transactional(rollbackFor = Exception.class)
    public int updateBonusAndTotalBonus(Long id, BigDecimal bonus, BigDecimal totalBonus, BigDecimal lowerLimit) {
        return bonusMapper.updateBonusAndTotalBonus(id, bonus, totalBonus, lowerLimit);
    }

    public long getMaxId(Long groupId, Long bonusPoolId) {
        LambdaQueryWrapper<Bonus> queryWrapper = new QueryWrapper<Bonus>().lambda();
        queryWrapper.eq(Bonus::getGroupId, groupId)
                .eq(Bonus::getBonusPoolId, bonusPoolId);
        queryWrapper.orderByDesc(Bonus::getId);
        queryWrapper.select(Bonus::getId);
        queryWrapper.last("limit 1");
        List<Bonus> list = bonusMapper.selectList(queryWrapper);

//        Page<Bonus> page = new Page<>(1, 1);
//        Page<Bonus> page1 = bonusMapper.selectPage(page, queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            return list.get(0).getId();
        }
        return (long) 0;
    }

    public long getMinid(Long groupId, Long bonusPoolId) {
        LambdaQueryWrapper<Bonus> queryWrapper = new QueryWrapper<Bonus>().lambda();
        queryWrapper.eq(Bonus::getGroupId, groupId)
                .eq(Bonus::getBonusPoolId, bonusPoolId);
        queryWrapper.orderByAsc(Bonus::getId);
        queryWrapper.select(Bonus::getId);
//        Page<Bonus> page = new Page<>(1, 1);
//        Page<Bonus> page1 = bonusMapper.selectPage(page, queryWrapper);
        queryWrapper.last("limit 1");
        List<Bonus> list = bonusMapper.selectList(queryWrapper);
        if (!CollectionUtils.isEmpty(list)) {
            return list.get(0).getId();
        }
        return (long) 0;
    }

    public long maxId() {
        Long max = bonusMapper.selectMaxId();
        if (max == null) {
            return 0;
        }
        return max.longValue();
    }

    public long minId() {
        Long min = bonusMapper.selectMinId();
        if (min == null) {
            return 0;
        }
        return min.longValue();
    }

    public long minId(Long bonusPoolId) {
        Long min = bonusMapper.selectBonusPoolMinId(bonusPoolId);
        if (min == null) {
            return 0;
        }
        return min.longValue();
    }

    public long maxId(Long bonusPoolId) {
        Long max = bonusMapper.selectBonusPoolMaxId(bonusPoolId);
        if (max == null) {
            return 0;
        }
        return max.longValue();
    }

    public List<BonusNotSumBonusEntity> selectBonusNotSumBonus(long startId, long endId, Long bonusPoolId) {
        return bonusMapper.selectBonusNotSumBonus(startId, endId, bonusPoolId);
    }

    public List<Bonus> getBonusGt0(Long bonusPoolId, long minId, long maxId) {
        LambdaQueryWrapper<Bonus> queryWrapper = new QueryWrapper<Bonus>().lambda();
        queryWrapper.eq(Bonus::getBonusPoolId, bonusPoolId)
                .gt(Bonus::getBonus, 0)
                .gt(Bonus::getId, minId)
                .le(Bonus::getId, maxId)
                .eq(Bonus::getBizStatus, BizStatusEnum.NORMAL);
        List<Bonus> list = bonusMapper.selectList(queryWrapper);
        return list;
    }

    public List<Bonus> selectBonusClearList(Long bonusPoolId, long startId, long endId, LocalDateTime expireTime) {
        List<Bonus> listBonus = bonusMapper.selectBonusClearList(bonusPoolId, startId, endId, expireTime);
        return listBonus;
    }

    /**
     * 此方法是查询用户预清零积分使用
     *
     * @param startId
     * @param endId
     * @param groupId
     * @param bonusPoolId
     * @return
     */
    public List<UserBonusUserInfoEntity> selectUserPreClearBonusList(long startId, long endId, Long groupId, Long bonusPoolId) {
        return bonusMapper.selectUserPreClearBonusList(startId, endId, groupId, bonusPoolId);
    }

    public void deleteBonus(Long userId) {
        LambdaUpdateWrapper<Bonus> updateWrapper = new LambdaUpdateWrapper<Bonus>()
                .eq(Bonus::getUserId, userId)
                .set(Bonus::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(Bonus::getUpdater, "会员注销");
        bonusMapper.update(null, updateWrapper);
    }
}
