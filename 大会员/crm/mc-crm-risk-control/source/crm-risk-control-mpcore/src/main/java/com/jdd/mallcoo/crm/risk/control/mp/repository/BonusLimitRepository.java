package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.BonusLimit;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.BonusLimitMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author gelian
 * @date 2020/9/7 11:14
 */
@Repository
public class BonusLimitRepository extends ServiceImpl<BonusLimitMapper, BonusLimit> {

    @Resource
    private BonusLimitMapper mapper;

    @Autofill
    public boolean insert(BonusLimit bonusLimit) {
        return super.save(bonusLimit);
    }

    @Override
    @Autofill(type = AutofillTypeEnum.UPDATE)
    public boolean updateById(BonusLimit bonusLimit) {
        return super.updateById(bonusLimit);
    }

    /**
     * 获取指定项目对应的积分上限规则列表
     *
     * @param projectId 项目ID
     * @return
     */
    public List<BonusLimit> getListByProject(Long projectId) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("project_id", projectId);
        columnMap.put("biz_status", BizStatusEnum.NORMAL.getCode());
        return mapper.selectByMap(columnMap);
    }
}
