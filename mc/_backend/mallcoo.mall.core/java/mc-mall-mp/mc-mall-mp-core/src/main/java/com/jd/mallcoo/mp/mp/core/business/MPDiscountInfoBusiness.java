package com.jd.mallcoo.mp.mp.core.business;

import com.jd.mallcoo.mp.common.client.discountcore.DiscountCoreClient;
import com.jd.mallcoo.mp.common.client.discountcore.dto.request.DMRItem;
import com.jd.mallcoo.mp.common.client.discountcore.dto.request.GetDiscountSettingListRequest;
import com.jd.mallcoo.mp.common.client.discountcore.dto.request.SetDSInfoRequest;
import com.jd.mallcoo.mp.common.client.discountcore.dto.response.DiscountSettingInfo;
import com.jd.mallcoo.mp.common.client.discountcore.dto.response.GetDiscountSettingListResponse;
import com.jd.mallcoo.mp.common.client.discountcore.dto.response.SetDSInfoResponse;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.activity.RightsSetParam;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.CouponRightsSetRepo;
import com.jd.mallcoo.mp.pojo.entity.activity.CouponRightsSet;
import com.jd.mallcoo.mp.mp.contract.activity.CouponRightsSetParam;
import com.jd.mallcoo.mp.mp.contract.response.GetRightsSetResponse;
import com.jd.mallcoo.mp.mp.contract.response.ResponseModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * MP折扣信息业务服务
 * 对应C#: Mc.Mall.MP.Business.MPDiscountInfoBusiness
 */
@Service
public class MPDiscountInfoBusiness {

    @Autowired
    private CouponRightsSetRepo couponRightsSetRepo;

    @Autowired
    private DiscountCoreClient discountCoreClient;

    /**
     * 获取优惠首页配置数据
     */
    public GetRightsSetResponse getDiscountSet(Long mallID, String url) {
        GetRightsSetResponse res = new GetRightsSetResponse();
        res.setData(new ArrayList<>());

        try {
            CouponRightsSet couponConfig = couponRightsSetRepo.getModelByMallID(mallID);
            
            GetDiscountSettingListRequest dsRequest = new GetDiscountSettingListRequest();
            dsRequest.setMallID(mallID);
            dsRequest.setBusiType(3);
            dsRequest.setIsOpen(false);
            
            ClientResponse<GetDiscountSettingListResponse> discountResult = discountCoreClient.getDSInfo(dsRequest);
            if (discountResult != null && discountResult.getCode() == 1 && discountResult.getData() != null
                    && discountResult.getData().getData() != null && !discountResult.getData().getData().isEmpty()) {
                
                List<String> hasDel = new ArrayList<>();
                GetDiscountSettingListRequest listRequest = new GetDiscountSettingListRequest();
                listRequest.setMallID(mallID);
                listRequest.setBusiType(3);
                listRequest.setBusiID("");
                
                ClientResponse<GetDiscountSettingListResponse> disResult = discountCoreClient.getDiscountSettingList(listRequest);
                if (disResult != null && disResult.getCode() == 1 && disResult.getData() != null
                        && disResult.getData().getData() != null && !disResult.getData().getData().isEmpty()) {
                    List<DiscountSettingInfo> tempS = disResult.getData().getData().stream()
                            .filter(x -> !x.getIsOpen())
                            .collect(Collectors.toList());
                    if (!tempS.isEmpty()) {
                        hasDel = tempS.stream().map(DiscountSettingInfo::getOrderRecord).collect(Collectors.toList());
                    }
                }
                
                String finalUrl = url;
                if (!finalUrl.endsWith("/")) {
                    finalUrl += "/";
                }
                for (DiscountSettingInfo item : discountResult.getData().getData()) {
                    if (!hasDel.contains(item.getOrderRecord())) {
                        String jumpUrl = item.getBackUrl() == null || item.getBackUrl().isEmpty() ? "" : item.getBackUrl();
                        if (item.getBackUrl() != null && item.getBackUrl().toLowerCase().equals("ppreferentialconfig/coupondeduction")) {
                            jumpUrl = finalUrl + "PpreferentialConfig/CouponDeduction?mallID=" + mallID + "&groupID=1";
                        }
                        
                        RightsSetParam param = new RightsSetParam();
                        param.setId(couponConfig != null && couponConfig.getId() > 0 ? couponConfig.getId() : 0);
                        param.setMallID(mallID);
                        param.setRightName(item.getDiscountName());
                        param.setOrderRecord(item.getOrderRecord());
                        param.setTypeName("商场优惠规则");
                        param.setRightTypeName(item.getIsStandard() ? "标准规则" : "特制规则");
                        param.setStatus(item.getStatus());
                        param.setHref(jumpUrl);
                        res.getData().add(param);
                    }
                }
            }
        } catch (Exception ex) {
            res.setCode(500);
            res.setMessage(ex.getMessage());
            return res;
        }

        res.setCode(1);
        return res;
    }

    /**
     * 设置券优惠规则
     */
    public ResponseModel addCouponRightsSet(CouponRightsSetParam requestParam, Long useId, String useName) {
        ResponseModel result = new ResponseModel();
        CouponRightsSet model = couponRightsSetRepo.getModelByMallID(requestParam.getMallID());

        if (model == null) {
            CouponRightsSet entity = convertToEntity(requestParam);
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(useName);
            entity.setCreatorID(useId);
            entity.setStatus(Status.Normal.getCode());
            couponRightsSetRepo.insertModel(entity);
        } else {
            model.setCouponLimitType(requestParam.getCouponLimitType());
            model.setCouponUseNumber(requestParam.getCouponUseNumber());
            model.setCouponUseNumberEverytime(requestParam.getCouponUseNumberEverytime());
            model.setIsIntellegent(requestParam.isIntellegent());
            model.setUpdator(useName);
            model.setUpdatorID(useId);
            model.setUpdateTime(LocalDateTime.now());
            couponRightsSetRepo.modifyModel(model);
        }

        result.setCode(1);
        return result;
    }

    /**
     * 查询券配置
     */
    public CouponRightsSet getCouponConfig(Long mallID) {
        return couponRightsSetRepo.getModelByMallID(mallID);
    }

    /**
     * 设置规则状态
     */
    public ResponseModel setDiscountSet(RightsSetParam item) {
        ResponseModel result = new ResponseModel();
        try {
            List<DMRItem> dmrItemList = new ArrayList<>();
            DMRItem dmrItem = new DMRItem();
            dmrItem.setOrderRecord(item.getOrderRecord());
            dmrItem.setIsOpen(Status.Normal.getCode() != item.getStatus());
            dmrItemList.add(dmrItem);
            
            SetDSInfoRequest setRequest = new SetDSInfoRequest();
            setRequest.setMallID(item.getMallID());
            setRequest.setBusiType(3);
            setRequest.setDmrItemList(dmrItemList);
            
            ClientResponse<SetDSInfoResponse> discountResult = discountCoreClient.setDSInfo(setRequest);
            if (discountResult != null) {
                result.setCode(discountResult.getCode());
            } else {
                result.setCode(1);
            }
        } catch (Exception ex) {
            result.setCode(500);
            result.setMessage(ex.getMessage());
            return result;
        }
        return result;
    }

    private CouponRightsSet convertToEntity(CouponRightsSetParam param) {
        CouponRightsSet entity = new CouponRightsSet();
        entity.setId(param.getId());
        entity.setMallID(param.getMallID());
        entity.setCouponLimitType(param.getCouponLimitType());
        entity.setCouponUseNumber(param.getCouponUseNumber());
        entity.setCouponUseNumberEverytime(param.getCouponUseNumberEverytime());
        entity.setIsIntellegent(param.isIntellegent());
        return entity;
    }
}
