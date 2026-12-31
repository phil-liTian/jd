package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.CardVoucherRuleResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.GetSelViewRequest;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetRules_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.PlatformService;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import com.jd.mallcoo.cardvoucher.mp.service.dict.DataDictCardVoucher;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.CardVoucherRuleMapping;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.*;

@RestController
@RequestMapping("/CVRuleTemp/SelCVRule/")
@Tag(name = "选券控件")
@Deprecated
public class SelCVRuleController {

    private static final Logger logger = LoggerFactory.getLogger(SelCVRuleController.class);

    @Autowired
    private CardVoucherRuleService cvrService;

    @Autowired
    private CMSService cmsService;

    @Autowired
    private PlatformService platformService;

    @Autowired
    private CouponClient couponClient;

//    @ModelAttribute
//    public void setResponseHeader(HttpServletRequest request, HttpServletResponse response) {
//        WebConfig.crossDomain(request, response);
//    }

    @GetMapping("PlatformNavigation")
    @Operation(summary = "券渠道导航组件")
    public String platformNavigation(
            @RequestParam Long mallID,
            @RequestParam Integer platformType,
            Model model) {
        model.addAttribute("PlatformTypes", platformService.getPTIntByMall(mallID));
        model.addAttribute("MallID", mallID);
        model.addAttribute("PlatformType", platformType);
        return "SelCVRule/PlatformNavigation";
    }

    @GetMapping("GetPTIntByMall")

    @Operation(summary = "获取当前商场所有可用券渠道")
    public Map<String, Object> getPTIntByMall(@RequestParam Long mallID) {
        List<Integer> ptIntList = platformService.getPTIntByMall(mallID);
        Map<String, Object> result = new HashMap<>();
        result.put("m", 1);
        result.put("d", ptIntList);
        return result;
    }

    @GetMapping("List")
    @Operation(summary = "模板List【单选】")
    public Map<String, Object> list(
            @RequestParam Long mallID,
            @RequestParam(required = false) Long shopID,
            @RequestParam(required = false) String type,
            @RequestParam(required = false) String platformsToShow,
            @RequestParam(defaultValue = "0") Long mgroupID,
            @RequestParam(required = false) String applyChannel,
            @RequestParam(defaultValue = "0") Integer verification,
            @RequestParam(defaultValue = "true") Boolean isOnlyValidData) {
        Map<String, Object> model = new HashMap<>();
        model.put("SelectType", 1);
        return listPub(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData, model);
    }

    @GetMapping("ListMultiple")
    @Operation(summary = "模板List【多选】")
    public Map<String, Object> listMultiple(
            @RequestParam Long mallID,
            @RequestParam(required = false) Long shopID,
            @RequestParam(required = false) String type,
            @RequestParam(required = false) String platformsToShow,
            @RequestParam(defaultValue = "0") Long mgroupID,
            @RequestParam(required = false) String applyChannel,
            @RequestParam(defaultValue = "0") Integer verification,
            @RequestParam(defaultValue = "true") Boolean isOnlyValidData) {
        Map<String, Object> model = new HashMap<>();
        model.putIfAbsent("SelectType", 2);
        return listPub(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData, model);
    }

    @GetMapping("ListWhole")
    @Operation(summary = "模板List【完整页面-单选】")
    public Map<String, Object> listWhole(
            @RequestParam Long mallID,
            @RequestParam(required = false) Long shopID,
            @RequestParam(required = false) String type,
            @RequestParam(required = false) String platformsToShow,
            @RequestParam(defaultValue = "0") Long mgroupID,
            @RequestParam(required = false) String applyChannel,
            @RequestParam(defaultValue = "0") Integer verification,
            @RequestParam(defaultValue = "true") Boolean isOnlyValidData) {
        Map<String, Object> model = list(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        model.put("IsWhole", 1);
        return model;
    }

    @GetMapping("ListMultipleWhole")
    @Operation(summary = "模板List【完整页面-多选】")
    public Map<String, Object> listMultipleWhole(
            @RequestParam Long mallID,
            @RequestParam(required = false) Long shopID,
            @RequestParam(required = false) String type,
            @RequestParam(required = false) String platformsToShow,
            @RequestParam(defaultValue = "0") Long mgroupID,
            @RequestParam(required = false) String applyChannel,
            @RequestParam(defaultValue = "0") Integer verification,
            @RequestParam(defaultValue = "true") Boolean isOnlyValidData) {

        Map<String, Object> model = listMultiple(mallID, shopID, type, platformsToShow, mgroupID, applyChannel, verification, isOnlyValidData);
        model.put("IsWhole", 1);
        return model;
    }

    private Map<String, Object> listPub(
            Long mallID, Long shopID, String type, String platformsToShow,
            Long mgroupID, String applyChannel, Integer verification,
            Boolean isOnlyValidData, Map<String, Object> model) {
        model.put("mallID", mallID);
        model.put("mgroupID", mgroupID);
        model.put("LevelType", CouponBusiness.getLevelByID(mgroupID, mallID, shopID));

        if (mgroupID <= 0 && mallID > 0) {
            model.put("mgroupID", cmsService.getGroupIDByMall(mallID));
        }

        model.put("Type", type);

        if (shopID != null && shopID > 0) {
            model.put("shopID", shopID);
        }

        List<dictItem> cardVoucherTypeDicts = typeToDic(type);
        model.put("platformToShow", getPlatformToShow(mallID, platformsToShow));
        model.put("applyChannel", applyChannel);
        model.put("verification", verification);
        model.put("isOnlyValidData", isOnlyValidData);
        model.put("cardVoucherTypeDicts", cardVoucherTypeDicts);

        return model;
    }

    record  dictItem(int Key,String Value){};
    private List<dictItem> typeToDic(String type) {
        List<dictItem> list=new ArrayList<>();
        DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.clear();
        if (type == null || type.trim().isEmpty()) {
            DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(CardVoucherType.Vouchers, CardVoucherType.Vouchers.getDesc());
            DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(CardVoucherType.DiscountCoupon, CardVoucherType.DiscountCoupon.getDesc());
            DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(CardVoucherType.ExchangeVoucher, CardVoucherType.ExchangeVoucher.getDesc());
            DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(CardVoucherType.Coupon, CardVoucherType.Coupon.getDesc());
            DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(CardVoucherType.ParkingTicket, CardVoucherType.ParkingTicket.getDesc());

            list.add(new dictItem(CardVoucherType.Vouchers.getCode(), CardVoucherType.Vouchers.getDesc()));
            list.add(new dictItem(CardVoucherType.DiscountCoupon.getCode(), CardVoucherType.DiscountCoupon.getDesc()));
            list.add(new dictItem(CardVoucherType.ExchangeVoucher.getCode(), CardVoucherType.ExchangeVoucher.getDesc()));
            list.add(new dictItem(CardVoucherType.Coupon.getCode(), CardVoucherType.Coupon.getDesc()));
            list.add(new dictItem(CardVoucherType.ParkingTicket.getCode(), CardVoucherType.ParkingTicket.getDesc()));
        } else {
            String[] strs = type.split(",");
            for (String str : strs) {
                try {
                    int typeValue = Integer.parseInt(str.trim());
                    CardVoucherType cvType = CommonEnum.getEnum(typeValue, CardVoucherType.class);
                    if (cvType != null) {
                        DataDictCardVoucher.CARD_VOUCHER_TYPE_DICT.put(cvType, cvType.getDesc());
                        list.add(new dictItem(cvType.getCode(), cvType.getDesc()));
                    }
                } catch (NumberFormatException e) {
                    logger.warn("Invalid card voucher type: {}", str);
                }
            }
        }
        return  list;
    }

    private List<PlatformType> getPlatformToShow(Long mallID, String platformsToShow) {
        List<PlatformType> supportPlatformEnumList = platformService.getShowPTByMall(mallID);
        List<PlatformType> platformsToShowList = getEnumListByString(platformsToShow);
        List<PlatformType> platformToShowBag = new ArrayList<>();
        if (!platformsToShowList.isEmpty()) {
            for (PlatformType item : platformsToShowList) {
                if (supportPlatformEnumList.contains(item)) {
                    platformToShowBag.add(item);
                }
            }
            if (!platformToShowBag.isEmpty()) {
                return platformToShowBag;
            } else {
                return supportPlatformEnumList;
            }
        } else {
            return supportPlatformEnumList;
        }
    }

    private List<PlatformType> getEnumListByString(String enumString) {
        List<PlatformType> platforms = new ArrayList<>();

        if (enumString != null && !enumString.trim().isEmpty()) {
            List<String> enumArray = Arrays.asList(enumString.split(","));
            for (String enumItem : enumArray) {
                try {
                    int itemInt = Integer.parseInt(enumItem.trim());
                    PlatformType platformType = CommonEnum.getEnum(itemInt, PlatformType.class);
                    if (platformType != null) {
                        platforms.add(platformType);
                    }
                } catch (NumberFormatException e) {
                    continue;
                }
            }
        }
        return platforms;
    }

    @PostMapping("ListView")

    @Operation(summary = "奖券模板ListView")
    public Result<Map<String, Object>> listView(
            CardVoucherRule cvr,
            @RequestParam(required = false) Long shopID,
            @RequestParam Integer pageIndex,
            @RequestParam Integer pageSize,
            @RequestParam String type) {
        List<CardVoucherType> typeList = new ArrayList<>();
        if (type != null && !type.trim().isEmpty()) {
            String[] strs = type.split(",");
            for (String item : strs) {
                try {
                    int typeValue = Integer.parseInt(item.trim());
                    if (typeValue > 0) {
                        CardVoucherType cvType = CommonEnum.getEnum(typeValue, CardVoucherType.class);
                        if (cvType != null) {
                            typeList.add(cvType);
                        }
                    }
                } catch (NumberFormatException e) {
                    logger.warn("Invalid type value: {}", item);
                }
            }
        }

        cvr.setFixedDateEnd(LocalDateTime.now());
        Result<List<CardVoucherRuleResponse>> data = cvrService.getPageList2(cvr, typeList,
                TimeUtil.getLocalDateTimeMin(), TimeUtil.getLocalDateTimeMin(), null, pageSize, pageIndex, shopID, true);

        Map<String, Object> map = new HashMap<>();
        map.put("List", data.getData());
        map.put("Total", data.getCount());
        map.put("PageIndex", pageIndex);
        map.put("PageSize", pageSize);

        return ResultBuilder.success(map);
    }

    @PostMapping("SelView")

    @Operation(summary = "券模板ListView【单选】")
    public Result<Map<String, Object>> selView(
            @RequestBody GetSelViewRequest request
    ) {
        Map<String, Object> map = new HashMap<>();
        CardVoucherRule cvr = request.getCvr();
        Long shopID = request.getShopID();
        Integer pageIndex = request.getPageIndex();
        Integer pageSize = request.getPageSize();
        String type = request.getType();
        Integer platformType = request.getPlatformType();
        int blevelType = request.getBlevelType();
        String applyChannel = request.getApplyChannel();
        Boolean isOnlyValidData = request.getIsOnlyValidData();
        map.put("SelectType", 1);
        return selViewPub(cvr, shopID, pageIndex, pageSize, type, platformType, blevelType, applyChannel, isOnlyValidData, map);
    }

    @PostMapping("SelViewMultiple")

    @Operation(summary = "券模板ListView【多选】")
    public Result<Map<String, Object>> selViewMultiple(
            CardVoucherRule cvr,
            @RequestParam(required = false) Long shopID,
            @RequestParam Integer pageIndex,
            @RequestParam Integer pageSize,
            @RequestParam String type,
            @RequestParam(required = false) Integer platformType,
            @RequestParam(required = false) int blevelType,
            @RequestParam(required = false) String applyChannel,
            @RequestParam(defaultValue = "true") Boolean isOnlyValidData) {
        Map<String, Object> map = new HashMap<>();
        map.put("SelectType", 2);
        return selViewPub(cvr, shopID, pageIndex, pageSize, type, platformType, blevelType, applyChannel, isOnlyValidData, map);
    }

    private Result<Map<String, Object>> selViewPub(
            CardVoucherRule cvr, Long shopID, Integer pageIndex, Integer pageSize,
            String type, Integer platformType, int blevelType,
            String applyChannel, Boolean isOnlyValidData, Map<String, Object> map) {
        map.put("mgroupID", cvr.getGroupID());
        map.put("IsGroup", cvr.getGroupID() > 0 ? 1 : 0);
        map.put("LevelType", CouponBusiness.getLevelByID(cvr.getGroupID(), cvr.getMallID(), shopID));

        GetRulesParam param = new GetRulesParam();
        param.setMallID(cvr.getMallID());
        param.setGroupID(cvr.getGroupID());
        param.setShopID(shopID != null ? shopID : 0L);
        param.setName(cvr.getName());
        param.setPlatformRuleNo(cvr.getRuleNo());
        param.setGroupRuleNo(cvr.getGroupRuleNo());
        param.setPageSize(pageSize);
        param.setPageIndex(pageIndex);
        param.setVerification(cvr.getVerification());
        param.setIsOnlyValidData(isOnlyValidData);
        param.setPlatformType(platformType);
        param.setApplyChannelList(getApplyChannelList(applyChannel));

        if (blevelType > 0) {
            param.setBlevelType(blevelType);
        }

        param.setType(RuleHandle.selViewGetType(CommonEnum.getEnum(cvr.getType(), CardVoucherType.class), type));

        List<CardVoucherRuleResponse> rulelist = new ArrayList<>();
        long count = 0;

        CouponResult<GetRulesModel> res = couponClient.getRules(param);
        if (res.getCode() == Code.Success.getCode() && res.getData() != null) {
            List<GetRules_Out> getRulesList = res.getData().getGetRulesList();
            rulelist = CardVoucherRuleMapping.INSTANCE.toResponseList(getRulesList);
            if (rulelist != null) {
                for (var rule : rulelist) {
                    // 券模板所属平台
                    rule.setPlatformType(param.getPlatformType());

                    var levelTypeEnum = CommonEnum.getEnum(rule.getLevelType(), com.jd.mallcoo.cardvoucher.enums.Basic.LevelType.class);
                    if (levelTypeEnum != null) {
                        rule.setLevelTypeDesc(levelTypeEnum.getDesc());
                    }

                    var verificationTypeEnum = CommonEnum.getEnum(rule.getVerification(), com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType.class);
                    if (verificationTypeEnum != null) {
                        rule.setVerificationDesc(verificationTypeEnum.getDesc());
                    }
                    //固定写死的
                    rule.setWxCheckState(2);
                    rule.setStatuName("审核成功");
                }
            }
            count = res.getData().getCount();
        }

        map.put("List", rulelist);
        map.put("PlatformType", param.getPlatformType());
        map.put("Total", count);
        map.put("PageIndex", pageIndex);
        map.put("PageSize", pageSize);

        return ResultBuilder.success(map);
    }

    private List<Integer> getApplyChannelList(String applyChannel) {
        if (applyChannel == null || applyChannel.trim().isEmpty()) {
            return null;
        }

        List<Integer> result = new ArrayList<>();
        String[] parts = applyChannel.split(",");
        for (String part : parts) {
            try {
                result.add(Integer.parseInt(part.trim()));
            } catch (NumberFormatException e) {
                logger.warn("Invalid apply channel: {}", part);
            }
        }
        return result;
    }
}