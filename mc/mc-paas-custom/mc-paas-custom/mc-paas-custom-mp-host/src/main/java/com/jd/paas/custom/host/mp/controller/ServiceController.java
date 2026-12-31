package com.jd.paas.custom.host.mp.controller;

import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.request.CouponRuleListRequest;
import com.jd.paas.custom.mp.contract.request.ShopDataListRequest;
import com.jd.paas.custom.mp.contract.response.dto.ShopDto;
import com.jd.paas.custom.mp.core.client.coupon.ClientCoupon;
import com.jd.paas.custom.mp.core.client.coupon.dto.CouponBaseResponse;
import com.jd.paas.custom.mp.core.client.coupon.dto.GetRulesListModel;
import com.jd.paas.custom.mp.core.client.coupon.dto.GetRulesParam;
import com.jd.paas.custom.mp.core.client.mall.MallClient;
import com.jd.paas.custom.mp.core.client.mall.dto.GetShopInfoRequest;
import com.jd.paas.custom.mp.core.client.mall.dto.MallResponseModel;
import com.jd.paas.custom.mp.core.client.mall.dto.ShopInfoModel;
import com.jd.paas.custom.mp.core.client.mp.BasicDataDTO;
import com.jd.paas.custom.mp.core.client.mp.BasicDataGetListByCodeRequest;
import com.jd.paas.custom.mp.core.client.mp.MpServiceClient;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import org.apache.commons.collections4.CollectionUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/2/17 15:58
 * @Desc 公用服务
 */
@RestController
@RequestMapping("/service")
@Api(tags = "公用服务")
public class ServiceController {


    @Autowired
    private MallClient mallClient;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private MpServiceClient mpServiceClient;

    /**
     * 查询商户信息
     * @param request
     * @return
     */
    @ApiOperation("查询商户信息")
    @PostMapping(value = "/shopDataList")
    public BizResult<List<ShopDto>> shopDataList(@RequestBody ShopDataListRequest request) {

        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.MallID = request.getMallId();
        getShopInfoRequest.IsIgoredStatus = true;
        getShopInfoRequest.ShelfOff = 2;
        getShopInfoRequest.Keyword = request.getKeyWord();
        MallResponseModel<List<ShopInfoModel>> listShop = mallClient.GetShopList(getShopInfoRequest);
        List<ShopDto> shopList = new ArrayList<>();
        if(CollectionUtils.isNotEmpty(listShop.getData())){
            shopList = listShop.getData().stream().map(e -> new ShopDto(e.ShopID, e.ShopName,e.ShopCode))
                    .limit(20)
                    .collect(Collectors.toList());
        }
        return BizResultUtil.success(shopList);
    }

    /**
     * 查询商户信息
     * @param request
     * @return
     */
    @ApiOperation("查询商户信息")
    @PostMapping(value = "/shopAllList")
    public BizResult<List<ShopInfoModel>> shopDataList(@RequestBody BaseMallIdRequest request)
    {
        GetShopInfoRequest getShopInfoRequest = new GetShopInfoRequest();
        getShopInfoRequest.MallID = request.getMallId();
        getShopInfoRequest.ShelfOff = 2;
        MallResponseModel<List<ShopInfoModel>> listShop = mallClient.GetShopList(getShopInfoRequest);
        if(listShop.getCode()!=1){
            return BizResultUtil.fail(listShop.getMessage());
        }
        return BizResultUtil.success(listShop.getData());
    }

    /**
     * 查询商户信息
     * @param request
     * @return
     */
    @ApiOperation("查询券规则信息")
    @PostMapping(value = "/couponRuleDataList")
    public BizResult<List<GetRulesListModel.RulesListModel>> couponRuleDataList(@RequestBody CouponRuleListRequest request) {

        GetRulesParam getRulesParam = new GetRulesParam();
        getRulesParam.setMallID(request.getMallId());
        getRulesParam.setName(request.getName());
        getRulesParam.setPlatformRuleNo(request.getRuleNo());
        getRulesParam.setPageIndex(1);
        getRulesParam.setPageSize(10);
        getRulesParam.setType(request.getType());
        getRulesParam.setVerification(request.getVerification());

        CouponBaseResponse<GetRulesListModel> getRulesListResponse = clientCoupon.GetRules(getRulesParam);
        if(getRulesListResponse.getCode() ==1
                && getRulesListResponse.getData() != null && CollectionUtils.isNotEmpty(getRulesListResponse.getData().getGetRulesList())){
            return BizResultUtil.success(getRulesListResponse.getData().getGetRulesList());
        }
        return BizResultUtil.success(new ArrayList<>());
    }

    /**
     * 根据编码获取基础数据列表
     * @param request
     * @return
     */
    @ApiOperation("根据编码获取基础数据列表")
    @PostMapping(value = "/basicDataListByCode")
    public BizResult<List<BasicDataDTO>> basicDataListByCode(@RequestBody BasicDataGetListByCodeRequest request) {
        ResultVO<BizResult<List<BasicDataDTO>>> resultVO = mpServiceClient.getBasicDataListByCode(request);
        if (resultVO == null || resultVO.data == null) {
            return BizResultUtil.success(new ArrayList<>());
        }
        BizResult<List<BasicDataDTO>> bizResult = resultVO.data;
        if (CollectionUtils.isEmpty(bizResult.getData())) {
            return BizResultUtil.success(new ArrayList<>());
        }
        return BizResultUtil.success(bizResult.getData());
    }
}
