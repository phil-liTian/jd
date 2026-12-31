package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimple;
import com.jd.mallcoo.crm.mp.domain.GradeRecordSimplePageQueryParam;
import com.jd.mallcoo.crm.pojo.GradeRecord;

import java.util.List;

public interface GradeRecordMapper extends BaseMapper<GradeRecord> {

    /**
     * 查询用户或会员的等级变更记录列表
     *
     * @param param 查询参数
     * @return
     */
    List<GradeRecordSimple> selectSimpleList(GradeRecordSimplePageQueryParam param);

    /**
     * 统计用户或会员的等级变更记录数量
     *
     * @param param 查询参数
     * @return
     */
    long selectSimpleCount(GradeRecordSimplePageQueryParam param);
}