package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.saas.BusinessPoolSaas;
import com.jd.mallcoo.crm.pojo.saas.OrganizeSaas;
import com.jd.mallcoo.synccore.repository.dao.BusinessPoolSaasMapper;
import com.jd.mallcoo.synccore.repository.dao.OrganizeSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BusinessPoolSaasRepository {

    @Resource
    private BusinessPoolSaasMapper businessPoolSaasMapper;

    /**
     * 插入数据
     * @param businessPoolSaas
     * @return
     */
    public boolean insert(BusinessPoolSaas businessPoolSaas) {
        return businessPoolSaasMapper.insert(businessPoolSaas) == 1;
    }

    public BusinessPoolSaas getById(Long id) {
        LambdaQueryWrapper<BusinessPoolSaas> queryWrapper = new QueryWrapper<BusinessPoolSaas>().lambda();
        queryWrapper.eq(BusinessPoolSaas::getId, id).last("limit 1");
        return businessPoolSaasMapper.selectOne(queryWrapper);
    }


    /**
     * 删除数据
     * @param id
     * @return
     */
    public boolean delete(Long id) {
        return businessPoolSaasMapper.deleteById(id) == 1;
    }

    /**
     * 更新数据
     * @param update
     */
    public void updateById(BusinessPoolSaas update) {
        businessPoolSaasMapper.updateById(update);
    }
}
