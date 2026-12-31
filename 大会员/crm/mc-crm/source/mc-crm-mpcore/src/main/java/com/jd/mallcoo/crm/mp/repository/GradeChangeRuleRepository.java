package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.GradeChangeRuleWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.GradeChangeRuleMapper;
import com.jd.mallcoo.crm.pojo.GradeChangeRule;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-24
 */
@Repository
public class GradeChangeRuleRepository extends ServiceImpl<GradeChangeRuleMapper, GradeChangeRule> {

    @Resource
    private GradeChangeRuleMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(GradeChangeRule gradeChangeRule) {
        return mapper.insert(gradeChangeRule) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(GradeChangeRule gradeChangeRule) {
        return mapper.updateById(gradeChangeRule) == 1;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insertBatch(List<GradeChangeRule> rules) {
        return this.saveOrUpdateBatch(rules);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateBatch(List<GradeChangeRule> rules) {
        return this.updateBatchById(rules);
    }

    public List<GradeChangeRuleWrapper> selectByMemberPoolId(Long memberPoolId) {
        return mapper.selectByMemberPoolId(memberPoolId);
    }

    public GradeChangeRule selectById(Long id) {
        return mapper.selectById(id);
    }
}
