package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.saas.CategorySaas;
import com.jd.mallcoo.crm.pojo.saas.ProjectSaas;
import com.jd.mallcoo.synccore.repository.dao.CategorySaasMapper;
import com.jd.mallcoo.synccore.repository.dao.ProjectSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class CategorySaasRepository {

    @Resource
    private CategorySaasMapper categorySaasMapper;

    /**
     * 插入数据
     * @param categorySaas
     * @return
     */
    public boolean insert(CategorySaas categorySaas) {
        return categorySaasMapper.insert(categorySaas) == 1;
    }

    public CategorySaas getById(Long id) {
        LambdaQueryWrapper<CategorySaas> queryWrapper = new QueryWrapper<CategorySaas>().lambda();
        queryWrapper.eq(CategorySaas::getId, id).last("limit 1");
        return categorySaasMapper.selectOne(queryWrapper);
    }


    /**
     * 删除数据
     * @param id
     * @return
     */
    public boolean delete(Long id) {
        return categorySaasMapper.deleteById(id) == 1;
    }

    /**
     * 更新数据
     * @param update
     */
    public void updateById(CategorySaas update) {
        categorySaasMapper.updateById(update);
    }
}
