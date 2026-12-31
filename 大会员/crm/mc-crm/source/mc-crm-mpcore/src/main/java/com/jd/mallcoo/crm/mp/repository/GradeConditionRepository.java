package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.repository.dao.GradeConditionMapper;
import com.jd.mallcoo.crm.pojo.GradeCondition;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-24
 */
@Service
public class GradeConditionRepository extends ServiceImpl<GradeConditionMapper, GradeCondition> {

    @Resource
    private GradeConditionMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(GradeCondition gradeCondition){
        return mapper.insert(gradeCondition) == 1;
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(GradeCondition gradeCondition){
        return mapper.updateById(gradeCondition) == 1;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insertBatch(List<GradeCondition> gradeConditions){
        return super.saveOrUpdateBatch(gradeConditions);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateBatch(List<GradeCondition> gradeConditions){
        return this.updateBatchById(gradeConditions);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean saveOrUpdateBatch(List<GradeCondition> gradeConditions){
        return super.saveOrUpdateBatch(gradeConditions);
    }

    public List<GradeCondition> selectByRuleId(Long ruleId){
        QueryWrapper<GradeCondition> query = new QueryWrapper<>();
        query.eq("grade_change_rule_id", ruleId);
        query.eq("biz_status", BizStatusEnum.NORMAL.getCode());
        return mapper.selectList(query);
    }
}
