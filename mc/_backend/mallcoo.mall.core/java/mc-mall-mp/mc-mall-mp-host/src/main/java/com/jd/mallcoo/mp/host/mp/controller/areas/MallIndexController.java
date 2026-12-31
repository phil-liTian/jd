package com.jd.mallcoo.mp.host.mp.controller.areas;

import com.jd.mallcoo.mp.common.client.bi.BIServiceClient;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.client.bi.dto.request.BIRequestModel;
import com.jd.mallcoo.mp.common.client.bi.dto.response.BIResponseModel;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetMallWxaCodeRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxaCodeModel;
import com.jd.mallcoo.mp.common.client.opservice.OPServiceClient;
import com.jd.mallcoo.mp.common.client.opservice.dto.request.GetPerQrCodeForMallRequest;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.QrCodeModel;
import com.jd.mallcoo.mp.host.mp.config.MallIndexBiProperties;
import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.host.mp.dto.MallIndexCountRequest;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ProjectConfigRepo;
import com.jd.mallcoo.mp.pojo.entity.bi.AppUserRegisterDailyCount;
import com.jd.mallcoo.mp.pojo.entity.index.News;
import com.jd.mallcoo.mp.mp.contract.request.BaseRequest;
import com.jd.mallcoo.mp.mp.contract.request.IndexDataByDateRequest;
import com.jd.mallcoo.mp.mp.contract.request.IndexDataRequest;
import com.jd.mallcoo.mp.mp.contract.request.NewsRequest;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.MallSurveyModel;
import com.jd.mallcoo.mp.mp.contract.response.TodoItem;
import com.jd.mallcoo.mp.mp.core.business.TodoViewBusiness;
import com.jd.mallcoo.mp.mp.core.business.maintenance.MaintenanceBusiness;
import com.jd.mallcoo.mp.mp.core.repository.mongo.bi.AppUserRegisterDailyCountRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.NewsRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

/**
 * 商场首页控制
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.API.Controllers.MallIndexController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("mallIndex")
@Tag(name = "商场首页")
public class MallIndexController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(MallIndexController.class);

    @Autowired
    private TodoViewBusiness todoViewBusiness;

    @Autowired
    private NewsRepo newsRepo;

    @Autowired
    private AppUserRegisterDailyCountRepository appUserRegisterDailyCountRepository;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ProjectConfigRepo projectConfigRepo;

    @Autowired
    private MaintenanceBusiness maintenanceBusiness;

    @Autowired
    private BIServiceClient biServiceClient;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private OPServiceClient opServiceClient;

    @Autowired
    private MallIndexBiProperties biProperties;

    @Value("${site.domain.current:}")
    private String siteDomainCurrent;

    @Value("${site.domain.splapp:}")
    private String siteDomainSplapp;

    /**
     * 获取数量
     *
     * @param param 请求参数
     * @return 数量
     */
    @PostMapping("getCount")
    @Operation(summary = "获取数量")
    public ApiResponse<Long> getCount(@RequestBody MallIndexCountRequest param) {
        Long mallId = param.getMallId();
        Integer type = param.getType();

        // 微信粉丝数取DB
        if (type != null && type == 1) {
            return getAppUserCount(mallId);
        }

        // 其他类型通过BI服务获取
        String apiId = getCountApiId(type);
        if (apiId == null || apiId.isEmpty()) {
            return ApiResponse.success(0L);
        }

        try {
            BIRequestModel request = new BIRequestModel()
                    .setMallID(mallId)
                    .setApiID(apiId);

            String url = getAnalysisUrl(type);
            ClientResponse<BIResponseModel> result;

            if ("/v2/mall/analysis/attribute".equals(url)) {
                result = biServiceClient.analyzeAttribute(request);
            } else {
                result = biServiceClient.analyzeBehavior(request);
            }

            if (result != null && result.getCode() == 200 && result.getData() != null) {
                BIResponseModel data = result.getData();
                if (data.getRows() != null && !data.getRows().isEmpty()) {
                    Long count = data.getRows().get(0).getM0();
                    return ApiResponse.success(count != null ? count : 0L);
                }
            }
        } catch (Exception e) {
            logger.error("获取统计数据失败, mallId={}, type={}", mallId, type, e);
        }

        return ApiResponse.success(0L);
    }

    /**
     * 以appUserRegisterDailyCount统计微信粉丝
     *
     * @param mallId 商场ID
     * @return 微信粉丝
     */
    private ApiResponse<Long> getAppUserCount(Long mallId) {
        long result = 0L;
        // 数据库查出来过去三天的，昨天的有值用昨天的，昨天的无值往前推
        LocalDateTime yesterday = LocalDate.now().minusDays(1).atStartOfDay();
        LocalDateTime startTime = yesterday.minusDays(2);

        List<AppUserRegisterDailyCount> list = appUserRegisterDailyCountRepository
                .getListByDate(mallId, startTime, yesterday);

        if (list != null && !list.isEmpty()) {
            list.sort(Comparator.comparing(AppUserRegisterDailyCount::getDate).reversed());
            for (AppUserRegisterDailyCount d : list) {
                if (d.getWXCount() != null && d.getWXCount() > 0) {
                    result = d.getWXCount();
                    break;
                }
            }
        }

        return ApiResponse.success(result);
    }

    /**
     * 获取分组
     *
     * @param param 请求参数
     * @return BI响应模型
     */
    @PostMapping("getCountGroup")
    @Operation(summary = "获取分组")
    public ApiResponse<BIResponseModel> getCountGroup(@RequestBody IndexDataRequest param) {
        Long mallId = param.getMallID();
        Integer type = param.getType();

        BIResponseModel result = new BIResponseModel();
        result.setColumns(new ArrayList<>());
        result.setRows(new ArrayList<>());

        // 微信粉丝数取DB
        if (type != null && type == 1) {
            return getAppUserCountGroup(mallId, result);
        }

        // 其他类型通过BI服务获取
        String apiId = getGroupApiId(type);
        if (apiId == null || apiId.isEmpty()) {
            return ApiResponse.success(result);
        }

        try {
            BIRequestModel request = new BIRequestModel()
                    .setMallID(mallId)
                    .setApiID(apiId);

            ClientResponse<BIResponseModel> response = biServiceClient.analyzeBehavior(request);

            if (response != null && response.isSuccess() && response.getData() != null) {
                return ApiResponse.success(response.getData());
            }
        } catch (Exception e) {
            logger.error("获取分组数据失败, mallId={}, type={}", mallId, type, e);
        }

        return ApiResponse.success(result);
    }

    /**
     * 以appUserRegisterDailyCount统计微信粉丝数分
     *
     * @param mallId 商场ID
     * @param result 响应模型
     * @return BI响应模型
     */
    private ApiResponse<BIResponseModel> getAppUserCountGroup(Long mallId, BIResponseModel result) {
        result.setColumns(new ArrayList<>());
        result.setRows(new ArrayList<>());

        // 添加列定
        BIResponseModel.Columns column1 = new BIResponseModel.Columns();
        column1.setAlias("g0");
        column1.setFullAlias("event_time_dim");
        column1.setTitle("事件发生时间");
        result.getColumns().add(column1);

        BIResponseModel.Columns column2 = new BIResponseModel.Columns();
        column2.setAlias("m0");
        column2.setFullAlias("13002_user_fixed_user_mid_distinct");
        column2.setTitle("关注/取消关注微信的�人");
        result.getColumns().add(column2);

        LocalDateTime yesterday = LocalDate.now().minusDays(1).atStartOfDay();
        LocalDateTime start = yesterday.minusYears(1);

        String[] yearMonthArr = new String[13];
        for (int i = 0; i < yearMonthArr.length; i++) {
            yearMonthArr[i] = start.plusMonths(i).format(DateTimeFormatter.ofPattern("yyyy-MM"));
        }

        List<AppUserRegisterDailyCount> list = appUserRegisterDailyCountRepository
                .getListByDate(mallId, start, yesterday);

        if (list != null && !list.isEmpty()) {
            for (String yearMonth : yearMonthArr) {
                LocalDate date = LocalDate.parse(yearMonth + "-01");
                BIResponseModel.Rows row = new BIResponseModel.Rows();
                row.setG0(yearMonth);

                long count = list.stream()
                        .filter(x -> x.getDate() != null
                                && x.getDate().getYear() == date.getYear()
                                && x.getDate().getMonthValue() == date.getMonthValue()
                                && x.getFollowCount() != null)
                        .mapToLong(AppUserRegisterDailyCount::getFollowCount)
                        .sum();

                row.setM0(count);
                result.getRows().add(row);
            }
        }

        return ApiResponse.success(result);
    }

    /**
     * 根据时间获取分组
     *
     * @param param 请求参数
     * @return BI响应模型
     */
    @PostMapping("getCountGroupByDate")
    @Operation(summary = "根据时间获取分组")
    public ApiResponse<BIResponseModel> getCountGroupByDate(@RequestBody IndexDataByDateRequest param) {
        Long mallId = param.getMallID();
        Integer type = param.getType();
        String startTime = param.getStartTime();
        String endTime = param.getEndTime();

        BIResponseModel result = new BIResponseModel();
        result.setColumns(new ArrayList<>());
        result.setRows(new ArrayList<>());

        String apiId = getDateGroupApiId(type);
        if (apiId == null || apiId.isEmpty() || mallId == null || mallId <= 0) {
            return ApiResponse.fail("参数有误");
        }

        try {
            BIRequestModel request = new BIRequestModel()
                    .setMallID(mallId)
                    .setApiID(apiId)
                    .setInjection(new BIRequestModel.TimeRanges()
                            .setTimeRanges(java.util.Collections.singletonList(
                                    new BIRequestModel.TimeRange()
                                            .setStart(startTime)
                                            .setEnd(endTime)
                            )));

            ClientResponse<BIResponseModel> response = biServiceClient.analyzeBehavior(request);

            if (response != null && response.isSuccess() && response.getData() != null) {
                return ApiResponse.success(response.getData());
            }
        } catch (Exception e) {
            logger.error("获取时间分组数据失败, mallId={}, type={}", mallId, type, e);
        }

        return ApiResponse.success(result);
    }

    /**
     * 获取待处理事
     *
     * @param param 请求参数
     * @return 待处理事项列
     */
    @PostMapping("getTodoItemList")
    @Operation(summary = "获取待处理事")
    public ApiResponse<List<TodoItem>> getTodoItemList(@RequestBody BaseRequest param) {
        List<TodoItem> todoItemList = todoViewBusiness.getTodoItemByMallId(param.getMallId());
        return ApiResponse.success(todoItemList);
    }

    /**
     * 获取通知
     *
     * @param param 请求参数
     * @return 通知列表
     */
    @PostMapping("getNoticeList")
    @Operation(summary = "获取通知")
    public ApiResponse<List<News>> getNoticeList(@RequestBody NewsRequest param) {
        List<News> noticeList = newsRepo.getNoticeList(
                "",
                param.getCategoryID(),
                false,
                Status.Normal,
                param.getPageIndex(),
                param.getPageSize(),
                true
        );
        return ApiResponse.success(noticeList);
    }

    /**
     * 获取应用概况
     *
     * @param param 请求参数
     * @return 商场概况
     */
    @PostMapping("getMallSurvey")
    @Operation(summary = "获取应用概况")
    public ApiResponse<MallSurveyModel> getMallSurvey(@RequestBody BaseRequest param) {
        Long mallId = param.getMallId();
        MallSurveyModel result = new MallSurveyModel();

        // 获取商场信息
        try {
            Mall mall = mallRepository.findById(mallId);
            if (mall != null && mall.getId() > 0) {
            // 处理商场图片，使用ImageUtility生成指定尺寸的图
            String photo = mall.getPhoto();
            if (photo == null || photo.isEmpty()) {
                result.setMallPhoto(siteDomainCurrent + "/assets/img/images-mp/sample-mall.jpg");
            } else {
                // 使用宽度150px的等比缩放图
                String resizedPhoto = ImageUtility.getPhotoByUrl(photo, 150, 1, 
                        ImageUtility.PhotoResizeTypeEnum.WidthBase);
                result.setMallPhoto(resizedPhoto != null && !resizedPhoto.isEmpty() ? resizedPhoto : photo);
            }
            } else {
                result.setMallPhoto(siteDomainCurrent + "/assets/img/images-mp/sample-mall.jpg");
            }
        } catch (Exception e) {
            logger.warn("获取商场信息失败, mallId={}", mallId, e);
            result.setMallPhoto(siteDomainCurrent + "/assets/img/images-mp/sample-mall.jpg");
        }

        // 获取维保信息
        try {
            Maintenance maintenance = maintenanceBusiness.getByMallId(mallId);
            if (maintenance != null && maintenance.getId() != null && maintenance.getId() > 0) {
                result.setMaintenanceEndTime(maintenance.getEndTime());
            }
        } catch (Exception e) {
            logger.warn("获取维保信息失败, mallId={}", mallId, e);
        }

        // 获取微信小程序码
        try {
            GetMallWxaCodeRequest wxaCodeRequest = new GetMallWxaCodeRequest()
                    .setMallID(mallId)
                    .setWidth(280);

            ClientResponse<WxaCodeModel> weApp = liteAppClient.getMallWxaCode(wxaCodeRequest);
            if (weApp != null && weApp.isSuccess() && weApp.getData() != null
                    && weApp.getData().getImageBASE64Data() != null
                    && !weApp.getData().getImageBASE64Data().isEmpty()) {
                result.setWeAppImageBASE64Data("data:image//png;base64," + weApp.getData().getImageBASE64Data());
            }
        } catch (Exception e) {
            logger.warn("获取微信小程序码失败, mallId={}", mallId, e);
        }

        // 获取微信公众号二维码
        try {
            GetPerQrCodeForMallRequest qrRequest = new GetPerQrCodeForMallRequest()
                    .setMallID(mallId);

            ResultVO<QrCodeModel> res = opServiceClient.getPerQrCodeForMall(qrRequest);
            if (res != null && res.code == 1  && res.data != null ){
                result.setWeixinUrl(siteDomainCurrent + "/service/QrCode?qr="
                        + res.data+ "&w=111&h=111");
            }
        } catch (Exception e) {
            logger.warn("获取微信公众号二维码失败, mallId={}", mallId, e);
        }

        // 商场App是否已配
        try {
            Long projectConfigId = projectConfigRepo.getProjectConfigID(mallId);
            if (projectConfigId != null && projectConfigId > 0) {
                result.setWeSiteUrl(siteDomainCurrent + "/service/QrCode?qr="
                        + siteDomainSplapp + mallId + "&w=100&h=100");
            }
        } catch (Exception e) {
            logger.warn("获取项目配置失败, mallId={}", mallId, e);
        }

        return ApiResponse.success(result);
    }

    // ============ 私有方法 ============

    private String getCountApiId(Integer type) {
        if (type == null) return null;
        switch (type) {
            case 1: return biProperties.getWxCount();
            case 2: return biProperties.getBonusCount();
            case 3: return biProperties.getCouponCount();
            case 4: return biProperties.getMemberCount();
            case 5: return biProperties.getParkMoneyCount();
            case 6: return biProperties.getTuanOrderCount();
            default: return null;
        }
    }

    private String getGroupApiId(Integer type) {
        if (type == null) return null;
        switch (type) {
            case 1: return biProperties.getWxGroup();
            case 2: return biProperties.getBonusGroup();
            case 3: return biProperties.getCouponGroup();
            case 4: return biProperties.getMemberGroup();
            case 5: return biProperties.getParkMoneyGroup();
            case 6: return biProperties.getTuanPayOrderGroup();
            default: return null;
        }
    }

    private String getDateGroupApiId(Integer type) {
        if (type == null) return null;
        switch (type) {
            case 1: return biProperties.getUserGrowthGroup();
            case 2: return biProperties.getMemberGrowthGroup();
            case 3: return biProperties.getSendCouponGroup();
            case 4: return biProperties.getDestructionCouponGroup();
            case 5: return biProperties.getParkPayGroup();
            case 6: return biProperties.getTuanOrderGroup();
            case 7: return biProperties.getActivityGroup();
            case 8: return biProperties.getPromotionGroup();
            default: return null;
        }
    }

    private String getAnalysisUrl(Integer type) {
        if (type == null) return "/v2/mall/analysis/behavior";
        switch (type) {
            case 1:
            case 4:
                return "/v2/mall/analysis/attribute";
            default:
                return "/v2/mall/analysis/behavior";
        }
    }
}
