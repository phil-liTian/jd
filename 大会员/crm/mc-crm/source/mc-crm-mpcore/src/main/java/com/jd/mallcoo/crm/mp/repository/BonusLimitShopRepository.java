package com.jd.mallcoo.crm.mp.repository;

import cn.hutool.core.util.ArrayUtil;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusLimitShopMapper;
import com.jd.mallcoo.crm.pojo.BonusLimitShop;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.lang.reflect.Field;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author gelian
 * @date 2020/9/7 11:21
 */
@Repository
public class BonusLimitShopRepository extends ServiceImpl<BonusLimitShopMapper, BonusLimitShop> {

    @Resource
    private BonusLimitShopMapper mapper;

    @AutoFill
    public boolean insert(BonusLimitShop bonusLimitShop) {
        return super.save(bonusLimitShop);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusLimitShop bonusLimitShop) {
        return super.updateById(bonusLimitShop);
    }

    /**
     * 获取指定项目对应的积分上限（单商户）规则配置
     *
     * @param groupId
     * @param projectId
     * @return
     */
    public BonusLimitShop getByProjection(Long groupId, Long projectId) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("group_id", groupId);
        columnMap.put("project_id", projectId);
        columnMap.put("biz_status", BizStatusEnum.NORMAL.getCode());
        List<BonusLimitShop> list = mapper.selectByMap(columnMap);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }
}
