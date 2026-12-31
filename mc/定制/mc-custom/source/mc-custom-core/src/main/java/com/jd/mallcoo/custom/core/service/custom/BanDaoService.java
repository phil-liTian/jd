package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.bandao.ConsumeDto;
import com.jd.mallcoo.custom.contract.dto.bandao.VisaValidateDto;
import com.jd.mallcoo.custom.contract.request.bandao.ConsumeRequest;
import com.jd.mallcoo.custom.contract.request.bandao.GetPosTicketBonusRequest;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.*;
import com.jd.mallcoo.custom.contract.request.bandao.CouponQueryRequest;
import com.jd.mallcoo.custom.contract.response.bandao.CategoryTypeResponse;
import com.jd.mallcoo.custom.contract.response.bandao.RegionContentResponse;
import com.jd.mallcoo.custom.contract.response.bandao.CouponConfigResponse;
import com.jd.mallcoo.custom.core.client.consume.ConsumeClient;
import com.jd.mallcoo.custom.core.client.consume.dto.ConsumeCModel;
import com.jd.mallcoo.custom.core.client.consume.dto.GetConsumeByTradeIDRequest;
import com.jd.mallcoo.custom.core.client.consume.dto.GetConsumeListRequest;
import com.jd.mallcoo.custom.core.client.consume.dto.GetConsumeResponse;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetMyCouponListParam;

import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.bandao.BanDaoConsumeSumRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.repository.mongo.bandao.BanDaoCouponConfigRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.bandao.BanDaoCouponConfig;
import com.jd.mallcoo.auto.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Calendar;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2025-04-25
 */
@Service
public class BanDaoService extends ServiceBase {

    @Autowired
    private ConsumeClient consumeClient;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private  BanDaoConsumeSumRepository baoDaoConsumeSumRepository;
    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private BanDaoCouponConfigRepository banDaoCouponConfigRepository;
    /**
     * 获取消费
     * @return
     */
    public BizResult<ConsumeDto>  getConsume(ConsumeRequest request) {
        if(request.getPayType()!=null&&!request.getPayType().equals(16)){
            return new BizResult<>(0,"参数异常");
        }
//        if(request.getPayType()!=null&&request.getPayType().equals(16)){
//            return getVisaConsume(request);
//        }
        ConsumeDto result = new ConsumeDto();
        var today = LocalDate.now();
        String year = String.valueOf(today.getYear());
        try {
            var queryYear = getExtConfig(request.getMallID(), "BanDao_Consume_Query_Year");
            if(!StringUtils.isEmpty(queryYear)){
                year=queryYear;
            }
        }catch (Exception ex){

        }
        //region 获取今日消费
        var extConfig = getExtConfig(request.getMallID(), (request.getPayType()!=null&&request.getPayType().equals(16))?"BanDao_Consume_Visa_Time":"BanDao_Consume_Time");
        if (!StringUtils.isEmpty(extConfig)) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
            JSONObject obj = JSON.parseObject(extConfig);
            var startTime = LocalDate.parse(obj.getString("StartTime"), formatter);
            var endTime = LocalDate.parse(obj.getString("EndTime"), formatter);
            if(!today.isBefore(startTime) && !today.isAfter(endTime)) {
                GetConsumeListRequest getConsumeListRequest = new GetConsumeListRequest();
                getConsumeListRequest.setMallId(request.getMallID());
                getConsumeListRequest.setUserId(LoginUtil.getUserId());
                getConsumeListRequest.setCreateStartTime(LocalDateTime.of(today, LocalTime.MIN));
                getConsumeListRequest.setCreateEndTime(LocalDateTime.of(today, LocalTime.MAX));
                getConsumeListRequest.setBonusVerifyStatus(0);
                getConsumeListRequest.setPayType(request.getPayType());
                var consumeRes = consumeClient.GetConsumeList(getConsumeListRequest);
                if (consumeRes.getCode() == 1 && consumeRes.getData() != null && !CollectionUtils.isEmpty(consumeRes.getData().getConsumeHistoryList())) {
                    result.setTodayConsume(consumeRes.getData().getConsumeHistoryList().stream().filter(x -> (x.getAuditStatus() == null || x.getAuditStatus().equals(0)) && (x.getDataStatus() == null || x.getDataStatus().equals(1))).map(consumeHistoryModel -> BigDecimal.valueOf(consumeHistoryModel.getAmount())) // 提取 amount 并转换为 BigDecimal
                            .reduce(BigDecimal.ZERO, BigDecimal::add));
                }
            }
        }
        //endregion
        //region 查询历史消费读表
        String sumField = "ConsumeSum" + year;
        if(request.getPayType()!=null&&request.getPayType().equals(16)){
            sumField = "VisaConsumeSum" + year;
        }
        result.setHistoryConsume(baoDaoConsumeSumRepository.getConsume(request.getMallID(), LoginUtil.getUserId(),sumField));
        //endregion
        return new BizResult<>(result);
    }

    public BizResult<ConsumeDto> getVisaConsume(ConsumeRequest request)
    {
        ConsumeDto result = new ConsumeDto();
        var today = LocalDate.now();
        //region 获取开始时间
        var extConfig = getExtConfig(request.getMallID(), "BanDao_Consume_Visa_Time");
        if (!StringUtils.isEmpty(extConfig)) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
            JSONObject obj = JSON.parseObject(extConfig);
            var startTime = LocalDate.parse(obj.getString("StartTime"), formatter);
            var endTime = LocalDate.parse(obj.getString("EndTime"), formatter);
            if(!today.isBefore(startTime) && !today.isAfter(endTime)){
                //region 获取今日消费
                GetConsumeListRequest getConsumeListRequest = new GetConsumeListRequest();
                getConsumeListRequest.setMallId(request.getMallID());
                getConsumeListRequest.setUserId(LoginUtil.getUserId());
                getConsumeListRequest.setCreateStartTime(LocalDateTime.of(today, LocalTime.MIN));
                getConsumeListRequest.setCreateEndTime(LocalDateTime.of(today, LocalTime.MAX));
                getConsumeListRequest.setBonusVerifyStatus(0);
                getConsumeListRequest.setPayType(request.getPayType());
                var consumeRes = consumeClient.GetConsumeList(getConsumeListRequest);
                if (consumeRes.getCode() == 1 && consumeRes.getData() != null && !CollectionUtils.isEmpty(consumeRes.getData().getConsumeHistoryList())) {
                    result.setTodayConsume(consumeRes.getData().getConsumeHistoryList().stream().filter(x -> (x.getAuditStatus() == null || x.getAuditStatus().equals(0)) && (x.getDataStatus() == null || x.getDataStatus().equals(1))).map(consumeHistoryModel -> BigDecimal.valueOf(consumeHistoryModel.getAmount())) // 提取 amount 并转换为 BigDecimal
                            .reduce(BigDecimal.ZERO, BigDecimal::add));
                }
                //endregion
            }
        }
        //endregion
        //region 查询历史消费读表
        String year = String.valueOf(LocalDate.now().getYear());
        String sumField = "ConsumeSum" + year;
        if(request.getPayType()!=null&&request.getPayType().equals(16)){
            sumField = "VisaConsumeSum" + year;
        }
        result.setHistoryConsume(baoDaoConsumeSumRepository.getConsume(request.getMallID(), LoginUtil.getUserId(),sumField));
        //endregion
        return new BizResult<>(result);
    }
    /**
     * visa认证
     * @param request
     * @return
     */
    public BizResult<VisaValidateDto> visaValidate(BaseMallIDRequest request){
        //region 获取会员
        var mallCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("BanDao_PreverifyCashier");
            setArgs(Arrays.asList(mallCard.getCardNo()));
        }});
        resp.success();
        VisaValidateDto data = resp.getFormatData(VisaValidateDto.class);
        return new BizResult<>(data);
    }

    /**
     * 获取消费数据
     * @param request
     * @return
     */
    public BizResult<ConsumeCModel>  getConsumeList(GetConsumeListRequest request)
    {
        request.setUserId(LoginUtil.getUserId());
        request.setBonusVerifyStatus(0);
        if(request.getPayType()!=null&&request.getPayType().equals(16)){
            try{
                //region 获取开始时间
                var extConfig = getExtConfig(request.getMallId(), "BanDao_Consume_Visa_Time");
                if (!StringUtils.isEmpty(extConfig)) {
                    DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
                    JSONObject obj = JSON.parseObject(extConfig);
                    var startTime = LocalDate.parse(obj.getString("StartTime"), formatter);
                    var endTime = LocalDate.parse(obj.getString("EndTime"), formatter);
                    request.setCreateStartTime(LocalDateTime.of(startTime, LocalTime.MIN));
                    request.setCreateEndTime(LocalDateTime.of(endTime, LocalTime.MAX));
                }
                //endregion
            } catch (Exception ex){
                return new BizResult<>(1,"",new ConsumeCModel());
            }
        }else{
            try{
                //region 获取开始时间
                var extConfig = getExtConfig(request.getMallId(), "BanDao_Consume_Time");
                if (!StringUtils.isEmpty(extConfig)) {
                    DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
                    JSONObject obj = JSON.parseObject(extConfig);
                    var startTime = LocalDate.parse(obj.getString("StartTime"), formatter);
                    var endTime = LocalDate.parse(obj.getString("EndTime"), formatter);
                    request.setCreateStartTime(LocalDateTime.of(startTime, LocalTime.MIN));
                    request.setCreateEndTime(LocalDateTime.of(endTime, LocalTime.MAX));
                }
                //endregion
            } catch (Exception ex){
                return new BizResult<>(1,"",new ConsumeCModel());
            }
        }
        var consumeRes = consumeClient.GetConsumeList(request);
        return new BizResult<>(consumeRes.getCode(),consumeRes.getMessage(),consumeRes.getData());
    }


    /**
     * GetConsumeByTradeID
     * @param request
     * @return
     */
    public BizResult<GetConsumeResponse> getConsumeByTradeId(GetConsumeByTradeIDRequest request){
        var consumeRes = consumeClient.GetConsumeByTradeID(request);
        if(consumeRes.getData()!=null&&!consumeRes.getData().UserID.equals(LoginUtil.getUserId())){
            return new BizResult<>(0,"参数异常");
        }
        return new BizResult<>(consumeRes.getCode(),consumeRes.getMessage(),consumeRes.getData());
    }

    /**
     * 获取拍照申请记录列表V2
     * @param request
     * @return
     */
    public BizResult<List<PosTicketBonusModel>> getPosTicketBonusV2(GetPosTicketBonusRequest request) {
        // 构建ConsumeClient所需的请求对象
        GetPosTicketBonusV2Request clientRequest =
            new GetPosTicketBonusV2Request();
        
        clientRequest.setMallId(request.getMallID());
        clientRequest.setUserId(LoginUtil.getUserId());
        clientRequest.setPageIndex(request.getPageIndex());
        clientRequest.setPageSize(request.getPageSize());
        
        // 根据dateType设置时间范围
        Calendar calendar = Calendar.getInstance();
        int currentYear = calendar.get(Calendar.YEAR);
        
        if (request.getDateType() != null) {
            if (request.getDateType() == 1) { // 去年
                clientRequest.setCreateTimeStart((currentYear - 1) + "-01-01 00:00:00");
                clientRequest.setCreateTimeEnd((currentYear - 1) + "-12-31 23:59:59");
            } else if (request.getDateType() == 2) { // 今年
                clientRequest.setCreateTimeStart(currentYear + "-01-01 00:00:00");
                clientRequest.setCreateTimeEnd(currentYear + "-12-31 23:59:59");
            }
        }
        
        var consumeRes = consumeClient.GetPosTicketBonusV2(clientRequest);
        return new BizResult<>(consumeRes.getCode(), consumeRes.getMessage(), consumeRes.getData());
    }

    /**
     * 获取拍照申请记录详情
     * @param request
     * @return
     */
    public BizResult<PosTicketBonusModel> getPosTicketBonusDetails(com.jd.mallcoo.custom.contract.request.bandao.GetPosTicketBonusDetailsRequest request) {
        // 构建ConsumeClient所需的请求对象
        com.jd.mallcoo.custom.core.client.consume.dto.GetPosTicketBonusDetailsRequest clientRequest =
            new com.jd.mallcoo.custom.core.client.consume.dto.GetPosTicketBonusDetailsRequest();
        
        clientRequest.setMallId(request.getMallID());
        clientRequest.setUserId(LoginUtil.getUserId());
        clientRequest.setId(request.getConsumeId());
        
        var consumeRes = consumeClient.GetPosTicketBonusDetails(clientRequest);
        return new BizResult<>(consumeRes.getCode(), consumeRes.getMessage(), consumeRes.getData());
    }

    //region 半岛定制券包
    public List<CategoryTypeResponse> getCategoryTypes(BaseMallIDRequest request) {
        List<CategoryTypeResponse> categoryTypes = new ArrayList<>();

        // 专属礼赏分类
        CategoryTypeResponse exclusiveCategory = new CategoryTypeResponse();
        exclusiveCategory.setCategoryId("exclusive");
        exclusiveCategory.setCategoryName("专属礼赏");
        exclusiveCategory.setCategoryCode("EXCLUSIVE_PRIVILEGE");

        List<CategoryTypeResponse.CategoryItemResponse> exclusiveItems = new ArrayList<>();
        CategoryTypeResponse.CategoryItemResponse item1 = new CategoryTypeResponse.CategoryItemResponse();
        item1.setItemId("exclusive_001");
        item1.setItemName("精品廊奖赏");
        item1.setItemCode("PREMIUM_AWARD_VOUCHER");
        exclusiveItems.add(item1);

        CategoryTypeResponse.CategoryItemResponse item2 = new CategoryTypeResponse.CategoryItemResponse();
        item2.setItemId("exclusive_002");
        item2.setItemName("专属礼遇");
        item2.setItemCode("EXCLUSIVE_PRIVILEGE_ITEM");
        exclusiveItems.add(item2);

        exclusiveCategory.setItems(exclusiveItems);
        categoryTypes.add(exclusiveCategory);

        // 会员礼遇分类
        CategoryTypeResponse memberCategory = new CategoryTypeResponse();
        memberCategory.setCategoryId("member");
        memberCategory.setCategoryName("会员礼遇");
        memberCategory.setCategoryCode("MEMBER_PRIVILEGE");

        List<CategoryTypeResponse.CategoryItemResponse> memberItems = new ArrayList<>();
        CategoryTypeResponse.CategoryItemResponse memberItem1 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem1.setItemId("member_001");
        memberItem1.setItemName("生日臻礼");
        memberItem1.setItemCode("BIRTHDAY_MEAL_GIFT");
        memberItems.add(memberItem1);

        CategoryTypeResponse.CategoryItemResponse memberItem2 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem2.setItemId("member_002");
        memberItem2.setItemName("迎新臻礼");
        memberItem2.setItemCode("WELCOME_MEAL_GIFT");
        memberItems.add(memberItem2);

        CategoryTypeResponse.CategoryItemResponse memberItem3 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem3.setItemId("member_003");
        memberItem3.setItemName("会员臻礼");
        memberItem3.setItemCode("MEMBER_MEAL_GIFT");
        memberItems.add(memberItem3);

        CategoryTypeResponse.CategoryItemResponse memberItem4 = new CategoryTypeResponse.CategoryItemResponse();
        memberItem4.setItemId("member_004");
        memberItem4.setItemName("季节限定");
        memberItem4.setItemCode("SEASONAL_LIMITED");
        memberItems.add(memberItem4);

        memberCategory.setItems(memberItems);
        categoryTypes.add(memberCategory);

        return categoryTypes;
    }

    /**
     * 查询区域内容
     */
    public List<RegionContentResponse> getRegionContents(BaseMallIDRequest request) {
        List<RegionContentResponse> regionContents = new ArrayList<>();

        // 上海半岛酒店
        RegionContentResponse shanghai = new RegionContentResponse();
        shanghai.setRegionId("region_001");
        shanghai.setRegionName("上海半岛酒店");
        shanghai.setRegionCode("SHANGHAI_PENINSULA");
        regionContents.add(shanghai);

        // 香港半岛酒店
        RegionContentResponse hongkong = new RegionContentResponse();
        hongkong.setRegionId("region_002");
        hongkong.setRegionName("香港半岛酒店");
        hongkong.setRegionCode("HONGKONG_PENINSULA");
        regionContents.add(hongkong);

        // 北京王府半岛酒店
        RegionContentResponse beijing = new RegionContentResponse();
        beijing.setRegionId("region_003");
        beijing.setRegionName("北京王府半岛酒店");
        beijing.setRegionCode("BEIJING_WANGFU_PENINSULA");
        regionContents.add(beijing);

        // 北京王府、上海、香港三家半岛酒店（联合区域）
        RegionContentResponse combined = new RegionContentResponse();
        combined.setRegionId("region_004");
        combined.setRegionName("北京王府、上海、香港三家半岛酒店");
        combined.setRegionCode("THREE_PENINSULA_HOTELS");
        regionContents.add(combined);

        // 全球半岛酒店
        RegionContentResponse global = new RegionContentResponse();
        global.setRegionId("region_005");
        global.setRegionName("全球半岛酒店");
        global.setRegionCode("GLOBAL_PENINSULA");
        regionContents.add(global);

        // 香港浅水湾影音厅
        RegionContentResponse repulseBay = new RegionContentResponse();
        repulseBay.setRegionId("region_006");
        repulseBay.setRegionName("香港浅水湾影音厅");
        repulseBay.setRegionCode("HONGKONG_REPULSE_BAY_CINEMA");
        regionContents.add(repulseBay);

        // 上海新天地旗舰店
        RegionContentResponse xintiandi = new RegionContentResponse();
        xintiandi.setRegionId("region_007");
        xintiandi.setRegionName("上海新天地旗舰店");
        xintiandi.setRegionCode("SHANGHAI_XINTIANDI_FLAGSHIP");
        regionContents.add(xintiandi);

        return regionContents;
    }

    /**
     * 查询券列表
     */
    public BizResult<List<CouponConfigResponse>> queryCouponList(CouponQueryRequest request) {
        // 参数验证
        if (request.getStatus() == 0 && StringUtils.isEmpty(request.getItemId()) && StringUtils.isEmpty(request.getCouponName())) {
            return BizResultUtil.fail(0, "itemId和couponName至少提供一个");
        }
        request.setUserId(LoginUtil.getUserId());
        if(request.getMallID() <= 0 || request.getUserId() == 0){
            throw new BizException(0, "参数异常");
        }

        // 调用Repository查询
        List<BanDaoCouponConfig> couponConfigs = banDaoCouponConfigRepository.queryCouponsByItemIdOrName(
                request.getMallID(),
                request.getItemId(),
                request.getCouponName()
        );
        if(!CollectionUtils.isEmpty(couponConfigs)){

            GetMyCouponListParam couponRequest = new GetMyCouponListParam();
            couponRequest.MallID = request.getMallID();
            couponRequest.UserID = request.getUserId();
            couponRequest.CVRIDList = couponConfigs.stream().map(BanDaoCouponConfig::getRuleID).collect(Collectors.toList());
            couponRequest.MinID = 0L;
            couponRequest.PageSize = 200;
            if(request.getStatus() == 0){
                couponRequest.SearchType = 1; //可用券
                couponRequest.PageType = 1; //ID排序，领券时间倒叙
            }else{
                couponRequest.SearchType = 3; //历史券
            }
            //region 获取当前用户的券
            var couponListData = clientCoupon.getMyCouponList(couponRequest);
            if(couponListData.getCode() != 1){
                return BizResultUtil.fail(couponListData.getCode(), couponListData.getMessage());
            }
            if(CollectionUtils.isEmpty(couponListData.getData())){
                return BizResultUtil.success();
            }

            List<CouponConfigResponse> responses = new ArrayList<>();
            
            // 如果是历史券查询，需要按UseState排序：已使用(1) > 已过期(2) > 其他状态
            var couponList = couponListData.getData();
            if(request.getStatus() == 1) { // 历史券
                couponList = couponList.stream()
                    .sorted((c1, c2) -> {
                        // 获取状态优先级：已使用(1)=1, 已过期(2)=2, 其他状态=3
                        int priority1 = c1.UseState.equals(1) ? 1 : (c1.UseState.equals(2) ? 2 : 3);
                        int priority2 = c2.UseState.equals(1) ? 1 : (c2.UseState.equals(2) ? 2 : 3);
                        
                        return Integer.compare(priority1, priority2);
                    })
                    .collect(Collectors.toList());
            } else if(request.getStatus() == 0 && request.getItemId() != null && request.getItemId().contains("member")) {
                // 如果是可用券查询且itemId包含member，按类别排序：生日臻礼 > 迎新臻礼 > 全年臻礼 > 季节限定
                couponList = couponList.stream()
                    .sorted((c1, c2) -> {
                        // 通过couponConfig获取对应的itemId进行排序
                        BanDaoCouponConfig config1 = couponConfigs.stream()
                            .filter(c -> c.getRuleNo().equals(c1.RuleNo))
                            .findFirst().orElse(null);
                        BanDaoCouponConfig config2 = couponConfigs.stream()
                            .filter(c -> c.getRuleNo().equals(c2.RuleNo))
                            .findFirst().orElse(null);
                        
                        // 获取会员券类别优先级
                        String itemId1 = config1 != null ? config1.getItemId() : null;
                        String itemId2 = config2 != null ? config2.getItemId() : null;
                        
                        // 直接在lambda中实现优先级判断逻辑
                        int priority1 = 999; // 默认优先级
                        if (itemId1 != null) {
                            switch (itemId1) {
                                case "member_001": priority1 = 1; break; // 生日臻礼
                                case "member_002": priority1 = 2; break; // 迎新臻礼
                                case "member_003": priority1 = 3; break; // 全年臻礼
                                case "member_004": priority1 = 4; break; // 季节限定
                            }
                        }
                        
                        int priority2 = 999; // 默认优先级
                        if (itemId2 != null) {
                            switch (itemId2) {
                                case "member_001": priority2 = 1; break; // 生日臻礼
                                case "member_002": priority2 = 2; break; // 迎新臻礼
                                case "member_003": priority2 = 3; break; // 全年臻礼
                                case "member_004": priority2 = 4; break; // 季节限定
                            }
                        }
                        
                        return Integer.compare(priority1, priority2);
                    })
                    .collect(Collectors.toList());
            }
            
            for (var coupon : couponList) {

                BanDaoCouponConfig couponConfig = couponConfigs.stream().filter(c -> c.getRuleNo().equals(coupon.RuleNo)).findFirst().orElse(null);

                CouponConfigResponse couponConfigResponse = ModelConverterUtil.toVo(couponConfig, CouponConfigResponse.class);
                couponConfigResponse.setCouponID(coupon.CouponID);
                couponConfigResponse.setCouponName(coupon.Name);
                couponConfigResponse.setValidityPeriodDesc(coupon.ValidityPeriodDesc);
                couponConfigResponse.setValidityPeriodDescNew(coupon.ValidityPeriodDescNew);
                couponConfigResponse.setSubtitle(coupon.Subtitle);
                couponConfigResponse.setSingleCosts(coupon.SingleCosts);
                couponConfigResponse.setReduceMoney(coupon.ReduceMoney);
                couponConfigResponse.setDeductible(coupon.Deductible);
                couponConfigResponse.setDiscountAmount(coupon.DiscountAmount);
                couponConfigResponse.setInsteadMoney(coupon.InsteadMoney);
                couponConfigResponse.setInsteadTime(coupon.InsteadTime);
                couponConfigResponse.setSubsidy(coupon.Subsidy);
                couponConfigResponse.setType(coupon.Type);
                couponConfigResponse.setEnableTime(coupon.EnableTime);
                couponConfigResponse.setOverdueTime(coupon.OverdueTime);
                couponConfigResponse.setUseState(coupon.UseState);
                couponConfigResponse.setMallLogo(coupon.MallLogo);
                responses.add(couponConfigResponse);
            }
            //endregion
            return BizResultUtil.success(responses);
        }

        return BizResultUtil.success();
    }
    //endregion
}
