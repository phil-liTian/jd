package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.jlcf.ShopInfoExtDto;
import com.jd.mallcoo.custom.core.repository.mongo.jlcf.ShopInfoExtRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author liuxiaoqing45
 * @date 2025-05-07
 */
@Service
public class JLCFService extends ServiceBase {
    @Autowired
    private ShopInfoExtRepository shopInfoExtRepository;

    public BizResult getShopInfoExt(BaseMallIDRequest request){
         var list=shopInfoExtRepository.getShopInfoExt(request.getMallID());
         return  new BizResult(ModelConverterUtil.toVos(list, ShopInfoExtDto.class));
    }
}
