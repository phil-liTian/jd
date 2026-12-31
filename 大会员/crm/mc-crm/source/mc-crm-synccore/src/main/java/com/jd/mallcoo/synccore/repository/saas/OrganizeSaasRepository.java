package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.saas.CategorySaas;
import com.jd.mallcoo.crm.pojo.saas.OrganizeSaas;
import com.jd.mallcoo.synccore.repository.dao.CategorySaasMapper;
import com.jd.mallcoo.synccore.repository.dao.OrganizeSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class OrganizeSaasRepository {

    @Resource
    private OrganizeSaasMapper organizeSaasMapper;

    /**
     * 插入数据
     * @param organizeSaas
     * @return
     */
    public boolean insert(OrganizeSaas organizeSaas) {
        return organizeSaasMapper.insert(organizeSaas) == 1;
    }

    public OrganizeSaas getById(Long id) {
        LambdaQueryWrapper<OrganizeSaas> queryWrapper = new QueryWrapper<OrganizeSaas>().lambda();
        queryWrapper.eq(OrganizeSaas::getId, id).last("limit 1");
        return organizeSaasMapper.selectOne(queryWrapper);
    }


    /**
     * 删除数据
     * @param id
     * @return
     */
    public boolean delete(Long id) {
        return organizeSaasMapper.deleteById(id) == 1;
    }

    /**
     * 更新数据
     * @param update
     */
    public void updateById(OrganizeSaas update) {
        organizeSaasMapper.updateById(update);
    }
}
