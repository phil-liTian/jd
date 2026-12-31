package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.mp.repository.dao.GradeRecordMapper;
import com.jd.mallcoo.crm.pojo.GradeRecord;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-14
 */
@Repository
public class GradeRecordRepository extends ServiceImpl<GradeRecordMapper, GradeRecord> {

    @Resource
    private GradeRecordMapper mapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public int insert(GradeRecord gradeRecord) {
        return mapper.insert(gradeRecord);
    }

    public long selectSimpleCount(GradeRecordSimplePageQueryParam param) {
        return mapper.selectSimpleCount(param);
    }

    public List<GradeRecordSimple> selectSimpleList(GradeRecordSimplePageQueryParam param) {
        return mapper.selectSimpleList(param);
    }
}
