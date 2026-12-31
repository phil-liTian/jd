package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.ReturnBonusRuleMapper;
import com.jd.mallcoo.crm.pojo.ReturnBonusRule;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * @author gelian
 * @date 2020/9/8 10:28
 */
@Repository
public class ReturnBonusRuleRepository extends ServiceImpl<ReturnBonusRuleMapper, ReturnBonusRule> {

    @Resource
    private ReturnBonusRuleMapper mapper;

    /**
     * 获取指定积分池对应的消费积分规则配置数据
     *
     * @param groupId   集团ID
     * @param projectId 积分池ID
     * @return
     */
    public ReturnBonusRule selectOneByProject(Long groupId, Long projectId) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("group_id", groupId);
        columnMap.put("project_id", projectId);
        columnMap.put("is_delete", "0");
        List<ReturnBonusRule> list = mapper.selectByMap(columnMap);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ReturnBonusRule returnBonusRule) {
        return super.save(returnBonusRule);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(ReturnBonusRule returnBonusRule) {
        return super.updateById(returnBonusRule);
    }

    public ReturnBonusRule selectById(Long id) {
        return mapper.selectById(id);
    }
}
