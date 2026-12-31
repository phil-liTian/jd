package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.repository.dao.CategoryMapper;
import org.apache.ibatis.annotations.Param;
import org.apache.kafka.common.protocol.types.Field;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class CategoryRepository {
    @Resource
    private CategoryMapper categoryMapper;

    public Category getOne(long projectID, Integer code, Integer level) {
        LambdaQueryWrapper<Category> queryWrapper = new QueryWrapper<Category>().lambda();
        queryWrapper.eq(Category::getProjectId, projectID)
                .eq(Category::getLevel, level)
                .eq(Category::getCode, code)
                .eq(Category::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return categoryMapper.selectOne(queryWrapper);
    }

    public Category selectMaxCodeByGroupIdProjectId(Long groupId, Long projectId) {
        return categoryMapper.selectMaxCodeByGroupIdProjectId(groupId, projectId);
    }


    public List<Category> getTopByProjectId(Long projectId) {
        LambdaQueryWrapper<Category> query = new LambdaQueryWrapper<Category>()
                .eq(Category::getProjectId, projectId)
                .eq(Category::getLevel, 1)
                .ne(Category::getBizStatus, BizStatusEnum.DELETED.getCode())
                .orderByDesc(Category::getId);

        return categoryMapper.selectList(query);
    }

    public Category getThirdCategoryID(Long projectId, String thirdMallCategoryID, Integer level) {
        LambdaQueryWrapper<Category> queryWrapper = new QueryWrapper<Category>().lambda();
        queryWrapper.eq(Category::getProjectId, projectId)
                .eq(Category::getLevel, level)
                .eq(Category::getThirdCategoryId, thirdMallCategoryID)
                .ne(Category::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");
        return categoryMapper.selectOne(queryWrapper);
    }

    public Category getCode(long projectID, Integer code, Integer level) {
        LambdaQueryWrapper<Category> queryWrapper = new QueryWrapper<Category>().lambda();
        queryWrapper.eq(Category::getProjectId, projectID)
                .eq(Category::getLevel, level)
                .eq(Category::getCode, code)
                .ne(Category::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");
        return categoryMapper.selectOne(queryWrapper);
    }

    public boolean insert(Category category) {
        return categoryMapper.insert(category) > 0;
    }

    public boolean update(Category category) {
        return categoryMapper.updateById(category) > 0;
    }


    //await mallCategoryRepo.GetAsync(g = > g.Code == categoryObj.ParentID && g.Level == 1 && g.MallID == request.MallID && g.Status != Status.Deleted)            ;

    //categoryObj = await mallCategoryRepo.GetAsync(g = > g.ThirdMallCategoryID == request.ThirdMallCategoryID && g.Level == 2 && g.MallID == request.MallID && g.Status != Status.Deleted)
}
