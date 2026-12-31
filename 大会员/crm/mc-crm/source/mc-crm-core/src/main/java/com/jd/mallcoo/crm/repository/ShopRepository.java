package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.crm.repository.dao.ShopMapper;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ShopRepository {
    @Resource
    private ShopMapper shopMapper;

    public Shop getOne(long projectID, long shopID) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.eq(Shop::getProjectId, projectID)
                .eq(Shop::getId, shopID)
                .eq(Shop::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return shopMapper.selectOne(queryWrapper);
    }

    public Shop GetOneByCode(Long projectID, String shopCode) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.eq(Shop::getProjectId, projectID)
                .eq(Shop::getShopCode, shopCode)
                .eq(Shop::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");
        return shopMapper.selectOne(queryWrapper);
    }

    public Shop getShopById(Long shopId) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.eq(Shop::getId, shopId).last("limit 1");
        return shopMapper.selectOne(queryWrapper);
    }

    public Shop getThirdShopID(Long projectId, String thirdShopID) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.eq(Shop::getProjectId, projectId)
                .eq(Shop::getThirdShopId, thirdShopID)
                .ne(Shop::getBizStatus, BizStatusEnum.DELETED.getCode())
                .last("limit 1");
        return shopMapper.selectOne(queryWrapper);
    }
    public boolean insert(Shop shop) {
        return shopMapper.insert(shop) > 0;
    }
    public boolean update(Shop shop) {
        return shopMapper.updateById(shop)>0;
    }


    //await shopRepo.GetAsync(g = > g.ThirdShopID == request.ThirdShopID && g.MallID == request.MallID && g.Status != Status.Deleted);

    public List<Shop> getShopListByIds(List<Long> ids) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.in(Shop::getId, ids);
        queryWrapper.ne(Shop::getBizStatus, BizStatusEnum.DELETED.getCode());
        return shopMapper.selectList(queryWrapper);
    }

    public List<Shop> getShopListByMallIds(List<Long> mallIds, List<Long> shopIds) {
        LambdaQueryWrapper<Shop> queryWrapper = new QueryWrapper<Shop>().lambda();
        queryWrapper.in(Shop::getProjectId, mallIds);
        if (!CollectionUtils.isEmpty(shopIds)) {
            queryWrapper.in(Shop::getId, shopIds);
            queryWrapper.ne(Shop::getBizStatus, BizStatusEnum.DELETED.getCode());
        }
        return shopMapper.selectList(queryWrapper);
    }

    public List<Shop> getShopsByProjectId(Long projectId) {
        LambdaQueryWrapper<Shop> query = new LambdaQueryWrapper<Shop>()
                .eq(Shop::getProjectId, projectId)
                .ne(Shop::getBizStatus, BizStatusEnum.DELETED.getCode())
                .orderByDesc(Shop::getId);

        return shopMapper.selectList(query);
    }
}
