package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.pojo.GradeWhiteList;
import org.apache.ibatis.annotations.Param;

/**
 * @author yuanchengman
 * @date 2023-02-13
 */
public interface GradeWhiteListMapper extends BaseMapper<GradeWhiteList> {
    IPage<GradeWhiteList> selectPage(IPage<GradeWhiteList> page, @Param("param") GetGradeWhiteListPageParam param);
}
