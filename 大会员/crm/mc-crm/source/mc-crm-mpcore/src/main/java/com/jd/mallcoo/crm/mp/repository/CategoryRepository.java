package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.CategoryPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.CategoryWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.CategoryMapper;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.framework.utils.SpringContextUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author gelian
 * @date 2020/9/9 15:22
 */
@Repository
public class CategoryRepository extends ServiceImpl<CategoryMapper, Category> {

    @Resource
    private CategoryMapper categoryMapper;

    /**
     * 根据project查询，父业态Code传值为可空类型，如果为空，该字段不作为筛选条件
     * 仅返回有效状态
     *
     * @param groupId   集团Id
     * @param projectId 项目Id
     * @param parentId  父业态Id
     * @return
     */
    public List<Category> getMainList(Long groupId, Long projectId, Long parentId) {
        QueryWrapper<Category> query = new QueryWrapper<>();
        query.eq("group_id", groupId).eq("project_id", projectId)
                .eq("is_delete", 0).eq("biz_status", 1);
        //parentId = null表示查询所有业态（不分一级和二级），若只查一级业态，parentId 传 0;
        if (parentId != null) {
            query.eq("parent_id", parentId);
        }
        return categoryMapper.selectList(query);
    }

    /**
     * 根据Id集合获取其对应的业态信息集合
     *
     * @param ids 主键集合
     * @return
     */
    public List<Category> getListByIds(List<Long> ids) {
        QueryWrapper<Category> query = new QueryWrapper<>();
        query.in("id", ids);
        return categoryMapper.selectList(query);
    }

    public List<Category> getListByCodes(Long projectId, Integer level, List<Integer> codes) {
        QueryWrapper<Category> query = new QueryWrapper<>();
        query.eq("project_id", projectId)
                .eq("level", level)
                .ne("biz_status", 3)
                .in("code", codes);
        return categoryMapper.selectList(query);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(Category category) {
        return categoryMapper.insert(category) == 1;
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean batchInsert(List<Category> categories) {
        if (CollectionUtils.isEmpty(categories)) {
            return true;
        }
        return SpringContextUtil.getBean(CategoryRepository.class).saveBatch(categories);
    }

    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(Category category) {
        return super.updateById(category);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean batchUpdateById(List<Category> categories) {
        if (CollectionUtils.isEmpty(categories)) {
            return true;
        }
        return SpringContextUtil.getBean(CategoryRepository.class).updateBatchById(categories);
    }

    public Category selectByName(Long groupId, Long projectId, Integer parentId, String name) {
        return categoryMapper.selectByName(groupId, projectId, parentId, name);
    }

    public Category selectByThirdCategoryId(Long groupId, Long projectId, String thirdCategoryId) {
        return categoryMapper.selectByThirdCategoryId(groupId, projectId, thirdCategoryId);
    }

    public Category selectById(Long id) {
        return categoryMapper.selectById(id);
    }

    public Category selectByParentId(Long groupId, Long projectId, Integer parentId) {
        return categoryMapper.selectByParentId(groupId, projectId, parentId);
    }

    public List<Category> selectListByParentId(Long groupId, Long projectId, Integer parentId) {
        return categoryMapper.selectListByParentId(groupId, projectId, parentId);
    }

    public Category selectMaxCodeByGroupIdProjectId(Long groupId, Long projectId) {
        return categoryMapper.selectMaxCodeByGroupIdProjectId(groupId, projectId);
    }

    public Category selectMaxCodeByGroupIdProjectIdParentCode(Long groupId, Long projectId, Integer parentCode) {
        return categoryMapper.selectMaxCodeByGroupIdProjectIdParentCode(groupId, projectId, parentCode);
    }

    public long selectPageCount(CategoryPageQueryParam param) {
        return categoryMapper.selectPageCount(param);
    }

    public List<CategoryWrapper> selectPageList(CategoryPageQueryParam param) {
        return categoryMapper.selectPageList(param);
    }

    public List<Category> selectByGroupIdProjectId(Long groupId, Long projectId) {
        return categoryMapper.selectByGroupIdProjectId(groupId, projectId);
    }

    public Category selectByCode(Long groupId, Long projectId, Integer code) {
        return categoryMapper.selectByCode(groupId, projectId, code);
    }

    public List<Category> selectAllProjectId(Long projectId) {
        LambdaQueryWrapper<Category> queryWrapper = new LambdaQueryWrapper<Category>()
                .eq(Category::getProjectId, projectId);
        return categoryMapper.selectList(queryWrapper);
    }

    public List<Category> selectAllProjectIdByName(Long projectId, Integer level, String name) {
        LambdaQueryWrapper<Category> queryWrapper = new LambdaQueryWrapper<Category>()
                .ne(Category::getBizStatus, BizStatusEnum.DELETED.getCode())
                .eq(Category::getProjectId, projectId);
        if (level != null && level > 0) {
            queryWrapper.eq(Category::getLevel, level);
        }
        if (StringUtils.isNoneBlank(name)) {
            queryWrapper.like(Category::getName, name);
        }
        return categoryMapper.selectList(queryWrapper);
    }
}
