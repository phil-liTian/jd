package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.domain.GradeConditionShopEntity;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.GradeConditionShop;
import com.jd.mallcoo.crm.repository.dao.GradeConditionShopMapper;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class GradeConditionShopRepository {
    @Resource
    private GradeConditionShopMapper gradeConditionShopMapper;

    public List<GradeConditionShop> GetGradeConditionShopList(Long gradeConditionId) {
        LambdaQueryWrapper<GradeConditionShop> queryWrapper = new QueryWrapper<GradeConditionShop>().lambda();
        queryWrapper.eq(GradeConditionShop::getGradeConditionId, gradeConditionId);
        queryWrapper.eq(GradeConditionShop::getBizStatus, BizStatusEnum.NORMAL.getCode());
        List<GradeConditionShop> list = gradeConditionShopMapper.selectList(queryWrapper);
        return list;


    }

    /**
     * 返回list 返回结果包含ProjectID
     * @param gradeConditionId
     * @return
     */
    public List<GradeConditionShopEntity> GradeConditionShopList(Long gradeConditionId) {
        List<GradeConditionShopEntity> gradeConditionShopEntities = gradeConditionShopMapper.GradeConditionShopList(gradeConditionId);
        return gradeConditionShopEntities;
    }

    /**
     * 返回list 返回结果包含ProjectID
     * @param gradeConditionId
     * @return
     */
    public List<GradeConditionShopEntity> GradeConditionShopList2(Long gradeConditionId) {
        List<GradeConditionShopEntity> gradeConditionShopEntities = gradeConditionShopMapper.GradeConditionShopList2(gradeConditionId);
        return gradeConditionShopEntities;
    }
}
