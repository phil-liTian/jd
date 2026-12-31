package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.BonusLimitShop;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.BonusLimitShopMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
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

    @Autofill
    public boolean insert(BonusLimitShop bonusLimitShop) {
        return super.save(bonusLimitShop);
    }

    @Override
    @Autofill(type = AutofillTypeEnum.UPDATE)
    public boolean updateById(BonusLimitShop bonusLimitShop) {
        return super.updateById(bonusLimitShop);
    }

    /**
     * 获取指定项目对应的积分上限（单商户）规则配置
     *
     * @param projectId
     * @return
     */
    public BonusLimitShop getByProjectId(Long projectId) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("project_id", projectId);
        columnMap.put("biz_status", BizStatusEnum.NORMAL.getCode());
        List<BonusLimitShop> list = mapper.selectByMap(columnMap);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }
}
