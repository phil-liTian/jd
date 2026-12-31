package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.baomidou.mybatisplus.core.toolkit.Wrappers;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.GradeConditionShopMapper;
import com.jd.mallcoo.crm.pojo.GradeConditionShop;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class GradeConditionShopRepository extends ServiceImpl<GradeConditionShopMapper, GradeConditionShop> {

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insertBatch(List<GradeConditionShop> gradeConditionShops) {
        return super.saveOrUpdateBatch(gradeConditionShops);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateBatch(List<GradeConditionShop> gradeConditionShops) {
        return this.updateBatchById(gradeConditionShops);
    }

    public List<GradeConditionShop> getByMemberPoolId(Long memberPoolId) {
        LambdaQueryWrapper<GradeConditionShop> queryWrapper = new QueryWrapper<GradeConditionShop>()
                .lambda()
                .eq(GradeConditionShop::getMemberPoolId, memberPoolId)
                .eq(GradeConditionShop::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return super.list(queryWrapper);
    }

    public void deleteByConditionId(Long gradeConditionId) {
        UpdateWrapper<GradeConditionShop> update = Wrappers.update();
        update.lambda().eq(GradeConditionShop::getGradeConditionId, gradeConditionId)
                .eq(GradeConditionShop::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .set(GradeConditionShop::getBizStatus, BizStatusEnum.DELETED.getCode());
        super.update(null, update);
    }
}
