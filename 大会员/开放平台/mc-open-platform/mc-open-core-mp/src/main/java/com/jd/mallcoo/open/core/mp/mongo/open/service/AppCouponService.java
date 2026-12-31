package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.open.common.utils.EnumUtil;
import com.jd.mallcoo.open.contract.mpapi.*;
import com.jd.mallcoo.open.contract.mpapi.dto.AppCouponListDTO;
import com.jd.mallcoo.open.contract.proxy.client.CouponApiService;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.GetCouponRuleListIn;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.GetCouponRuleListOut;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.PutInCouponEntity;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.PutInEntity;
import com.jd.mallcoo.open.contract.proxy.dto.rpc.APIResponse;
import com.jd.mallcoo.open.contract.proxy.request.GetCouponRuleListRequest;
import com.jd.mallcoo.open.contract.proxy.request.PutInCouponsRequest;
import com.jd.mallcoo.open.contract.proxy.response.PutInCouponBatchResponse;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.contract.utils.Pager;
import com.jd.mallcoo.open.repository.open.CouponPutInInfoRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.open.enums.CardVoucherType;
import com.jd.mallcoo.open.enums.StatusEnum;
import com.jd.mallcoo.open.enums.VerificationType;
import com.jd.mallcoo.open.model.mongo.open.entity.CouponPutInInfo;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

@Service
public class AppCouponService {

    private static final int limit = 50;

    @Autowired
    private CouponPutInInfoRepository couponPutInInfoRepository;
    @Autowired
    private CouponApiService couponApiService;

    public BizResult<Pager<AppCouponListDTO>> getPageList(GetAppCouponPageRequest request) {
        Pager<CouponPutInInfo> pager = couponPutInInfoRepository.pageList(request);
        List<CouponPutInInfo> loaclPutInList = pager.getData();
        if (CollectionUtils.isEmpty(loaclPutInList)) {
            return BizResultBuilder.Success();
        }

        GetCouponRuleListRequest queryList = new GetCouponRuleListRequest();
        for (CouponPutInInfo item : loaclPutInList) {
            if (item.getCvrId() != null && item.getCvrId() > 0){
                queryList.getGetCouponRuleInList().add(new GetCouponRuleListIn(item.getCvrId(), item.getPicmId()));
            }
        }
        var response = couponApiService.couponRuleList(queryList);
        List<AppCouponListDTO> list = new ArrayList<>();
        if (response.getCode() == 1 && response.getData() != null && response.getData().getGetCouponRuleOutList() != null) {
            for (GetCouponRuleListOut item : response.getData().getGetCouponRuleOutList()) {
                AppCouponListDTO dto = new AppCouponListDTO();
                dto.setCouponName(item.getName());
                dto.setCouponRuleNo(item.getRuleNo());
                dto.setCouponType(item.getType());
                dto.setCouponTypeName(EnumUtil.getDesc(item.getType(), CardVoucherType.class));
                dto.setCvrId(item.getId());
                dto.setIsPwdForVerify(item.getIsPwdForVerify() ? "是" : "否");
                dto.setVerification(EnumUtil.getDesc(item.getVerification(), VerificationType.class));
                dto.setStoreCount(item.getStoreCount());
                dto.setStoreOverCount(item.getStoreOverGount());

                if (item.getPutInID() < 1) {
                    dto.setState("投放失败");
                    dto.setPicmId(0L);
                    var entity = loaclPutInList.stream()
                            .filter(x -> Objects.equals(x.getCvrId(), item.getId()) &&
                                    Objects.equals(x.getPicmId(), 0L) &&
                                    Objects.equals(x.getStatus(), StatusEnum.Freeze.getCode()))
                            .findFirst().orElse(null);
                    if (entity != null) {
                        dto.setEdMaxGet(entity.getEdMaxGet());
                        dto.setEpMaxGet(entity.getEpMaxGet());
                        dto.setIsEDMaxGetInfinite(entity.getIsEDMaxGetInfinite());
                        dto.setIsEPMaxGetInfinite(entity.getIsEPMaxGetInfinite());
                        dto.setPutInStoreCount(entity.getStoreCount());
                    }
                } else {
                    dto.setState("投放成功");
                    dto.setPicmId(item.getPutInID());
                    dto.setEdMaxGet(item.getEdMaxGet());
                    dto.setEpMaxGet(item.getEpMaxGet());
                    dto.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
                    dto.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
                    dto.setPutInStoreOverCount(item.getPutInStoreOverGount());
                    dto.setPutInStoreCount(item.getPutInStoreCount());
                    dto.setEdMaxGetOverplus(item.getEdMaxGetOverplus());
                }
                list.add(dto);
            }
        }
        return BizResultBuilder.Success(new Pager<>(pager.getPageIndex(), pager.getPageSize(), list.size(), list));
    }

    public BizResult<Void> add(AddAppCouponRequest request) {
        int newCount = request.getPutInfoList().size();
        if (newCount > limit){
            return BizResultBuilder.Fail(String.format("最多保存%s张券", limit));
        }
        long oldCount = couponPutInInfoRepository.countByAppId(request.getAppId());
        if (oldCount + newCount > limit){
            return BizResultBuilder.Fail(String.format("最多保存%s张券", limit));
        }
        long userId = AuthContextUtil.getCurrentUser().getId();
        String userName = AuthContextUtil.getCurrentUser().getName();
        for (AddPutInInfoApp addPutInInfoApp : request.getPutInfoList()) {
            CouponPutInInfo entity = new CouponPutInInfo();
            entity.setMallID(request.getMallId());
            entity.setDevId(request.getDevId());
            entity.setAppID(request.getAppId());
            entity.setAppName(request.getName());
            entity.setPicmId(0L);
            entity.setCvrId(addPutInInfoApp.getCvrId());
            entity.setCouponName(addPutInInfoApp.getCouponName());
            entity.setCouponRuleNo(addPutInInfoApp.getCouponRuleNo());
            entity.setCouponType(addPutInInfoApp.getCouponType());
            entity.setStoreCount(0);
            entity.setEpMaxGet(0);
            entity.setIsEPMaxGetInfinite(true);
            entity.setEdMaxGet(0);
            entity.setIsEDMaxGetInfinite(true);
            entity.setUpdating(0);
            entity.setCreatorId(userId);
            entity.setCreator(userName);
            entity.setUpdatorId(userId);
            entity.setUpdator(userName);
            entity.setStatus(StatusEnum.Freeze.getCode());
            boolean existed = couponPutInInfoRepository.existsByAppIdAndCvrId(request.getAppId(), addPutInInfoApp.getCvrId());
            if (!existed){
                couponPutInInfoRepository.insert(entity);
            }
        }
        return BizResultBuilder.Success();
    }

    public BizResult<Void> update(UpdatePutInInfoApp request) {
        CouponPutInInfo couponPutInInfo = couponPutInInfoRepository.getByAppIdAndCvrId(request.getAppId(), request.getCvrId());
        if (couponPutInInfo == null || couponPutInInfo.getId() < 1){
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }
        if (Objects.equals(couponPutInInfo.getUpdating(), 1)){
            return BizResultBuilder.Fail("券正在投放中，请稍后再试");
        }
        // 防止更新时数据被删除
        couponPutInInfoRepository.updateUpdating(couponPutInInfo.getId(), 1);
        try {
            PutInCouponsRequest putInCouponsRequest = new PutInCouponsRequest();
            putInCouponsRequest.setMallID(couponPutInInfo.getMallID());
            putInCouponsRequest.setUserID(AuthContextUtil.getCurrentUser().getId());
            putInCouponsRequest.setUserName(AuthContextUtil.getCurrentUser().getName());

            PutInCouponEntity putInCouponEntity = new PutInCouponEntity();
            putInCouponEntity.setId(couponPutInInfo.getPicmId());
            putInCouponEntity.setCardVoucherRuleID(couponPutInInfo.getCvrId());
            putInCouponEntity.setType(couponPutInInfo.getCouponType());
            putInCouponEntity.setPutInChannelID(12L);
            putInCouponEntity.setStoreCount(request.getOperationCount());
            putInCouponEntity.setEpMaxGet(request.getEpMaxGet());
            putInCouponEntity.setIsEPMaxGetInfinite(request.getIsEPMaxGetInfinite());
            putInCouponEntity.setEdMaxGet(request.getEdMaxGet());
            putInCouponEntity.setIsEDMaxGetInfinite(request.getIsEDMaxGetInfinite());
            putInCouponEntity.setThirdPartyID(couponPutInInfo.getAppID());
            putInCouponEntity.setThirdPartyName(couponPutInInfo.getAppName());
            putInCouponEntity.setThirdPartyItemID(couponPutInInfo.getId());

            if (couponPutInInfo.getPicmId() == null || couponPutInInfo.getPicmId() < 1){
                // 新增
                putInCouponsRequest.getAddPutInCoupon().add(putInCouponEntity);
            } else {
                //更新
                putInCouponsRequest.getUpdatePutInCoupon().add(putInCouponEntity);
            }
            BizResult<PutInCouponBatchResponse> result = changeCoupon(putInCouponsRequest);
            if (result.getBizCode() == 1 && result.getData() != null && result.getData().getItemResult() != null){
                String key = String.valueOf(putInCouponEntity.getThirdPartyID()) + putInCouponEntity.getThirdPartyItemID();
                PutInEntity putInEntity = result.getData().getItemResult().get(key);
                if (putInEntity != null){
                    couponPutInInfoRepository.updatePicmid((Long) putInCouponEntity.getThirdPartyItemID(), putInEntity.getPutInID(), request);
                    return BizResultBuilder.Success();
                } else {
                    return BizResultBuilder.Create(BizCodeEnum.ERROR);
                }
            } else {
                return BizResultBuilder.Fail(result.getMsg());
            }
        } finally {
            couponPutInInfoRepository.updateUpdating(couponPutInInfo.getId(), 0);
        }
    }

    public BizResult<Void> delete(DeleteCouponRequest request) {
        CouponPutInInfo couponPutInInfo = couponPutInInfoRepository.getByAppIdAndCvrId(request.getAppId(), request.getCvrId());
        if (couponPutInInfo == null || couponPutInInfo.getId() < 1){
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }
        if (Objects.equals(couponPutInInfo.getUpdating(), 1)){
            return BizResultBuilder.Fail("券正在投放中，请稍后再试");
        }
        if (couponPutInInfo.getPicmId() == null || couponPutInInfo.getPicmId() < 1) {
            couponPutInInfoRepository.deleteById(couponPutInInfo.getId());
            return BizResultBuilder.Success();
        }
        PutInCouponsRequest putInCouponsRequest = new PutInCouponsRequest();
        PutInCouponEntity putInCouponEntity = new PutInCouponEntity(couponPutInInfo.getPicmId(), couponPutInInfo.getId());
        putInCouponsRequest.getDeletePutInCoupon().add(putInCouponEntity);
        putInCouponsRequest.setMallID(couponPutInInfo.getMallID());
        putInCouponsRequest.setUserID(AuthContextUtil.getCurrentUser().getId());
        putInCouponsRequest.setUserName(AuthContextUtil.getCurrentUser().getName());
        BizResult<PutInCouponBatchResponse> result = changeCoupon(putInCouponsRequest);
        if (result.getBizCode() == 1) {
            couponPutInInfoRepository.deleteById(couponPutInInfo.getId());
            return BizResultBuilder.Success();
        } else {
            return BizResultBuilder.Fail(result.getMsg());
        }
    }

    private BizResult<PutInCouponBatchResponse> changeCoupon(PutInCouponsRequest request) {
        APIResponse<PutInCouponBatchResponse> response = couponApiService.putInCouponBatch(request);
        if (response.getCode() == 1 && response.getData() != null && !StringUtils.hasText(response.getData().getFailKey())) {
            return BizResultBuilder.Success(response.getData());
        } else {
            return BizResultBuilder.Fail(response.getMessage());
        }
    }
}
