package com.jd.mallcoo.mp.host.mp.service;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.mp.common.Pager;
import com.jd.mallcoo.mp.common.client.coupon.CouponClient;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.GetCouponRuleListByIDsRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponResponse;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponRuleListData;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.CouponRuleOutModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.PutInCouponBatchModel;
import com.jd.mallcoo.mp.common.client.coupon.dto.response.PutInModel;
import com.jd.mallcoo.mp.common.client.fun.FunClient;
import com.jd.mallcoo.mp.common.client.fun.dto.request.GetLotteryInfoByIDListRequest;
import com.jd.mallcoo.mp.common.client.fun.dto.response.FunInfoModel;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxMiniAppModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.CardVoucherType;
import com.jd.mallcoo.mp.common.enums.ExportExcelStatus;
import com.jd.mallcoo.mp.common.enums.ExportExcelType;
import com.jd.mallcoo.mp.common.enums.pqrtcode.JumpType;
import com.jd.mallcoo.mp.common.enums.pqrtcode.PQRTPutInType;
import com.jd.mallcoo.mp.common.exception.BizException;
import com.jd.mallcoo.mp.common.utils.JsonUtil;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.DataChangeV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.ContinueGenerateV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.DeliveryPointExportV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.DownLoadListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GeneratePDFV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GeneratePQRCodeV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.GetInterfaceDataV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.PDFListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.PostSetTempV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.TicketListViewV2Request;
import com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2.TicketModifyPostV2Request;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.CardRuleDTOV2;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ContinueGenerateV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DataChangeV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DeliveryImportItem;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DeliveryPointExportV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.DownLoadViewV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ExcelImportV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GeneratePDFV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GeneratePQRCodeV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.GetInterfaceDataV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.ModifyTempContentV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.PDFListV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.PostSetTempV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.PutInCouponManageDTOV2;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.SetTempContentV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketListV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketModifyPostV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.TicketModifyV2Response;
import com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2.WxMiniAppModelV2;
import com.jd.mallcoo.mp.mp.contract.dto.InterfaceDataModelV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.DeliveryPointDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.GeneratePDFDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.GenerateQRCodeDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.PQRTCodeV2Mapper;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.SmallTicketQrCodeInfoDTOV2;
import com.jd.mallcoo.mp.mp.contract.response.pqrtcode.v2.TemplateContentDTOV2;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.DeliveryPointRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GeneratePDFRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.GenerateQRCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeInfoRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.SmallTicketQrCodeRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopRepo;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.pojo.entity.ExportExcel;
import com.jd.mallcoo.mp.pojo.entity.mall.JumpContent;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.DeliveryPoint;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCode;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.SmallTicketQrCodeInfo;
import com.jd.mallcoo.mp.pojo.entity.pqrtcode.TemplateContent;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GeneratePDF;
import com.jd.mallcoo.mp.pojo.entity.pqrttask.GenerateQRCode;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.util.StringUtils;
import org.springframework.web.server.ResponseStatusException;
import org.springframework.web.multipart.MultipartFile;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 小票二维码 V2 业务服务层
 * 对应三层架构：Controller → Service → Repository
 *
 * <p>功能说明
 * 承载从 V1 控制器提取的全部业务逻辑，对齐 C# 原始代码逻辑。
 * 入参/出参统一使用小驼峰命名，ID 查询由控制器直接传参，
 * 分页查询使用 POST + JSON 请求体。
 *
 * <p>对应 .NET: Mc.Mall.MP.WebSite.Areas.PQR.Controllers.PQRTCodeController
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Service
public class PQRTCodeService {

    private static final Logger logger = LoggerFactory.getLogger(PQRTCodeService.class);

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

    // ==================== 用户上下文辅助 ====================

    /**
     * 获取当前登录用户ID
     */
    private Long getCurrentUserId() {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        return user != null ? user.getId() : null;
    }

    /**
     * 获取当前登录用户名
     */
    private String getCurrentUserName() {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        return user != null ? user.getName() : null;
    }

    // ==================== 1. 小票列表页面 ====================

    /**
     * 小票二维码列表页面
     * 对应 C# List 方法
     *
     * @param mallId 商场ID
     * @return 列表页面数据
     */
    public TicketListV2Response list(Long mallId) {
        TicketListV2Response response = new TicketListV2Response();
        response.setMallId(mallId);
        return response;
    }

    // ==================== 2. 小票列表视图（分页 POST+JSON） ====================

    /**
     * 小票二维码列表视图
     * 对应 C# ListView 方法
     * 分页查询小票二维码列表，支持按场景名称和投放名称筛选，
     * 同时获取每个小票关联的投放点和下载状态信息
     *
     * @param request 分页请求（mallId, ticketName, pointName, pageIndex, pageSize）
     * @return 小票二维码列表数据
     */
    public Pager<SmallTicketQrCodeDTOV2> listView(TicketListViewV2Request request) {
        Long mid = request.getMallId();
        Integer pageIndex = request.getPageIndex();
        Integer pageSize = request.getPageSize();

        // 按投放名称筛选时，先查出关联的小票ID列表；无匹配则直接返回空页
        List<Long> pointIDList = new ArrayList<>();
        String pointName = request.getPointName();
        if (pointName != null && !pointName.isEmpty()) {
            pointIDList = deliveryPointRepository.getSTQCIDListByName(mid, pointName);
            if (pointIDList.isEmpty()) {
                return new Pager<>(pageIndex, pageSize, 0, new ArrayList<>());
            }
        }

        // 分页查询小票
        SmallTicketQrCode searchModel = new SmallTicketQrCode();
        searchModel.setMallID(mid);
        searchModel.setName(request.getTicketName());

        Pager<SmallTicketQrCode> pager = smallTicketQrCodeRepository.getPageList(searchModel, pointIDList, pageIndex, pageSize);
        List<SmallTicketQrCode> ticketList = pager.getData() != null ? pager.getData() : new ArrayList<>();
        List<SmallTicketQrCodeDTOV2> dtoList = PQRTCodeV2Mapper.INSTANCE.toDTOV2List(ticketList);

        // 填充投放点列表和下载状态
        if (dtoList != null && !dtoList.isEmpty()) {
            List<Long> ticketIdList = dtoList.stream().map(SmallTicketQrCodeDTOV2::getId).collect(Collectors.toList());
            Map<Long, List<DeliveryPointDTOV2>> pointMap = groupPointByTicketId(ticketIdList);

            for (SmallTicketQrCodeDTOV2 dto : dtoList) {
                dto.setPointList(pointMap.getOrDefault(dto.getId(), new ArrayList<>()));
                dto.setIsDownLoad(smallTicketQrCodeInfoRepository.getByTicketIDIsDown(dto.getId())[1]);
            }
        }

        return new Pager<>(pageIndex, pageSize, pager.getTotalCount(), dtoList);
    }

    /**
     * 查询指定小票ID列表关联的投放点，按小票ID分组返回
     *
     * @param ticketIdList 小票ID列表
     * @return Map&lt;小票ID, 投放点列表&gt;
     */
    private Map<Long, List<DeliveryPointDTOV2>> groupPointByTicketId(List<Long> ticketIdList) {
        List<DeliveryPoint> pointList = deliveryPointRepository.getByTicketIDList(ticketIdList);
        Map<Long, List<DeliveryPointDTOV2>> pointMap = new HashMap<>();
        if (pointList != null && !pointList.isEmpty()) {
            List<DeliveryPointDTOV2> pointDtoList = PQRTCodeV2Mapper.INSTANCE.toDeliveryPointDTOV2List(pointList);
            if (pointDtoList != null) {
                for (DeliveryPointDTOV2 point : pointDtoList) {
                    pointMap.computeIfAbsent(point.getSmallTicketQrCodeId(), k -> new ArrayList<>()).add(point);
                }
            }
        }
        return pointMap;
    }

    // ==================== 3. 导出投放点信息（POST+JSON） ====================

    /**
     * 导出投放点信息
     * 对应 C# DeliveryPointExport 方法
     * 异步导出指定小票的投放点信息到Excel，检查限定时间内是否重复下载
     *
     * @param request 导出请求（mallId, ticketId）
     * @return 导出任务提交结果
     */
    public DeliveryPointExportV2Response deliveryPointExport(DeliveryPointExportV2Request request) {
        DeliveryPointExportV2Response response = new DeliveryPointExportV2Response();
        Long mid = request.getMallId();
        Integer ticketID = request.getTicketId();

        try {
            Long userId = getCurrentUserId();
            if (userId == null || userId <= 0 || mid <= 0) {
                response.setSuccess(false);
                response.setMessage("查询条件错误");
                return response;
            }

            int minute = 5;

            // 构建查询条件，与C#一致：{MallID: mid, STQCID: ticketID}
            Map<String, Object> conditions = new LinkedHashMap<>();
            conditions.put("MallID", mid);
            conditions.put("STQCID", ticketID);
            String filterExp = JsonUtil.obj2String(conditions);

            boolean flag = exportExcelRepository.searchByTimeSlot(
                    userId, filterExp, minute, ExportExcelType.DELIVERY_POINT_LIST);

            if (flag) {
                response.setSuccess(true);
                response.setMessage(minute + "分钟内已下载过");
                return response;
            }

            ExportExcel entity = new ExportExcel();
            entity.setMallID(mid);
            entity.setUid(userId);
            entity.setExportType(ExportExcelType.DELIVERY_POINT_LIST.getCode());
            entity.setExportExcelStatus(ExportExcelStatus.QUEUE.getCode());
            entity.setFilterExp(filterExp);

            exportExcelRepository.insert(entity);

            response.setSuccess(true);
            response.setMessage("请等待一段时间后去下载页面下载");
            return response;
        } catch (Exception ex) {
            logger.error("导出投放点信息失败", ex);
            response.setSuccess(false);
            response.setMessage("导出失败: " + ex.getMessage());
            return response;
        }
    }

    // ==================== 4. 获取商场小程序列表（GET） ====================

    /**
     * 获取商场小程序列表
     * 对应 C# TicketEdit 方法
     * 获取商场的小程序列表，用于跳转小程序配置
     *
     * @param mallId 商场ID
     * @return 小程序列表
     */
    public List<WxMiniAppModelV2> getWeAppList(Long mallId) {
        try {
            GetWxMiniAppRequest wxRequest = new GetWxMiniAppRequest();
            wxRequest.setMallId(mallId);
            wxRequest.setIsPublish(true);
            ClientResponse<List<WxMiniAppModel>> wxResult = liteAppClient.acquireWxMiniAppList(wxRequest);
            List<WxMiniAppModel> weAppList = wxResult.getData();
            if (weAppList == null) {
                weAppList = new ArrayList<>();
            }
            // 始终追加"第三方小程序"选项，与 C# 原版一致
            WxMiniAppModel thirdWeApp = new WxMiniAppModel();
            thirdWeApp.setAppID("-100");
            thirdWeApp.setName("第三方小程序");
            weAppList.add(thirdWeApp);
            return toWxMiniAppModelV2List(weAppList);
        } catch (Exception e) {
            logger.warn("获取小程序列表失败, mallid: {}", mallId, e);
            return Collections.emptyList();
        }
    }

    // ==================== 5. 获取接口数据（分页 POST+JSON） ====================

    /**
     * 获取接口数据
     * 对应 C# GetInterfaceData 方法
     * 根据类型获取关联的接口数据（如抽奖活动列表）
     *
     * @param request 分页请求（mallId, id, type, keyword, pageIndex, pageSize）
     * @return 接口数据列表
     */
    public GetInterfaceDataV2Response getInterfaceData(GetInterfaceDataV2Request request) {
        GetInterfaceDataV2Response response = new GetInterfaceDataV2Response();
        Long mid = request.getMallId();
        Integer id = request.getId();
        Integer type = request.getType();
        Integer pageIndex = request.getPageIndex();
        Integer pageSize = request.getPageSize();

        response.setPageIndex(pageIndex);
        response.setPageSize(pageSize);

        try {
            List<InterfaceDataModelV2> list = new ArrayList<>();
            long count = 0;

            switch (type) {
                case 1:
                    Tuple<Long, List<InterfaceDataModelV2>> result = getLotteryList(mid, id, type);
                    list = result.getSecond();
                    count = result.getFirst();
                    break;
                case 4:
                case 5:
                    break;
            }

            response.setTotalCount(count);
            response.setList(list);
            return response;
        } catch (Exception ex) {
            logger.error("获取接口数据失败", ex);
            throw new RuntimeException("获取接口数据失败: " + ex.getMessage(), ex);
        }
    }

    // ==================== 6. 保存小票数据（POST+JSON） ====================

    /**
     * 保存小票数据V2（新增）
     * 对应 C# DataChange 方法
     * 保存小票二维码及投放点数据，如果跳转类型是优惠券，则自动投放券库存
     *
     * @param request 小票及投放点数据（小驼峰JSON）
     * @return 保存结果
     */
    public DataChangeV2Response dataChange(DataChangeV2Request request) {
        DataChangeV2Response response = new DataChangeV2Response();

        DataChangeV2Request.Ticket ticket = request.getTicket();
        if (ticket == null) {
            response.setSuccess(false);
            response.setMessage("小票数据不能为空");
            return response;
        }
        List<DataChangeV2Request.DeliveryPoint> deliveryPoints = request.getDeliveryPoints();
        if (deliveryPoints == null || deliveryPoints.isEmpty()) {
            response.setSuccess(false);
            response.setMessage("投放点数据不能为空");
            return response;
        }

        try {
            // 构建小票实体
            SmallTicketQrCode entity = new SmallTicketQrCode();
            entity.setMallID(ticket.getMallID());
            entity.setName(ticket.getName());
            entity.setDpType(ticket.getDpType());
            entity.setEndTime(ticket.getEndTime());
            entity.setMessageType(ticket.getMessageType());
            entity.setJumpApplet(ticket.getJumpApplet());
            entity.setThirdAppID(ticket.getThirdAppID());
            entity.setReplyTitle(ticket.getReplyTitle());
            entity.setReplyDesc(ticket.getReplyDesc());
            entity.setReplyImg(ticket.getReplyImg());
            entity.setJumpType(ticket.getJumpType());
            entity.setThirdPartyID(ticket.getThirdPartyID());
            entity.setThirdPartyName(ticket.getThirdPartyName());
            entity.setThirdPartyTypeID(ticket.getThirdPartyTypeID());
            entity.setThirdPartyUrl(ticket.getThirdPartyUrl());
            entity.setCardType(ticket.getCardType());
            entity.setJumpLink(ticket.getJumpLink());
            entity.setPoints(ticket.getPoints());

            // 跳转内容[对应跳转类型：优惠、活动]
            if (ticket.getJumpContent() != null) {
                JumpContent jumpContent = new JumpContent();
                jumpContent.setType(ticket.getJumpContent().getType());
                jumpContent.setOneID(ticket.getJumpContent().getOneID());
                jumpContent.setTowID(ticket.getJumpContent().getTowID());
                entity.setJumpContent(jumpContent);
            }

            entity.setSmallTicketTemplateID(ticket.getSmallTicketTemplateID());
            entity.setPaperTemplateID(ticket.getPaperTemplateID());
            entity.setEpCount(ticket.getEpCount());

            // 第三方小程序的链接保留在 JumpLink，普通跳转配置不能随旧表单值一起保存。
            if ("-100".equals(entity.getJumpApplet())) {
                entity.setJumpType(JumpType.None.getCode());
                entity.setThirdPartyID("");
                entity.setThirdPartyName("");
                entity.setThirdPartyTypeID(0);
                entity.setThirdPartyUrl("");
                entity.setCardType(0);
                entity.setPoints(0);
                entity.setJumpContent(null);
                entity.setEpCount(0);
            } else {
                entity.setThirdAppID("");
            }

            // 构建投放点实体列表
            List<DeliveryPoint> deliveryList = new ArrayList<>();
            for (DataChangeV2Request.DeliveryPoint dp : deliveryPoints) {
                DeliveryPoint point = new DeliveryPoint();
                point.setThirdPartyID(dp.getThirdPartyID());
                point.setThirdPartyName(dp.getThirdPartyName());
                point.setStoreCount(dp.getStoreCount());
                deliveryList.add(point);
            }

            // 验证投放点
            if (entity.getDpType() == PQRTPutInType.Shop.getCode()) {
                List<String> shopIDList = deliveryList.stream()
                        .map(DeliveryPoint::getThirdPartyID)
                        .collect(Collectors.toList());

                Set<String> shopIDSet = new HashSet<>(shopIDList);
                if (shopIDList.size() != shopIDSet.size()) {
                    response.setSuccess(false);
                    response.setMessage("存在相同ID的项");
                    return response;
                }

                List<Long> idList = shopIDList.stream()
                        .map(Long::parseLong)
                        .collect(Collectors.toList());

                List<Long> validShopIds = shopRepo.getByIDList(idList, entity.getMallID());
                if (validShopIds.size() != shopIDList.size()) {
                    response.setSuccess(false);
                    response.setMessage("存在没有的ID或已失效的ID(在当前商场下)");
                    return response;
                }
            } else {
                List<String> nameList = deliveryList.stream()
                        .map(DeliveryPoint::getThirdPartyName)
                        .collect(Collectors.toList());

                Set<String> nameSet = new HashSet<>(nameList);
                if (nameList.size() != nameSet.size()) {
                    response.setSuccess(false);
                    response.setMessage("投放点存在相同投放名称的项");
                    return response;
                }
            }

            // 计算总库存
            int storeCount = deliveryList.stream()
                    .mapToInt(DeliveryPoint::getStoreCount)
                    .sum();
            entity.setStoreCount(storeCount);

            // 保存小票
            smallTicketQrCodeRepository.insert(entity);

            // 如果是券类型，投放券库存
            if (entity.getJumpType() == JumpType.GetCouponPage.getCode()) {
                logger.info("投放券库存, ticketID: {}, storeCount: {}", entity.getId(), storeCount);

                PutInCouponBatchRequest putInRequest = new PutInCouponBatchRequest();
                putInRequest.setMallID(entity.getMallID());
                putInRequest.setUserID(getCurrentUserId());
                putInRequest.setUserName(getCurrentUserName());

                List<PutInCouponBatchRequest.PutInCouponItem> putInList = new ArrayList<>();
                PutInCouponBatchRequest.PutInCouponItem putInCoupon = new PutInCouponBatchRequest.PutInCouponItem();
                putInCoupon.setId(0L);
                putInCoupon.setCardVoucherRuleID(Long.parseLong(entity.getThirdPartyID()));
                putInCoupon.setType(entity.getCardType());
                putInCoupon.setPutInChannelID(8L);
                putInCoupon.setStoreCount(storeCount);
                int epCount = entity.getEpCount() != null ? entity.getEpCount() : 0;
                putInCoupon.setEpMaxGet(epCount);
                putInCoupon.setIsEPMaxGetInfinite(!(epCount > 0));
                putInCoupon.setEdMaxGet(0);
                putInCoupon.setIsEDMaxGetInfinite(true);
                putInCoupon.setThirdPartyID(entity.getId().toString());
                putInCoupon.setThirdPartyName(entity.getName());
                putInList.add(putInCoupon);

                putInRequest.setAddPutInCoupon(putInList);

                CouponResponse<PutInCouponBatchModel> putInResult = couponClient.putInCouponBatch(putInRequest);

                if (putInResult == null || putInResult.getCode() == null || putInResult.getCode() != 1 ||
                        (putInResult.getData() != null && putInResult.getData().getFailKey() != null
                                && !putInResult.getData().getFailKey().isEmpty())) {
                    logger.error("投放券库存失败: {}", putInResult != null ? putInResult.getMessage() : "null");
                    smallTicketQrCodeRepository.deleteOne(entity.getId());
                    response.setSuccess(false);
                    response.setMessage("投放券库存失败: " + (putInResult != null ? putInResult.getMessage() : "null"));
                    return response;
                }

                // 投放成功后回写投放ID
                if (putInResult.getData() != null && putInResult.getData().getItemResult() != null) {
                    for (PutInCouponBatchModel.PutInEntity item : putInResult.getData().getItemResult().values()) {
                        if (item.getPutInID() != null) {
                            smallTicketQrCodeRepository.modifyPutID(entity.getId(), item.getPutInID());
                            logger.info("回写投放ID成功, ticketID: {}, putInID: {}", entity.getId(), item.getPutInID());
                        }
                    }
                }
            }

            // 保存投放点
            for (DeliveryPoint point : deliveryList) {
                point.setSmallTicketQrCodeID(entity.getId());
            }
            deliveryPointRepository.insertBatch(deliveryList);

            response.setSuccess(true);
            return response;
        } catch (Exception ex) {
            logger.error("保存小票数据失败", ex);
            response.setSuccess(false);
            response.setMessage("保存失败: " + ex.getMessage());
            return response;
        }
    }

    // ==================== 7. 导入投放点数据（POST multipart） ====================

    /**
     * 导入投放点数据
     * 对应 C# ExcelImport 方法
     * 通过Excel文件批量导入投放点数据
     *
     * @param mallId 商场ID
     * @param dpType 投放类型（1-商家，其他-自定义）
     * @param file   Excel文件
     * @return 导入结果
     */
    public ExcelImportV2Response excelImport(Long mallId, Integer dpType, MultipartFile file) {
        ExcelImportV2Response response = new ExcelImportV2Response();

        try {
            Long userId = getCurrentUserId();
            if (userId == null) {
                response.setSuccess(false);
                response.setMessage("您尚未登录，请先登录后再进行操作");
                return response;
            }

            if (file == null || file.isEmpty()) {
                response.setSuccess(false);
                response.setMessage("未找到上传文件");
                return response;
            }

            logger.info("开始导入投放点, mallID: {}, dpType: {}, fileName: {}",
                    mallId, dpType, file.getOriginalFilename());

            List<DeliveryImportModel> uploadList = com.alibaba.excel.EasyExcel.read(file.getInputStream())
                    .head(DeliveryImportModel.class)
                    .sheet()
                    .doReadSync();

            if (uploadList == null || uploadList.isEmpty()) {
                response.setSuccess(false);
                response.setMessage("文件中没有有效的投放点数据");
                return response;
            }

            // 校验数据有效性
            for (DeliveryImportModel item : uploadList) {
                if (item.getDeliveryName() == null || item.getDeliveryName().isEmpty()) {
                    response.setSuccess(false);
                    response.setMessage("投放名称不能为空");
                    return response;
                }
                if (item.getDeliveryName().contains("/") || item.getDeliveryName().contains("\\")) {
                    response.setSuccess(false);
                    response.setMessage("投放名称不能包含斜杠与反斜杠");
                    return response;
                }
                if (item.getDeliveryCount() == null || item.getDeliveryCount().isEmpty()) {
                    response.setSuccess(false);
                    response.setMessage("投放数量不能为空");
                    return response;
                }
                try {
                    Integer.parseInt(item.getDeliveryCount());
                } catch (NumberFormatException e) {
                    response.setSuccess(false);
                    response.setMessage("投放数量存在非数字");
                    return response;
                }
            }

            // 查重复数据
            if (dpType == 1) {
                // 商家类型，检查ID重复
                List<String> shopIdList = uploadList.stream()
                        .map(DeliveryImportModel::getShopID)
                        .filter(id -> id != null && !id.isEmpty())
                        .collect(Collectors.toList());

                if (shopIdList.isEmpty()) {
                    response.setSuccess(false);
                    response.setMessage("商户ID不能为空");
                    return response;
                }

                Set<String> uniqueIds = new HashSet<>(shopIdList);
                if (uniqueIds.size() < shopIdList.size()) {
                    response.setSuccess(false);
                    response.setMessage("商户ID重复");
                    return response;
                }

                // 验证商家ID有效
                List<Long> idList = new ArrayList<>();
                try {
                    for (String sid : shopIdList) {
                        idList.add(Long.parseLong(sid));
                    }
                } catch (NumberFormatException e) {
                    response.setSuccess(false);
                    response.setMessage("存在无效商户ID的项");
                    return response;
                }

                List<Shop> validShops = shopRepo.getListByIds(idList);
                Map<Long, Shop> validShopMap = validShops.stream()
                        .collect(Collectors.toMap(Shop::getId, e -> e, (a, b) -> a));

                List<String> errors = new ArrayList<>();
                for (Long shopId : idList) {
                    Shop shop = validShopMap.get(shopId);
                    if (shop == null) {
                        errors.add("商户ID " + shopId + " 不存在");
                    } else if (!shop.getMallID().equals(mallId)) {
                        errors.add("商户ID " + shopId + " 不属于当前商场");
                    } else if (shop.getStatus() == null || shop.getStatus() != 1) {
                        errors.add("商户ID " + shopId + " 状态非正常");
                    }
                }
                if (!errors.isEmpty()) {
                    response.setSuccess(false);
                    response.setMessage("存在非正常商户ID数据");
                    response.setErrors(errors);
                    return response;
                }
            } else {
                // 自定义类型，检查名称重复
                List<String> nameList = uploadList.stream()
                        .map(DeliveryImportModel::getDeliveryName)
                        .filter(name -> name != null && !name.isEmpty())
                        .collect(Collectors.toList());

                Set<String> uniqueNames = new HashSet<>(nameList);
                if (uniqueNames.size() < nameList.size()) {
                    response.setSuccess(false);
                    response.setMessage("投放名称重复");
                    return response;
                }
            }

            // 构建返回数据
            List<DeliveryImportItem> codeList = new ArrayList<>();
            for (DeliveryImportModel item : uploadList) {
                DeliveryImportItem importItem = new DeliveryImportItem();
                importItem.setShopId(item.getShopID());
                importItem.setDeliveryName(item.getDeliveryName());
                importItem.setDeliveryCount(item.getDeliveryCount());
                codeList.add(importItem);
            }

            response.setSuccess(true);
            response.setData(codeList);
            return response;
        } catch (Exception ex) {
            logger.error("导入投放点失败", ex);
            response.setSuccess(false);
            response.setMessage("导入失败: " + ex.getMessage());
            return response;
        }
    }

    // ==================== 8. 小票修改页面（GET） ====================

    /**
     * 小票修改页面
     * 对应 C# TicketModify 方法
     * 获取小票修改页面数据，包括小票信息、投放点列表、关联的券信息等
     *
     * @param id 小票ID
     * @return 修改页面数据
     */
    public TicketModifyV2Response ticketModify(Long id) {
        TicketModifyV2Response response = new TicketModifyV2Response();

        try {
            SmallTicketQrCode ticketModel = smallTicketQrCodeRepository.get(id);
            SmallTicketQrCodeDTOV2 smallTicketModel = PQRTCodeV2Mapper.INSTANCE.toDTOV2(ticketModel);

            List<DeliveryPoint> deliveryPointList = deliveryPointRepository.getListByStqcId(id);
            smallTicketModel.setPointList(PQRTCodeV2Mapper.INSTANCE.toDeliveryPointDTOV2List(deliveryPointList));
            response.setSmallTicketModel(smallTicketModel);

            if (ticketModel != null && ticketModel.getJumpType() != null
                    && ticketModel.getJumpType() == JumpType.GetCouponPage.getCode()) {
                // 获取领券数据（对齐 C# TicketModify 领券分支）
                logger.info("获取券投放信息, ticketID: {}", id);

                // 第一步：获取券投放信息 → putList
                GetPutListByIDsRequest putRequest = new GetPutListByIDsRequest();
                putRequest.setMallID(ticketModel.getMallID());
                putRequest.setPutInIDs(Collections.singletonList(ticketModel.getPutInCouponManageID()));

                CouponResponse<List<PutInModel>> putResult = couponClient.getPutListByIDs(putRequest);
                if (putResult != null && putResult.getCode() != null && putResult.getCode() == 1 &&
                        putResult.getData() != null && !putResult.getData().isEmpty()) {

                    List<PutInCouponManageDTOV2> putList = new ArrayList<>();
                    for (PutInModel p : putResult.getData()) {
                        PutInCouponManageDTOV2 dto = new PutInCouponManageDTOV2()
                                .setStoreCount(p.getStoreCount())
                                .setStoreOverGount(p.getStoreOverGount())
                                .setEpMaxGet(p.getEpMaxGet())
                                .setCardVoucherRuleId(p.getCardVoucherRuleID());
                        putList.add(dto);
                    }
                    response.setPutList(putList);

                    // 第二步：获取卡券规则模板 → cardRule（只投放一次，取第一条）
                    PutInCouponManageDTOV2 putEn = putList.get(0);
                    GetCouponRuleListByIDsRequest ruleRequest = new GetCouponRuleListByIDsRequest();
                    GetCouponRuleListByIDsRequest.GetCouponRuleInItem ruleIn = new GetCouponRuleListByIDsRequest.GetCouponRuleInItem()
                            .setCvrid(putEn.getCardVoucherRuleId())
                            .setPutInID(ticketModel.getPutInCouponManageID());
                    ruleRequest.setCouponRuleInList(Collections.singletonList(ruleIn));

                    CouponResponse<CouponRuleListData> ruleResult = couponClient.getCouponRuleListByIDs(ruleRequest);
                    if (ruleResult != null && ruleResult.getCode() != null && ruleResult.getCode() == 1 &&
                            ruleResult.getData() != null && ruleResult.getData().getCouponRuleOutList() != null &&
                            !ruleResult.getData().getCouponRuleOutList().isEmpty()) {
                        CouponRuleOutModel ruleOut = ruleResult.getData().getCouponRuleOutList().get(0);
                        CardRuleDTOV2 cardRule = new CardRuleDTOV2()
                                .setTypeDesc(CardVoucherType.getDescByCode(ruleOut.getType()))
                                .setRuleNo(ruleOut.getRuleNo())
                                .setName(ruleOut.getName())
                                .setVerification(ruleOut.getVerification());
                        response.setCardRule(cardRule);
                    }
                }
            }

            if (ticketModel != null && ticketModel.getJumpType() != null
                    && ticketModel.getJumpType() == JumpType.Lottery.getCode()) {
                // 获取抽奖信息
                Tuple<Long, List<InterfaceDataModelV2>> result = getLotteryList(ticketModel.getMallID(),
                        Integer.parseInt(ticketModel.getThirdPartyID()),
                        ticketModel.getThirdPartyTypeID());
                List<InterfaceDataModelV2> lotteryList = result.getSecond();

                if (!lotteryList.isEmpty()) {
                    Long thirdPartyID = Long.parseLong(ticketModel.getThirdPartyID());
                    InterfaceDataModelV2 lotteryM = lotteryList.stream()
                            .filter(l -> l.getId().equals(thirdPartyID))
                            .findFirst()
                            .orElse(null);
                    response.setLotteryM(lotteryM);
                }
            }

            // 获取小程序列表（复用 getWeAppList，保证与新增页一致）
            try {
                response.setWeAppData(getWeAppList(ticketModel.getMallID()));
            } catch (Exception e) {
                logger.warn("获取小程序列表失败", e);
            }

            return response;
        } catch (Exception ex) {
            logger.error("获取小票修改页面失败, id: {}", id, ex);
            throw new RuntimeException("获取小票修改页面失败: " + ex.getMessage(), ex);
        }
    }

    // ==================== 9. 修改小票数据（POST+JSON） ====================

    /**
     * 修改小票数据
     * 对应 C# TicketModifyPost 方法
     * 保存小票修改数据
     *
     * @param request 修改请求（包含小票数据）
     * @return 修改结果
     */
    public TicketModifyPostV2Response ticketModifyPost(TicketModifyPostV2Request request) {
        TicketModifyPostV2Response response = new TicketModifyPostV2Response();

        try {
            SmallTicketQrCodeDTOV2 dto = request.getTicket();
            SmallTicketQrCode entity = toEntity(dto);
            Long userId = getCurrentUserId();
            String userName = getCurrentUserName();

            boolean success = smallTicketQrCodeRepository.modify(entity, userId, userName);
            response.setSuccess(success);
            return response;
        } catch (Exception ex) {
            logger.error("修改小票数据失败", ex);
            response.setSuccess(false);
            return response;
        }
    }

    // ==================== 10. 设置模板页面（GET） ====================

    /**
     * 设置模板页面
     * 对应 C# SetTempContent 方法
     * 显示小票模板设置页面
     *
     * @param id    小票ID
     * @param mallId 商场ID
     * @return 模板设置页面数据
     */
    public SetTempContentV2Response setTempContent(Long id, Long mallId) {
        SetTempContentV2Response response = new SetTempContentV2Response();
        response.setSmallTicketQrCodeId(id);
        response.setMallId(mallId);
        return response;
    }

    // ==================== 11. 重设模板页面（GET） ====================

    /**
     * 重设模板页面
     * 对应 C# ModifyTempContent 方法
     * 显示重新设置小票模板页面，加载已有模板内容
     *
     * @param id 小票ID
     * @return 模板设置页面数据
     */
    public ModifyTempContentV2Response modifyTempContent(Long id) {
        ModifyTempContentV2Response response = new ModifyTempContentV2Response();

        try {
            SmallTicketQrCode ticketEntity = smallTicketQrCodeRepository.getByID(id);
            response.setTicketEntity(PQRTCodeV2Mapper.INSTANCE.toDTOV2(ticketEntity));
            return response;
        } catch (Exception ex) {
            logger.error("获取重设模板页面失败", ex);
            throw new RuntimeException("获取模板页面失败: " + ex.getMessage(), ex);
        }
    }

    // ==================== 12. 保存模板设置（POST+JSON） ====================

    /**
     * 保存模板设置
     * 对应 C# PostSetTemp 方法
     * 保存小票模板内容设置
     *
     * @param request 保存请求（id, templateContent）
     * @return 保存结果
     */
    public PostSetTempV2Response postSetTemp(PostSetTempV2Request request) {
        PostSetTempV2Response response = new PostSetTempV2Response();

        try {
            TemplateContentDTOV2 dto = request.getTemplateContent();
            TemplateContent templateContent = PQRTCodeV2Mapper.INSTANCE.toTemplateContent(dto);
            if (dto.getDescList() != null) {
                dto.setDescList(dto.getDescList().replace("\n", ""));
            }

            boolean success = smallTicketQrCodeRepository.modifyTempContent(request.getId(), templateContent);
            response.setSuccess(success);
            return response;
        } catch (Exception ex) {
            logger.error("保存模板设置失败", ex);
            response.setSuccess(false);
            return response;
        }
    }

    // ==================== 13. 下载二维码页面（GET） ====================

    /**
     * 下载二维码页面
     * 对应 C# DownLoadView 方法
     * 显示下载二维码页面，检查模板是否已设置
     *
     * @param ticketId 小票ID
     * @return 下载页面数据
     */
    public DownLoadViewV2Response downLoadView(Long ticketId) {
        DownLoadViewV2Response response = new DownLoadViewV2Response();

        try {
            SmallTicketQrCode entity = smallTicketQrCodeRepository.getByID(ticketId);
            response.setTicketEntity(PQRTCodeV2Mapper.INSTANCE.toDTOV2(entity));

            if (entity.getTemplateContent() == null
                    || entity.getTemplateContent().getPageSelected() == null
                    || entity.getTemplateContent().getTempSelected() == null) {
                response.setNeedTemplate(true);
                response.setMessage("请选择模板");
                return response;
            }

            // 查询是否可以下载数据
            List<SmallTicketQrCodeInfo> ticketInfoList = smallTicketQrCodeInfoRepository.getByTicketID_IsDL(ticketId);
            response.setTicketInfoList(PQRTCodeV2Mapper.INSTANCE.toSmallTicketQrCodeInfoDTOV2List(ticketInfoList));
            response.setCanDownloadAll(smallTicketQrCodeInfoRepository.countAvailable(ticketId, null, false) > 0);
            response.setCanDownloadUndownloaded(
                    smallTicketQrCodeInfoRepository.countAvailable(ticketId, null, true) > 0);

            return response;
        } catch (Exception ex) {
            logger.error("获取下载二维码页面失败", ex);
            throw new RuntimeException("获取下载页面失败: " + ex.getMessage(), ex);
        }
    }

    // ==================== 14. 下载列表视图（分页 POST+JSON） ====================

    /**
     * 下载列表视图
     * 对应 C# DownLoadListView 方法
     * 分页查询小票的投放点列表，每个投放点携带已生成/已下载数量
     *
     * @param request 分页请求（ticketId, pageIndex, pageSize）
     * @return 投放点分页列表
     */
    public Pager<DeliveryPointDTOV2> downLoadListView(DownLoadListViewV2Request request) {
        Long ticketID = request.getTicketId();
        Integer pageIndex = request.getPageIndex();
        Integer pageSize = request.getPageSize();

        Pager<DeliveryPoint> pager = deliveryPointRepository.getPageList(ticketID, pageIndex, pageSize);
        List<DeliveryPoint> paperList = pager.getData() != null ? pager.getData() : new ArrayList<>();
        List<DeliveryPointDTOV2> dtoList = PQRTCodeV2Mapper.INSTANCE.toDeliveryPointDTOV2List(paperList);

        // 与 C# 下载列表一致：任务按 ID 倒序查询，每个投放点取第一条
        if (dtoList != null && !dtoList.isEmpty()) {
            Map<Long, GenerateQRCodeDTOV2> taskByPointId = new HashMap<>();
            List<GenerateQRCode> tasks = generateQRCodeRepository.getByTicketID(ticketID);
            if (tasks != null) {
                for (GenerateQRCode task : tasks) {
                    if (task.getDeliveryPointID() != null) {
                        taskByPointId.computeIfAbsent(task.getDeliveryPointID(),
                                id -> PQRTCodeV2Mapper.INSTANCE.toGenerateQRCodeDTOV2(task));
                    }
                }
            }

            for (DeliveryPointDTOV2 dto : dtoList) {
                long[] result = smallTicketQrCodeInfoRepository.getByDPIDAIsGeneTrue(dto.getId());
                dto.setGenerateCount(result[0]);
                dto.setDownloadCount(result[1]);
                dto.setGenerateTask(taskByPointId.get(dto.getId()));
            }
        }

        return new Pager<>(pageIndex, pageSize, pager.getTotalCount(), dtoList);
    }

    // ==================== 15. 生成二维码（POST+JSON） ====================

    /**
     * 生成二维码
     * 对应 C# GeneratePQRCode 方法
     * 为指定投放点生成二维码任务
     *
     * @param request 生成请求（ticketId, pointId, putId, endTime）
     * @return 生成任务提交结果
     */
    public GeneratePQRCodeV2Response generatePQRCode(GeneratePQRCodeV2Request request) {
        GeneratePQRCodeV2Response response = new GeneratePQRCodeV2Response();
        Long ticketID = request.getTicketId();
        Long pointID = request.getPointId();
        Long putID = request.getPutId();
        LocalDateTime endTime = request.getEndTime();

        try {
            boolean isExists = generateQRCodeRepository.searchByTimeSlot(ticketID, pointID);

            if (isExists) {
                response.setSuccess(false);
                response.setMessage("已经在生成过程中,请耐心等待...");
                return response;
            }

            GenerateQRCode entity = new GenerateQRCode();
            entity.setSmallTicketQrCodeID(ticketID);
            entity.setDeliveryPointID(pointID);
            entity.setEndTime(endTime);
            entity.setPutInCouponManageID(putID);
            entity.setErrCount(0);
            entity.setIsBackGroudOpe(false);
            entity.setStatus(ExportExcelStatus.QUEUE.getCode());
            entity.setIsComplate(false);

            generateQRCodeRepository.insert(entity);

            response.setSuccess(true);
            response.setMessage("已启动生成,请耐心等待...");
            return response;
        } catch (Exception ex) {
            logger.error("生成二维码失败", ex);
            response.setSuccess(false);
            response.setMessage("生成失败: " + ex.getMessage());
            return response;
        }
    }

    // ==================== 16. 继续生成二维码（POST+JSON） ====================

    /**
     * 继续生成二维码
     * 对应 C# ContinueGenerate 方法
     * 继续执行已中断的二维码生成任务
     *
     * @param request 继续生成请求（ticketId, pointId）
     * @return 继续生成结果
     */
    public ContinueGenerateV2Response continueGenerate(ContinueGenerateV2Request request) {
        ContinueGenerateV2Response response = new ContinueGenerateV2Response();
        Long ticketID = request.getTicketId();
        Long pointID = request.getPointId();

        try {
            boolean isExists = generateQRCodeRepository.searchByTimeSlot(ticketID, pointID);

            if (isExists) {
                boolean isComplete = generateQRCodeRepository.continueGenerate(ticketID, pointID);
                response.setSuccess(isComplete);
                response.setMessage("已经重启生成,请耐心等待...");
            } else {
                response.setSuccess(false);
                response.setMessage("请先生成二维码...");
            }

            return response;
        } catch (Exception ex) {
            logger.error("继续生成二维码失败", ex);
            response.setSuccess(false);
            response.setMessage("继续生成失败: " + ex.getMessage());
            return response;
        }
    }

    // ==================== 17. 生成PDF任务（POST+JSON） ====================

    /**
     * 生成PDF任务
     * 对应 C# GeneratePDF 方法
     * 创建生成PDF文件的任务
     *
     * @param request 生成PDF请求（mallId, ticketId, dpointId, dltype, pageStartIndex, pageEndIndex）
     * @return 任务创建结果
     */
    public GeneratePDFV2Response generatePDF(GeneratePDFV2Request request) {
        GeneratePDFV2Response response = new GeneratePDFV2Response();
        Long mid = request.getMallId();
        Long ticketID = request.getTicketId();
        Long dpointID = request.getDpointId();
        Integer dltype = request.getDltype();
        Integer pageStartIndex = request.getPageStartIndex();
        Integer pageEndIndex = request.getPageEndIndex();

        try {
            if (ticketID == null) {
                response.setSuccess(false);
                response.setMessage("小票二维码ID不能为空");
                return response;
            }

            boolean onlyUndownloaded = dltype != null && dltype == 2;
            long availableCount = smallTicketQrCodeInfoRepository.countAvailable(
                    ticketID, dpointID, onlyUndownloaded);
            if (availableCount <= 0) {
                response.setSuccess(false);
                response.setMessage(onlyUndownloaded
                        ? "当前没有未下载的二维码"
                        : "当前没有已生成的二维码可供下载");
                return response;
            }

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
            response.setMessage("已提交PDF生成任务");
            return response;
        } catch (Exception ex) {
            logger.error("生成PDF任务失败", ex);
            response.setSuccess(false);
            response.setMessage("生成PDF任务失败：" + ex.getMessage());
            return response;
        }
    }

    // ==================== 18. PDF下载列表页面（GET） ====================

    /**
     * PDF文件下载列表页面
     * 对应 C# PDFList 方法
     * 显示PDF文件下载列表页面
     *
     * @param mallId 商场ID
     * @return 列表页面数据
     */
    public PDFListV2Response pdfList(Long mallId) {
        PDFListV2Response response = new PDFListV2Response();
        response.setTitle("PDF下载");
        response.setMallId(mallId);
        return response;
    }

    // ==================== 19. PDF下载列表视图（分页 POST+JSON） ====================

    /**
     * PDF文件下载列表视图
     * 对应 C# PDFListView 方法
     * 分页查询PDF生成任务列表
     *
     * @param request 分页请求（mallId, startTime, endTime, status, isSuccess, pageIndex, pageSize）
     * @return PDF任务列表
     */
    public Pager<GeneratePDFDTOV2> pdfListView(PDFListViewV2Request request) {
        logger.info("PDF列表视图请求, mallId: {}, pageIndex: {}, pageSize: {}, status: {}, startTime: {}, endTime: {}, isSuccess: {}",
                request.getMallId(), request.getPageIndex(), request.getPageSize(), request.getStatus(),
                request.getStartTime(), request.getEndTime(), request.getIsSuccess());

        try {
            ExportExcelStatus status = request.getStatus() != null
                    ? ExportExcelStatus.values()[request.getStatus()] : null;

            Pager<GeneratePDF> pager = generatePDFRepository.getPageList(
                    request.getMallId(), getCurrentUserId(), status,
                    request.getStartTime(), request.getEndTime(), request.getIsSuccess(),
                    request.getPageIndex(), request.getPageSize());
            List<GeneratePDF> list = pager.getData() != null ? pager.getData() : new ArrayList<>();
            List<GeneratePDFDTOV2> dtoList = PQRTCodeV2Mapper.INSTANCE.toGeneratePDFDTOV2List(list);
            String currentUserName = getCurrentUserName();
            if (dtoList != null) {
                for (GeneratePDFDTOV2 dto : dtoList) {
                    dto.setCurrentUserName(currentUserName);
                }
            }

            return new Pager<>(pager.getPageIndex(), pager.getPageSize(), pager.getTotalCount(), dtoList);
        } catch (Exception ex) {
            logger.error("获取PDF列表失败", ex);
            throw new RuntimeException("获取PDF列表失败: " + ex.getMessage(), ex);
        }
    }

    /**
     * 获取导出状态列表，使用 V2 小驼峰字段。
     */
    public List<Map<String, Object>> getExportExcelStatusList() {
        return Arrays.stream(ExportExcelStatus.values())
                .filter(status -> status != ExportExcelStatus.NONE)
                .map(status -> {
                    Map<String, Object> item = new LinkedHashMap<>();
                    item.put("code", status.getCode());
                    item.put("name", status.getDesc());
                    return item;
                })
                .collect(Collectors.toList());
    }

    /**
     * 根据PDF任务ID获取当前用户可下载的文件地址。
     */
    public String getPDFDownloadUrl(Long id) {
        return getPDFDownloadUrl(id, getCurrentUserId());
    }

    String getPDFDownloadUrl(Long id, Long userId) {
        if (userId == null) {
            throw new BizException(0, "请先登录");
        }
        GeneratePDF pdf = id != null && id > 0 ? generatePDFRepository.findById(id) : null;
        if (pdf == null || !userId.equals(pdf.getUid())) {
            throw new BizException(0, "PDF任务不存在");
        }
        if (!Integer.valueOf(ExportExcelStatus.EXPORT_SUCCESS.getCode()).equals(pdf.getStatus())
                || !Boolean.TRUE.equals(pdf.getIsDownLoad())
                || !StringUtils.hasText(pdf.getDownLoadUrl())
                || StringUtils.hasText(pdf.getDownLoadDesc())) {
            throw new BizException(0, "PDF文件尚未生成成功");
        }
        return pdf.getDownLoadUrl();
    }

    // ==================== 20. 获取投放点类型枚举列表（GET） ====================

    /**
     * 获取投放点类型枚举列表
     * 对应 C# PQRTPutInTypeList 方法
     *
     * @return 投放点类型列表
     */
    public List<Map<String, Object>> getPQRTPutInTypeList() {
        return Arrays.stream(PQRTPutInType.values())
                .filter(type -> type.getCode() != 0)
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("code", type.getCode());
                    map.put("name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
    }

    // ==================== 21. 获取跳转类型枚举列表（GET） ====================

    /**
     * 获取跳转类型枚举列表
     * 对应 C# JumpTypeList 方法
     *
     * @return 跳转类型列表
     */
    public List<Map<String, Object>> getJumpTypeList() {
        return Arrays.stream(JumpType.values())
                .filter(type -> type.getCode() != 0)
                .map(type -> {
                    Map<String, Object> map = new LinkedHashMap<>();
                    map.put("code", type.getCode());
                    map.put("name", type.getDesc());
                    return map;
                })
                .collect(Collectors.toList());
    }

    // ==================== 私有辅助方法 ====================

    /**
     * 获取抽奖列表
     * 对应 C# getLotteryList 方法
     *
     * @param mallId 商场ID
     * @param id     关联ID
     * @param type   类型
     * @return Tuple<总数, 抽奖列表>
     */
    private Tuple<Long, List<InterfaceDataModelV2>> getLotteryList(long mallId, long id, int type) {
        long count = 0;
        try {
            logger.info("获取抽奖列表, mallId: {}, id: {}, type: {}", mallId, id, type);

            GetLotteryInfoByIDListRequest lotteryRequest = new GetLotteryInfoByIDListRequest();
            lotteryRequest.setMallID(mallId);

            GetLotteryInfoByIDListRequest.TypeID typeID = new GetLotteryInfoByIDListRequest.TypeID();
            typeID.setBiidList(Collections.singletonList(id));
            typeID.setLotteryType(type);
            lotteryRequest.setTypeIdList(Collections.singletonList(typeID));

            ClientResponse<List<FunInfoModel>> lotteryResult = funClient.getLotteryInfoByIDList(lotteryRequest);

            if (lotteryResult != null && lotteryResult.getCode() != null && lotteryResult.getCode() == 1 &&
                    lotteryResult.getData() != null && !lotteryResult.getData().isEmpty()) {
                count = lotteryResult.getData().size();
                List<InterfaceDataModelV2> rets = lotteryResult.getData().stream().map(e -> {
                    InterfaceDataModelV2 model = new InterfaceDataModelV2();
                    model.setId(e.getLotteryID());
                    model.setName(e.getLotteryName());
                    model.setUrl(e.getUrl());
                    model.setTypeName(e.getLotteryTypeName());
                    model.setTypeId(e.getLotteryType());
                    model.setStatus(1);
                    model.setTicketTime(LocalDateTimeUtil.formatNormal(e.getLotteryStartTime())
                            + "|" + LocalDateTimeUtil.formatNormal(e.getLotteryEndTime()));
                    model.setDisplayTime("");
                    return model;
                }).collect(Collectors.toList());
                return Tuple.of(count, rets);
            }
        } catch (Exception e) {
            logger.error("获取抽奖列表失败", e);
        }

        return Tuple.of(0L, new ArrayList<>());
    }

    /**
     * 生成分页HTML
     * 对应 C# generatePager 方法
     *
     * @param pageIndex  当前页码
     * @param pageSize    每页记录数
     * @param totalCount  总记录数
     * @param jsFunc      分页回调JS函数
     * @return 分页HTML字符串
     */
    private String generatePager(int pageIndex, int pageSize, int totalCount, String jsFunc) {
        if (jsFunc == null || jsFunc.isEmpty()) {
            jsFunc = "loadData";
        }
        int totalPages = (int) Math.ceil((double) totalCount / pageSize);
        return String.format(" %d 条记录， %d/%d ", totalCount, pageIndex, totalPages);
    }

    /**
     * WxMiniAppModel → WxMiniAppModelV2 转换
     *
     * @param list 小程序模型列表
     * @return V2小程序模型列表
     */
    private List<WxMiniAppModelV2> toWxMiniAppModelV2List(List<WxMiniAppModel> list) {
        if (list == null) {
            return null;
        }
        return list.stream().map(e -> {
            WxMiniAppModelV2 v2 = new WxMiniAppModelV2();
            v2.setName(e.getName());
            v2.setAppId(e.getAppID());
            v2.setVersion(e.getVersion());
            v2.setIsCanJump(e.getIsCanJump());
            v2.setMiniId(e.getMiniId());
            v2.setLiteAppType(e.getLiteAppType());
            return v2;
        }).collect(Collectors.toList());
    }

    /**
     * SmallTicketQrCodeDTOV2 → SmallTicketQrCode 实体转换
     * 用于修改小票数据时将DTO反向转为实体
     *
     * @param dto V2 DTO
     * @return 实体
     */
    private SmallTicketQrCode toEntity(SmallTicketQrCodeDTOV2 dto) {
        if (dto == null) {
            return null;
        }
        SmallTicketQrCode entity = new SmallTicketQrCode();
        entity.setId(dto.getId());
        entity.setMallID(dto.getMallId());
        entity.setName(dto.getName());
        entity.setDpType(dto.getDpType());
        entity.setEndTime(dto.getEndTime());
        entity.setMessageType(dto.getMessageType());
        entity.setJumpApplet(dto.getJumpApplet());
        entity.setThirdAppID(dto.getThirdAppId());
        entity.setReplyTitle(dto.getReplyTitle());
        entity.setReplyDesc(dto.getReplyDesc());
        entity.setReplyImg(dto.getReplyImg());
        entity.setJumpType(dto.getJumpType());
        entity.setThirdPartyID(dto.getThirdPartyId());
        entity.setThirdPartyName(dto.getThirdPartyName());
        entity.setThirdPartyTypeID(dto.getThirdPartyTypeId());
        entity.setThirdPartyUrl(dto.getThirdPartyUrl());
        entity.setCardType(dto.getCardType());
        entity.setJumpLink(dto.getJumpLink());
        entity.setPoints(dto.getPoints());
        // 跳转内容[对应跳转类型：优惠、活动]
        if (dto.getJumpContent() != null) {
            JumpContent jumpContent = new JumpContent();
            jumpContent.setType(dto.getJumpContent().getType());
            jumpContent.setOneID(dto.getJumpContent().getOneId());
            jumpContent.setTowID(dto.getJumpContent().getTowId());
            entity.setJumpContent(jumpContent);
        }
        entity.setSmallTicketTemplateID(dto.getSmallTicketTemplateId());
        entity.setPaperTemplateID(dto.getPaperTemplateId());
        entity.setPutInCouponManageID(dto.getPutInCouponManageId());
        entity.setStoreCount(dto.getStoreCount());
        entity.setEpCount(dto.getEpCount());
        entity.setCreateTime(dto.getCreateTime());
        entity.setState(dto.getState());
        if (dto.getTemplateContent() != null) {
            entity.setTemplateContent(PQRTCodeV2Mapper.INSTANCE.toTemplateContent(dto.getTemplateContent()));
        }
        return entity;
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
}
