package com.jd.mallcoo.data.exportservice.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.ExportStatusEnum;
import com.jd.mallcoo.crm.mp.repository.dao.CategoryMapper;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.pojo.Category;
import com.jd.mallcoo.crm.pojo.ExportTask;
import com.jd.mallcoo.data.exportservice.repository.dao.CategoryExportMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class CategoryExportRepository extends ServiceImpl<CategoryExportMapper, Category> {
    @Resource
    private CategoryExportMapper categoryExportMapper;

    public Category selectParent(Long groupId, Long projectId, Integer code) {
        LambdaQueryWrapper<Category> queryWrapper = new QueryWrapper<Category>().lambda();
        queryWrapper.eq(Category::getGroupId, groupId)
                .eq(Category::getProjectId, projectId)
                .eq(Category::getCode, code)
                .and(t -> t.eq(Category::getBizStatus, BizStatusEnum.NORMAL.getCode()).or().eq(Category::getBizStatus, BizStatusEnum.FREEZED.getCode()))
                .last("limit 1");
        return categoryExportMapper.selectOne(queryWrapper);
    }
}
