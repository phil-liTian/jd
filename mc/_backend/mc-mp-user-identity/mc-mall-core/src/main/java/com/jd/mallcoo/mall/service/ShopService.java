package com.jd.mallcoo.mall.service;

import com.jd.mallcoo.crm.contract.client.CrmServiceClient;
import com.jd.mallcoo.crm.contract.request.GetShopByIdRequest;
import com.jd.mallcoo.crm.contract.request.GetShopListByMallIdsRequest;
import com.jd.mallcoo.mall.dao.ShopDao;
import com.jd.mallcoo.mall.pojo.Shop;
import com.jd.mallcoo.mp.user.common.DeployModel;
import com.jd.mallcoo.mp.user.common.ModelConverter;
import com.jd.mallcoo.mp.user.contract.pmsn.dto.ShopSimpleDTO;
import lombok.Data;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.ArrayList;
import java.util.List;

/**
 * @author damon
 * @date 2020-08-17
 */
@Data
@Service
public class ShopService {

    @Autowired
    private ShopDao shopDao;

    @Resource
    private CrmServiceClient crmClient;

    /**
     * 查询商户信息
     *
     * @param shopId 商户id
     */
    public ShopSimpleDTO getShop(long shopId) {
        if (DeployModel.isLocal()) {
            var dto = new ShopSimpleDTO();
            var request = new GetShopByIdRequest();
            request.setShopId(shopId);
            var resultVO = crmClient.getShopById(request);
            if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
                dto.setId(resultVO.data.getData().getShopId());
                dto.setMallId(resultVO.data.getData().getProjectId());
                dto.setName(resultVO.data.getData().getName());
                dto.setLogo(resultVO.data.getData().getLogo());
            }
            return dto;
        } else {
            var result = shopDao.getShop(shopId);
            return ModelConverter.toVo(result, ShopSimpleDTO.class);
        }
    }

    /**
     * 商场查询商户[兼容线上部署和线下部署]
     *
     * @author xyy
     * @date 2020-08-31
     */
    public List<ShopSimpleDTO> getShopByMallIds(List<Long> mallIds) {
        if (DeployModel.isLocal()) {
            var shopList = new ArrayList<ShopSimpleDTO>();
            var request = new GetShopListByMallIdsRequest();
            request.setMallIds(mallIds);
            var resultVO = crmClient.getShopListByMallIds(request);
            if (resultVO.code.equals(1) && resultVO.data.getBizCode() == 1) {
                for (var shop : resultVO.data.getData()) {
                    shopList.add(new ShopSimpleDTO(shop.getShopId(), shop.getProjectId(), shop.getName(), shop.getLogo(), shop.getBizStatus()));
                }
            }
            return shopList;
        } else {
            var shops = shopDao.getShopListByMallIds(mallIds);
            return ModelConverter.toVos(shops, ShopSimpleDTO.class);
        }
    }

    /**
     * 根据商户id集合查询所有商户列表
     *
     * @param shopIds 商户id集合
     * @return List<ShopSimpleDTO>
     */
    public List<Shop> getShopList(List<Long> shopIds) {
        return shopDao.getShopListByIds(shopIds);
    }
    /**
     * 根据商户id集合查询所有商户列表[含删除的]
     *
     * @param shopIds 商户id集合
     * @return List<ShopSimpleDTO>
     */
    public List<Shop> getShopList2(List<Long> shopIds) {
        return shopDao.getShopListByIds2(shopIds);
    }
    /**
     * 根据商户id集合查询所有商户列表
     *
     * @param shopIds 商户id集合
     * @return List<ShopSimpleDTO>
     */
    public List<ShopSimpleDTO> getShopSimpleList(List<Long> shopIds) {
        var shops = shopDao.getShopSimpleListByIds(shopIds);
        return ModelConverter.toVos(shops, ShopSimpleDTO.class);
    }
}
