package com.jd.mallcoo.service.core.service.lifecycle;

import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.mall.entity.GetShopListByIDs;
import com.jd.mallcoo.common.apidto.mall.request.GetShopListByIDsRequest;
import com.jd.mallcoo.common.apidto.mall.response.GetShopListByIDsResponse;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.entity.GetListByIDOrVCode_Out;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.model.GetListByIDOrVCodeModel;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.param.GetListByIDOrVCodeParam;
import com.jd.mallcoo.service.core.client.MallClient;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycle_ESRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class LifeCycleService {

    // 服务注入

    /**
     * 券 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券生命周期 - 仓储
     */
    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    /**
     * 券生命周期 - es仓储
     */
    @Autowired
    private CouponLifeCycle_ESRepository couponLifeESRepo;


    @Autowired
    private MallClient mallClient;

    /**
     * 根据券ID或VCode获取其对应的所有生命周期的列表
     *
     * @param request 请求参数
     * @param openES  开启es查询通道
     * @return APIResponse<GetListByIDOrVCodeModel>
     */
    public APIResponse<GetListByIDOrVCodeModel> getListByIDOrVCode(GetListByIDOrVCodeParam request, boolean openES) {
        APIResponse<GetListByIDOrVCodeModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || (request.getCVIID() <= 0 && (request.getVCode() == null || request.getVCode().trim().isEmpty()))) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 根据vCode获取券ID
        if (request.getCVIID() <= 0 && request.getVCode() != null && !request.getVCode().trim().isEmpty()) {
            request.setCVIID(couponRepo.getIDByVCode(request.getMallID(), request.getVCode()));
        }
        if (request.getCVIID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        List<CouponLifeCycle> cclList;
        if (openES) {
            cclList = couponLifeESRepo.getListByCVIID(request.getMallID(), request.getCVIID());
        } else {
            cclList = couponLifeRepo.getListByCVIID(request.getMallID(), request.getCVIID());
        }
        if (cclList == null || cclList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 拼接结果集
        GetListByIDOrVCodeModel data = new GetListByIDOrVCodeModel();
        data.setGetListByIDOrVCodeList(cclList.stream().map(t->{
            return CouponMapping.INSTANCE.mapCouponLifeCycleToGetListByIDOrVCodeOut(t);
        }).collect(Collectors.toList()));
        response.setData(data);

        // 查询shopname
        List<Long> shopIds = data.getGetListByIDOrVCodeList().stream()
                .map(GetListByIDOrVCode_Out::getShopID)
                .filter(id -> id > 0)
                .distinct()
                .collect(Collectors.toList());


        GetShopListByIDsRequest getShopListRequest = new GetShopListByIDsRequest();
        getShopListRequest.setMallID(request.getMallID());
        getShopListRequest.setShopIds(shopIds);
        ResponseModel<GetShopListByIDsResponse> getShopListResponse = mallClient.getShopListByIDs(getShopListRequest);
        if (getShopListResponse.getData() == null) {
            getShopListResponse.setData(new GetShopListByIDsResponse());
        }
        if (getShopListResponse.getData().getShopList() == null) {
            getShopListResponse.getData().setShopList(new ArrayList<>());
        }

        Map<Long, GetShopListByIDs> shopDic = getShopListResponse.getData().getShopList()
                .stream()
                .collect(Collectors.toMap(GetShopListByIDs::getShopID, shop -> shop));

        data.getGetListByIDOrVCodeList().forEach(item -> {
            if (shopDic.containsKey(item.getShopID())) {
                item.setShopName(shopDic.get(item.getShopID()).getName());
            }
        });

        return response;
    }
}
