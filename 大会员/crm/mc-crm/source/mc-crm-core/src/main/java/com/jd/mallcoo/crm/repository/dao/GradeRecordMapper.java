package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.GradeRecord;
import org.apache.ibatis.annotations.Param;

import java.time.LocalDateTime;

public interface GradeRecordMapper extends BaseMapper<GradeRecord> {

    GradeRecord gradeRecord_Begin(@Param("memberPoolId") Long memberPoolId, @Param("userId") Long userId, @Param("createTime") LocalDateTime createTime);

    int updateMallCardIsInvalid(@Param("memberPoolId") Long memberPoolId, @Param("userId") Long userId, @Param("createTime") LocalDateTime createTime);

}