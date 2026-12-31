package com.jd.mallcoo.custom.core.service.custom.cztd;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.request.cztd.GetMerchantPositionRequest;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantMapConfigResponse;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantPositionDetailResponse;
import com.jd.mallcoo.custom.contract.response.cztd.GetMerchantPositionResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.repository.mongo.cztd.MerchantMapRepository;
import com.jd.mallcoo.custom.core.repository.mongo.cztd.MerchantPositionRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.cztd.merchant.MerchantPositionConfig;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;


/**
 * 商户配置接口
 */
@Service
public class MerchantPositionService extends ServiceBase {
    @Resource
    private MallClient mallClient;

    @Autowired
    private MerchantMapRepository mapRepository;

    @Autowired
    private MerchantPositionRepository positionRepository;


    /**
     * 获取地图配置
     */
    public GetMerchantMapConfigResponse getMerchantMapConfig(BaseMallIDRequest request){
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        var config = mapRepository.queryOne(criteria);
        if(config != null) {
            var result = ModelConverterUtil.toVo(config, GetMerchantMapConfigResponse.class);
            return result;
        }
        return null;
    }


    /* 分页 获取 获取 租赁 内容 列表*/
    public BizResult<Pager<GetMerchantPositionResponse>> getMerchantPositionList(GetMerchantPositionRequest request){
        Pager<GetMerchantPositionResponse> pageInfo = positionRepository.qryMerchantPositionPage(request);

        return new BizResult<>(pageInfo);
    }

    /* 分页 获取 获取 租赁 内容 列表*/
    public BizResult<GetMerchantPositionDetailResponse> getMerchantPosition(IdRequest request){
        MerchantPositionConfig pageInfo = positionRepository.queryById(request.getId());
        if(pageInfo == null) {
           return BizResultUtil.fail("未找到数据");
        }

        var result = ModelConverterUtil.toVo(pageInfo, GetMerchantPositionDetailResponse.class);

        var shopData = mallClient.GetShopInfo(new GetShopInfoRequest(request.getMallID(), pageInfo.getShopID()));
        if (shopData.getCode() == 1) {
            var shopInfo = shopData.getData();
            result.setShopName(shopInfo.ShopName);
            result.setDesc(shopInfo.Desc);
            result.setLogo(shopInfo.Logo);
            result.setPhoto(shopInfo.Photo);
        }

        return new BizResult<>(result);
    }


}