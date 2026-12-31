package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.jd.mallcoo.crm.mp.domain.GetGradeCommentConfigListParam;
import com.jd.mallcoo.crm.mp.domain.GetGradeWhiteListPageParam;
import com.jd.mallcoo.crm.pojo.GradeCommentConfig;
import com.jd.mallcoo.crm.pojo.GradeWhiteList;
import org.apache.ibatis.annotations.Param;

/**
 * @author wangchongfei
 * @date 2023-11-23
 */
public interface GradeCommentConfigMapper extends BaseMapper<GradeCommentConfig> {
    /**
     * 分页获取
     * @param page
     * @param param
     * @return
     */
    IPage<GradeCommentConfig> selectPage(IPage<GradeCommentConfig> page, @Param("param") GetGradeCommentConfigListParam param);
}
