package com.jd.mallcoo.synccore.repository.saas;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.pojo.saas.ShopSaas;
import com.jd.mallcoo.synccore.repository.dao.ShopSaasMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ShopSaasRepository {

    @Resource
    private ShopSaasMapper shopSaasMapper;

    /**
     * 插入数据
     * @param shopSaas
     * @return
     */
    public boolean insert(ShopSaas shopSaas) {
        return shopSaasMapper.insert(shopSaas) == 1;
    }

    public ShopSaas getById(Long shopId) {
        LambdaQueryWrapper<ShopSaas> queryWrapper = new QueryWrapper<ShopSaas>().lambda();
        queryWrapper.eq(ShopSaas::getId, shopId).last("limit 1");
        return shopSaasMapper.selectOne(queryWrapper);
    }

    /**
     * 删除数据
     * @param shopId
     * @return
     */
    public boolean delete(Long shopId) {
        return shopSaasMapper.deleteById(shopId) == 1;
    }

    /**
     * 更新数据
     * @param update
     */
    public void updateById(ShopSaas update) {
        shopSaasMapper.updateById(update);
    }
}
