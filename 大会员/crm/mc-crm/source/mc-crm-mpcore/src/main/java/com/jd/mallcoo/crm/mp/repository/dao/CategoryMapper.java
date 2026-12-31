package com.jd.mallcoo.crm.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jd.mallcoo.crm.mp.domain.CategoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CategoryWrapper;
import com.jd.mallcoo.crm.pojo.Category;
import org.apache.ibatis.annotations.Param;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/9 15:21
 */
public interface CategoryMapper extends BaseMapper<Category> {
    Category selectByName(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("parentId") Integer parentId, @Param("name") String name);

    Category selectByThirdCategoryId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("thirdCategoryId") String thirdCategoryId);

    Category selectMaxCodeByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

    Category selectMaxCodeByGroupIdProjectIdParentCode(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("parentCode") Integer parentCode);

    Category selectByParentId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("parentId") Integer parentId);

    List<Category> selectListByParentId(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("parentId") Integer parentId);

    long selectPageCount(CategoryPageQueryParam param);

    List<CategoryWrapper> selectPageList(CategoryPageQueryParam param);

    List<Category> selectByGroupIdProjectId(@Param("groupId") Long groupId, @Param("projectId") Long projectId);

    Category selectByCode(@Param("groupId") Long groupId, @Param("projectId") Long projectId, @Param("code") Integer code);

    boolean batchInsert(@Param("list") List<Category> categories);
}
