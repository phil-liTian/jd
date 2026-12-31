package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.comm.ShopPointConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.comm.UpdateShopPointConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.ShopPointConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.common.ShopPointConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author liuxiaoqing45
 * @date 2025-02-25
 */
@Service
public class ShopPointConfigService extends ServiceBase {

    @Autowired
    private ShopPointConfigRepository shopPointConfigRepository;
    /**
     * 获取商户积分配置
     * @param request
     * @return
     */
    public BizResult<ShopPointConfigDto> getShopPointConfig(BaseMallIDRequest request){
        var config= shopPointConfigRepository.getShopPointConfig(request.getMallID());
        var result= ModelConverterUtil.toVo(config,ShopPointConfigDto.class);
        return new BizResult<>(result);
    }

    /**
     * 获取商户积分配置
     * @param request
     * @return
     */
    public BizResult<ShopPointConfigDto> updateShopPointConfig(UpdateShopPointConfigRequest request){
        var config= shopPointConfigRepository.getShopPointConfig(request.getMallid());
        var newConfig=ModelConverterUtil.toVo(request, ShopPointConfig.class);
        if(config!=null) {//编辑
            newConfig=shopPointConfigRepository.updateShopPointConfig(newConfig);
        }else{//新增
            newConfig.setMallid(request.getMallid());
            defaualVal(newConfig);
            newConfig=shopPointConfigRepository.saveEntity(newConfig);
        }
        if(newConfig==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }
}
