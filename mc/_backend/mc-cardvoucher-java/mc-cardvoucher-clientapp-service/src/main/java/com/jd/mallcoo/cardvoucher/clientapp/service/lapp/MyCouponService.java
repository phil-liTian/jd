package com.jd.mallcoo.cardvoucher.clientapp.service.lapp;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappResponseT;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetDetailByIDModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.GetDetailByIDParam;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.clientapp.service.objmapping.CouponMapping;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.coupon.model.GetAboutCouponModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetCVIDetailByIDAndUserModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetMyCouponListModel;
import com.jd.mallcoo.cardvoucher.coupon.param.GetAboutCouponParam;
import com.jd.mallcoo.cardvoucher.coupon.param.GetCVIDetailByIDAndUserParam;
import com.jd.mallcoo.cardvoucher.coupon.param.GetMyCouponListParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 我的券包服务
 * 对应 C#: MyCouponService
 */
@Service
public class MyCouponService {

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private NodeConvertService nodeConvertService;

//    /**
//     * 根据券码获取其对应的核销方
//     *
//     * @param mallID 商场ID
//     * @param userID 用户ID
//     * @param vcode  券码
//     * @return 券的核销方
//     */
//    public VerificationType getVerifiByVCode(Long mallID, Long userID, String vcode) {
//        VerificationType verificationType = VerificationType.None;
//
//        GetDetailByIDParam param = new GetDetailByIDParam();
//        param.setMallID(mallID);
//        param.setVcode(vcode);
//
//        LappResponseT<GetDetailByIDModel> response = getDetailByID(userID, param);
//        if (response == null || response.getCode() != Code.Success.getCode() || response.getData() == null) {
//            return verificationType;
//        }
//
//        Integer verification = response.getData().getVerification();
//        if (verification != null) {
//            for (VerificationType type : VerificationType.values()) {
//                if (type.getCode() == verification) {
//                    verificationType = type;
//                    break;
//                }
//            }
//        }
//
//        return verificationType;
//    }

    /**
     * 根据券ID获取券明细信息（券详情页面适用）
     *
     * @param userID  用户ID
     * @param request 请求参数
     * @return 券明细信息响应
     */
    public LappResponseT<GetDetailByIDModel> getDetailByID(Long userID, GetDetailByIDParam request) {
        LappResponseT<GetDetailByIDModel> response = new LappResponseT<>();
        response.setCode(Code.Success.getCode());

        // 基础信息获取及判断
        if (request == null || request.getMallID() == null || request.getMallID() <= 0
                || (request.getCouponID() == null || request.getCouponID() <= 0)
                && (request.getVcode() == null || request.getVcode().trim().isEmpty())) {
            response.setCode(Code.ParameterError.getCode());
            response.setMessage(Code.ParameterError.getDesc());
            return response;
        }

        // 获取券明细
        GetCVIDetailByIDAndUserParam getCouponRequest = new GetCVIDetailByIDAndUserParam();
        // MallID 已废弃，转换为组织架构节点ID传入 NodeIDList
        getCouponRequest.setNodeIDList(nodeConvertService.toNodeIDList(Collections.singletonList(request.getMallID())));
        getCouponRequest.setUserID(userID);
        getCouponRequest.setCouponID(request.getCouponID());
        getCouponRequest.setVCode(request.getVcode());
        getCouponRequest.setDataType(request.getDataType());

        CouponResult<GetCVIDetailByIDAndUserModel> couponResponse;
        try {
            couponResponse = couponClient.getCVIDetailByIDAndUser(getCouponRequest);
        } catch (Exception ex) {
            response.setCode(Code.DataError.getCode());
            response.setMessage("获取券信息失败【" + ex.getMessage() + "】");
            return response;
        }

        if (couponResponse == null || couponResponse.getCode() != Code.Success.getCode() || couponResponse.getData() == null) {
            response.setCode(Code.DataEmpty.getCode());
            response.setMessage("数据不存在");
            return response;
        }

        // 拼接结果集
        GetCVIDetailByIDAndUserModel data = couponResponse.getData();
        GetDetailByIDModel model = convertToDetailModel(data);

        model.setTypeID(data.getType());
        model.setTypeDesc(getTypeDesc(data.getType()));
        model.setValidityPeriodStart(data.getValidityPeriodStartDesc());
        model.setValidityPeriodEnd(data.getValidityPeriodEndDesc());
        model.setValidityPeriodStartNew(data.getValidityPeriodStartDescNew());
        model.setValidityPeriodEndNew(data.getValidityPeriodEndDescNew());
        model.setOperatorTime(data.getOperatorTimeDesc());
        model.setDesc(data.getCouponDesc());
        model.setPartTime(data.getPartTimeDesc());
        model.setSplitVCode(CouponBusiness.getPresentationVCode(data.getVCode()));
        model.setImgUrl(data.getVCodeUrl());
        model.setCvrID(data.getCardVoucherRuleID());

        if (data.getApplyChannelList() != null && !data.getApplyChannelList().isEmpty()) {
            model.setApplyChannelList(data.getApplyChannelList());
        }

        // 服务器时间（用于前端判断是否生效）
        model.setServerTime(LocalDateTime.now());

        response.setData(model);
        return response;
    }

    /**
     * 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
     *
     * @param request           请求参数
     * @param couponVerdueCount 即将过期券天数
     * @return 我的券列表响应
     */
    public LappResponseT<List<GetAboutCouponModel>> getAboutCoupon(GetAboutCouponParam request, int couponVerdueCount) {
        // 此方法只支持根据页码分页的方式调用， 原先的根据ID分页的不支持（因为要计算偏移量）
        if (request.getPageType() != 2) {
            LappResponseT<List<GetAboutCouponModel>> errorResponse = new LappResponseT<>();
            errorResponse.setCode(Code.ParameterError.getCode());
            errorResponse.setMessage("此接口只支持根据页码分页");
            return errorResponse;
        }

        if (request.getPageSize() > 300) {
            LappResponseT<List<GetAboutCouponModel>> errorResponse = new LappResponseT<>();
            errorResponse.setCode(Code.ParameterError.getCode());
            errorResponse.setMessage("单页条数不能超过300条");
            return errorResponse;
        }

        request.setSearchType(1);

        GetMyCouponListParam clientRequest = new GetMyCouponListParam();
        BeanUtils.copyProperties(request, clientRequest);

        // MallID 已废弃，将其作为组织架构节点ID传入 NodeIDList
        if (request.getMallID() != null && request.getMallID() > 0) {
            clientRequest.setNodeIDList(Collections.singletonList(request.getMallID()));
        }

        CouponResult<List<GetMyCouponListModel>> myCouponListResponse = couponClient.getMyCouponList(clientRequest);

        LappResponseT<List<GetAboutCouponModel>> response = new LappResponseT<>();
        if (myCouponListResponse != null) {
            response.setCode(myCouponListResponse.getCode());
            response.setMessage(myCouponListResponse.getMessage());
            response.setData(convertToAboutCouponModel(myCouponListResponse.getData()));
            handleGetAboutCouponModel(response.getData());
        }

        return response;
    }

    /**
     * 获取即将过期的券的天数
     *
     * @param request           请求参数
     * @param couponVerdueCount 即将过期券天数
     * @return 天数
     */
    public int getCouponVerdueCount(GetAboutCouponParam request, int couponVerdueCount) {
        // 默认是最近 1 天
        int verdueCount = couponVerdueCount;
        // 如果使用了新的按照页码分页的方式，则默认时间调整为最近 7 天（为了兼容老版本小程序）
        if (request.getPageType() == 2) {
            return verdueCount + 6;
        }
        return verdueCount;
    }

    /**
     * 将客户端返回的券列表转换为 getAboutCoupon 专用出参
     *
     * @param source 客户端券列表
     * @return getAboutCoupon 专用券列表
     */
    public List<GetAboutCouponModel> convertToAboutCouponModel(List<GetMyCouponListModel> source) {
        if (source == null) {
            return null;
        }
        List<GetAboutCouponModel> target = new ArrayList<>(source.size());
        for (GetMyCouponListModel item : source) {
            GetAboutCouponModel model = new GetAboutCouponModel();
            BeanUtils.copyProperties(item, model);
            target.add(model);
        }
        return target;
    }

    /**
     * 获取用户可用券列表接口返回Model处理
     *
     * @param myCouponList 我的券列表
     */
    private void handleGetAboutCouponModel(List<GetAboutCouponModel> myCouponList) {
        if (myCouponList == null || myCouponList.isEmpty()) {
            return;
        }

        // 将单张券的适用商户限制为最多5个（有的商场可能配置几百个商户，导致获取到的集合数据量很大，前端渲染很慢）
        for (GetAboutCouponModel coupon : myCouponList) {
            if (coupon.getJoinShopList() != null && coupon.getJoinShopList().size() > 5) {
                coupon.setJoinShopList(coupon.getJoinShopList().stream()
                        .limit(5)
                        .collect(Collectors.toList()));
            }
        }
    }

    /**
     * 转换详情模型
     *
     * @param source 源数据
     * @return 目标模型
     */
    private GetDetailByIDModel convertToDetailModel(GetCVIDetailByIDAndUserModel source) {
        GetDetailByIDModel target = CouponMapping.INSTANCE.toModel(source);

        // 基础字段映射
        target.setId(source.getID());
        target.setName(source.getName());
        target.setSubtitle(source.getSubtitle());
        target.setSingleCosts(BigDecimal.valueOf(source.getSingleCosts()));
        target.setReduceMoney(source.getReduceMoney()==null?null:BigDecimal.valueOf(source.getReduceMoney()));
        target.setDeductible(source.getDeductible()==null?null:BigDecimal.valueOf(source.getDeductible()));
        target.setDiscountAmount(source.getDiscountAmount()==null?null:BigDecimal.valueOf(source.getDiscountAmount()));
        target.setDesc(source.getDesc());
        target.setConsumerHotline(source.getConsumerHotline());
        target.setUseDesc(source.getUseDesc());
        target.setVCode(source.getVCode());
        target.setVerification(source.getVerification());
        target.setState(source.getState());
        target.setIsPwdForVerify(source.getIsPwdForVerify());
        target.setOperationTips(source.getOperationTips());
        target.setInsteadMoney(BigDecimal.valueOf(source.getInsteadMoney()));
        target.setInsteadTime(source.getInsteadTime());
        target.setSubsidy(BigDecimal.valueOf(source.getSubsidy()));
        target.setPlatformType(source.getType());
        target.setIsPartTimeUse(source.getIsPartTimeUse());
        target.setIsAllApplyBusiness(source.getIsAllApplyBusiness());
        target.setApplyChannelList(source.getApplyChannelList());
        target.setEnableTime(source.getEnableTime());
        target.setOverdueTime(source.getOverdueTime());
        target.setUseState(source.getUseState());
        target.setShowType(source.getShowType() );
        if(target.getDptList()==null){
            target.setDptList(new ArrayList<>());
        }

//        target.setMallShopList(source.getJoinShopList() != null ?
//                source.getJoinShopList().stream()
//                        .map(shop -> {
//                            com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetShopByCVRIDModel shopModel =
//                                    new com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetShopByCVRIDModel();
//                            shopModel.setId(shop.getId());
//                            shopModel.setName(shop.getName());
//                            return shopModel;
//                        })
//                        .collect(Collectors.toList()) : null);

        return target;
    }

    /**
     * 获取类型描述
     *
     * @param type 类型
     * @return 描述
     */
    private String getTypeDesc(Integer type) {
        if (type == null) {
            return "";
        }

        return CommonEnum.getEnum(type,CardVoucherType.class).getDesc();
    }

}
