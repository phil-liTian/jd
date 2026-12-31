package com.jd.mallcoo.mp.host.mp.controller.pqr;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.PutInCouponBatchModel;
import com.jd.mallcoo.mp.common.client.fun.dto.response.FunInfoModel;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.utils.Pager;
import com.jd.mallcoo.mp.host.mp.Permission;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.PDFListViewRequest;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.*;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.*;
import com.jd.mallcoo.mp.host.mp.controller.BaseController;
import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModel;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.common.client.fun.FunClient;
import com.jd.mallcoo.mp.common.client.fun.dto.request.GetLotteryInfoByIDListRequest;
import com.jd.mallcoo.mp.common.client.coupon.CouponClient;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.GetCouponRuleListByIDsRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponRuleListData;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponRuleOutModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.PutInModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponResponse;
import com.jd.mallcoo.mp.common.enums.CardVoucherType;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.*;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.common.enums.pqrcode.PQRTPutInType;
import com.jd.mallcoo.mp.common.enums.pqrcode.JumpType;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GenerateQRCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeInfoRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GeneratePDFRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import io.swagger.v3.oas.annotations.Parameter;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;
import java.util.regex.Pattern;

/**
 * 小票二维码控制器
 * 对应 .NET: Mc.Mall.MP.WebSite.Areas.PQR.Controllers.PQRTCodeController
 * 
 * <p>功能说明
 * 本控制器提供小票二维码管理功能，包括小票二维码的创建、编辑�投放点管理
 * 二维码生成与下载、PDF导出等功能�小票二维码主要用于商家的票务和优惠券场景
 * 
 * <p>主要业务场景
 * <ul>
 *   <li>小票管理：创建和编辑小票二维码，支持多种跳转类型</li>
 *   <li>投放点管理：为小票配置投放点和投放数</li>
 *   <li>券投放：关联优惠券并投放库存</li>
 *   <li>模板设置：配置小票打印模板内</li>
 *   <li>二维码生成：批量生成二维码和PDF文件</li>
 * </ul>
 * 
 * @author mallcoo
 * @since 2026-03-22
 */
@RestController
@RequestMapping("PQRTCode/")
@Tag(name = "小票二维码管", description = "小票二维码的增删改查、投放点管理、二维码生成下载等接")
public class PQRTCodeController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(PQRTCodeController.class);

    @Autowired
    private SmallTicketQrCodeRepository smallTicketQrCodeRepository;

    @Autowired
    private DeliveryPointRepository deliveryPointRepository;

    @Autowired
    private GenerateQRCodeRepository generateQRCodeRepository;

    @Autowired
    private SmallTicketQrCodeInfoRepository smallTicketQrCodeInfoRepository;

    @Autowired
    private GeneratePDFRepository generatePDFRepository;

    @Autowired
    private ExportExcelRepo exportExcelRepository;

    @Autowired
    private ShopRepo shopRepo;

    @Autowired
    private LiteAppClient liteAppClient;


    @Autowired
    private FunClient funClient;

    @Autowired
    private CouponClient couponClient;

    private final ObjectMapper objectMapper = new ObjectMapper()
            .configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);

    private static final Pattern INT_PATTERN = Pattern.compile("^[+-]?\\d*$");

    /**
     * 小票二维码列表页
     * 
     * <p>功能说明
     * 显示小票二维码管理首页
     * 
     * @param mallID 商场ID
     * @return 列表页面数据
     */
    @GetMapping("List")
    @Operation(summary = "小票二维码列表页", description = "显示小票二维码管理首")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<TicketListResponse> list(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID) {
        
        TicketListResponse response = new TicketListResponse();
        response.setMallID(mallID);
        return ApiResponse.success(response);
    }

    /**
     * 小票二维码列表视
     * 
     * <p>功能说明
     * 分页查询小票二维码列表，支持按场景名称和投放名称筛��??
     * 同时获取每个小票关联的投放点和下载状态信息
     * 
     * @param mid 商场ID
     * @param ticketName 场景名称
     * @param pointName 投放名称
     * @param jsFunc 分页回调JS函数
     * @param pageIndex 页码
     * @param pageSize 每页记录
     * @return 小票二维码列表数
     */
    @GetMapping("ListView")
    @Operation(summary = "小票二维码列表视", description = "分页获取小票二维码列")
    @CheckPermission(Permission.CV_QR_CODE_LIST)
    public ApiResponse<TicketListViewDTO> listView(
            @Parameter(description = "商场ID") @RequestParam("mid") Long mid,
            @Parameter(description = "场景名称") @RequestParam(value = "ticketName", required = false) String ticketName,
            @Parameter(description = "投放名称") @RequestParam(value = "pointName", required = false) String pointName,
            @Parameter(description = "分页回调JS函数") @RequestParam(value = "jsFunc", required = false) String jsFunc,
            @Parameter(description = "页码") @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @Parameter(description = "每页记录") @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        TicketListViewDTO response = new TicketListViewDTO();

        try {
            List<Long> pointIDList = new ArrayList<>();

            if (pointName != null && !pointName.isEmpty()) {
                pointIDList = deliveryPointRepository.getSTQCIDListByName(mid, pointName);
                if (pointIDList.isEmpty()) {
                    response.setList(new ArrayList<>());
                    response.setPointList(new ArrayList<>());
                    return ApiResponse.success(response);
                }
            }

            int skip = (pageIndex - 1) * pageSize;
            SmallTicketQrCode searchModel = new SmallTicketQrCode();
            searchModel.setMallID(mid);
            searchModel.setName(ticketName);

            List<SmallTicketQrCode> ticketList = smallTicketQrCodeRepository.getList(searchModel, pointIDList, skip, pageSize);
            long count = smallTicketQrCodeRepository.getCount(searchModel, pointIDList);

            if (!ticketList.isEmpty()) {
                List<Long> ticketIdList = ticketList.stream().map(SmallTicketQrCode::getId).collect(Collectors.toList());
                List<DeliveryPoint> pointList = deliveryPointRepository.getByTicketIDList(ticketIdList);
                response.setPointList(PQRTCodeMapper.INSTANCE.toDeliveryPointDTOList(pointList));

                Map<Long, Boolean> isDownLoad = new HashMap<>();
                for (Long ticketId : ticketIdList) {
                    boolean[] result = smallTicketQrCodeInfoRepository.getByTicketIDIsDown(ticketId);
                    isDownLoad.put(ticketId, result[1]);
                }
                response.setIsDLInfo(isDownLoad);
            }

            response.setList(PQRTCodeMapper.INSTANCE.toDTOList(ticketList));

            TicketListViewDTO.PagerDto pager = new TicketListViewDTO.PagerDto();
            pager.setPageIndex(pageIndex);
            pager.setPageSize(pageSize);
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / pageSize));
            pager.setPagerHtml(generatePager(pageIndex, pageSize, (int) count, jsFunc));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取小票二维码列表失, mid: {}", mid, ex);
            return ApiResponse.fail("获取小票二维码列表失: " + ex.getMessage());
        }
    }


    /**
     * 导出投放点信
     * 
     * <p>功能说明
     * 异步导出指定小票的投放点信息到Excel
     * 查限定时间内是否重复下载
     * 
     * @param mid 商场ID
     * @param ticketID 小票ID
     * @return 导出任务提交结果
     */
    @PostMapping("DeliveryPointExport")
    @Operation(summary = "导出投放点信息", description = "异步导出投放点信息到Excel")
    public Map<String, Object> deliveryPointExport(
            @Parameter(description = "商场ID") @RequestParam("mid") Long mid,
            @Parameter(description = "小票ID") @RequestParam("ticketID") Integer ticketID) {

        Map<String, Object> result = new HashMap<>();

        try {
            Long userId = getCurrentUserId();
            if (userId == null || userId <= 0 || mid <= 0) {
                result.put("success", false);
                result.put("mess", "查询条件错误");
                return result;
            }

            int minute = 5; // 配置的限定分钟数

            // 构建查询条件，与C#一致：{MallID: mid, STQCID: ticketID}
            Map<String, Object> conditions = new LinkedHashMap<>();
            conditions.put("MallID", mid);
            conditions.put("STQCID", ticketID);
            String filterExp = JsonUtil.obj2String(conditions);

            boolean flag = exportExcelRepository.searchByTimeSlot(
                    userId, filterExp, minute, ExportExcelType.DELIVERY_POINT_LIST);

            if (flag) {
                result.put("success", true);
                result.put("mess", minute + "分钟内已下载过");
                return result;
            }

            ExportExcel entity = new ExportExcel();
            entity.setMallID(mid);
            entity.setUid(userId);
            entity.setExportType(ExportExcelType.DELIVERY_POINT_LIST.getCode());
            entity.setExportExcelStatus(ExportExcelStatus.QUEUE.getCode());
            entity.setFilterExp(filterExp);
            exportExcelRepository.insert(entity);

            result.put("success", true);
            result.put("mess", "请等待一段时间后去下载页面下载");
            return result;
        } catch (Exception ex) {
            logger.error("导出投放点信息失败", ex);
            result.put("success", false);
            result.put("mess", "导出失败: " + ex.getMessage());
            return result;
        }
    }

    /**
     * 小票编辑页面
     * 
     * <p>功能说明
     * 显示小票二维码编辑页面，获取商场的小程序列表用于跳转配置
     * 
     * @param mallid 商场ID
     * @return 编辑页面数据
     */
    @GetMapping("TicketEdit")
    @Operation(summary = "小票编辑页面", description = "显示小票二维码编辑页")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<TicketEditResponse> ticketEdit(
            @Parameter(description = "商场ID") @RequestParam("mallid") Long mallid) {
        
        TicketEditResponse response = new TicketEditResponse();
        response.setMallID(mallid);
        
        try {
            GetWxMiniAppRequest wxRequest = new GetWxMiniAppRequest();
            wxRequest.setMallId(mallid);
            ClientResponse<List<WxMiniAppModel>> wxResult = liteAppClient.acquireWxMiniAppList(wxRequest);
            var weAppList = wxResult.getData();
            if (CollectionUtils.isEmpty(wxResult.getData())) {
                WxMiniAppModel thirdWeApp = new WxMiniAppModel();
                thirdWeApp.setAppID("-100");
                thirdWeApp.setName("第三方小程序");
                weAppList.add(thirdWeApp);
            }
            response.setWeAppData(weAppList);
        } catch (Exception e) {
            logger.warn("获取小程序列表失, mallid: {}", mallid, e);
        }
        
        return ApiResponse.success(response);
    }

    /**
     * 获取接口数据
     * 
     * <p>功能说明
     * 根据类型获取关联的接口数据（如抽奖活动列表）
     * 
     * @param mid 商场ID
     * @param id 关联ID
     * @param type 类型1-抽奖4-活动5-优惠
     * @param keyword 关键字查
     * @param jsFunc 分页回调JS函数
     * @param pageIndex 页码
     * @param pageSize 每页记录
     * @return 接口数据列表
     */
    @GetMapping("GetInterfaceData")
    @Operation(summary = "获取接口数据", description = "根据类型获取关联的接口数")
    public ApiResponse<Pager<InterfaceDataModel>> getInterfaceData(
            @Parameter(description = "商场ID") @RequestParam("mid") Long mid,
            @Parameter(description = "关联ID") @RequestParam("id") Integer id,
            @Parameter(description = "类型") @RequestParam("type") Integer type,
            @Parameter(description = "关键") @RequestParam(value = "keyword", required = false) String keyword,
            @Parameter(description = "页码") @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @Parameter(description = "每页记录") @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        try {
            List<InterfaceDataModel> list = new ArrayList<>();
            long count = 0;

            switch (type) {
                case 1:
                    Tuple<Long,List<InterfaceDataModel>> result = getLotteryList(mid, id, type);
                    list = result.getSecond();
                    count = result.getFirst();
                    break;
                case 4:
                case 5:
                    break;
            }

            Pager<InterfaceDataModel> pager = new Pager<>(pageIndex, pageSize, count, list);
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取接口数据失败", ex);
            return ApiResponse.fail("获取接口数据失败: " + ex.getMessage());
        }
    }

    /**
     * 保存小票数据（新增）
     * 
     * <p>功能说明
     * 保存小票二维码及投放点数据
     * 如果跳转类型是优惠券，则自动投放券库存
     * 
     * @param strform 小票表单数据JSON
     * @param pointform 投放点表单数据JSON
     * @return 保存结果
     */
    @PostMapping("DataChange")
    @Operation(summary = "保存小票数据", description = "保存小票二维码及投放点数")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<DataChangeResponse> dataChange(
            @Parameter(description = "小票表单数据") @RequestParam("strform") String strform,
            @Parameter(description = "投放点表单数") @RequestParam("pointform") String pointform) {
        
        DataChangeResponse response = new DataChangeResponse();
        
        try {
            SmallTicketQrCodeDTO dto = JsonUtil.string2Obj(strform, SmallTicketQrCodeDTO.class);
            SmallTicketQrCode entity = PQRTCodeMapper.INSTANCE.toEntity(dto);
            List<DeliveryPointDTO> deliveryDTOList = JsonUtil.string2Obj(pointform,
                    new com.fasterxml.jackson.core.type.TypeReference<List<DeliveryPointDTO>>() {});
            List<DeliveryPoint> deliveryList = PQRTCodeMapper.INSTANCE.toEntity(deliveryDTOList);
            
            // 验证投放点数
            if (entity.getDpType() == PQRTPutInType.SHOP.getCode()) {
                List<String> shopIDList = deliveryList.stream()
                        .map(DeliveryPoint::getThirdPartyID)
                        .collect(Collectors.toList());
                
                Set<String> shopIDSet = new HashSet<>(shopIDList);
                if (shopIDList.size() != shopIDSet.size()) {
                    response.setSuccess(false);
                    response.setMessage("存在相同ID的项");
                    return ApiResponse.success(response);
                }
                
                List<Long> idList = shopIDList.stream()
                        .map(Long::parseLong)
                        .collect(Collectors.toList());
                
                List<Long> validShopIds = shopRepo.getByIDList(idList, entity.getMallID());
                if (validShopIds.size() != shopIDList.size()) {
                    response.setSuccess(false);
                    response.setMessage("存在没有的ID或已失效的ID(在当前商场下)");
                    return ApiResponse.success(response);
                }
            } else {
                List<String> nameList = deliveryList.stream()
                        .map(DeliveryPoint::getThirdPartyName)
                        .collect(Collectors.toList());
                
                Set<String> nameSet = new HashSet<>(nameList);
                if (nameList.size() != nameSet.size()) {
                    response.setSuccess(false);
                    response.setMessage("投放点存在相同投放名称的");
                    return ApiResponse.success(response);
                }
            }
            
            // 计算总库
            int storeCount = deliveryList.stream()
                    .mapToInt(DeliveryPoint::getStoreCount)
                    .sum();
            entity.setStoreCount(storeCount);
            
            // 保存小票
            smallTicketQrCodeRepository.insert(entity);
            
            // 如果是券类型，投放库
            if (entity.getJumpType() == JumpType.GetCouponPage.getCode()) {
                // 调用券投放服务（对齐 C# CouponPutIn + InitPutInNew）
                logger.info("投放券库, ticketID: {}, storeCount: {}", entity.getId(), storeCount);

                // 构建投放请求（对齐 C# CouponPutIn 方法字段）
                PutInCouponBatchRequest putInRequest = new PutInCouponBatchRequest();
                putInRequest.setMallID(entity.getMallID());
                putInRequest.setUserID(getCurrentUserId());
                putInRequest.setUserName(getCurrentUserName());

                List<PutInCouponBatchRequest.PutInCouponItem> putInList = new ArrayList<>();
                PutInCouponBatchRequest.PutInCouponItem putInCoupon = new PutInCouponBatchRequest.PutInCouponItem();
                putInCoupon.setId(0L);                                               // C#: ID = putID (新增时为0)
                putInCoupon.setCardVoucherRuleID(Long.parseLong(entity.getThirdPartyID()));
                putInCoupon.setType(entity.getCardType());                              // C#: Type = (CardVoucherType)(model.CardType)
                putInCoupon.setPutInChannelID(8L);                                      // C#: PutInChannelID = 8（小票二维码渠道）
                putInCoupon.setStoreCount(storeCount);                                  // C#: StoreCount = addCount
                int epCount = entity.getEpCount() != null ? entity.getEpCount() : 0;   // C#: EPCount 是 int，默认0
                putInCoupon.setEpMaxGet(epCount);                                       // C#: EPMaxGet = model.EPCount
                putInCoupon.setIsEPMaxGetInfinite(!(epCount > 0));                      // C#: IsEPMaxGetInfinite = !(model.EPCount > 0)
                putInCoupon.setEdMaxGet(0);                                             // C#: EDMaxGet = 0
                putInCoupon.setIsEDMaxGetInfinite(true);                               // C#: IsEDMaxGetInfinite = true
                putInCoupon.setThirdPartyID(entity.getId().toString());                 // C#: ThirdPartyID = model.ID
                putInCoupon.setThirdPartyName(entity.getName());                        // C#: ThirdPartyName = model.Name
                putInList.add(putInCoupon);

                putInRequest.setAddPutInCoupon(putInList);

                CouponResponse<PutInCouponBatchModel> putInResult = couponClient.putInCouponBatch(putInRequest);

                // C# 判断: Code != Success 或 FailKey 非空 → 投放失败
                if (putInResult == null || putInResult.getCode() == null || putInResult.getCode() != 1 ||
                        (putInResult.getData() != null && putInResult.getData().getFailKey() != null
                                && !putInResult.getData().getFailKey().isEmpty())) {
                    logger.error("投放券库存失败: {}", putInResult != null ? putInResult.getMessage() : "null");
                    // C#: 投放失败则删除已保存的小票（DelTicket）
                    smallTicketQrCodeRepository.deleteOne(entity.getId());
                    response.setSuccess(false);
                    response.setMessage("投放券库存失败: " + (putInResult != null ? putInResult.getMessage() : "null"));
                    return ApiResponse.success(response);
                }

                // 投放成功后回写投放ID（对应 C# ModifyPutID）
                if (putInResult.getData() != null && putInResult.getData().getItemResult() != null) {
                    for (PutInCouponBatchModel.PutInEntity item : putInResult.getData().getItemResult().values()) {
                        if (item.getPutInID() != null) {
                            smallTicketQrCodeRepository.modifyPutID(entity.getId(), item.getPutInID());
                            logger.info("回写投放ID成功, ticketID: {}, putInID: {}", entity.getId(), item.getPutInID());
                        }
                    }
                }
            }
            
            // 保存投放
            for (DeliveryPoint point : deliveryList) {
                point.setSmallTicketQrCodeID(entity.getId());
            }
            deliveryPointRepository.insertBatch(deliveryList);
            
            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存小票数据失败", ex);
            response.setSuccess(false);
            response.setMessage("保存失败: " + ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 导入投放点数
     * 
     * <p>功能说明
     * 通过Excel文件批量导入投放点数据
     * 
     * @param mallID 商场ID
     * @param dpType 投放类型1-商家，其-自定
     * @param file Excel文件
     * @return 导入结果
     */
    @PostMapping("ExcelImport")
    @Operation(summary = "导入投放点数", description = "通过Excel文件批量导入投放")
    public Map<String, Object> excelImport(
            @Parameter(description = "商场ID") @RequestParam("mallId") Long mallID,
            @Parameter(description = "投放类型") @RequestParam("dpType") Integer dpType,
            @Parameter(description = "Excel文件") @RequestParam("fileData") MultipartFile file) {

        Map<String, Object> result = new HashMap<>();

        try {
            Long userId = getCurrentUserId();
            if (userId == null) {
                result.put("e", false);
                result.put("m", "您尚未登录，请先登录后再进行操作");
                return result;
            }

            if (file == null || file.isEmpty()) {
                result.put("e", false);
                result.put("m", "未找到上传文件");
                return result;
            }

            // 使用EasyExcel解析文件
            logger.info("开始导入投放点, mallID: {}, dpType: {}, fileName: {}",
                    mallID, dpType, file.getOriginalFilename());

            // 解析Excel文件 - 使用 EasyExcel 正确方式
            List<DeliveryImportModel> uploadList = com.alibaba.excel.EasyExcel.read(file.getInputStream())
                    .head(DeliveryImportModel.class)
                    .sheet()
                    .doReadSync();

            if (uploadList == null || uploadList.isEmpty()) {
                result.put("e", false);
                result.put("m", "文件中没有有效的投放点数据");
                return result;
            }

            // 查数据有效
            for (DeliveryImportModel item : uploadList) {
                if (item.getDeliveryName() == null || item.getDeliveryName().isEmpty()) {
                    result.put("e", false);
                    result.put("m", "投放名称不能为空");
                    return result;
                }
                if (item.getDeliveryName().contains("/") || item.getDeliveryName().contains("\\")) {
                    result.put("e", false);
                    result.put("m", "投放名称不能包含斜杠与反斜杠");
                    return result;
                }
                if (item.getDeliveryCount() == null || item.getDeliveryCount().isEmpty()) {
                    result.put("e", false);
                    result.put("m", "投放数量不能为空");
                    return result;
                }
                try {
                    Integer.parseInt(item.getDeliveryCount());
                } catch (NumberFormatException e) {
                    result.put("e", false);
                    result.put("m", "投放数量存在非数字");
                    return result;
                }
            }

            // 查重复数
            if (dpType == 1) {
                // 商家类型，检查ID重复
                List<String> shopIdList = uploadList.stream()
                        .map(DeliveryImportModel::getShopID)
                        .filter(id -> id != null && !id.isEmpty())
                        .collect(Collectors.toList());

                if (shopIdList.isEmpty()) {
                    result.put("e", false);
                    result.put("m", "商户ID不能为空");
                    return result;
                }

                Set<String> uniqueIds = new HashSet<>(shopIdList);
                if (uniqueIds.size() < shopIdList.size()) {
                    result.put("e", false);
                    result.put("m", "商户ID重复");
                    return result;
                }

                // 验证商家ID有效
                List<Long> idList = new ArrayList<>();
                try {
                    for (String sid : shopIdList) {
                        idList.add(Long.parseLong(sid));
                    }
                } catch (NumberFormatException e) {
                    result.put("e", false);
                    result.put("m", "存在无效商户ID的项");
                    return result;
                }

                List<Shop> validShops = shopRepo.getListByIds(idList);
                List<Long> validShopIds = validShops.stream().filter(e -> e.getMallID() == mallID
                        && e.getStatus() == 1).map(e -> e.getId()).collect(Collectors.toList());
                if (validShopIds.size() != idList.size()) {
                    result.put("e", false);
                    result.put("m", "存在非正常商户ID数据");
                    return result;
                }
            } else {
                // 自定义类型，查名称重
                List<String> nameList = uploadList.stream()
                        .map(DeliveryImportModel::getDeliveryName)
                        .filter(name -> name != null && !name.isEmpty())
                        .collect(Collectors.toList());

                Set<String> uniqueNames = new HashSet<>(nameList);
                if (uniqueNames.size() < nameList.size()) {
                    result.put("e", false);
                    result.put("m", "投放名称重复");
                    return result;
                }
            }

            // 构建返回数据，使用 PascalCase 键名与前端一致
            List<Map<String, Object>> codeList = new ArrayList<>();
            for (DeliveryImportModel item : uploadList) {
                Map<String, Object> map = new HashMap<>();
                map.put("ShopID", item.getShopID());
                map.put("DeliveryName", item.getDeliveryName());
                map.put("DeliveryCount", item.getDeliveryCount());
                codeList.add(map);
            }

            result.put("e", true);
            result.put("d", codeList);
            return result;
        } catch (Exception ex) {
            logger.error("导入投放点失败", ex);
            result.put("e", false);
            result.put("m", "导入失败: " + ex.getMessage());
            return result;
        }
    }

    /**
     * 小票修改页面
     * 
     * <p>功能说明
     * 获取小票修改页面数据，包括小票信息�投放点列表、关联的券信息等
     * 
     * @param id 小票ID
     * @return 修改页面数据
     */
    @GetMapping("TicketModify")
    @Operation(summary = "小票修改页面", description = "获取小票修改页面数据")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<TicketModifyResponse> ticketModify(
            @Parameter(description = "小票ID") @RequestParam("id") Long id) {
        
        TicketModifyResponse response = new TicketModifyResponse();
        
        try {
            SmallTicketQrCode ticketModel = smallTicketQrCodeRepository.get(id);
            response.setSmallTicketModel(PQRTCodeMapper.INSTANCE.toDTO(ticketModel));
            
            List<DeliveryPoint> deliveryPointList = deliveryPointRepository.getListByStqcId(id);
            response.setDeliveryPointList(PQRTCodeMapper.INSTANCE.toDeliveryPointDTOList(deliveryPointList));
            
            if (ticketModel != null && ticketModel.getJumpType() != null && ticketModel.getJumpType() == JumpType.GetCouponPage.getCode()) {
                // 获取领券数据（对齐 .NET PQRTCodeController.TicketModify 领券分支）
                logger.info("获取券投放信息, ticketID: {}", id);

                // 第一步：获取券投放信息 → putList
                GetPutListByIDsRequest putRequest = new GetPutListByIDsRequest();
                putRequest.setMallID(ticketModel.getMallID());
                putRequest.setPutInIDs(Collections.singletonList(ticketModel.getPutInCouponManageID()));

                CouponResponse<List<PutInModel>> putResult = couponClient.getPutListByIDs(putRequest);
                if (putResult != null && putResult.getCode() != null && putResult.getCode() == 1 &&
                        putResult.getData() != null && !putResult.getData().isEmpty()) {

                    List<PutInCouponManageDTO> putList = new ArrayList<>();
                    for (PutInModel p : putResult.getData()) {
                        PutInCouponManageDTO dto = new PutInCouponManageDTO()
                                .setStoreCount(p.getStoreCount())
                                .setStoreOverGount(p.getStoreOverGount())
                                .setEpMaxGet(p.getEpMaxGet())
                                .setCardVoucherRuleID(p.getCardVoucherRuleID());
                        putList.add(dto);
                    }
                    response.setPutList(putList);

                    // 保持旧字段兼容
                    response.setCouponPutInModel(putResult.getData().get(0));

                    // 第二步：获取卡券规则模板 → cardRule（只投放一次，取第一条）
                    PutInCouponManageDTO putEn = putList.get(0);
                    GetCouponRuleListByIDsRequest ruleRequest = new GetCouponRuleListByIDsRequest();
                    GetCouponRuleListByIDsRequest.GetCouponRuleInItem ruleIn = new GetCouponRuleListByIDsRequest.GetCouponRuleInItem()
                            .setCvrid(putEn.getCardVoucherRuleID())
                            .setPutInID(ticketModel.getPutInCouponManageID());
                    ruleRequest.setCouponRuleInList(Collections.singletonList(ruleIn));

                    CouponResponse<CouponRuleListData> ruleResult = couponClient.getCouponRuleListByIDs(ruleRequest);
                    if (ruleResult != null && ruleResult.getCode() != null && ruleResult.getCode() == 1 &&
                            ruleResult.getData() != null && ruleResult.getData().getCouponRuleOutList() != null &&
                            !ruleResult.getData().getCouponRuleOutList().isEmpty()) {
                        CouponRuleOutModel ruleOut = ruleResult.getData().getCouponRuleOutList().get(0);
                        // C#: cardRuleEn.Type = responseResult.Data.GetCouponRuleOutList.FirstOrDefault().Type
                        //     C# view: @(cardRule.Type.GetDesc()) — GetDesc() 读 [Description] 特性
                        // GetCouponRuleList_Out 无 TypeDesc 字段，需用 Type 枚举值转描述
                        CardRuleDTO cardRule = new CardRuleDTO()
                                .setTypeDesc(CardVoucherType.getDescByCode(ruleOut.getType()))
                                .setRuleNo(ruleOut.getRuleNo())
                                .setName(ruleOut.getName())
                                .setVerification(ruleOut.getVerification());
                        response.setCardRule(cardRule);
                    }
                }
            }
            
            if (ticketModel != null && ticketModel.getJumpType() != null && ticketModel.getJumpType() == JumpType.Lottery.getCode()) {
                // 获取抽奖信息
                Tuple<Long,List<InterfaceDataModel>> result = getLotteryList(ticketModel.getMallID(),
                        Integer.parseInt(ticketModel.getThirdPartyID()), 
                        ticketModel.getThirdPartyTypeID());
                List<InterfaceDataModel> lotteryList = (List<InterfaceDataModel>) result.getSecond();
                
                if (!lotteryList.isEmpty()) {
                    Long thirdPartyID = Long.parseLong(ticketModel.getThirdPartyID());
                    InterfaceDataModel lotteryM = lotteryList.stream()
                            .filter(l -> l.getId().equals(thirdPartyID))
                            .findFirst()
                            .orElse(null);
                    response.setLotteryM(lotteryM);
                }
            }
            
            // 获取小程序列
            try {
                GetWxMiniAppRequest getWxMiniAppRequest = new GetWxMiniAppRequest();
                getWxMiniAppRequest.setMallId(ticketModel.getMallID());
                getWxMiniAppRequest.setIsPublish(true);

                ClientResponse<List<WxMiniAppModel>>  weAppList = liteAppClient.acquireWxMiniAppList(getWxMiniAppRequest);
                if (weAppList != null && !CollectionUtils.isEmpty(weAppList.getData())) {
                    WxMiniAppModel thirdWeApp = new WxMiniAppModel();
                    thirdWeApp.setAppID("-100");
                    thirdWeApp.setName("第三方小程序");
                    weAppList.getData().add(thirdWeApp);
                    response.setWeAppData(weAppList.getData());
                }

            } catch (Exception e) {
                logger.warn("获取小程序列表失", e);
            }

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取小票修改页面失败, id: {}", id, ex);
            return ApiResponse.fail("获取小票修改页面失败: " + ex.getMessage());
        }
    }

    /**
     * 修改小票数据
     * 
     * <p>功能说明
     * 保存小票修改数据
     * 
     * @param strform 小票表单数据JSON
     * @return 修改结果
     */
    @PostMapping("TicketModifyPost")
    @Operation(summary = "修改小票数据", description = "保存小票修改数据")
    public ApiResponse<TicketModifyPostResponse> ticketModifyPost(
            @Parameter(description = "小票表单数据") @RequestParam("strform") String strform) {
        
        TicketModifyPostResponse response = new TicketModifyPostResponse();
        
        try {
            SmallTicketQrCodeDTO dto = JsonUtil.string2Obj(strform, SmallTicketQrCodeDTO.class);
            SmallTicketQrCode entity = PQRTCodeMapper.INSTANCE.toEntity(dto);
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            boolean success = smallTicketQrCodeRepository.modify(entity, userId, userName);
            response.setSuccess(success);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("修改小票数据失败", ex);
            response.setSuccess(false);
            return ApiResponse.success(response);
        }
    }

    /**
     * 设置模板页面
     * 
     * <p>功能说明
     * 显示小票模板设置页面
     * 
     * @param id 小票ID
     * @param mallid 商场ID
     * @return 模板设置页面数据
     */
    @GetMapping("SetTempContent")
    @Operation(summary = "设置模板页面", description = "显示小票模板设置页面")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<SetTempContentResponse> setTempContent(
            @Parameter(description = "小票ID") @RequestParam("id") Long id,
            @Parameter(description = "商场ID") @RequestParam("mallid") Long mallid) {
        
        SetTempContentResponse response = new SetTempContentResponse();
        response.setSmallTicketQRCID(id);
        response.setMallID(mallid);
        
        return ApiResponse.success(response);
    }

    /**
     * 重设模板页面
     * 
     * <p>功能说明
     * 显示重新设置小票模板页面，加载已有模板内容
     * 
     * @param id 小票ID
     * @param mallid 商场ID
     * @return 模板设置页面数据
     */
    @GetMapping("ModifyTempContent")
    @Operation(summary = "重设模板页面", description = "显示重新设置小票模板页面")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<ModifyTempContentResponse> modifyTempContent(
            @Parameter(description = "小票ID") @RequestParam("id") Long id,
            @Parameter(description = "商场ID") @RequestParam("mallid") Long mallid) {
        
        ModifyTempContentResponse response = new ModifyTempContentResponse();
        
        try {
            SmallTicketQrCode ticketEntity = smallTicketQrCodeRepository.getByID(id);
            response.setTicketEntity(PQRTCodeMapper.INSTANCE.toDTO(ticketEntity));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取重设模板页面失败", ex);
            return ApiResponse.fail("获取模板页面失败: " + ex.getMessage());
        }
    }

    /**
     * 保存模板设置
     * 
     * <p>功能说明
     * 保存小票模板内容设置
     * 
     * @param id 小票ID
     * @param strform 模板内容JSON
     * @return 保存结果
     */
    @PostMapping("PostSetTemp")
    @Operation(summary = "保存模板设置", description = "保存小票模板内容设置")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<PostSetTempResponse> postSetTemp(
            @Parameter(description = "小票ID") @RequestParam("id") Long id,
            @Parameter(description = "模板内容JSON") @RequestParam("strform") String strform) {
        
        PostSetTempResponse response = new PostSetTempResponse();
        
        try {
            TemplateContentDTO entity = JsonUtil.string2Obj(strform, TemplateContentDTO.class);
            TemplateContent templateContent = PQRTCodeMapper.INSTANCE.toTemplateContent(entity);
            if (entity.getDescList() != null) {
                entity.setDescList(entity.getDescList().replace("\n", ""));
            }
            
            boolean success = smallTicketQrCodeRepository.modifyTempContent(id, templateContent);
            response.setSuccess(success);
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("保存模板设置失败", ex);
            response.setSuccess(false);
            return ApiResponse.success(response);
        }
    }

    /**
     * 下载二维码页
     * 
     * <p>功能说明
     * 显示下载二维码页面，查模板是否已设置
     * 
     * @param ticketID 小票ID
     * @return 下载页面数据
     */
    @GetMapping("DownLoadView")
    @Operation(summary = "下载二维码页", description = "显示下载二维码页")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<DownLoadViewResponse> downLoadView(
            @Parameter(description = "小票ID") @RequestParam("ticketID") Long ticketID) {
        
        DownLoadViewResponse response = new DownLoadViewResponse();
        
        try {
            SmallTicketQrCode entity = smallTicketQrCodeRepository.getByID(ticketID);
            response.setTicketEntity(PQRTCodeMapper.INSTANCE.toDTO(entity));
            
            if (entity.getTemplateContent() == null 
                    || entity.getTemplateContent().getPageSelected() == null 
                    || entity.getTemplateContent().getTempSelected() == null) {
                response.setNeedTemplate(true);
                response.setMessage("请选择模板");
                return ApiResponse.success(response);
            }
            
            // 查询是否可以下载数据
            List<SmallTicketQrCodeInfo> ticketInfoList = smallTicketQrCodeInfoRepository.getByTicketID_IsDL(ticketID);
            response.setTicketInfoList(PQRTCodeMapper.INSTANCE.toSmallTicketQrCodeInfoDTOList(ticketInfoList));
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取下载二维码页面失", ex);
            return ApiResponse.fail("获取下载页面失败: " + ex.getMessage());
        }
    }

    /**
     * 下载列表视图
     * 
     * <p>功能说明
     * 分页查询小票的投放点列表，显示生成和下载状��??
     * 
     * @param ticketID 小票ID
     * @param jsFunc 分页回调JS函数
     * @param pageIndex 页码
     * @param pageSize 每页记录
     * @return 下载列表数据
     */
    @GetMapping("DownLoadListView")
    @Operation(summary = "下载列表视图", description = "分页获取投放点下载列")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<DownLoadListViewDTO> downLoadListView(
            @Parameter(description = "小票ID") @RequestParam("ticketID") Long ticketID,
            @Parameter(description = "页码") @RequestParam(value = "pageIndex", defaultValue = "1") Integer pageIndex,
            @Parameter(description = "每页记录") @RequestParam(value = "pageSize", defaultValue = "10") Integer pageSize) {

        DownLoadListViewDTO response = new DownLoadListViewDTO();

        try {
            SmallTicketQrCode entity = smallTicketQrCodeRepository.getByID(ticketID);
            response.setTicketEntity(PQRTCodeMapper.INSTANCE.toDTO(entity));

            int skip = (pageIndex - 1) * pageSize;
            List<DeliveryPoint> paperList = deliveryPointRepository.getList(ticketID, skip, pageSize);
            long count = deliveryPointRepository.getCount(ticketID);

            response.setPaperList(PQRTCodeMapper.INSTANCE.toDeliveryPointDTOList(paperList));

            if (!paperList.isEmpty()) {
                Map<Long, Long> allInfo = new HashMap<>();
                Map<Long, Long> isDLInfo = new HashMap<>();

                for (DeliveryPoint point : paperList) {
                    long[] result = smallTicketQrCodeInfoRepository.getByDPIDAIsGeneTrue(point.getId());
                    allInfo.put(point.getId(), result[0]);
                    isDLInfo.put(point.getId(), result[1]);
                }

                response.setAllInfo(allInfo);
                response.setIsDLInfo(isDLInfo);
            }

            List<GenerateQRCode> createQrCodeList = generateQRCodeRepository.getByTicketID(ticketID);
            response.setCreateQrCodeList(PQRTCodeMapper.INSTANCE.toGenerateQRCodeDTOList(createQrCodeList));

            DownLoadListViewDTO.Pager pager = new DownLoadListViewDTO.Pager();
            pager.setPageIndex(pageIndex);
            pager.setPageSize(pageSize);
            pager.setTotalCount(count);
            pager.setTotalPages((int) Math.ceil((double) count / pageSize));
            response.setPager(pager);

            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("获取下载列表失败", ex);
            return ApiResponse.fail("获取下载列表失败: " + ex.getMessage());
        }
    }

    /**
     * 生成二维
     * 
     * <p>功能说明
     * 为指定投放点生成二维码任务
     * 
     * @param ticketID 小票ID
     * @param pointID 投放点ID
     * @param putID 投放ID
     * @param endTime 结束时间
     * @return 生成任务提交结果
     */
    @PostMapping("GeneratePQRCode")
    @Operation(summary = "生成二维", description = "为投放点生成二维码任")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<GeneratePQRCodeResponse> generatePQRCode(
            @Parameter(description = "小票ID") @RequestParam("ticketID") Long ticketID,
            @Parameter(description = "投放点ID") @RequestParam("pointID") Long pointID,
            @Parameter(description = "投放ID") @RequestParam("putID") Long putID,
            @Parameter(description = "结束时间") @RequestParam(value = "endTime", required = false) LocalDateTime endTime) {
        
        GeneratePQRCodeResponse response = new GeneratePQRCodeResponse();
        
        try {
            boolean isExists = generateQRCodeRepository.searchByTimeSlot(ticketID, pointID);
            
            if (isExists) {
                response.setSuccess(false);
                response.setMessage("已经在生成过程中,请�心等待...");
                return ApiResponse.success(response);
            }
            
            GenerateQRCode entity = new GenerateQRCode();
            entity.setSmallTicketQrCodeID(ticketID);
            entity.setDeliveryPointID(pointID);
            entity.setEndTime(endTime);
            entity.setPutInCouponManageID(putID);
            entity.setErrCount(0);
            entity.setIsBackGroudOpe(false);
            
            generateQRCodeRepository.insert(entity);
            
            response.setSuccess(true);
            response.setMessage("已启动生,请�心等待...");
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("生成二维码失", ex);
            response.setSuccess(false);
            response.setMessage("生成失败: " + ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 继续生成二维
     * 
     * <p>功能说明
     * 继续执行已中断的二维码生成任务
     * 
     * @param ticketID 小票ID
     * @param pointID 投放点ID
     * @return 继续生成结果
     */
    @PostMapping("ContinueGenerate")
    @Operation(summary = "继续生成二维", description = "继续执行二维码生成任")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<ContinueGenerateResponse> continueGenerate(
            @Parameter(description = "小票ID") @RequestParam("ticketID") Long ticketID,
            @Parameter(description = "投放点ID") @RequestParam("pointID") Long pointID) {
        
        ContinueGenerateResponse response = new ContinueGenerateResponse();
        
        try {
            boolean isExists = generateQRCodeRepository.searchByTimeSlot(ticketID, pointID);
            
            if (isExists) {
                boolean isComplete = generateQRCodeRepository.continueGenerate(ticketID, pointID);
                response.setSuccess(isComplete);
                response.setMessage("已经重启生成,请�心等待...");
            } else {
                response.setSuccess(false);
                response.setMessage("请先生成二维...");
            }
            
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("继续生成二维码失", ex);
            response.setSuccess(false);
            response.setMessage("继续生成失败: " + ex.getMessage());
            return ApiResponse.success(response);
        }
    }

    /**
     * 生成PDF任务
     * 
     * <p>功能说明
     * 创建生成PDF文件的任务
     * 
     * @param mid 商场ID
     * @param ticketID 小票ID
     * @param dpointID 投放点ID
     * @param dltype 下载类型
     * @param pageStartIndex 始页索引
     * @param pageEndIndex 结束页索
     * @return 任务创建结果
     */
    @PostMapping("GeneratePDF")
    @Operation(summary = "生成PDF任务", description = "创建生成PDF文件的任")
    @CheckPermission(Permission.CV_QR_CODE_EDIT)
    public ApiResponse<GeneratePDFResponse> generatePDF(
            @Parameter(description = "商场ID") @RequestParam("mid") Long mid,
            @Parameter(description = "小票ID") @RequestParam("ticketID") Long ticketID,
            @Parameter(description = "投放点ID") @RequestParam("dpointID") Long dpointID,
            @Parameter(description = "下载类型") @RequestParam(value = "dltype",required = false) Integer dltype,
            @Parameter(description = "始页索引") @RequestParam("pageStartIndex") Integer pageStartIndex,
            @Parameter(description = "结束页索") @RequestParam("pageEndIndex") Integer pageEndIndex) {
        
        GeneratePDFResponse response = new GeneratePDFResponse();
        
        try {
            Long userId = getCurrentUserId();
            
            GeneratePDF entity = new GeneratePDF();
            entity.setUid(userId);
            entity.setMallID(mid);
            entity.setType(dltype == null ? 1 : dltype);
            entity.setSmallTicketQrCodeID(ticketID);
            entity.setDeliveryPointID(dpointID != null ? dpointID : 0L);
            entity.setStartIndex(pageStartIndex);
            entity.setEndIndex(pageEndIndex == 0 ? Integer.MAX_VALUE : pageEndIndex);
            entity.setStatus(ExportExcelStatus.QUEUE.getCode());
            
            generatePDFRepository.insert(entity);
            
            response.setSuccess(true);
            return ApiResponse.success(response);
        } catch (Exception ex) {
            logger.error("生成PDF任务失败", ex);
            response.setSuccess(false);
            return ApiResponse.success(response);
        }
    }

    /**
     * PDF文件下载列表页面
     * 
     * <p>功能说明
     * 显示PDF文件下载列表页面
     * 
     * @param mallID 商场ID
     * @return 列表页面数据
     */
    @GetMapping("PDFList")
    @Operation(summary = "PDF下载列表页面", description = "显示PDF文件下载列表页面")
    public ApiResponse<PDFListResponse> pdfList(
            @Parameter(description = "商场ID") @RequestParam("mallID") Long mallID) {
        
        PDFListResponse response = new PDFListResponse();
        response.setTitle("PDF下载");
        response.setMallID(mallID);
        
        return ApiResponse.success(response);
    }

    /**
     * PDF文件下载列表视图
     *
     * <p>功能说明
     * 分页查询PDF生成任务列表
     *
     * @param request PDF列表视图请求
     * @return PDF任务列表
     */
    @GetMapping("PDFListView")
    @Operation(summary = "PDF下载列表视图", description = "分页获取PDF生成任务列表")
    public ApiResponse<Pager<GeneratePDFDTO>> pdfListView(PDFListViewRequest request) {
        logger.info("PDF列表视图请求, mid: {}, pageIndex: {}, pageSize: {}, status: {}, startTime: {}, endTime: {}, isSuccess: {}",
                request.getMid(), request.getPageIndex(), request.getPageSize(), request.getStatus(),
                request.getStartTime(), request.getEndTime(), request.getIsSuccess());

        try {
            int skip = (request.getPageIndex() - 1) * request.getPageSize();
            ExportExcelStatus status = request.getStatus() != null
                    ? ExportExcelStatus.values()[request.getStatus()] : null;

            List<GeneratePDF> list = generatePDFRepository.findListByConditions(
                    request.getMid(), getCurrentUserId(), status,
                    request.getStartTime(), request.getEndTime(), request.getIsSuccess(), skip, request.getPageSize());
            long count = generatePDFRepository.countByConditions(request.getMid(), getCurrentUserId(), status,
                    request.getStartTime(), request.getEndTime(), request.getIsSuccess());

            Pager<GeneratePDFDTO> pager = new Pager<>(request.getPageIndex(), request.getPageSize(), count,
                    PQRTCodeMapper.INSTANCE.toGeneratePDFDTOList(list));
            for (GeneratePDFDTO dto : pager.getData()) {
                dto.setCurrentUserName(getCurrentUserName());
            }
            return ApiResponse.success(pager);
        } catch (Exception ex) {
            logger.error("获取PDF列表失败", ex);
            return ApiResponse.fail("获取PDF列表失败: " + ex.getMessage());
        }
    }

    /**
     * 获取投放点类型枚举列表
     */
    @GetMapping("PQRTPutInTypeList")
    @Operation(summary = "投放点类型枚举")
    public ApiResponse<List<Map<String, Object>>> getPQRTPutInTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(PQRTPutInType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDescription());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }

    /**
     * 获取跳转链接类型枚举列表
     */
    @GetMapping("JumpTypeList")
    @Operation(summary = "跳转链接类型枚举")
    public ApiResponse<List<Map<String, Object>>> getJumpTypeList() {
        List<Map<String, Object>> typeList = Arrays.stream(JumpType.values())
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("Code", type.getCode());
                    map.put("Name", type.getDescription());
                    return map;
                })
                .collect(Collectors.toList());
        return ApiResponse.success(typeList);
    }

    // ==================== 私有辅助方法 ====================

    /**
     * 获取抽奖列表
     */
    private Tuple<Long,List<InterfaceDataModel>> getLotteryList(long mallId, long id, int type) {
        long count = 0;
        try {
            // 调用抽奖服务
            logger.info("获取抽奖列表, mallId: {}, id: {}, type: {}", mallId, id, type);
            
            GetLotteryInfoByIDListRequest lotteryRequest = new GetLotteryInfoByIDListRequest();
            lotteryRequest.setMallID(mallId);
            
            GetLotteryInfoByIDListRequest.TypeID typeID = new GetLotteryInfoByIDListRequest.TypeID();
            typeID.setBiidList(Collections.singletonList(id));
            typeID.setLotteryType(type);
            lotteryRequest.setTypeIdList(Collections.singletonList(typeID));
            
            ClientResponse<List<FunInfoModel>> lotteryResult = funClient.getLotteryInfoByIDList(lotteryRequest);
            
            if (lotteryResult != null && lotteryResult.getCode() == 0 && 
                    lotteryResult.getData() != null && !lotteryResult.getData().isEmpty()) {
                count = lotteryResult.getData().size();
                List<InterfaceDataModel> rets = lotteryResult.getData().stream().map(e->{
                    InterfaceDataModel interfaceDataModel = new InterfaceDataModel();
                    interfaceDataModel.setId(e.getLotteryID());
                    interfaceDataModel.setName(e.getLotteryName());
                    interfaceDataModel.setUrl(e.getUrl());
                    interfaceDataModel.setTypeName(e.getLotteryTypeName());
                    interfaceDataModel.setTicketTime(LocalDateTimeUtil.formatNormal(e.getLotteryStartTime()));
                    return interfaceDataModel;
                }).collect(Collectors.toList());
                return Tuple.of(count,rets);
            }
        } catch (Exception e) {
            logger.error("获取抽奖列表失败", e);
        }

        return Tuple.of(0L,new ArrayList<>());
    }

    // ==================== 内部DTO ====================

    /**
     * 投放导入模型
     * Excel模板表头为: ShopID, DeliveryName, DeliveryCount
     */
    @lombok.Data
    @lombok.NoArgsConstructor
    @lombok.AllArgsConstructor
    public static class DeliveryImportModel {
        @com.alibaba.excel.annotation.ExcelProperty(value = "ShopID", index = 0)
        private String ShopID;
        @com.alibaba.excel.annotation.ExcelProperty(value = "DeliveryName", index = 1)
        private String DeliveryName;
        @com.alibaba.excel.annotation.ExcelProperty(value = "DeliveryCount", index = 2)
        private String DeliveryCount;
    }

    /**
     * 生成分页HTML
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            jsFunc = "loadData";
        }
        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        return String.format(" %d 条记录， %d/%d ", totalCount, pageIndex, totalPages);
    }
}
