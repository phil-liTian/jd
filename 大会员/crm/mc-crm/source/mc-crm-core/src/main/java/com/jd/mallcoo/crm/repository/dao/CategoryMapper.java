package com.jd.mallcoo.crm.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.pojo.Category;
import org.apache.ibatis.annotations.Param;

/**
 * <p>
 * 业态 Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-09-09
 */
public interface CategoryMapper extends BaseMapper<Category> {

    Category selectMaxCodeByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

}
