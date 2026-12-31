//package com.jd.mallcoo.cardvoucher.clientapp.website.controller;
//
//import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
//import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCVRIDParam;
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappResponseT;
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity.DailyPartTime;
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetDetailByIDModel;
//import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetShopByCVRIDModel;
//import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
//import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.CouponRuleService;
//import com.jd.mallcoo.cardvoucher.clientapp.website.config.WebConfig;
//import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
//import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
//import com.jd.mallcoo.cardvoucher.enums.Client.Code;
//import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
//import com.jd.mallcoo.framework.utils.JsonUtil;
//import io.swagger.v3.oas.annotations.Operation;
//import io.swagger.v3.oas.annotations.tags.Tag;
//import lombok.extern.slf4j.Slf4j;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.web.bind.annotation.GetMapping;
//import org.springframework.web.bind.annotation.PostMapping;
//import org.springframework.web.bind.annotation.RequestBody;
//import org.springframework.web.bind.annotation.RequestMapping;
//import org.springframework.web.bind.annotation.RequestParam;
//import org.springframework.web.bind.annotation.RestController;
//
//import java.time.LocalTime;
//import java.time.LocalTime;
//import java.util.*;
//
///**
// * 模板控制器
// * 提供券详情页面模板数据
// * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Controllers.TemplateController
// *
// * @author mallcoo
// */
//@Slf4j
//@RestController
//@RequestMapping("template/")
//@Tag(name = "模板", description = "券详情页面模板相关接口")
//public class TemplateController {
//
//    @Autowired
//    private CouponClient couponClient;
//
//    @Autowired
//    private CouponRuleService couponRuleService;
//
//    @Autowired
//    private WebConfig webConfig;
//
//    /**
//     * 券详情数据模型（用于页面渲染）
//     */
//    @lombok.Data
//    public static class CouponDetailViewModel {
//        private String jsonData;
//        private GetDetailByIDModel data;
//        private boolean showVeri;
//        private String siteDomainRes;
//        private String siteDomainCurrent;
//    }
//
//    /**
//     * 券详情页参数
//     */
//    @lombok.Data
//    public static class DetailParam {
//        private Long[] week;
//        private LocalTime[] timeBegin;
//        private LocalTime[] timeEnd;
//        private List<DailyPartTime> dptList;
//    }
//
//    /**
//     * 券详情页面数据
//     * 对应C#: TemplateController.Details
//     *
//     * @param cim        券详情模型
//     * @param isShowVeri 是否显示核销信息
//     * @return 页面数据
//     */
//    @PostMapping("details")
//    @Operation(summary = "券详情页面数据", description = "获取券详情页面渲染所需数据")
//    public LappResponseT<CouponDetailViewModel> details(@RequestBody GetDetailByIDModel cim,
//                                                        @RequestParam(defaultValue = "true") boolean isShowVeri) {
//        List<DailyPartTime> dptList = new ArrayList<>();
//
//        // 处理星期和时段数据
//        if (cim.getWeek() != null) {
//            for (int i = 0; i < cim.getWeek().length; i++) {
//                DailyPartTime dpt = new DailyPartTime();
//                dpt.setWeek(cim.getWeek()[i]);
//
//                if (cim.getTimeBegin() != null && cim.getTimeBegin().length > 0 && i < cim.getTimeBegin().length) {
//                    dpt.setTimeBegin(cim.getTimeBegin()[i]);
//                    if (cim.getTimeEnd() != null && i < cim.getTimeEnd().length) {
//                        dpt.setTimeEnd(cim.getTimeEnd()[i]);
//                    }
//                }
//
//                dptList.add(dpt);
//            }
//        }
//
//        // 重新构建时段列表（转换时间格式）
//        List<DailyPartTime> processedDptList = new ArrayList<>();
//        for (DailyPartTime item : dptList) {
//            DailyPartTime dpt = new DailyPartTime();
//            dpt.setWeek(item.getWeek());
//
//            if (item.getTimeBegin() != null) {
//                dpt.setTimeBegin(LocalTime.of(item.getTimeBegin().getHour(), item.getTimeBegin().getMinute(), 0));
//            }
//            if (item.getTimeEnd() != null) {
//                // 结束时间设为59秒
////                dpt.setTimeEnd(LocalTime.of(item.getTimeEnd().toHoursPart(), item.getTimeEnd().toMinutesPart(), 59));
//                dpt.setTimeEnd(LocalTime.of(item.getTimeEnd().getHour(), item.getTimeEnd().getMinute(), 59));
//            }
//
//            processedDptList.add(dpt);
//        }
//
//        cim.setDptList(processedDptList);
//
//        // 调用服务获取适用时段描述
//        //  需要 CouponBusiness.getPartTime 实现
//
//        List<com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime> dailyPartTimeList = new ArrayList<>();
//        cim.getDptList().forEach(dpt -> {
//            com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime partTime = new com.jd.mallcoo.cardvoucher.entity.rule.DailyPartTime();
//            partTime.setWeek(dpt.getWeek());
//            partTime.setTimeBegin(dpt.getTimeBegin());
//            partTime.setTimeEnd(dpt.getTimeEnd());
//            dailyPartTimeList.add(partTime);
//        });
//
//
//        cim.setPartTime(CouponBusiness.getPartTime(cim.getPartTimeList(), dailyPartTimeList));
//
//        // 构建视图模型
//        CouponDetailViewModel viewModel = new CouponDetailViewModel();
//        viewModel.setJsonData(JsonUtil.serialize(cim));
//        viewModel.setData(cim);
//        viewModel.setShowVeri(isShowVeri);
//        viewModel.setSiteDomainRes(webConfig.getSiteDomainRes());
//        // viewModel.setSiteDomainCurrent(request.getScheme() + "://" + request.getHost());
//
//        LappResponseT<CouponDetailViewModel> response = new LappResponseT<>();
//        response.setCode(Code.Success.getCode());
//        response.setMessage("成功");
//        response.setData(viewModel);
//
//        return response;
//    }
//
//    /**
//     * 卡券预览
//     * 对应C#: TemplateController.Detail_Lapp
//     *
//     * @param cvrID  券规则ID
//     * @param type   数据源类型
//     * @param mallID 商场ID
//     * @return 券详情数据
//     */
//    @GetMapping("detail_lapp")
//    @Operation(summary = "卡券预览", description = "根据券规则ID获取券预览数据")
//    public LappResponseT<GetDetailByIDModel> detailLapp(
//            @RequestParam("cvrID") long cvrID,
//            @RequestParam(value = "type", defaultValue = "0") int type,
//            @RequestParam("mallID") long mallID) {
//
//        LappResponseT<GetDetailByIDModel> response = new LappResponseT<>();
//
//        // 1. 获取券规则信息
//        var cvrInfo = couponRuleService.getCvrInfo(cvrID);
//        if (cvrInfo == null) {
//            response.setCode(Code.DataEmpty.getCode());
//            response.setMessage("获取券信息失败");
//            return response;
//        }
//
//        GetDetailByIDModel cim = new GetDetailByIDModel();
//
//        // 2. 处理时段和星期数据
//        int[] week = null;
//        if (cvrInfo.getPartTimeList() != null && !cvrInfo.getPartTimeList().isEmpty()) {
//            week = cvrInfo.getPartTimeList().stream().mapToInt(Integer::intValue).toArray();
//        }
//
//        LocalTime[] timeBegin = null;
//        LocalTime[] timeEnd = null;
//        if (cvrInfo.getDPTList() != null && !cvrInfo.getDPTList().isEmpty()) {
//            timeBegin = cvrInfo.getDPTList().stream()
//                    .map(dpt -> dpt.getTimeBegin())
//                    .toArray(LocalTime[]::new);
//            timeEnd = cvrInfo.getDPTList().stream()
//                    .map(dpt -> dpt.getTimeEnd())
//                    .toArray(LocalTime[]::new);
//        }
//
//        // 3. 获取券类型简称
//        String typeName = "";
//        if (cvrInfo.getType() > 0) {
//            typeName = getCardVoucherTypeShortName(cvrInfo.getType());
//        }
//        typeName = "优".equals(typeName) ? "惠" : typeName;
//
//        // 4. 获取业态与商户信息
//        List<GetShopByCVRIDModel> mallShopList = null;
//        com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCVRIDParam getShopParam = new GetShopByCVRIDParam();
//        getShopParam.setCVRID(cvrID);
//        getShopParam.setMallID(mallID);
//
//        try {
//            CouponResult<List<GetShopByCVRIDModel>> getShopResponse =
//                    couponClient.getShopByCVRID(getShopParam);
//            if (getShopResponse != null && getShopResponse.getCode() == Code.Success.getCode() && getShopResponse.getData() != null) {
//                // 转换商户信息
//                mallShopList = convertShopList(getShopResponse.getData());
//            }
//        } catch (Exception e) {
//            log.warn("获取商户信息失败: {}", e.getMessage());
//        }
//
//        // 5. 券简介拼接
//        String desc = generateCouponDesc(cvrInfo.getType(),
//                cvrInfo.getDiscountAmount(), cvrInfo.getInsteadMoney(),
//                cvrInfo.getInsteadTime(), cvrInfo.getDeductible(), cvrInfo.getReduceMoney(),
//                cvrInfo.getExchangeInfo(), cvrInfo.getYouHuiInfo(), cvrInfo.getDesc());
//
//        // 6. 结果拼接
//        cim.setConsumerHotline(cvrInfo.getConsumerHotline());
//        cim.setCvrID(cvrID);
//        cim.setDesc(desc);
//        cim.setDptList(null);
//        cim.setIsPwdForVerify(cvrInfo.getIsPwdForVerify());
//        cim.setName(cvrInfo.getName());
//        cim.setShowType(cvrInfo.getShowType());
//        cim.setSubtitle(cvrInfo.getSubtitle());
//        cim.setTimeBegin(timeBegin);
//        cim.setTimeEnd(timeEnd);
//        cim.setExpDate(cvrInfo.getValidityDateDesc());
//        cim.setTypeID(cvrInfo.getType());
//        cim.setTypeName(typeName);
//        cim.setUseDesc(cvrInfo.getUseDesc());
//        cim.setVerification(cvrInfo.getVerification());
//        cim.setPartTimeList(cvrInfo.getPartTimeList());
//        cim.setMallShopList(mallShopList);
//
//        response.setCode(Code.Success.getCode());
//        response.setMessage("成功");
//        response.setData(cim);
//
//        return response;
//    }
//
//    /**
//     * 获取卡券类型简称
//     *
//     * @param type 卡券类型
//     * @return 简称
//     */
//    private String getCardVoucherTypeShortName(int type) {
//        CardVoucherType voucherType = CommonEnum.getEnum(type, CardVoucherType.class);
//
//
//        return voucherType.getDesc();
//    }
//
//    /**
//     * 转换商户列表
//     *
//     * @param source 源商户列表
//     * @return 目标商户列表
//     */
//    private List<GetShopByCVRIDModel> convertShopList(List<GetShopByCVRIDModel> source) {
//        if (source == null) return null;
//
//        List<GetShopByCVRIDModel> result = new ArrayList<>();
//        for (GetShopByCVRIDModel item : source) {
//            GetShopByCVRIDModel model = new GetShopByCVRIDModel();
//            model.setMallID(item.getMallID());
//            model.setMallName(item.getMallName());
//            model.setTypeID(item.getTypeID());
//            model.setTypeName(item.getTypeName());
//            model.setShopList(item.getShopList());
//            result.add(model);
//        }
//        return result;
//    }
//
//    /**
//     * 生成券简介
//     * 对应C#: CouponBusiness.GenerateCouponDesc
//     *
//     * @param type           券类型
//     * @param discountAmount 折扣额度
//     * @param insteadMoney   抵用金额
//     * @param insteadTime    抵消时长
//     * @param deductible     抵扣条件
//     * @param reduceMoney    减免金额
//     * @param exchangeInfo   兑换说明
//     * @param youHuiInfo     优惠说明
//     * @param desc           描述
//     * @return 券简介
//     */
//    private String generateCouponDesc(int type, Double discountAmount,
//                                      Double insteadMoney, Long insteadTime,
//                                      Double deductible, Double reduceMoney,
//                                      String exchangeInfo, String youHuiInfo, String desc) {
//        CardVoucherType voucherType = CommonEnum.getEnum(type, CardVoucherType.class);
//        return CouponBusiness.generateCouponDesc(voucherType,discountAmount,insteadMoney,insteadTime,deductible,reduceMoney,exchangeInfo,youHuiInfo,desc);
//    }
//}
