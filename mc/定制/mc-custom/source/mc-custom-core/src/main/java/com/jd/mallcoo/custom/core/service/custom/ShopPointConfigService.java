package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.contract.dto.comm.ShopPointConfigDto;
import com.jd.mallcoo.custom.contract.dto.comm.ShopPointConfigRequest;
import com.jd.mallcoo.custom.core.repository.mongo.common.ShopPointConfigRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

/**
 * @author liuxiaoqing45
 * @date 2025-02-24
 */
@Service
public class ShopPointConfigService extends ServiceBase {

    @Autowired
    private  ShopPointConfigRepository shopPointConfigRepository;
    /**
     * 获取商户积分配置
     * @return
     */
    public BizResult<ShopPointConfigDto>  getShopPointConfig(ShopPointConfigRequest request){
         var config = shopPointConfigRepository.getShopPointConfig(request.getMallID());
        var result=new ShopPointConfigDto();
        result.setShopId(request.getShopId());
         if(config!=null){
             if(!CollectionUtils.isEmpty(config.getPhotoPointShops())&&config.getPhotoPointShops().stream().anyMatch(x->x.equals(request.getShopId()))){
                 result.setPointContentId(config.getPhotoPointContentId());
                 result.setPointType("photo");
             }else if(!CollectionUtils.isEmpty(config.getScanShops())&&config.getScanShops().stream().anyMatch(x->x.equals(request.getShopId()))){
                 result.setPointContentId(config.getScanContentId());
                 result.setPointType("scan");
             }else if(!CollectionUtils.isEmpty(config.getAiShops())&&config.getAiShops().stream().anyMatch(x->x.equals(request.getShopId()))){
                 result.setPointContentId(config.getAiContentId());
                 result.setPointType("ai");
             }else if(!CollectionUtils.isEmpty(config.getWxMiniAppShops())&&config.getWxMiniAppShops().stream().anyMatch(x->x.equals(request.getShopId()))){
                 result.setPointContentId(config.getWxMiniAppContentId());
                 result.setPointType("wxminiprogram");
             }
         }
         return new BizResult<>(result);
    }
}
