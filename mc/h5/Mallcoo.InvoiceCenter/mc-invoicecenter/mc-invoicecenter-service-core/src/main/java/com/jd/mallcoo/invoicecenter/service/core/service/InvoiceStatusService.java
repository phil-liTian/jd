package com.jd.mallcoo.invoicecenter.service.core.service;

import com.jd.mallcoo.invoicecenter.common.enums.CommonEnum;
import com.jd.mallcoo.invoicecenter.common.enums.EmailStatusEnum;
import com.jd.mallcoo.invoicecenter.common.enums.InvoiceStatusEnum;
import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.common.utils.MyStrUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.InvoiceDetailModel;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.InvoiceOrderStatusChangeModel;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.service.contract.request.DealOrderInvoiceStatusRequest;
import com.jd.mallcoo.invoicecenter.service.core.client.mall.MallClient;
import com.jd.mallcoo.invoicecenter.service.core.client.mq.RabbitMQClient;
import com.jd.mallcoo.invoicecenter.service.core.client.op.OpServiceClient;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.TrdAnyClient;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.TrdMallcardClient;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base.*;
import com.jd.mallcoo.invoicecenter.service.core.mongo.BasicDataConfigRepository;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceOrderLogRepository;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceOrderRepository;
import org.apache.commons.lang3.StringUtils;
import org.aspectj.weaver.ast.Var;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/10/31 11:06
 * @desc : 文件描述
 */
@Service
public class InvoiceStatusService {

    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;
    @Autowired
    private TrdMallcardClient trdMallcardClient;
    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;
    @Autowired
    private FileUploadService fileUploadService;
    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;
    @Autowired
    private BasicDataConfigRepository basicDataConfigRepository;
    @Autowired
    private RabbitMQClient rabbitMQClient;

    /**
     * 历史渠道出票服务
     *
     * @param type 1:3小时内  2：3天内
     * @return
     */
    public BaseResult historyOtherInvoice(int type) {
        var cri = Criteria.where("Platform").in(1, 4, 5, 6, 14, 15).and("InvoiceStatus").is(2);
        if (type == 1) {
            cri = cri.andOperator(Criteria.where("InvoiceTime").gte(LocalDateTime.now().minusHours(3))
                    .lt(LocalDateTime.now().minusMinutes(2)));
        } else {
            cri = cri.andOperator(Criteria.where("InvoiceTime").gte(LocalDateTime.now().minusDays(7))
                    .lt(LocalDateTime.now().minusHours(3)));
        }
        Query query = new Query(cri);
        query.limit(20).with(Sort.by(Sort.Direction.ASC, "RetryCount"));
        // 出票中的订单
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList != null && orderList.size() > 0) {
            for (InvoiceOrder order : orderList) {
                // 更新次数+1
                invoiceOrderRepository.addRetryCount(order.getId(), 1);

                try {
                    // 开票配置
                    var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                    if (invoiceConfig == null) {
                        // 无效的开票配置
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvalidInvoiceConfig, "", "发票状态更新服务");
                        continue;
                    }

                    var client_mid = basicDataConfigRepository.getThirdMallId(invoiceConfig.getPlatform());
                    var getCreateBillStatus = getBillStatus(client_mid, order, invoiceConfig);

                    if (getCreateBillStatus.getCode() != 1) {
                        continue;
                    }
                    if (StringUtils.isBlank(getCreateBillStatus.getData()))
                        continue;

                    var statusRes = getCreateBillStatus.getFormatData(QueryBillStatusResponse.class);
                    if (statusRes == null)
                        continue;
                    if (statusRes.code == 3) {
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceSuccess, getCreateBillStatus.getData(), "发票状态更新服务");
                        order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
                        InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
                        invoiceDetailModel.setDrawer(statusRes.object.kpr);
                        invoiceDetailModel.setInvoiceNo(statusRes.object.fphm);
                        invoiceDetailModel.setInvoiceCode(statusRes.object.fpdm);
                        invoiceDetailModel.setDrawerID(statusRes.object.kprId);
                        order.setInvoiceDetail(invoiceDetailModel);
                        // 查询发票地址
                        var getBillInfo = getBillInfo(client_mid, order, invoiceConfig);
                        if (getBillInfo.getCode() == 0) {
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                            continue;
                        }
                        InvocieBillModel bill = getBillInfo.getFormatData(InvocieBillModel.class);
                        if (bill == null) {
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                            continue;
                        }

                        var detail = order.getInvoiceDetail();
                        if (detail == null) {
                            detail = new InvoiceDetailModel();
                        }
                        if (StringUtils.isNotBlank(bill.fpdm)) {
                            detail.setInvoiceCode(bill.fpdm);
                        }
                        if (StringUtils.isNotBlank(bill.fphm)) {
                            detail.setInvoiceNo(bill.fphm);
                        }
                        if (StringUtils.isNotBlank(bill.CheckCode)) {
                            detail.setInvoiceCheckCode(bill.CheckCode);
                        }
                        order.setInvoiceDetail(detail);

                        order.setInvoiceUrl(bill.url);
                        if (order.getPlatform() == 5 || bill.FileType == 2) {
                            AbstractMap.SimpleEntry<Boolean, String> uploadResult = fileUploadService.uploadPdfToOss(order);
                            if (!uploadResult.getKey()) {
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail, uploadResult.getValue(), "发票状态更新服务");
                                continue;
                            }
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, uploadResult.getValue(), "发票状态更新服务");
                            order.setInvoiceUrl(uploadResult.getValue());
                        }
                        order.setHasInvoiceUrl(true);
                        order.setInvoiceTime(MyStrUtil.parseDateTime(bill.kprq));
                    } else if (statusRes.code == 6) {
                        // 开票失败
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceFail, getCreateBillStatus.getMessage(), "发票状态更新服务");
                        order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                    } else if (statusRes.code == 4) {
                        // 开票中
                        continue;
                    }
                    // 更新字段
                    var updateFields = new HashMap<String, Object>();
                    updateFields.put("InvoiceStatus", order.getInvoiceStatus());
                    updateFields.put("InvoiceTime", order.getInvoiceTime());
                    updateFields.put("InvoiceDetail", order.getInvoiceDetail());
                    updateFields.put("InvoiceUrl", order.getInvoiceUrl());
                    updateFields.put("HasInvoiceUrl", order.isHasInvoiceUrl());
                    invoiceOrderRepository.updateFieldsById(order.getId(), updateFields);

                    // 此处发出事件
                    rabbitMQClient.sendMessage("invoice.orderstatus.change",
                            new InvoiceOrderStatusChangeModel(order));

                } catch (Exception ex) {
                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.Exception, ex.toString(), "发票状态更新服务");
                }
            }
        }

        return BaseResultUtil.success();
    }

    /**
     * 百旺（沪友）出票服务
     *
     * @return
     */
    public BaseResult bwhyInvoice() {
        var cri = Criteria.where("Platform").is(3)
                .and("InvoiceTime").gte(LocalDateTime.now().minusDays(7));
        cri = cri.orOperator(Criteria.where("InvoiceStatus").in(2, -2),
                Criteria.where("InvoiceStatus").is(3).and("InvoiceUrl").isNull());
        Query query = new Query(cri);
        query.limit(20).with(Sort.by(Sort.Direction.ASC, "RetryCount"));
        // 出票中的订单
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList != null && orderList.size() > 0) {
            for (InvoiceOrder order : orderList) {
                // 更新次数+1
                invoiceOrderRepository.addRetryCount(order.getId(), 1);

                try {
                    // 开票配置
                    var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                    if (invoiceConfig == null) {
                        // 无效的开票配置
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvalidInvoiceConfig, "", "BWJob");
                        continue;
                    }
                    var client_mid = basicDataConfigRepository.getThirdMallId(invoiceConfig.getPlatform());

                    var getCreateBillStatus = getBillStatus(client_mid, order, invoiceConfig);
                    if (getCreateBillStatus.getCode() == 0) {
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceFail, getCreateBillStatus.getMessage(), "BWJob");
                        order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                    } else if (getCreateBillStatus.getCode() == -1) {
                        continue;
                    } else {
                        var statusRes = getCreateBillStatus.getFormatData(QueryBillStatusResponse.class);
                        if (statusRes.code == 3) {
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceSuccess, getCreateBillStatus.getData(), "BWJob");
                            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
                            InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
                            invoiceDetailModel.setDrawer(statusRes.object.kpr);
                            invoiceDetailModel.setInvoiceNo(statusRes.object.fphm);
                            invoiceDetailModel.setInvoiceCode(statusRes.object.fpdm);
                            invoiceDetailModel.setDrawerID(statusRes.object.kprId);
                            order.setInvoiceDetail(invoiceDetailModel);
                            var getBillInfo = getBillInfo(client_mid, order, invoiceConfig);
                            if (getBillInfo.getCode() == 0) {
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "BWJob");
                                continue;
                            }
                            InvocieBillModel bill = getBillInfo.getFormatData(InvocieBillModel.class);
                            if (bill != null && StringUtils.isNotBlank(bill.url)) {
                                // 百旺需要单独提取发票
                                var pdfParam = "{\"appId\":\"%s\",\"appSecret\":\"%s\",\"mid\":%s,\"pdfKey\":\"%s\"}";
                                List<String> inputs = new ArrayList<String>();
                                inputs.add(pdfParam);
                                AnyResponse pdfResult = trdMallcardClient.AnyMallCard(new AnyRequest("GetPDF", inputs, client_mid));
                                if (pdfResult.getCode() == 0) {
                                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, pdfResult.getMessage(), "BWJob");
                                    continue;
                                }
                                // 上传pdf
                                order.setInvoiceUrl(pdfResult.getData());
                                AbstractMap.SimpleEntry<Boolean, String> ossResult = fileUploadService.uploadBase64PdfToOss(order);
                                if (!ossResult.getKey()) {
                                    order.setInvoiceUrl("");
                                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail, ossResult.getValue(), "BWJob");
                                } else {
                                    order.setInvoiceUrl(ossResult.getValue());
                                    order.setHasInvoiceUrl(true);
                                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, "上传发票pdf成功," + ossResult.getValue(), "BWJob");
                                }
                            }
                            order.setInvoiceTime(MyStrUtil.parseDateTime(bill.kprq));
                        }
                    }
                    // 更新字段
                    var updateFields = new HashMap<String, Object>();
                    updateFields.put("InvoiceStatus", order.getInvoiceStatus());
                    updateFields.put("InvoiceTime", order.getInvoiceTime());
                    updateFields.put("InvoiceDetail", order.getInvoiceDetail());
                    updateFields.put("InvoiceUrl", order.getInvoiceUrl());
                    updateFields.put("HasInvoiceUrl", order.isHasInvoiceUrl());
                    invoiceOrderRepository.updateFieldsById(order.getId(), updateFields);

                    // 此处发出事件
                    rabbitMQClient.sendMessage("invoice.orderstatus.change",
                            new InvoiceOrderStatusChangeModel(order));

                } catch (Exception ex) {
                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.Exception, ex.toString(), "BWJob");
                }
            }
        }

        return BaseResultUtil.success();
    }


    public AnyResponse getBillStatus(long client_mid, InvoiceOrder order, InvoiceConfig invoiceConfig) {
        var queryParam = new QueryBillStatusRequest();
        queryParam.appId = invoiceConfig.getAccount();
        queryParam.appSecret = invoiceConfig.getSecret();
        queryParam.id = order.getInvoiceID();
        queryParam.mid = order.getMallID();
        queryParam.Nsrsbh = order.getSalesTaxNo();
        queryParam.OrderNo = order.getInvoiceOrderNo();

        List<String> inputs = new ArrayList<String>();
        inputs.add(JsonUtil.obj2String(queryParam));
        return trdMallcardClient.AnyMallCard(new AnyRequest("GetCreateBillStatus", inputs, client_mid));
    }

    public AnyResponse getBillInfo(long client_mid, InvoiceOrder order, InvoiceConfig invoiceConfig) {
        // 查询发票地址
        GetBillRequest getBillRequest = new GetBillRequest();
        getBillRequest.appId = invoiceConfig.getAccount();
        getBillRequest.appSecret = invoiceConfig.getSecret();
        getBillRequest.mid = order.getMallID();
        if (order.getInvoiceDetail() != null) {
            getBillRequest.fpdm = order.getInvoiceDetail().getInvoiceCode();
            getBillRequest.fphm = order.getInvoiceDetail().getInvoiceNo();
        }
        getBillRequest.Nsrsbh = order.getSalesTaxNo();
        getBillRequest.OrderNo = order.getInvoiceOrderNo();
        getBillRequest.saltValue = invoiceConfig.getSaltValue();
        getBillRequest.InvoiceID = order.getInvoiceID();
        getBillRequest.OrgCode = invoiceConfig.getCompany().getOrgCode();
        getBillRequest.devAppKey = invoiceConfig.getCompany().getDevAppKey();
        getBillRequest.devAppSecret = invoiceConfig.getCompany().getDevAppSecret();
        getBillRequest.other = "{\"InvoiceTypeCode\":\"" + invoiceConfig.getCompany().getInvoiceTypeCode() + "\",\"RegionCode\":\"" + invoiceConfig.getCompany().getRegionCode() + "\",\"TaxDiskNo\":\"" + invoiceConfig.getCompany().getTaxDiskNo() + "\"}";
        List<String> inputs = new ArrayList<String>();
        inputs.add(JsonUtil.obj2String(getBillRequest));
        return trdMallcardClient.AnyMallCard(new AnyRequest("GetBillInfo", inputs, client_mid));
    }

    public AnyResponse getBillExStatus(long client_mid, InvoiceOrder order, InvoiceConfig invoiceConfig) {
        // 查询发票地址
        GetBillRequest getBillRequest = new GetBillRequest();
        getBillRequest.appId = invoiceConfig.getAccount();
        getBillRequest.appSecret = invoiceConfig.getSecret();
        getBillRequest.mid = order.getMallID();
        if (order.getInvoiceDetail() != null) {
            getBillRequest.fpdm = order.getInvoiceDetail().getInvoiceCode();
            getBillRequest.fphm = order.getInvoiceDetail().getInvoiceNo();
        }
        getBillRequest.Nsrsbh = order.getSalesTaxNo();
        getBillRequest.OrderNo = order.getInvoiceOrderNo();
        getBillRequest.saltValue = invoiceConfig.getSaltValue();
        getBillRequest.InvoiceID = order.getInvoiceID();
        getBillRequest.OrgCode = invoiceConfig.getCompany().getOrgCode();
        getBillRequest.devAppKey = invoiceConfig.getCompany().getDevAppKey();
        getBillRequest.devAppSecret = invoiceConfig.getCompany().getDevAppSecret();
        getBillRequest.other = "{\"InvoiceTypeCode\":\"" + invoiceConfig.getCompany().getInvoiceTypeCode() + "\",\"TaxDiskNo\":\"" + invoiceConfig.getCompany().getTaxDiskNo() + "\"}";
        List<String> inputs = new ArrayList<String>();
        inputs.add(JsonUtil.obj2String(getBillRequest));
        return trdMallcardClient.AnyMallCard(new AnyRequest("GetBillStatus", inputs, client_mid));
    }

    public BaseResult orderExpire() {
        var cri = Criteria.where("InvoiceStatus").is(1)
                .and("ExpireTime").lt(LocalDateTime.now());
        var orderList = invoiceOrderRepository.getList(new Query(cri));
        if (orderList != null && orderList.size() > 0) {
            for (InvoiceOrder order : orderList) {
                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.OrderTimeout, "预开票订单超时", "订单过期服务");

                Update update = new Update();
                order.setInvoiceStatus(InvoiceStatusEnum.PreOrderTimeout);
                update.set("InvoiceStatus", order.getInvoiceStatus());
                invoiceOrderRepository.updateOne(new Query(Criteria.where(DBConst.ID).is(order.getId())), update);
                // 此处发出事件
                rabbitMQClient.sendMessage("invoice.orderstatus.change",
                        new InvoiceOrderStatusChangeModel(order));
            }


        }
        return BaseResultUtil.success();
    }

    public BaseResult commonInvoiceStatus() {
        // 针对开票超时的订单处理
        dealInvoiceTimeoutOrder();
        // 票通文件上传服务
        ptInvoicePdfUpload();
        dealCommonInvoiceStatus(0);
        return BaseResultUtil.success();
    }

    /**
     * 票通文件上传服务
     */
    public void ptInvoicePdfUpload() {
        var cri = Criteria.where("Platform").in(2, 23).and("InvoiceStatus").is(3)
                .and("HasInvoiceUrl").is(false)
                .and("InvoiceTime").gte(LocalDateTime.now().minusHours(3));
        Query query = new Query(cri);
        query.limit(20).with(Sort.by(Sort.Direction.ASC, "RetryCount"));
        // 出票中的订单
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList != null && orderList.size() > 0) {
            for (InvoiceOrder order : orderList) {
                // 更新次数+1
                invoiceOrderRepository.addRetryCount(order.getId(), 1);

                try {
                    // 开票配置
                    var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                    if (invoiceConfig == null) {
                        // 无效的开票配置
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvalidInvoiceConfig, "", "发票状态更新服务");
                        continue;
                    }

                    var client_mid = basicDataConfigRepository.getThirdMallId(invoiceConfig.getPlatform());
                    // 查询发票地址
                    var getBillInfo = getBillInfo(client_mid, order, invoiceConfig);
                    if (getBillInfo.getCode() != 1) {
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                        continue;
                    }
                    InvocieBillModel bill = getBillInfo.getFormatData(InvocieBillModel.class);
                    if (bill == null || StringUtils.isBlank(bill.url)) {
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                        continue;
                    }
                    if (bill.FileType == 2) {
                        order.setInvoiceUrl(bill.url);
                        AbstractMap.SimpleEntry<Boolean, String> uploadResult = fileUploadService.uploadPdfToOss(order);
                        if (!uploadResult.getKey()) {
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail,
                                    uploadResult.getValue(), "发票状态更新服务");
                            continue;
                        }
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess,
                                bill.FileContent + "->" + uploadResult.getValue(), "发票状态更新服务");
                        order.setInvoiceUrl(uploadResult.getValue());
                    } else if (StringUtils.isNotBlank(bill.url)) {// base64
                        order.setInvoiceUrl(bill.url);
                        AbstractMap.SimpleEntry<Boolean, String> uploadResult = fileUploadService.uploadBase64PdfToOss(order);
                        if (!uploadResult.getKey()) {
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail,
                                    uploadResult.getValue(), "发票状态更新服务");
                            continue;
                        }
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess,
                                uploadResult.getValue(), "发票状态更新服务");
                        order.setInvoiceUrl(uploadResult.getValue());
                    }

                    order.setHasInvoiceUrl(true);
                    if (StringUtils.isBlank(order.getInvoiceUrl())) {
                        order.setHasInvoiceUrl(false);
                    }

                    // 更新字段
                    var updateFields = new HashMap<String, Object>();
                    order.setInvoiceTime(MyStrUtil.parseDateTime(bill.kprq));
                    updateFields.put("InvoiceTime", order.getInvoiceTime());
                    updateFields.put("InvoiceUrl", order.getInvoiceUrl());
                    updateFields.put("HasInvoiceUrl", order.isHasInvoiceUrl());
                    invoiceOrderRepository.updateFieldsById(order.getId(), updateFields);
                } catch (Exception ex) {
                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.Exception, ex.toString(), "发票状态更新服务");
                }
            }
        }
    }

    /**
     * 通用出票服务
     *
     * @param type 0：3小时内  3天内
     */
    public void dealCommonInvoiceStatus(int type) {
        var cri = Criteria.where("Platform").nin(1, 3, 4, 5, 6, 14, 15,25)// 排除掉历史出票job
                .and("InvoiceStatus").is(2);
        if (type == 0) {
            cri = cri.andOperator(Criteria.where("InvoiceTime").gte(LocalDateTime.now().minusHours(3))
                    .lt(LocalDateTime.now().minusMinutes(1)));
        } else {
            cri = cri.andOperator(Criteria.where("InvoiceTime").gte(LocalDateTime.now().minusDays(3))
                    .lt(LocalDateTime.now().minusHours(3)));
        }
        Query query = new Query(cri);
        // 计算数量
        long count = invoiceOrderRepository.count(query);
        // 通过数量按批次处理
        query.limit(30).with(Sort.by(Sort.Direction.ASC, "LastUpdateTime"));
        while (count > 0) {
            // 出票中的订单
            var orderList = invoiceOrderRepository.getList(query);
            count -= 30;
            if (type == 0) {
                count = 0;// 三小时内的申请排队出票
            }
            if (orderList != null && orderList.size() > 0) {
                for (InvoiceOrder order : orderList) {
                    // 更新次数+1
                    invoiceOrderRepository.addRetryCount(order.getId(), 1);

                    try {
                        // 开票配置
                        var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                        if (invoiceConfig == null) {
                            // 无效的开票配置
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvalidInvoiceConfig, "", "发票状态更新服务");
                            continue;
                        }

                        // 日志记录，前5次全部记录
                        var isNeedLog = (order.getRetryCount() % 10) == 0;
                        if (order.getRetryCount() <= 5 || type != 0)
                            isNeedLog = true;

                        var client_mid = basicDataConfigRepository.getThirdMallId(invoiceConfig.getPlatform());
                        // 查询发票地址
                        var getBillInfo = getBillInfo(client_mid, order, invoiceConfig);
                        if (getBillInfo.getCode() != 1) {
                            if (getBillInfo.getMessage().contains("不提供自定义接口服务"))
                                continue;
                            // 重试12次未出票成功 视为失败了
                            if (client_mid == 716 && order.getRetryCount() >= 12) {
                                isNeedLog = true;
                                order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                                invoiceOrderRepository.updateInvoiceStatus(order.getId(), InvoiceStatusEnum.InvoiceFail);
                            }
                            if (getBillInfo.getMessage().contains("发票已经被退回")) {
                                isNeedLog = true;
                                order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                                invoiceOrderRepository.updateInvoiceStatus(order.getId(), InvoiceStatusEnum.InvoiceFail);
                            } else if (getBillInfo.getMessage().contains("开票失败")
                                    &&!getBillInfo.getMessage().contains("9999")
                                    &&!getBillInfo.getMessage().contains("认证")
                                    &&!getBillInfo.getMessage().contains("登录")
                                    &&!getBillInfo.getMessage().contains("过期")
                                    &&!getBillInfo.getMessage().contains("失效")) {
                                isNeedLog = true;
                                order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                                invoiceOrderRepository.updateInvoiceStatus(order.getId(), InvoiceStatusEnum.InvoiceFail);
                            }
                            if (isNeedLog)
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                            if (order.getInvoiceStatus() == InvoiceStatusEnum.InvoiceFail) {
                                // 通知开票失败
                                rabbitMQClient.sendMessage("invoice.orderstatus.change",
                                        new InvoiceOrderStatusChangeModel(order));
                            }
                            continue;
                        }
                        InvocieBillModel bill = getBillInfo.getFormatData(InvocieBillModel.class);
                        if (bill == null) {
                            if (isNeedLog)
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.QueryPDFFail, getBillInfo.getMessage(), "发票状态更新服务");
                            continue;
                        }
                        var detail = order.getInvoiceDetail();
                        if (detail == null) {
                            detail = new InvoiceDetailModel();
                        }
                        if (StringUtils.isNotBlank(bill.fpdm)) {
                            detail.setInvoiceCode(bill.fpdm);
                        }
                        if (StringUtils.isNotBlank(bill.fphm)) {
                            detail.setInvoiceNo(bill.fphm);
                        }
                        if (StringUtils.isNotBlank(bill.CheckCode)) {
                            detail.setInvoiceCheckCode(bill.CheckCode);
                        }

                        order.setInvoiceDetail(detail);

                        if (bill.FileType == 0) {
                            order.setInvoiceUrl(bill.url);
                            if (bill.url.toLowerCase().contains(".pdf")) {
                                AbstractMap.SimpleEntry<Boolean, String> uploadResult =
                                        fileUploadService.uploadPdfToOss(order);
                                if (!uploadResult.getKey()) {
                                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail,
                                            uploadResult.getValue(), "发票状态更新服务");
                                } else {
                                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess,
                                            uploadResult.getValue(), "发票状态更新服务");
                                    order.setInvoiceUrl(uploadResult.getValue());
                                }
                            }
                        } else if (bill.FileType == 1) {// base64
                            order.setInvoiceUrl(bill.FileContent);
                            AbstractMap.SimpleEntry<Boolean, String> uploadResult = fileUploadService.uploadBase64PdfToOss(order);
                            if (!uploadResult.getKey()) {
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail,
                                        uploadResult.getValue(), "发票状态更新服务");
                                continue;
                            }
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess,
                                    uploadResult.getValue(), "发票状态更新服务");
                            order.setInvoiceUrl(uploadResult.getValue());
                        } else if (order.getPlatform() == 7 || bill.FileType == 2) {
                            if (order.getPlatform() == 16) {
                                bill.FileContent = invoiceConfig.getCompany().getTaxControlUrl() + bill.FileContent;
                            }
                            order.setInvoiceUrl(bill.FileContent);
                            AbstractMap.SimpleEntry<Boolean, String> uploadResult = fileUploadService.uploadPdfToOss(order);
                            if (!uploadResult.getKey()) {
                                invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail,
                                        uploadResult.getValue(), "发票状态更新服务");
                                continue;
                            }
                            invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess,
                                    bill.FileContent + "->" + uploadResult.getValue(), "发票状态更新服务");
                            order.setInvoiceUrl(uploadResult.getValue());
                        }
                        order.setHasInvoiceUrl(true);
                        if (StringUtils.isBlank(order.getInvoiceUrl())) {
                            order.setHasInvoiceUrl(false);
                        } else {
                            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
                        }

                        // 更新字段
                        var updateFields = new HashMap<String, Object>();
                        updateFields.put("InvoiceStatus", order.getInvoiceStatus());
                        if (bill.IsUsekprq) {
                            order.setInvoiceTime(MyStrUtil.parseDateTime(bill.kprq));
                            updateFields.put("InvoiceTime", order.getInvoiceTime());
                        }
                        updateFields.put("InvoiceDetail", order.getInvoiceDetail());
                        updateFields.put("InvoiceUrl", order.getInvoiceUrl());
                        updateFields.put("HasInvoiceUrl", order.isHasInvoiceUrl());
                        invoiceOrderRepository.updateFieldsById(order.getId(), updateFields);
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceSuccess, "", "发票状态更新服务");
                        // 此处发出事件
                        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                                new InvoiceOrderStatusChangeModel(order));
                    } catch (Exception ex) {
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.Exception, ex.toString(), "发票状态更新服务");
                    }
                }
            }
        }

    }


    private void dealInvoiceTimeoutOrder() {
        var cri = Criteria.where("Platform").in(26, 27)
                .and("InvoiceStatus").is(2);
        cri = cri.andOperator(Criteria.where("InvoiceTime").gte(LocalDateTime.now().minusHours(3))
                .lt(LocalDateTime.now().minusMinutes(1)));
        Query query = new Query(cri);
        query.limit(30).with(Sort.by(Sort.Direction.DESC, "_id"));
        // 出票中的订单
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList != null && orderList.size() > 0) {
            for (InvoiceOrder order : orderList) {
                // 开票配置
                var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                if (invoiceConfig == null) {
                    // 无效的开票配置
                    invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvalidInvoiceConfig, "", "发票状态更新服务");
                    continue;
                }
                var client_mid = basicDataConfigRepository.getThirdMallId(invoiceConfig.getPlatform());
                AnyResponse billExStatus = getBillExStatus(client_mid, order, invoiceConfig);
                if (billExStatus.getCode() == 1 && StringUtils.isNotBlank(billExStatus.getData())) {
                    var statusRes = billExStatus.getFormatData(QueryBillStatusResponse.class);
                    if (statusRes.code == 6) {
                        if (StringUtils.isBlank(statusRes.message)) {
                            statusRes.message = "开票申请超时，请重新开票";
                        }
                        // 开票失败
                        invoiceOrderLogRepository.addLog(order, OrderLogEventEnum.InvoiceFail, statusRes.message, "发票状态更新服务");
                        invoiceOrderRepository.updateInvoiceStatus(order.getId(), InvoiceStatusEnum.InvoiceFail);
                    }
                }
            }
        }
    }

    public void dealOrderInvoiceStatus(DealOrderInvoiceStatusRequest request) {
        var cri = Criteria.where("Platform").is(request.Platform)
                .and("MallID").is(request.MallID)
                .and("InvoiceStatus").is(request.SrcStatus);
        if (StringUtils.isNotBlank(request.InvoiceOrderNo)) {
            cri = cri.and("InvoiceOrderNo").is(request.InvoiceOrderNo);
        } else {
            var startTime = MyStrUtil.parseDateTime(request.StartTime);
            var endTime = MyStrUtil.parseDateTime(request.EndTime);
            cri = cri.andOperator(Criteria.where("InvoiceTime").gte(startTime)
                    .lt(endTime));
        }
        Query query = new Query(cri);
        Update update = new Update();
        InvoiceStatusEnum setStatus = CommonEnum.getEnum(request.SetStatus, InvoiceStatusEnum.class);
        update.set("InvoiceStatus", setStatus);
        update.set("InvoiceTime", LocalDateTime.now());
        update.set("RetryCount", 1);
        invoiceOrderRepository.updateMany(query, update);
    }
}