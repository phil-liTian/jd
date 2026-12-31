package com.jd.mallcoo.service.core.service.statistics;


import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.business.DateTimeBusiness;
import com.jd.mallcoo.common.utils.ExpireTimeUtil;
import com.jd.mallcoo.enums.basic.VerificationType;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.enums.statistics.StatisticsType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.statistics.DailySendCouponStatistics;
import com.jd.mallcoo.pojo.statistics.DailyVerifyStatisticsV2;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.statistics.entity.*;
import com.jd.mallcoo.service.contract.dto.v1.statistics.model.*;
import com.jd.mallcoo.service.contract.dto.v1.statistics.param.*;
import com.jd.mallcoo.service.core.repository.coupon.*;
import com.jd.mallcoo.service.core.repository.rule.*;
import com.jd.mallcoo.service.core.repository.statistics.*;
import com.jd.mallcoo.common.utils.TimeHelper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@Service
public class StatisticsInfoService {

    /** 券模板 - 仓储 */
    @Autowired
    private CouponRuleRepository ruleRepo;

    /** 券 - 仓储 */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /** 券 - es仓储 */
    @Autowired
    private CardVoucherInfo_ESRepository couponESRepo;

    /** 券生命周期 - 仓储 */
    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    /** 券生命周期 - es仓储 */
    @Autowired
    private CouponLifeCycle_ESRepository couponLifeESRepo;

    /** 每日发券统计 - 仓储 */
    @Autowired
    private DailySCStatisticsRepository dailySCRepo;

    /** 每日核销统计 - 仓储 */
    @Autowired
    private DailyVerifyStatisticsV2Repository dailyVerifyRepo;

    /** 总发券统计 - 仓储 */
    @Autowired
    private TotalSCStatisticsRepository totalSCRepo;

    /** 总核销统计 - 仓储 */
    @Autowired
    private TotalVerifyStatisticsV2Repository totalVerifyRepo;

    /** 券附属规则信息表 - 仓储 */
    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    /**
     * 根据条件查询并展示发券统计列表（分页）
     */
    public APIResponse<GetSendStatisticsListModel> getSendStatisticsList(GetSendStatisticsListParam request) {
        APIResponse<GetSendStatisticsListModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        List<CouponRule> cvrList = null;
        List<Long> cvrIDs = null;

        // 如果传入了券名称，先根据名称查询券模板
        if (request.getName() != null && !request.getName().trim().isEmpty()) {
            cvrList = ruleRepo.getListByMallIDAndNameLike(request.getMallID(), request.getName());
            if (cvrList == null || cvrList.isEmpty()) {
                response.setCode(APIClientCode.DataIsNull.getCode());
                response.setMessage(APIClientCode.DataIsNull.getDesc());
                return response;
            }
            cvrIDs = cvrList.stream().map(CouponRule::getId).collect(Collectors.toList());
        }

        // 获取统计类型
        int sType = CouponBusiness.getStatisticsType(request.getShopID()).getCode();
        
        // 计算跳过条数
        int skipCount = request.getPageSize() * (request.getPageIndex() - 1);
        
        // 查询发券统计列表
        var tscsList = totalSCRepo.getSendStatisticsList(sType, request.getMallID(), request.getShopID(), cvrIDs, request.getPageSize(), skipCount);
        if (tscsList == null || tscsList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 如果之前没有查询券模板，现在根据统计结果查询对应的券模板
        if (cvrList == null || cvrList.isEmpty()) {
            cvrIDs = tscsList.stream().map(x -> x.getCVRID()).collect(Collectors.toList());
            cvrList = ruleRepo.getListByIDsAndMallID(cvrIDs, request.getMallID());
            if (cvrList == null || cvrList.isEmpty()) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
        }

        GetSendStatisticsListModel data = new GetSendStatisticsListModel();
        data.setGetSendStatisticsOutList(new ArrayList<>());
        for (var item : tscsList) {
            var cvr = cvrList.stream().filter(x -> x.getId() == item.getCVRID()).findFirst().orElse(null);
            if (cvr == null) {
                continue;
            }
            GetSendStatisticsList_Out model = new GetSendStatisticsList_Out();
            model.setCVRID(cvr.getId());
            model.setName(cvr.getName());
            model.setSubTitle(cvr.getSubtitle());
            model.setType(cvr.getType());
            data.getGetSendStatisticsOutList().add(model);
        }
        response.setData(data);
        return response;
    }

    /**
     * 券发放统计明细（分页，每日发放明细）
     */
    public APIResponse<GetDetailSendStatisticsListModel> getDetailSendStatisticsList(GetDetailSendStatisticsListParam request, boolean openES) {
        APIResponse<GetDetailSendStatisticsListModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || request.getCVRID() <= 0 || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        OperationMethod sendType = OperationMethod.Mall;
        if (request.getShopID() > 0) {
            sendType = OperationMethod.Shop;
        }

        List<CardVoucherInfo> cviList = couponESRepo.getDetailSendList(
                request.getMallID(), request.getShopID(), request.getCVRID(), sendType,
                request.getStartTime(), request.getEndTime(), request.getPageSize(), request.getPageIndex());

        if (cviList == null || cviList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        DateTimeFormatter dateFormatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
        Map<String, List<CardVoucherInfo>> cviDic = cviList.stream()
                .collect(Collectors.groupingBy(x -> x.getCreateTime().format(dateFormatter)));

        var cvr = ruleRepo.getByIDForStatistics(request.getCVRID());
        if (cvr == null || cvr.getId() == 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        GetDetailSendStatisticsListModel data = new GetDetailSendStatisticsListModel();
        data.setGetDetailSendStatisticsDic(new HashMap<>());
        for (String dicKey : cviDic.keySet()) {
            data.getGetDetailSendStatisticsDic().put(dicKey, new ArrayList<>());
            for (var dicValue : cviDic.get(dicKey)) {
                GetDetailSendStatisticsList_Out outModel = new GetDetailSendStatisticsList_Out();
                outModel.setCouponID(dicValue.getId());
                outModel.setCVRID(dicValue.getCouponCenterRuleID());
                outModel.setCreateTime(dicValue.getCreateTime());
                outModel.setName(dicValue.getName());
                outModel.setNickName(dicValue.getNickName() != null && !dicValue.getNickName().trim().isEmpty() ? dicValue.getNickName() : dicValue.getUserName());
                outModel.setType(dicValue.getType());
                outModel.setSubTitle(cvr.getSubtitle());
                data.getGetDetailSendStatisticsDic().get(dicKey).add(outModel);
            }
        }
        response.setData(data);
        return response;
    }

    /**
     * 券发放统计数量（分页，每日/每月 数量统计）
     */
    public APIResponse<GetCountSendStatisticsListModel> getCountSendStatisticsList(GetCountSendStatisticsListParam request) {
        APIResponse<GetCountSendStatisticsListModel> response = new APIResponse<>();

        if (request == null || request.getCVRID() <= 0 || request.getMallID() <= 0 || request.getPageSize() <= 0 || request.getPageIndex() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        var cvr = ruleRepo.getByID(request.getCVRID());
        if (cvr == null || cvr.getId() == 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        int sType = CouponBusiness.getStatisticsType(request.getShopID()).getCode();
        var totalS = totalSCRepo.getTotalSendStatistics(sType, request.getMallID(), request.getShopID(), request.getCVRID());
        if (totalS == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        GetCountSendStatisticsListModel data = new GetCountSendStatisticsListModel();
        data.setCVRID(request.getCVRID());
        data.setName(cvr.getName());
        data.setSubtitle(cvr.getSubtitle());
        data.setType(cvr.getType());
        data.setTotalCount(totalS.getCount());

        if (request.getType() == 1) {
            data.setGetCountSendStatisticsOutList(getSendDailyCountList(request, sType));
        } else if (request.getType() == 2) {
            data.setGetCountSendStatisticsOutList(getSendMonthCountList(request, sType));
        }
        if (data.getGetCountSendStatisticsOutList() != null) {
            Collections.reverse(data.getGetCountSendStatisticsOutList());
        }

        response.setData(data);
        return response;
    }

    /**
     * 获取每月发券量统计-分页
     */
    private List<GetCountSendStatisticsList_Out> getSendMonthCountList(GetCountSendStatisticsListParam request, int sType) {
        LocalDateTime nowTime = LocalDateTime.now();
        String timeFormat = "yyyy-MM";

        LocalDateTime startTime = DateTimeBusiness.getMonthTime(nowTime.plusMonths(-((request.getPageIndex() * request.getPageSize()) - 1)), 1);
        LocalDateTime endTime = DateTimeBusiness.getMonthTime(nowTime.plusMonths(-((request.getPageIndex() - 1) * request.getPageSize())), 2);

        var monthList = dailySCRepo.getDailySendStatisticsList(sType, request.getMallID(), request.getShopID(), request.getCVRID(), startTime, endTime);

        Map<String, List<DailySendCouponStatistics>> monthDic = null;
        if (monthList != null && !monthList.isEmpty()) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
            monthDic = monthList.stream().collect(Collectors.groupingBy(x -> x.getCreateTime().format(formatter)));
        }

        List<GetCountSendStatisticsList_Out> data = new ArrayList<>();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
        do {
            GetCountSendStatisticsList_Out model = new GetCountSendStatisticsList_Out();
            model.setDateString(startTime.format(formatter));
            model.setSendCount(0L);
            data.add(model);

            if (monthDic != null && monthDic.containsKey(model.getDateString())) {
                long sum = monthDic.get(model.getDateString()).stream().mapToLong(DailySendCouponStatistics::getCount).sum();
                model.setSendCount(sum);
            }
            startTime = startTime.plusMonths(1);
        } while (!startTime.isAfter(endTime));

        return data;
    }

    /**
     * 获取每日发券量统计-分页
     */
    private List<GetCountSendStatisticsList_Out> getSendDailyCountList(GetCountSendStatisticsListParam request, int sType) {
        LocalDateTime nowTime = LocalDateTime.now();
        String timeFormat = "yyyy-MM-dd";

        LocalDateTime startTime = DateTimeBusiness.getDailyTime(nowTime.plusDays(-((request.getPageIndex() * request.getPageSize()) - 1)), 1);
        LocalDateTime endTime = DateTimeBusiness.getDailyTime(nowTime.plusDays(-((request.getPageIndex() - 1) * request.getPageSize())), 2);

        var dailyList = dailySCRepo.getDailySendStatisticsList(sType, request.getMallID(), request.getShopID(), request.getCVRID(), startTime, endTime);

        List<GetCountSendStatisticsList_Out> data = new ArrayList<>();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
        do {
            GetCountSendStatisticsList_Out model = new GetCountSendStatisticsList_Out();
            model.setDateString(startTime.format(formatter));
            model.setSendCount(0L);
            data.add(model);
            if (dailyList != null && !dailyList.isEmpty()) {
                long createTimeCount = TimeHelper.getAppointDaysNumber(startTime);
                var dailyInfo = dailyList.stream().filter(x -> x.getCreateTimeCount() == createTimeCount).findFirst().orElse(null);
                if (dailyInfo != null) {
                    model.setSendCount(dailyInfo.getCount());
                }
            }
            startTime = startTime.plusDays(1);
        } while (!startTime.isAfter(endTime));

        return data;
    }

    /**
     * 获取券核销统计列表（分页，支持按照券名称来查询）
     */
    public APIResponse<GetUseStatisticsListModel> getUseStatisticsList(GetUseStatisticsListParam request) {
        APIResponse<GetUseStatisticsListModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        List<CouponRule> cvrList = null;
        List<Long> cvrIDs = null;

        // 如果传入了券名称，先根据名称查询券模板
        if (request.getName() != null && !request.getName().trim().isEmpty()) {
            cvrList = ruleRepo.getListByMallIDAndNameLike(request.getMallID(), request.getName());
            if (cvrList == null || cvrList.isEmpty()) {
                response.setCode(APIClientCode.DataIsNull.getCode());
                response.setMessage(APIClientCode.DataIsNull.getDesc());
                return response;
            }
            cvrIDs = cvrList.stream().map(CouponRule::getId).collect(Collectors.toList());
        }

        // 获取统计类型
        StatisticsType sType = CouponBusiness.getStatisticsType(request.getShopID());
        
        // 计算跳过条数
        int skipCount = request.getPageSize() * (request.getPageIndex() - 1);
        
        // 查询核销统计列表
        var tvsList = totalVerifyRepo.getListByPage(request.getMallID(), request.getShopID(),
                sType, cvrIDs, request.getPageSize(), request.getPageIndex());
        if (tvsList == null || tvsList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        // 如果之前没有查询券模板，现在根据统计结果查询对应的券模板
        if (cvrList == null || cvrList.isEmpty()) {
            cvrIDs = tvsList.stream().map(x -> x.getCVRID()).collect(Collectors.toList());
            cvrList = ruleRepo.getListByIDsAndMallID(cvrIDs, request.getMallID());
            if (cvrList == null || cvrList.isEmpty()) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc());
                return response;
            }
        }

        GetUseStatisticsListModel data = new GetUseStatisticsListModel();
        data.setGetUseStatisticsOutList(new ArrayList<>());
        for (var item : tvsList) {
            var cvr = cvrList.stream().filter(x -> x.getId() == item.getCVRID()).findFirst().orElse(null);
            if (cvr == null) {
                continue;
            }
            GetUseStatisticsList_Out model = new GetUseStatisticsList_Out();
            model.setCVRID(cvr.getId());
            model.setName(cvr.getName());
            model.setSubTitle(cvr.getSubtitle());
            model.setType(cvr.getType());
            data.getGetUseStatisticsOutList().add(model);
        }
        response.setData(data);
        return response;
    }

    /**
     * 券核销统计数量（分页，每日/每月 数量统计）
     */
    public APIResponse<GetCountUseStatisticsListModel> getCountUseStatisticsList(GetCountUseStatisticsListParam request) {
        APIResponse<GetCountUseStatisticsListModel> response = new APIResponse<>();

        if (request == null || request.getCVRID() <= 0 || request.getMallID() <= 0 || request.getPageSize() <= 0 || request.getPageIndex() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        var cvr = ruleRepo.getByIDForStatistics(request.getCVRID());
        if (cvr == null || cvr.getId() <= 0) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        int sType = CouponBusiness.getStatisticsType(request.getShopID()).getCode();
        var totalS = totalVerifyRepo.getTotalVerifyStatistics(sType, request.getMallID(), request.getShopID(), request.getCVRID());
        if (totalS == null) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        GetCountUseStatisticsListModel data = new GetCountUseStatisticsListModel();
        data.setCVRID(request.getCVRID());
        data.setName(cvr.getName());
        data.setSubtitle(cvr.getSubtitle());
        data.setType(cvr.getType());
        data.setTotalCount(totalS.getCount() - totalS.getCancelCount());

        if (request.getType() == 1) {
            data.setGetCountUseStatisticsOutList(getUseDailyCountList(request, sType));
        } else if (request.getType() == 2) {
            data.setGetCountUseStatisticsOutList(getUseMonthCountList(request, sType));
        }
        if (data.getGetCountUseStatisticsOutList() != null) {
            Collections.reverse(data.getGetCountUseStatisticsOutList());
        }

        response.setData(data);
        return response;
    }

    /**
     * 获取每月核销量统计-分页
     */
    private List<GetCountUseStatisticsList_Out> getUseMonthCountList(GetCountUseStatisticsListParam request, int sType) {
        LocalDateTime nowTime = LocalDateTime.now();
        String timeFormat = "yyyy-MM";

        LocalDateTime startTime = DateTimeBusiness.getMonthTime(nowTime.plusMonths(-((request.getPageIndex() * request.getPageSize()) - 1)), 1);
        LocalDateTime endTime = DateTimeBusiness.getMonthTime(nowTime.plusMonths(-((request.getPageIndex() - 1) * request.getPageSize())), 2);

        var monthList = dailyVerifyRepo.getDailyVerifyStatisticsList(sType, request.getMallID(), request.getShopID(), request.getCVRID(), startTime, endTime);

        Map<String, List<DailyVerifyStatisticsV2>> monthDic = null;
        if (monthList != null && !monthList.isEmpty()) {
            DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
            monthDic = monthList.stream().collect(Collectors.groupingBy(x -> x.getCreateTime().format(formatter)));
        }

        List<GetCountUseStatisticsList_Out> data = new ArrayList<>();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
        do {
            GetCountUseStatisticsList_Out model = new GetCountUseStatisticsList_Out();
            model.setDateString(startTime.format(formatter));
            data.add(model);
            if (monthDic != null && monthDic.containsKey(model.getDateString())) {
                long sum = monthDic.get(model.getDateString()).stream().mapToLong(x -> x.getCount() - x.getCancelCount()).sum();
                model.setVeriCount(sum);
            }
            startTime = startTime.plusMonths(1);
        } while (!startTime.isAfter(endTime));

        return data;
    }

    /**
     * 获取每日核销量统计-分页
     */
    private List<GetCountUseStatisticsList_Out> getUseDailyCountList(GetCountUseStatisticsListParam request, int sType) {
        LocalDateTime nowTime = LocalDateTime.now();
        String timeFormat = "yyyy-MM-dd";

        LocalDateTime startTime = DateTimeBusiness.getDailyTime(nowTime.plusDays(-((request.getPageIndex() * request.getPageSize()) - 1)), 1);
        LocalDateTime endTime = DateTimeBusiness.getDailyTime(nowTime.plusDays(-((request.getPageIndex() - 1) * request.getPageSize())), 2);

        var dailyList = dailyVerifyRepo.getDailyVerifyStatisticsList(sType, request.getMallID(), request.getShopID(), request.getCVRID(), startTime, endTime);

        List<GetCountUseStatisticsList_Out> data = new ArrayList<>();
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern(timeFormat);
        do {
            GetCountUseStatisticsList_Out model = new GetCountUseStatisticsList_Out();
            model.setDateString(startTime.format(formatter));
            data.add(model);
            if (dailyList != null && !dailyList.isEmpty()) {
                long createTimeCount = TimeHelper.getAppointDaysNumber(startTime);
                var dailyInfo = dailyList.stream().filter(x -> x.getCreateTimeCount() == createTimeCount).findFirst().orElse(null);
                if (dailyInfo != null) {
                    model.setVeriCount(dailyInfo.getCount() - dailyInfo.getCancelCount());
                }
            }
            startTime = startTime.plusDays(1);
        } while (!startTime.isAfter(endTime));

        return data;
    }

    /**
     * 撤销核销记录列表（分页）
     * 核销方为此商户或商场的券的撤销记录（按操作时间倒序排列）
     */
    public APIResponse<GetCancelUseListModel> getCancelUseList(GetCancelUseListParam request, boolean openES) {
        APIResponse<GetCancelUseListModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || request.getPageIndex() <= 0 || request.getPageSize() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        List<CouponLifeCycle> clcList = getCouponLifeCyclesFromCacheOrES(request);
        if (clcList == null || clcList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        var cviIDs = clcList.stream().map(CouponLifeCycle::getCardVoucherInfoID).collect(Collectors.toList());
        var cviList = couponRepo.getListByIDsAndMallIDForCancelList(request.getMallID(), cviIDs);
        var affiliateList = couponAffiliateRepo.getListByCouponIDsForCancelList(cviIDs);
        if (cviList == null || cviList.isEmpty() || affiliateList == null || affiliateList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc());
            return response;
        }

        GetCancelUseListModel data = new GetCancelUseListModel();
        data.setGetCancelUseOutList(new ArrayList<>());
        for (var clc : clcList) {
            var cvi = cviList.stream().filter(x -> x.getId() == clc.getCardVoucherInfoID()).findFirst().orElse(null);
            var affiliate = affiliateList.stream().filter(x -> x.getCouponID() == clc.getCardVoucherInfoID()).findFirst().orElse(null);
            if (cvi == null || affiliate == null) {
                continue;
            }

            GetCancelUseList_Out out = new GetCancelUseList_Out();
            out.setCVIID(clc.getCardVoucherInfoID());
            out.setCVRID(affiliate.getCouponCenterRuleID());
            out.setChangeTime(clc.getChangeTime());
            out.setName(cvi.getName());
            out.setType(cvi.getType());
            out.setMobile(cvi.getMobile());
            out.setSubTitle(affiliate.getSubtitle());
            out.setOperatorName(cvi.getOperatorName());
            data.getGetCancelUseOutList().add(out);
        }

        response.setData(data);
        return response;
    }

    /**
     * 查询撤销核销记录列表
     */
    private List<CouponLifeCycle> getCouponLifeCyclesFromCacheOrES(GetCancelUseListParam request) {
        CouponChangeType couponChangeType = CouponChangeType.CancelVerification;
        /*String cacheKey = "GetCancelUseList_" + couponChangeType + "#" + request.getMallID() + "#" + request.getShopID() + "#" + request.getPageSize() + "#" + request.getPageIndex();
        List<CouponLifeCycle> cacheValue = memoryCache.get(cacheKey, List.class);
        if (cacheValue != null) {
            return cacheValue;
        }*/

        List<CouponLifeCycle> couponLifeCycles = couponLifeESRepo.getCancelUseList(
                request.getMallID(), request.getShopID(), couponChangeType, request.getPageSize(), request.getPageIndex());

        /*var expireTime = ExpireTimeUtil.getNextExpireTime(10, IntervalType.Second);
        memoryCache.set(cacheKey, couponLifeCycles, expireTime);*/

        return couponLifeCycles;
    }

    /**
     * 核销明细列表，分页，按核销时间倒序排列
     */
    public APIResponse<GetUseDetailListModel> getUseDetailList(GetUseDetailListParam request, boolean openES) {
        APIResponse<GetUseDetailListModel> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || request.getPageSize() <= 0 || request.getPageIndex() < 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        VerificationType veriType = VerificationType.MallVerification;
        if (request.getShopID() > 0) {
            veriType = VerificationType.ShopVerification;
        }

        var cviList = getCardVoucherInfosFromCacheOrES(request, veriType);
        if (cviList == null || cviList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc());
            return response;
        }

        GetUseDetailListModel data = new GetUseDetailListModel();
        data.setGetUseDetailOutList(new ArrayList<>());
        for (var cvi : cviList) {
            GetUseDetailList_Out out = new GetUseDetailList_Out();
            out.setCVRID(cvi.getCouponCenterRuleID());
            out.setMobile(cvi.getMobile());
            out.setName(cvi.getName());
            out.setType(cvi.getType());
            out.setVCode(cvi.getVCode());
            out.setVeriTime(cvi.getOperatorTime());
            out.setOperatorName(cvi.getOperatorName());
            data.getGetUseDetailOutList().add(out);
        }

        response.setData(data);
        return response;
    }

    /**
     * 获取对应券信息（优先从缓存中读取）
     */
    private List<CardVoucherInfo> getCardVoucherInfosFromCacheOrES(GetUseDetailListParam request, VerificationType veriType) {
        /*String cacheKey = "GetUseDetailList_" + veriType + "#" + request.getMallID() + "#" + request.getShopID() + "#"
                + request.getCVRID() + "#" + request.getVCode() + "#" + request.getStartTime() + "#"
                + request.getEndTime() + "#" + request.getPageSize() + "#" + request.getPageIndex();
        List<CardVoucherInfo> cacheValue = memoryCache.get(cacheKey, List.class);
        if (cacheValue != null) {
            return cacheValue;
        }*/

        List<CardVoucherInfo> cardVoucherInfos = couponESRepo.getUseDetailList(
                request.getMallID(), request.getShopID(), veriType, request.getCVRID(), request.getVCode(),
                request.getStartTime(), request.getEndTime(), request.getPageSize(), request.getPageIndex());

        /*var expireTime = ExpireTimeUtil.getNextExpireTime(10, IntervalType.Second);
        memoryCache.set(cacheKey, cardVoucherInfos, expireTime);*/

        return cardVoucherInfos;
    }
}
