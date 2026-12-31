package com.jd.mallcoo.open.api.web.service.coupon;

import com.jd.mallcoo.open.api.web.client.coupon.CouponClient;
import com.jd.mallcoo.open.api.web.client.coupon.request.GetPICMIDByAPPIDParam;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetPICMIDByAPPIDResult;
import com.jd.mallcoo.open.api.web.client.coupon.request.GetPutInCouponRuleManageParam;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetPutInCouponRuleManageModel;
import com.jd.mallcoo.open.api.web.client.coupon.response.GetPutInCouponRuleManageModelV2;
import com.jd.mallcoo.open.api.web.client.coupon.response.JoinShopItem;
import com.jd.mallcoo.open.api.web.client.coupon.response.DailyPartTimeItem;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.coupon.entity.DailyPartTime;
import com.jd.mallcoo.open.api.web.model.coupon.entity.JoinShop;
import com.jd.mallcoo.open.api.web.model.coupon.model.GetPutInAllModel;
import com.jd.mallcoo.open.api.web.model.coupon.v2.model.GetPutInAllModelV2;
import com.jd.mallcoo.open.api.web.model.coupon.v3.param.GetPutInAllParamV3;
import com.jd.mallcoo.open.api.web.model.coupon.v4.model.GetPutInPageModelV4;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.util.CouponTools;
import com.jd.mallcoo.open.api.web.util.EncryptHelper;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;

/**
 * 券投放服务
 */
@Slf4j
@Service
public class CouponPutInService {

    @Autowired
    private CouponClient couponClient;

    /**
     * 获取投放ID
     *
     * @param appID 应用ID
     * @return 投放ID列表
     */
    public CompletableFuture<List<String>> getPICMIDByAPPID(String appID) {
        return CompletableFuture.supplyAsync(() -> {
            try {
                GetPICMIDByAPPIDParam param = new GetPICMIDByAPPIDParam();
                param.setAppID(appID);
                param.setPageIndex(1);
                param.setPageSize(999);

                GetPICMIDByAPPIDResult response = couponClient.getPICMIDByAPPID(param);

                if (response != null && response.getPicmIDList() != null) {
                    return response.getPicmIDList();
                }
                return new ArrayList<>();
            } catch (Exception e) {
                log.error("获取投放ID失败: appID={}, error={}", appID, e.getMessage());
                return new ArrayList<>();
            }
        });
    }

    /**
     * 获取所有券规则与对应投放库存信息接口
     *
     * @param basicInfo 开发者基础信息
     * @return 投放信息列表
     */
    public APIResponse<List<GetPutInAllModel>> getPutInAll(BasicInfo basicInfo) {
        APIResponse<List<GetPutInAllModel>> result = new APIResponse<>();

        try {
            // 获取PICMID列表
            List<String> picmIDList = getPICMIDByAPPID(basicInfo.getAppID()).join();
            if (picmIDList == null || picmIDList.isEmpty()) {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
                return result;
            }

            // 调用卡券系统接口
            GetPutInCouponRuleManageParam param = new GetPutInCouponRuleManageParam();
            param.setMallID(basicInfo.getMallID());
            param.setPicmIDList(picmIDList);

            List<GetPutInCouponRuleManageModel> couponResult = couponClient.getPutInCouponRuleManage(param);

            if (couponResult != null) {
                List<GetPutInAllModel> dataList = new ArrayList<>();
                for (GetPutInCouponRuleManageModel item : couponResult) {
                    GetPutInAllModel model = convertToGetPutInAllModel(item);
                    // 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                    if (model.getJoinShopList() != null) {
                        for (JoinShop joinShop : model.getJoinShopList()) {
                            joinShop.setLogo(ImageUtil.getPhotoByUrl(joinShop.getLogo()));
                        }
                    }
                    dataList.add(model);
                }
                result.setData(dataList);
                result.setCode(ClientCode.SUCCESS.getCode());
            } else {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
            }

        } catch (Exception e) {
            log.error("获取券投放信息失败: error={}", e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("获取券投放信息失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 获取所有券规则与对应投放库存信息接口 V2
     *
     * @param basicInfo 开发者基础信息
     * @return 投放信息列表
     */
    public APIResponse<List<GetPutInAllModelV2>> getPutInAllV2(BasicInfo basicInfo) {
        APIResponse<List<GetPutInAllModelV2>> result = new APIResponse<>();

        try {
            // 获取PICMID列表
            List<String> picmIDList = getPICMIDByAPPID(basicInfo.getAppID()).join();
            if (picmIDList == null || picmIDList.isEmpty()) {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
                return result;
            }

            // 调用卡券系统接口
            GetPutInCouponRuleManageParam param = new GetPutInCouponRuleManageParam();
            param.setMallID(basicInfo.getMallID());
            param.setPicmIDList(picmIDList);

            List<GetPutInCouponRuleManageModel> couponResult = couponClient.getPutInCouponRuleManage(param);

            if (couponResult != null) {
                List<GetPutInAllModelV2> dataList = new ArrayList<>();
                for (GetPutInCouponRuleManageModel item : couponResult) {
                    GetPutInAllModelV2 model = convertToGetPutInAllModelV2(item);
                    // 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                    if (model.getJoinShopList() != null) {
                        for (JoinShop joinShop : model.getJoinShopList()) {
                            joinShop.setLogo(ImageUtil.getPhotoByUrl(joinShop.getLogo()));
                        }
                    }
                    dataList.add(model);
                }
                result.setData(dataList);
                result.setCode(ClientCode.SUCCESS.getCode());
            } else {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
            }

        } catch (Exception e) {
            log.error("获取券投放信息V2失败: error={}", e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("获取券投放信息失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 转换为 GetPutInAllModel
     */
    private GetPutInAllModel convertToGetPutInAllModel(GetPutInCouponRuleManageModel item) {
        GetPutInAllModel model = new GetPutInAllModel();
        model.setMallID(item.getMallID());
        model.setMallName(item.getMallName());
        model.setPicmID(item.getPicmID());
        model.setStoreCount(item.getStoreCount());
        model.setStoreOverGount(item.getStoreOverGount());
        model.setEpMaxGet(item.getEpMaxGet());
        model.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
        model.setEdMaxGet(item.getEdMaxGet());
        model.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
        model.setEdMaxGetOverplus(item.getEdMaxGetOverplus());
        model.setCouponRuleNo(item.getCouponRuleNo());
        model.setCouponName(item.getCouponName());
        model.setCouponSubtitle(item.getCouponSubtitle());
        model.setCouponType(item.getCouponType());
        model.setCouponDesc(item.getCouponDesc());
        model.setConsumerHotline(item.getConsumerHotline());
        model.setIsFixedDate(item.getIsFixedDate());
        model.setFixedDateBegin(item.getFixedDateBegin());
        model.setFixedDateEnd(item.getFixedDateEnd());
        model.setDelayEffectiveDays(item.getDelayEffectiveDays());
        model.setDelayEffectiveTime(item.getDelayEffectiveTime());
        model.setEffectiveDays(item.getEffectiveDays());
        model.setEffectiveTime(item.getEffectiveTime());
        model.setPartTimeList(item.getPartTimeList());
        model.setVerification(item.getVerification());
        model.setIsPwdForVerify(item.getIsPwdForVerify());
        model.setShowType(item.getShowType());
        model.setOperationTips(item.getOperationTips());
        model.setUseDesc(item.getUseDesc());

        // 转换JoinShopList
        if (item.getJoinShopList() != null) {
            List<JoinShop> joinShopList = new ArrayList<>();
            for (JoinShopItem shopItem : item.getJoinShopList()) {
                JoinShop joinShop = new JoinShop();
                joinShop.setShopID(shopItem.getShopID());
                joinShop.setShopName(shopItem.getShopName());
                joinShop.setLogo(shopItem.getLogo());
                joinShopList.add(joinShop);
            }
            model.setJoinShopList(joinShopList);
        }

        // 转换DptList
        if (item.getDptList() != null) {
            List<DailyPartTime> dptList = new ArrayList<>();
            for (DailyPartTimeItem dptItem : item.getDptList()) {
                DailyPartTime dpt = new DailyPartTime();
                dpt.setWeek(dptItem.getWeek());
                dpt.setStartTime(dptItem.getStartTime());
                dpt.setEndTime(dptItem.getEndTime());
                dptList.add(dpt);
            }
            model.setDptList(dptList);
        }

        return model;
    }

    /**
     * 转换为 GetPutInAllModelV2
     */
    private GetPutInAllModelV2 convertToGetPutInAllModelV2(GetPutInCouponRuleManageModel item) {
        GetPutInAllModelV2 model = new GetPutInAllModelV2();
        model.setMallID(item.getMallID());
        model.setMallName(item.getMallName());
        model.setPicmID(item.getPicmID());
        model.setStoreCount(item.getStoreCount());
        model.setStoreOverGount(item.getStoreOverGount());
        model.setEpMaxGet(item.getEpMaxGet());
        model.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
        model.setEdMaxGet(item.getEdMaxGet());
        model.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
        model.setEdMaxGetOverplus(item.getEdMaxGetOverplus());
        model.setCouponRuleNo(item.getCouponRuleNo());
        model.setCouponName(item.getCouponName());
        model.setCouponSubtitle(item.getCouponSubtitle());
        model.setCouponType(item.getCouponType());
        model.setCouponDesc(item.getCouponDesc());
        model.setConsumerHotline(item.getConsumerHotline());
        model.setIsFixedDate(item.getIsFixedDate());
        model.setFixedDateBegin(item.getFixedDateBegin());
        model.setFixedDateEnd(item.getFixedDateEnd());
        model.setDelayEffectiveDays(item.getDelayEffectiveDays());
        model.setDelayEffectiveTime(item.getDelayEffectiveTime());
        model.setEffectiveDays(item.getEffectiveDays());
        model.setEffectiveTime(item.getEffectiveTime());
        model.setPartTimeList(item.getPartTimeList());
        model.setVerification(item.getVerification());
        model.setIsPwdForVerify(item.getIsPwdForVerify());
        model.setShowType(item.getShowType());
        model.setOperationTips(item.getOperationTips());
        model.setUseDesc(item.getUseDesc());

        // 转换JoinShopList
        if (item.getJoinShopList() != null) {
            List<JoinShop> joinShopList = new ArrayList<>();
            for (JoinShopItem shopItem : item.getJoinShopList()) {
                JoinShop joinShop = new JoinShop();
                joinShop.setShopID(shopItem.getShopID());
                joinShop.setShopName(shopItem.getShopName());
                joinShop.setLogo(shopItem.getLogo());
                joinShopList.add(joinShop);
            }
            model.setJoinShopList(joinShopList);
        }

        // 转换DptList
        if (item.getDptList() != null) {
            List<DailyPartTime> dptList = new ArrayList<>();
            for (DailyPartTimeItem dptItem : item.getDptList()) {
                DailyPartTime dpt = new DailyPartTime();
                dpt.setWeek(dptItem.getWeek());
                dpt.setStartTime(dptItem.getStartTime());
                dpt.setEndTime(dptItem.getEndTime());
                dptList.add(dpt);
            }
            model.setDptList(dptList);
        }

        return model;
    }

    /**
     * 获取投放ID（分页）
     *
     * @param appID              应用ID
     * @param requestPICMIDList  请求入参中的原始投放ID集合（加密的）
     * @param pageIndex          当前页码
     * @param pageSize           每页展示条数
     * @return 投放ID列表（加密的）
     */
    public List<String> getPICMIDPageByAPPID(String appID, List<String> requestPICMIDList, int pageIndex, int pageSize) {
        try {
            // 请求入参中的投放ID集合处理（解密）
            List<Long> requestPICMIDLongList = new ArrayList<>();
            if (requestPICMIDList != null && !requestPICMIDList.isEmpty()) {
                for (String picmIDStr : requestPICMIDList) {
                    try {
                        String decrypted = EncryptHelper.des3Decrypt(picmIDStr);
                        requestPICMIDLongList.add(Long.parseLong(decrypted));
                    } catch (Exception e) {
                        log.warn("解密PICMID失败: {}", picmIDStr);
                    }
                }
            }

            // 调用API获取所有PICMID
            GetPICMIDByAPPIDParam param = new GetPICMIDByAPPIDParam();
            param.setAppID(appID);
            param.setPageIndex(1);
            param.setPageSize(999);

            GetPICMIDByAPPIDResult response = couponClient.getPICMIDByAPPID(param);

            if (response == null || response.getPicmIDList() == null) {
                return new ArrayList<>();
            }

            List<String> allPicmIDList = response.getPicmIDList();
            if (allPicmIDList == null || allPicmIDList.isEmpty()) {
                return new ArrayList<>();
            }

            // 如果请求中有指定的PICMID列表，则进行过滤
            List<Long> filteredPicmIDList;
            if (!requestPICMIDLongList.isEmpty()) {
                // 将API返回的PICMID转换为Long进行比较
                List<Long> allPicmIDLongList = allPicmIDList.stream()
                        .map(Long::parseLong)
                        .collect(Collectors.toList());
                // 取交集
                filteredPicmIDList = allPicmIDLongList.stream()
                        .filter(requestPICMIDLongList::contains)
                        .collect(Collectors.toList());
            } else {
                filteredPicmIDList = allPicmIDList.stream()
                        .map(Long::parseLong)
                        .collect(Collectors.toList());
            }

            // 分页处理
            int skipCount = (pageIndex - 1) * pageSize;
            List<Long> pagedPicmIDList = filteredPicmIDList.stream()
                    .skip(skipCount)
                    .limit(pageSize)
                    .collect(Collectors.toList());

            // 加密返回
            List<String> encryptedPicmIDList = new ArrayList<>();
            for (Long picmID : pagedPicmIDList) {
                encryptedPicmIDList.add(EncryptHelper.des3Encrypt(picmID.toString()));
            }

            return encryptedPicmIDList;

        } catch (Exception e) {
            log.error("获取投放ID分页失败: appID={}, error={}", appID, e.getMessage());
            return new ArrayList<>();
        }
    }

    /**
     * 获取所有券规则与对应投放库存信息接口 V3（分页版本）
     *
     * @param param     分页参数
     * @param basicInfo 开发者基础信息
     * @return 投放信息列表
     */
    public APIResponse<List<GetPutInAllModelV2>> getPutInAllV3(GetPutInAllParamV3 param, BasicInfo basicInfo) {
        APIResponse<List<GetPutInAllModelV2>> result = new APIResponse<>();

        try {
            // 获取PICMID列表（分页）
            List<String> picmIDList = getPICMIDPageByAPPID(
                    basicInfo.getAppID(),
                    param.getPicmIDList(),
                    param.getPageIndex(),
                    param.getPageSize()
            );

            if (picmIDList == null || picmIDList.isEmpty()) {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
                return result;
            }

            // 调用卡券系统接口
            GetPutInCouponRuleManageParam apiParam = new GetPutInCouponRuleManageParam();
            apiParam.setMallID(basicInfo.getMallID());
            apiParam.setPicmIDList(picmIDList);

            List<GetPutInCouponRuleManageModel> couponResult = couponClient.getPutInCouponRuleManage(apiParam);

            if (couponResult != null) {
                List<GetPutInAllModelV2> dataList = new ArrayList<>();
                for (GetPutInCouponRuleManageModel item : couponResult) {
                    GetPutInAllModelV2 model = convertToGetPutInAllModelV2(item);
                    // 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                    if (model.getJoinShopList() != null) {
                        for (JoinShop joinShop : model.getJoinShopList()) {
                            joinShop.setLogo(ImageUtil.getPhotoByUrl(joinShop.getLogo()));
                        }
                    }
                    dataList.add(model);
                }
                result.setData(dataList);
                result.setCode(ClientCode.SUCCESS.getCode());
            } else {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
            }

        } catch (Exception e) {
            log.error("获取券投放信息V3失败: error={}", e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("获取券投放信息失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 分页获取投放的券模板信息 V4
     *
     * @param param     分页参数
     * @param basicInfo 开发者基础信息
     * @return 投放信息列表
     */
    public APIResponse<List<GetPutInPageModelV4>> getPutInPage(GetPutInAllParamV3 param, BasicInfo basicInfo) {
        APIResponse<List<GetPutInPageModelV4>> result = new APIResponse<>();

        try {
            // 获取PICMID列表（分页）
            List<String> picmIDList = getPICMIDPageByAPPID(
                    basicInfo.getAppID(),
                    param.getPicmIDList(),
                    param.getPageIndex(),
                    param.getPageSize()
            );

            if (picmIDList == null || picmIDList.isEmpty()) {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
                return result;
            }

            // 调用卡券系统接口V2
            GetPutInCouponRuleManageParam apiParam = new GetPutInCouponRuleManageParam();
            apiParam.setMallID(basicInfo.getMallID());
            apiParam.setPicmIDList(picmIDList);

            List<GetPutInCouponRuleManageModelV2> couponResult = couponClient.getPutInCouponRuleManageV2(apiParam);

            if (couponResult != null) {
                List<GetPutInPageModelV4> dataList = new ArrayList<>();
                for (GetPutInCouponRuleManageModelV2 item : couponResult) {
                    GetPutInPageModelV4 model = convertToGetPutInPageModelV4(item);
                    // 将支持的商户Logo地址从内部转换为外部可访问的完整地址
                    if (model.getJoinShopList() != null) {
                        for (JoinShop joinShop : model.getJoinShopList()) {
                            joinShop.setLogo(ImageUtil.getPhotoByUrl(joinShop.getLogo()));
                        }
                    }
                    // 转换商场Logo
                    model.setMallLogo(ImageUtil.getPhotoByUrl(model.getMallLogo()));
                    dataList.add(model);
                }
                result.setData(dataList);
                result.setCode(ClientCode.SUCCESS.getCode());
            } else {
                result.setCode(ClientCode.DATA_IS_NULL.getCode());
                result.setMessage(ClientCode.DATA_IS_NULL.getDescription());
            }

        } catch (Exception e) {
            log.error("获取券投放信息V4失败: error={}", e.getMessage(), e);
            result.setCode(ClientCode.ERROR.getCode());
            result.setMessage("获取券投放信息失败: " + e.getMessage());
        }

        return result;
    }

    /**
     * 转换为 GetPutInPageModelV4
     */
    private GetPutInPageModelV4 convertToGetPutInPageModelV4(GetPutInCouponRuleManageModelV2 item) {
        GetPutInPageModelV4 model = new GetPutInPageModelV4();
        model.setMallLogo(item.getMallLogo());
        model.setMallName(item.getMallName());
        model.setPicmID(item.getPicmID());
        model.setStoreCount(item.getStoreCount());
        model.setStoreOverCount(item.getStoreOverCount());
        model.setEpMaxGet(item.getEpMaxGet());
        model.setIsEPMaxGetInfinite(item.getIsEPMaxGetInfinite());
        model.setEdMaxGet(item.getEdMaxGet());
        model.setIsEDMaxGetInfinite(item.getIsEDMaxGetInfinite());
        model.setEdMaxGetOverplus(item.getEdMaxGetOverplus());
        model.setEpedMaxGet(item.getEpedMaxGet());
        model.setIsEPEDMaxGetInfinite(item.getIsEPEDMaxGetInfinite());
        model.setRuleNo(item.getRuleNo());
        model.setName(item.getName());
        model.setSubtitle(item.getSubtitle());
        model.setSingleCosts(item.getSingleCosts());
        model.setSubsidy(item.getSubsidy());
        model.setType(item.getType());
        model.setReduceMoney(item.getReduceMoney());
        model.setDeductible(item.getDeductible());
        model.setDiscountAmount(item.getDiscountAmount());
        model.setInsteadMoney(item.getInsteadMoney());
        model.setInsteadTime(item.getInsteadTime());
        model.setDesc(item.getDesc());
        model.setConsumerHotline(item.getConsumerHotline());
        model.setIndateType(item.getIndateType());
        model.setIndateDesc(item.getIndateDesc());
        model.setFixedDateBegin(item.getFixedDateBegin());
        model.setFixedDateEnd(item.getFixedDateEnd());
        model.setDelayEffectiveDays(item.getDelayEffectiveDays());
        model.setDelayEffectiveTime(item.getDelayEffectiveTime());
        model.setEffectiveDays(item.getEffectiveDays());
        model.setEffectiveTime(item.getEffectiveTime());
        model.setDateCycleType(item.getDateCycleType());
        model.setPartTimeList(item.getPartTimeList());
        model.setVerification(item.getVerification());
        model.setExchangeInfo(item.getExchangeInfo());
        model.setYouHuiInfo(item.getYouHuiInfo());
        model.setUseDesc(item.getUseDesc());

        // 转换JoinShopList
        if (item.getJoinShopList() != null) {
            List<JoinShop> joinShopList = new ArrayList<>();
            for (JoinShopItem shopItem : item.getJoinShopList()) {
                JoinShop joinShop = new JoinShop();
                joinShop.setShopID(shopItem.getShopID());
                joinShop.setShopName(shopItem.getShopName());
                joinShop.setLogo(shopItem.getLogo());
                joinShopList.add(joinShop);
            }
            model.setJoinShopList(joinShopList);
        }

        // 转换DptList
        if (item.getDptList() != null) {
            List<DailyPartTime> dptList = new ArrayList<>();
            for (DailyPartTimeItem dptItem : item.getDptList()) {
                DailyPartTime dpt = new DailyPartTime();
                dpt.setWeek(dptItem.getWeek());
                dpt.setStartTime(dptItem.getStartTime());
                dpt.setEndTime(dptItem.getEndTime());
                dptList.add(dpt);
            }
            model.setDptList(dptList);
        }

        return model;
    }
}
