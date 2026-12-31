package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.*;
import com.jd.mallcoo.crm.mp.repository.dao.BusinessPoolMapper;
import com.jd.mallcoo.crm.pojo.BusinessPool;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@Repository
public class BusinessPoolRepository extends ServiceImpl<BusinessPoolMapper, BusinessPool> {
    @Resource
    private BusinessPoolMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(BusinessPool businessPool) {
        return mapper.insert(businessPool) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BusinessPool businessPool) {
        return mapper.updateById(businessPool) == 1;
    }

    public List<BonusPoolSimple> selectBonusPoolPage(BonusPoolPageParam param) {
        return mapper.selectBonusPoolPage(param);
    }

    public long countBonusPoolPage(BonusPoolPageParam param) {
        return mapper.countBonusPoolPage(param);
    }

    public BonusPoolSimple selectBonusPoolById(Long groupId, Long projectId, Long bonusPoolId) {
        return mapper.selectBonusPoolById(groupId, projectId, bonusPoolId);
    }

    public BusinessPool selectById(Long id) {
        return mapper.selectById(id);
    }

    public boolean isExistByName(Long groupId, String name) {
        return mapper.isExistByName(groupId, name);
    }

    public long countSimpleBusinessPool(BusinessPoolPageParam param) {
        return mapper.countSimpleBusinessPool(param);
    }

    public BusinessPoolWrapper selectWrapperByPrimaryKey(Long id) {
        return mapper.selectWrapperByPrimaryKey(id);
    }

    public List<BusinessPoolDataSimple> selectSimpleBusinessPools(BusinessPoolPageParam param) {
        return mapper.selectSimpleBusinessPools(param);
    }

    public List<BusinessPoolSimple> selectSimpleBusinessPoolsByGroupId(Long groupId) {
        return mapper.selectSimpleBusinessPoolsByGroupId(groupId);
    }

    public List<BusinessPoolSimple2> selectSimple2BusinessPoolsByGroupId(Long groupId, Long projectId) {
        return mapper.selectSimple2BusinessPoolsByGroupId(groupId, projectId);
    }

    public long selectCountIncludeCardLevelAndBonus(BusinessPoolPageQuery2Param param) {
        return mapper.selectCountIncludeCardLevelAndBonus(param);
    }

    public List<BusinessPoolDataWrapper2> selectListIncludeCardLevelAndBonus(BusinessPoolPageQuery2Param param) {
        return mapper.selectListIncludeCardLevelAndBonus(param);
    }

    public BusinessPoolWrapper selectWrapperByProjectId(Long projectId, Integer businessPoolType) {
        return mapper.selectWrapperByProjectId(projectId, businessPoolType);
    }

    public List<BusinessPool> selectByIds(List<Long> businessPoolIds) {
        return mapper.selectByIds(businessPoolIds);
    }
}
