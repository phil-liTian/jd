package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusClearRemindInformMapper;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 积分清零提醒仓储
 *
 * @author gelian
 * @date 2020/9/4 15:36
 */
@Repository
public class BonusClearRemindInformRepository extends ServiceImpl<BonusClearRemindInformMapper, BonusClearRemindInform> {

    @Resource
    private BonusClearRemindInformMapper mapper;

    @AutoFill
    public boolean insert(BonusClearRemindInform bonusClearRemind) {
        return super.save(bonusClearRemind);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusClearRemindInform bonusClearRemind) {
        return super.updateById(bonusClearRemind);
    }

    /**
     * 获取指定积分池的积分清零提醒规则配置
     *
     * @param groupId     集团ID
     * @param bonusPoolId 积分池ID
     * @param bcrtype     清零提醒类型
     * @return
     */
    public BonusClearRemindInform getDetailByBonusPool(Long groupId, Long bonusPoolId,Long projectId, Integer bcrtype) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("group_id", groupId);
        columnMap.put("project_id", projectId);
        columnMap.put("bonus_pool_id", bonusPoolId);
        columnMap.put("bcrtype", bcrtype);
        List<BonusClearRemindInform> list = mapper.selectByMap(columnMap);
        if (CollectionUtils.isEmpty(list)) {
            return null;
        }
        return list.get(0);
    }
}
