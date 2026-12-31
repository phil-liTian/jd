package com.jd.mallcoo.invoicecenter.mp.core.service;

import cn.hutool.core.date.DateTime;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.mallcoo.invoicecenter.common.enums.DataTypeEnum;
import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;
import com.jd.mallcoo.invoicecenter.common.utils.BizResultUtil;
import com.jd.mallcoo.invoicecenter.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseMallIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.RefreshFieldRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceOrderDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceOrderExportDto;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceOrderLogDto;

import java.text.DecimalFormat;
import java.time.LocalDateTime;
import java.math.BigDecimal;

import com.jd.mallcoo.invoicecenter.common.Pager;
import com.jd.mallcoo.invoicecenter.common.exception.BizException;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.request.InvoiceOrderPageRequest;
import com.jd.mallcoo.invoicecenter.mp.contract.response.InvoiceProjectDto;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.BasicDataConfigRepository;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.InvoiceOrderLogRepository;
import com.jd.mallcoo.invoicecenter.mp.core.repository.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.basicconfig.BasicDataConfig;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.math.RoundingMode;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2023/8/14 14:22
 * @desc : 文件描述
 */
@Service
public class InvoceOrderService {
    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;

    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;

    @Autowired
    private MallcooExportService mallcooExportService;

    @Autowired
    private BasicDataConfigRepository basicDataConfigRepository;


    /**
     * 分页查询订单数据
     *
     * @param request
     * @return
     */
    public BizResult<Pager<InvoiceOrderDto>> getInvoiceOrderPage(InvoiceOrderPageRequest request) {
        //region 查询条件组装
        Query query = getInvoiceOrderListQuery(request);
        //endregion
        var result = invoiceOrderRepository.getPageData(query, request.getPageIndex(),
                request.getPageSize());
        var orderDtoList = new ArrayList<InvoiceOrderDto>();
        var basicDataList  =basicDataConfigRepository.getList(Criteria.where(DBConst.IS_DEL).ne(true));

        for (var order : result.getT2()) {

            int businessType = order.getBusinessType();
            int platform = order.getPlatform();
            BasicDataConfig bus = basicDataList.stream().filter(e ->e.getDataValue() == businessType && e.getDataType() == DataTypeEnum.InvoiceBusiness).findFirst().get();
            BasicDataConfig plat = basicDataList.stream().filter(e ->e.getDataValue() == platform && e.getDataType() == DataTypeEnum.PlateForm).findFirst().get();
            Map<String, Object> updateFields = new HashMap<>();
            updateFields.put("BusinessTypeName",bus.getDataName());
            updateFields.put("PlatformName",plat.getDataName());
            invoiceOrderRepository.updateOne(order.getId(), updateFields);

            InvoiceOrderDto invoiceOrderDto = new InvoiceOrderDto();
            if (order.getProjectList() != null) {
                List<InvoiceProjectDto> projectDtos = ModelConverterUtil.toVos(order.getProjectList(), InvoiceProjectDto.class);
                invoiceOrderDto.setProjectList(projectDtos);
            }

            invoiceOrderDto.setInvoiceType(order.getInvoiceType().getDesc());
            if (order.getPurchaser() != null) {
                invoiceOrderDto.setInvoiceTitle(order.getPurchaser().getInvoiceTitle());
                invoiceOrderDto.setTaxPayerNo(order.getPurchaser().getTaxPayerNo());
            }
            invoiceOrderDto.setWxCardStatus(order.getWxCardStatus().getCode());
            invoiceOrderDto.setWxCardStatusStr(order.getWxCardStatus().getDesc());
            invoiceOrderDto.setAliCardStatus(order.getAliCardStatus().getCode());
            invoiceOrderDto.setAliCardStatusStr(order.getAliCardStatus().getDesc());
            invoiceOrderDto.setEmailStatus(order.getEmailStatus().getCode());
            invoiceOrderDto.setEmailStatusStr(order.getEmailStatus().getDesc());
            invoiceOrderDto.setInvoiceStatus(order.getInvoiceStatus().getCode());
            invoiceOrderDto.setInvoiceStatusStr(order.getInvoiceStatus().getDesc());
            invoiceOrderDto.setCreateTime(order.getCreateTime());
            invoiceOrderDto.setInvoiceTime(order.getInvoiceTime());
            invoiceOrderDto.setInvoiceUrl(order.getInvoiceUrl());
            if (order.getOrderList() != null) {
                invoiceOrderDto.setOrderNos(order.getOrderList().stream().map(e -> e.getOrderNo()).collect(Collectors.toList()));
            }
            invoiceOrderDto.setId(order.getId());
            invoiceOrderDto.setInvoiceOrderNo(order.getInvoiceOrderNo());
            invoiceOrderDto.setBusinessType(order.getBusinessType());
            invoiceOrderDto.setBusinessTypeName(order.getBusinessTypeName());
            invoiceOrderDto.setPlatform(order.getPlatform());
            invoiceOrderDto.setPlatformName(order.getPlatformName());
            invoiceOrderDto.setBusinessOrderNo(order.getBusinessOrderNo());
            invoiceOrderDto.setOrderNum(order.getOrderNum());
            invoiceOrderDto.setInvoiceAmount(BigDecimal.valueOf(order.getInvoiceAmount()).divide(BigDecimal.valueOf(100)).setScale(2, RoundingMode.HALF_UP));
            orderDtoList.add(invoiceOrderDto);
        }
        return new BizResult<>(new Pager<>(request.getPageIndex(), request.getPageSize(), result.getT1(),
                orderDtoList));
    }

    private Query getInvoiceOrderListQuery(InvoiceOrderPageRequest request) {
        var criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId());
        if (StringUtils.isNotBlank(request.getBusinessOrderNo())) {
            criteria.and("BusinessOrderNo").is(request.getBusinessOrderNo());
        }
        if (StringUtils.isNotBlank(request.getInvoiceOrderNo())) {
            criteria.and("InvoiceOrderNo").is(request.getInvoiceOrderNo());
        }
        if (StringUtils.isNotBlank(request.getRatNo())) {
            criteria.and("Purchaser.TaxPayerNo").is(request.getRatNo());
        }
        if (StringUtils.isNotBlank(request.getBuyer())) {
            criteria.and("Purchaser.InvoiceTitle").is(request.getBuyer());
        }
        if (StringUtils.isNotBlank(request.getOrderNo())) {
            criteria.and("OrderList.OrderNo").is(request.getOrderNo());
        }
        if (request.getInvoiceStatus() != null) {
            criteria.and("InvoiceStatus").is(request.getInvoiceStatus());
        }

        if (request.getBusinessType() != null) {
            criteria.and("BusinessType").is(request.getBusinessType());
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            Criteria endTime = Criteria.where("CreateTime").gte(request.getStartTime()); //申请时间 大于等于 搜索开始时间
            Criteria startTime = Criteria.where("CreateTime").lte(request.getEndTime()); //申请时间 小于【等于】 搜索结束时间
            criteria.andOperator(endTime, startTime);
        }
        var query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, DBConst.ID));
        return query;
    }

    /**
     * 订单驳回
     *
     * @param request
     * @return
     */
    public BizResult orderReject(BaseIdRequest<Long> request) {
        // 查询订单
        var order = invoiceOrderRepository.getEntityByMallIdAndId(request.getMallId(), request.getId());
        if (order == null)
            throw new BizException(0, "订单不存在");
        // 更新开票状态
        HashMap<String, Object> fields = new HashMap<>();
        fields.put("InvoiceStatus", -3);
        invoiceOrderRepository.updateFieldsById(order.getId(), fields);

        InvoiceOrderLog log = new InvoiceOrderLog();
        log.setOrderID(order.getId());
        log.setOrderNo(order.getInvoiceOrderNo());
        log.setMallID(order.getMallID());
        log.setOrderTime(order.getOrderTime());
        log.setLogEvent(OrderLogEventEnum.InvoiceFail);
        log.setInterfaceLog("");
        log.setLogMsg("开票申请驳回");
        log.setLogTime(LocalDateTime.now());
        log.setOperator(AuthContextUtil.getCurrentUser().getName());

        invoiceOrderLogRepository.insert(log);
        return BizResultUtil.success();
    }

    public BizResult<List<InvoiceOrderLogDto>> orderLogs(BaseIdRequest<Long> request) {
        var query = new Query(Criteria.where("OrderID").is(request.getId()));
        query.with(Sort.by(Sort.Direction.ASC, DBConst.ID));
        List<InvoiceOrderLogDto> list = invoiceOrderLogRepository.getList(query, InvoiceOrderLogDto.class);
        return BizResultUtil.success(list);
    }

    /**
     * 刷新开票单状态
     *
     * @param request
     * @return
     */
    public BizResult refreshInvoices(BaseMallIdRequest request) {
        // 开票中或开票成功发票文件缺失的订单（最近三个月的订单）
        Criteria criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId())
                .and("InvoiceStatus").is(2).and("CreateTime").gte(LocalDateTime.now().minusMonths(3));
        List<InvoiceOrder> orderList = invoiceOrderRepository.getList(criteria);
        // 开票成功 发票地址为空
        criteria = Criteria.where(DBConst.MAll_ID).is(request.getMallId())
                .and("InvoiceStatus").is(3)
                .and("InvoiceUrl").isNullValue()
                .and("InvoiceTime").gte(LocalDateTime.now().minusMonths(2));
        List<InvoiceOrder> noFileOrders = invoiceOrderRepository.getList(criteria);
        if (orderList != null && orderList.stream().count() > 0) {
            noFileOrders.addAll(orderList);
        }
        if (noFileOrders != null && noFileOrders.stream().count() > 0) {
            // 更新开票时间及开票重试次数，开票状态
            List<Long> oids = noFileOrders.stream().map(e -> e.getId()).collect(Collectors.toList());
            Update update = new Update();
            update.set("InvoiceTime", LocalDateTime.now());
            update.set("InvoiceStatus", 2);
            update.set("RetryCount", 0);
            invoiceOrderRepository.updateMany(new Query(Criteria.where(DBConst.ID).in(oids)), update);
        }
        return BizResultUtil.success();
    }

    public BizResult exportInvoiceOrders(InvoiceOrderPageRequest request) {
        //region 查询条件组装
        Query query = getInvoiceOrderListQuery(request);
        List<InvoiceOrder> orderList = invoiceOrderRepository.getList(query);
        if(orderList.size()==0)
        {
            throw new BizException("没有可以导出的数据");
        }
        var orderExportList = new ArrayList<InvoiceOrderExportDto>();
        for (var order : orderList) {
            var orderExport = new InvoiceOrderExportDto();
            if (order.getProjectList() != null) {
                String prj = order.getProjectList().stream()
                        .map(e -> e.getSpmc()).collect(Collectors.joining(","));
                orderExport.setInvoiceProject(prj);
            }

            orderExport.setInvoiceType(order.getInvoiceType().getDesc());
            if (order.getPurchaser() != null) {
                orderExport.setInvoiceTitle(order.getPurchaser().getInvoiceTitle());
                orderExport.setTaxPayerNo(order.getPurchaser().getTaxPayerNo());
            }
            orderExport.setWxCardStatusStr(order.getWxCardStatus().getDesc());
            orderExport.setAliCardStatusStr(order.getAliCardStatus().getDesc());
            orderExport.setEmailStatusStr(order.getEmailStatus().getDesc());
            orderExport.setInvoiceStatusStr(order.getInvoiceStatus().getDesc());
            orderExport.setCreateTime(order.getCreateTime());
            orderExport.setInvoiceTime(order.getInvoiceTime());
            if (order.getOrderList() != null) {
                orderExport.setBusinessOrderNos(order.getOrderList().stream().map(e -> e.getOrderNo()).collect(Collectors.joining(",")));
            }
            orderExport.setInvoiceOrderNo(order.getInvoiceOrderNo());
            orderExport.setBusinessTypeStr(order.getBusinessTypeName());
            orderExport.setBusinessOrderNo(order.getBusinessOrderNo());
            orderExport.setOrderNum(order.getOrderNum());
            DecimalFormat df = new DecimalFormat("#.##");
            orderExport.setInvoiceAmount(df.format(BigDecimal.valueOf(order.getInvoiceAmount()).divide(BigDecimal.valueOf(100))));
            orderExportList.add(orderExport);
        }

        // 导出请求
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(AuthContextUtil.getCurrentUser().getId());
        addExportRequest.setUserName(AuthContextUtil.getCurrentUser().getName());
        addExportRequest.setMallID(request.getMallId());
        addExportRequest.setExportType(903);
        // 新增过滤条件
        addExportRequest.setFilterExp(query.toString());
        addExportRequest.setGroupID(0L);

        mallcooExportService.exportExcel(orderExportList, addExportRequest,
                "开票单记录_" + LocalDateTimeUtil.format(LocalDateTime.now(), "yyyyMMddHHmmss") + "_" + request.getMallId() + ".xlsx",
                InvoiceOrderExportDto.class);

        return BizResultUtil.success();
    }

    public BizResult RefreshOrderField(RefreshFieldRequest request) {
        var basicDataList = basicDataConfigRepository.getList(new Query(Criteria.where("dataType").is(1)
                .and(DBConst.IS_DEL).ne(true)));
        for (BasicDataConfig dataconfig: basicDataList) {
            Update update = new Update();
            update.set("BusinessTypeName", dataconfig.getDataName());
            Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                    .and("BusinessTypeName").isNull().and("BusinessType").is(dataconfig.getDataValue());
            invoiceOrderRepository.updateMany(new Query(criteria), update);
        }


        var basicDataList2 = basicDataConfigRepository.getList(new Query(Criteria.where("dataType").is(2)
                .and(DBConst.IS_DEL).ne(true)));
        for (BasicDataConfig dataconfig: basicDataList2) {
            Update update = new Update();
            update.set("PlatformName", dataconfig.getDataName());
            Criteria criteria = Criteria.where(DBConst.ID).gte(request.StartId).lte(request.EndId)
                    .and("PlatformName").isNull().and("Platform").is(dataconfig.getDataValue());
            invoiceOrderRepository.updateMany(new Query(criteria),  update);
        }

        return BizResultUtil.success();
    }


}
