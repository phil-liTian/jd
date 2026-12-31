package com.jd.mallcoo.crm.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ShopPageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ShopWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.ShopMapper;
import com.jd.mallcoo.crm.pojo.Shop;
import com.jd.mallcoo.framework.utils.SpringContextUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author gelian
 * @date 2020/9/9 18:35
 */
@Repository
public class ShopRepository extends ServiceImpl<ShopMapper, Shop> {
    @Autowired
    private ShopMapper shopMapper;

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(Shop shop) {
        return super.save(shop);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insertBatch(List<Shop> shops) {
        return SpringContextUtil.getBean(ShopRepository.class).saveBatch(shops);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean update(Shop shop) {
        return super.updateById(shop);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean batchUpdateById(List<Shop> shops) {
        return SpringContextUtil.getBean(ShopRepository.class).updateBatchById(shops);
    }

    /**
     * 获取指定project的所有可用商户列表
     *
     * @param groupId   集团Id
     * @param projectId 项目Id
     * @return
     */
    public List<Shop> getList(Long groupId, Long projectId) {
        QueryWrapper<Shop> query = new QueryWrapper<>();
        query.eq("group_id", groupId);
        if (projectId != null) {
            query.eq("project_id", projectId);
        }
        query.eq("is_delete", 0).eq("biz_status", 1);
        return shopMapper.selectList(query);
    }

    /**
     * 查询全部状态的商户列表
     *
     * @param projectId 项目Id
     * @return
     */
    public List<Shop> getList(Long projectId) {
        QueryWrapper<Shop> query = new QueryWrapper<>();
        query.eq("project_id", projectId);
        //query.ne("biz_status", BizStatusEnum.DELETED.getCode());
        return shopMapper.selectList(query);
    }

    public List<Shop> getListByIds(List<Long> shopIds) {
        QueryWrapper<Shop> query = new QueryWrapper<>();
        query.in("id", shopIds);
        return shopMapper.selectList(query);
    }

    public List<Shop> getListByProjectIdIds(Long projectId, List<Long> shopIds) {
        QueryWrapper<Shop> query = new QueryWrapper<>();
        query.in("id", shopIds)
                .eq("project_id", projectId)
                .ne("biz_status", BizStatusEnum.DELETED.getCode());
        return shopMapper.selectList(query);
    }

    public Shop getById(Long id) {
        return shopMapper.selectById(id);
    }

    public boolean isExistBySubCategoryCode(Long groupId, Long projectId, Integer subCategoryCode) {
        return shopMapper.isExistBySubCategoryCode(groupId, projectId, subCategoryCode);
    }

    public long selectPageCount(ShopPageQueryParam param) {
        return shopMapper.selectPageCount(param);
    }

    public List<Shop> selectPageList(ShopPageQueryParam param) {
        return shopMapper.selectPageList(param);
    }

    public int updateBizStatus(Long id, Integer bizStatus) {
        return shopMapper.updateBizStatus(id, bizStatus);
    }

    public Shop selectBySearchNum(Long groupId, Long projectId, String searchNum) {
        return shopMapper.selectBySearchNum(groupId, projectId, searchNum);
    }

    public Shop selectByThirdShopId(Long groupId, Long projectId, String thirdShopId) {
        return shopMapper.selectByThirdShopId(groupId, projectId, thirdShopId);
    }

    public Shop selectByName(Long groupId, Long projectId, String name) {
        return shopMapper.selectByName(groupId, projectId, name);
    }

    public List<Shop> getShopByShopNameOrSearchNum(Long groupId, Long projectId, String shopNameOrSearchNum) {
        return shopMapper.getShopByShopNameOrSearchNum(groupId, projectId, shopNameOrSearchNum);
    }

    public List<ShopWrapper> getWrapperShopsByMemberPoolId(Long memberPoolId) {
        return shopMapper.getWrapperShopsByMemberPoolId(memberPoolId);
    }

    public List<ShopWrapper> getWrapperShopsByBonusPoolId(Long bonusPoolId) {
        return shopMapper.getWrapperShopsByBonusPoolId(bonusPoolId);
    }
}
