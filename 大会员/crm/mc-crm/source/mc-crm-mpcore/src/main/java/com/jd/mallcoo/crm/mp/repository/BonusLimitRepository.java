package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.BonusLimitMapper;
import com.jd.mallcoo.crm.pojo.BonusLimit;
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

    @AutoFill
    public boolean insert(BonusLimit bonusLimit) {
        return super.save(bonusLimit);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(BonusLimit bonusLimit) {
        return super.updateById(bonusLimit);
    }

    /**
     * 获取指定项目对应的积分上限规则列表
     *
     * @param groupId   集团ID
     * @param projectId 项目ID
     * @return
     */
    public List<BonusLimit> getListByProject(Long groupId, Long projectId) {
        Map<String, Object> columnMap = new HashMap<>();
        columnMap.put("group_id", groupId);
        columnMap.put("project_id", projectId);
        columnMap.put("biz_status", BizStatusEnum.NORMAL.getCode());
        return mapper.selectByMap(columnMap);
    }
}
