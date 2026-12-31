package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.saas.ProjectSaas;
import com.jd.mallcoo.crm.pojo.saas.ShopSaas;
import com.jd.mallcoo.synccore.repository.dao.ProjectSaasMapper;
import com.jd.mallcoo.synccore.repository.dao.ShopSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ProjectSaasRepository {

    @Resource
    private ProjectSaasMapper projectSaasMapper;

    /**
     * 插入数据
     * @param projectSaas
     * @return
     */
    public boolean insert(ProjectSaas projectSaas) {
        return projectSaasMapper.insert(projectSaas) == 1;
    }

    public ProjectSaas getById(Long projectId) {
        LambdaQueryWrapper<ProjectSaas> queryWrapper = new QueryWrapper<ProjectSaas>().lambda();
        queryWrapper.eq(ProjectSaas::getId, projectId).last("limit 1");
        return projectSaasMapper.selectOne(queryWrapper);
    }

    /**
     * 删除数据
     * @param projectId
     * @return
     */
    public boolean delete(Long projectId) {
        return projectSaasMapper.deleteById(projectId) == 1;
    }

    /**
     * 更新数据
     * @param update
     */
    public void updateById(ProjectSaas update) {
        projectSaasMapper.updateById(update);
    }
}
