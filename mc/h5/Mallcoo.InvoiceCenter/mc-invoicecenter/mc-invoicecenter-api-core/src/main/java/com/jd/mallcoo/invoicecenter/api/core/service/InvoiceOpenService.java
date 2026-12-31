package com.jd.mallcoo.invoicecenter.api.core.service;

import cn.hutool.core.collection.CollectionUtil;
import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.fasterxml.jackson.databind.DeserializationFeature;
import com.fasterxml.jackson.dataformat.xml.XmlMapper;
import com.jd.mallcoo.invoicecenter.api.contract.request.*;
import com.jd.mallcoo.invoicecenter.api.contract.response.*;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.core.client.mq.RabbitMQClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdMallcardClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyResponse;
import com.jd.mallcoo.invoicecenter.common.enums.*;
import com.jd.mallcoo.invoicecenter.common.utils.CryptoUtil;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;

import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderLogRepository;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.common.utils.MyStrUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.InvoiceDetailModel;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.InvoiceOrderStatusChangeModel;
import org.apache.commons.lang3.StringUtils;
import org.jdom2.Document;
import org.jdom2.Element;
import org.jdom2.JDOMException;
import org.jdom2.input.SAXBuilder;
import org.jdom2.output.Format;
import org.jdom2.output.XMLOutputter;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.io.IOException;
import java.io.StringReader;
import java.math.BigDecimal;
import java.nio.charset.StandardCharsets;
import java.text.DecimalFormat;
import java.text.MessageFormat;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.regex.Matcher;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:33
 * @desc : 文件描述
 */
@Service
public class InvoiceOpenService {
    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;
    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;

    @Autowired
    private TrdMallcardClient trdMallcardClient;

    @Autowired
    private FileUploadService fileUploadService;

    @Value("${spring.profiles.active}")
    private String environmentType;

    @Autowired
    private RabbitMQClient rabbitMQClient;

    public OPlusBackResponse invoiceOpenBack(List<InvoiceOpenBackRequest> request) {
        if (request != null && request.size() > 0) {
            for (InvoiceOpenBackRequest backOrder : request) {
                InvoiceDetailModel invoiceDetail = new InvoiceDetailModel();
                invoiceDetail.setInvoiceCode(backOrder.getReceiptCode());
                InvoiceOrder invoiceOrder = invoiceOrderRepository.get(Criteria.where("Platform").is(10)
                        .and("InvoiceID").is(backOrder.getOrderNo()));
                if (invoiceOrder != null) {
                    Map<String, Object> changeMap = invoiceOrder.getChangeMap();
                    changeMap.put("InvoiceDetail", invoiceDetail);
                    changeMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceSuccess);
                    changeMap.put("HasInvoiceUrl", true);
                    changeMap.put("InvoiceUrl", backOrder.getReceiptImgUrl());
                    changeMap.put("InvoiceTime", LocalDateTime.now());
                    invoiceOrderRepository.updateFieldsById(invoiceOrder.getId(), changeMap);

                    invoiceOrder.setInvoiceUrl(backOrder.getReceiptImgUrl());
                    invoiceOrder.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
                    rabbitMQClient.sendMessage("invoice.orderstatus.change",
                            new InvoiceOrderStatusChangeModel(invoiceOrder));

                    // 增加日志
                    addOrderLog(invoiceOrder, OrderLogEventEnum.InvoiceSuccess, JsonUtil.obj2String(backOrder), "第三方回写");
                    // 增加 如果是pdf文件需要上传到oss

                    if (backOrder.getReceiptImgUrl().toLowerCase().endsWith("pdf")) {
                        var ret = fileUploadService.uploadPdfToOss(invoiceOrder);
                        if (ret.getKey()) {
                            invoiceOrder.setInvoiceUrl(ret.getValue());
                            // 记录日志
                            addOrderLog(invoiceOrder, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, ret.getValue(),
                                    "上传发票文件");
                            changeMap.clear();
                            changeMap.put("InvoiceUrl", invoiceOrder.getInvoiceUrl());
                            invoiceOrderRepository.updateFieldsById(invoiceOrder.getId(), changeMap);
                        }
                    }
                }
            }
        }
        OPlusBackResponse oPlusBackResponse = new OPlusBackResponse();
        oPlusBackResponse.code = "000";
        oPlusBackResponse.msg = "通知成功";
        return oPlusBackResponse;
    }

    private void addOrderLog(InvoiceOrder order, OrderLogEventEnum evt, String thirdLog, String op) {
        InvoiceOrderLog invoiceOrderLog = new InvoiceOrderLog();
        invoiceOrderLog.setOrderID(order.getId());
        invoiceOrderLog.setMallID(order.getMallID());
        invoiceOrderLog.setOrderNo(order.getInvoiceOrderNo());
        invoiceOrderLog.setOrderTime(order.getCreateTime());
        invoiceOrderLog.setLogEvent(evt);
        invoiceOrderLog.setInterfaceLog(thirdLog);
        invoiceOrderLog.setLogMsg(evt.getDesc());
        invoiceOrderLog.setLogTime(LocalDateTime.now());
        invoiceOrderLog.setOperator(op + "(tsp)");
        invoiceOrderLogRepository.save(invoiceOrderLog);
    }


    //region 天安云谷开票接口
    private static final Map<String, String> _dicCerPwd = new HashMap<String, String>() {
        {
            put("0", "");
            put("2", "78028C");
        }
    };

    private static final Map<String, String> _dicXSF_MC = new HashMap<String, String>() {
        {
            put("0", "百旺电子测试2");
            put("2", "深圳市天安云谷物业服务有限公司");
        }
    };

    private static final Map<String, String> _dicXSF_DZDH = new HashMap<String, String>() {
        {
            put("0", "深圳科技园");
            put("2", "深圳市龙岗区坂田街道雪岗路2018号天安云谷产业园一期1栋A座1F 0755-85236957");
        }
    };

    private static final Map<String, String> _dicXSF_YHZH = new HashMap<String, String>() {
        {
            put("0", "3213213213");
            put("2", "民生银行深圳坂田支行  1835014170000039");
        }
    };

    private static final Map<String, String> _dicAppID = new HashMap<String, String>() {
        {
            put("0", "6d29f136114544bcc73edcce960c430231183cc192c433e2b9ebcad56e8ceb08");
            put("2", "114e06a2e5211b307e6af421da7fc1a96bfb15d8fddaeee41b7efa153483e6eb");
        }
    };

    private static final Map<String, String> _dicAppKey = new HashMap<String, String>() {
        {
            put("0", "5EE6C2C11DD421F2");
            put("2", "8E96032ACA807842");
        }
    };

    /**
     * 天安云谷开票中转
     *
     * @param request
     * @return
     */
    public BaseResult<String> taygInvoice(XmlParamInvoiceRequest request) {
        var pKey = environmentType.equals("dev") ? "2" : "2";
        String retXml = "<RESPONSE><RSCODE>{0}</RSCODE><MSG>{1}</MSG></RESPONSE>";

        try {
            if (StringUtils.isNotBlank(request.getXmlParam())) {
                var xmlParam = "";
                try {

                    xmlParam = convertXmlNodesToLowercase(request.getXmlParam());
                } catch (Exception ex) {
                    retXml = MessageFormat.format(retXml, 2, "报文解析失败");
                    return BaseResultUtil.success(retXml);
                }
                ObjectMapper objectMapper = new XmlMapper();
                objectMapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
                var syncModel = objectMapper.readValue(xmlParam,
                        TaygInvoiceSyncModel.class);

                if (syncModel == null) {
                    retXml = MessageFormat.format(retXml, 2, "验签失败");
                    return BaseResultUtil.success(retXml);
                }
                double amount = Double.parseDouble(syncModel.getAmt());
                double se = (amount / (1 + 0.05)) * 0.05;
                List<TaygInvoiceItemModel> taygInvoiceItems = new ArrayList<>();
                TaygInvoiceItemModel taygInvoiceItem = new TaygInvoiceItemModel();
                taygInvoiceItem.setFPHXZ("0");
                taygInvoiceItem.setSPBM("3040502020200000000");
                taygInvoiceItem.setZXBM("");
                taygInvoiceItem.setYHZCBS("0");
                taygInvoiceItem.setLSLBS("");
                taygInvoiceItem.setZZSTSGL("");
                taygInvoiceItem.setXMMC("停车费");
                taygInvoiceItem.setGGXH("");
                taygInvoiceItem.setDW("");
                taygInvoiceItem.setXMSL("1");
                DecimalFormat decimalFormat = new DecimalFormat("#,##0.00");
                taygInvoiceItem.setXMDJ(decimalFormat.format(amount - se));//项目单价
                taygInvoiceItem.setXMJE(decimalFormat.format(amount - se));
                taygInvoiceItem.setSL("0.05");
                taygInvoiceItem.setSE(decimalFormat.format(se));
                taygInvoiceItem.setBY1("");
                taygInvoiceItem.setBY2("");
                taygInvoiceItem.setBY3("");
                taygInvoiceItem.setBY4("");
                taygInvoiceItem.setBY5("");
                taygInvoiceItems.add(taygInvoiceItem);

                var taygInvoiceModel = new TaygInvoiceFullModel.TaygInvoiceModel();
                taygInvoiceModel.setFpqqlsh(syncModel.getOrderNo());
                taygInvoiceModel.setBmbBbh(syncModel.getVersion());
                taygInvoiceModel.setZsfs("0");
                taygInvoiceModel.setKplx("0");
                taygInvoiceModel.setXsfNsrsbh(syncModel.getNsrsbh());
                taygInvoiceModel.setXsfMc(_dicXSF_MC.get(pKey));
                taygInvoiceModel.setXsfDzdh(_dicXSF_DZDH.get(pKey));
                taygInvoiceModel.setXsfYhzh(_dicXSF_YHZH.get(pKey));
                taygInvoiceModel.setGmfNsrsbh(syncModel.getGmfNsrsbh());
                taygInvoiceModel.setGmfMc(syncModel.getHead());
                taygInvoiceModel.setGmfDzdh(syncModel.getGmfDzdh());
                taygInvoiceModel.setGmfYhzh(syncModel.getGmfYhzh());
                taygInvoiceModel.setGmfSjh(syncModel.getPhone());
                taygInvoiceModel.setGmfDzyx(syncModel.getEmail());
                taygInvoiceModel.setFptZh(syncModel.getFptAccount());
                taygInvoiceModel.setWxOpenid(syncModel.getOpenId());
                taygInvoiceModel.setKpr("林云琪");
                taygInvoiceModel.setSkr("许金金");
                taygInvoiceModel.setFhr("方东全");
                taygInvoiceModel.setYfpDm("");
                taygInvoiceModel.setYfpHm("");
                taygInvoiceModel.setJshj(BigDecimal.valueOf(amount));
                taygInvoiceModel.setHjje(decimalFormat.format(amount - se));
                taygInvoiceModel.setHjse(decimalFormat.format(se));
                taygInvoiceModel.setKce("");
                taygInvoiceModel.setBz("");
                taygInvoiceModel.setHylx("0");
                taygInvoiceModel.setBy1("");
                taygInvoiceModel.setBy2("");
                taygInvoiceModel.setBy3("");
                taygInvoiceModel.setBy4("");
                taygInvoiceModel.setBy5("");
                taygInvoiceModel.setBy6("");
                taygInvoiceModel.setBy7("");
                taygInvoiceModel.setBy8("");
                taygInvoiceModel.setBy9("");
                taygInvoiceModel.setBy10("");
                TaygInvoiceFullModel.CommonFpkjXmxxs commonFpkjXmxxs = new TaygInvoiceFullModel.CommonFpkjXmxxs();
                commonFpkjXmxxs.setCommonFpkjXmxx(taygInvoiceItems);
                taygInvoiceModel.setCommonFpkjXmxxs(commonFpkjXmxxs);

                TaygInvoiceFullModel taygInvoiceFullModel = new TaygInvoiceFullModel();
                taygInvoiceFullModel.REQUEST_COMMON_FPKJ = taygInvoiceModel;

                String jsondata = JsonUtil.obj2String(taygInvoiceFullModel);
                String appid = _dicAppID.get(pKey);
                String interfaceCode = "DFXJ1001";
                String interfaceId = "";
                String AesKey = _dicAppKey.get(pKey);
                String requestCode = "DZFPQZ";
                LocalDateTime now = LocalDateTime.now();
                String requestTime = LocalDateTimeUtil.formatNormal(now);
                String responseCode = "DS";
                String dataExchangeId = responseCode + interfaceCode
                        + LocalDateTimeUtil.format(now, DatePattern.PURE_DATE_PATTERN) +
                        LocalDateTimeUtil.format(now, "HHmmssSSS");
                var content = CryptoUtil.strToBase64(jsondata);
                var md5content = CryptoUtil.strToMd5(content);
                // aes加密
                var aes_content = CryptoUtil.aesEncrypt(md5content, AesKey);

                var data = new TaygCreateInvoiceRequest(new TaygCreateInvoiceRequest.InterfaceStructure(
                        new TaygCreateInvoiceRequest.GlobalInfoStructure(appid, interfaceId, interfaceCode, requestCode, requestTime, responseCode, dataExchangeId),
                        new TaygCreateInvoiceRequest.ReturnStateInfoStructure("", ""),
                        new TaygCreateInvoiceRequest.DataInfoStructure(new TaygCreateInvoiceRequest.DataDescriptionStructure("0"), content, aes_content)
                ));
                String postParam = JsonUtil.obj2String(data);

                AnyResponse ret = trdMallcardClient.AnyMallCard(new AnyRequest("CreateNotifyBill", new ArrayList<>() {{
                    add(postParam);
                }}, 11108));
                if (ret.getCode() != 1) {
                    retXml = MessageFormat.format(retXml, 5, ret.getMessage());
                } else {
                    var invoice_res = ret.getFormatData(TaygCreateInvoiceResponse.class);
                    if (invoice_res != null) {
                        if (invoice_res.returnCode.equals("0000")
                                && invoice_res.returnMessage.contains("此发票已经开具过")) {
                            retXml = MessageFormat.format(retXml, 0, invoice_res.returnMessage);
                        } else {
                            retXml = MessageFormat.format(retXml, invoice_res.returnCode, invoice_res.returnMessage);
                        }
                    } else
                        retXml = MessageFormat.format(retXml, 1, ret.getMessage() + "开票失败");
                }
                return BaseResultUtil.success(retXml);
            }
        } catch (Exception ex) {
            retXml = MessageFormat.format(retXml, 3, ex.getMessage());
        }
        return BaseResultUtil.success(retXml);
    }

    public static String convertXmlNodesToLowercase(String xmlString)
            throws JDOMException, IOException {
        xmlString = xmlString.replaceAll("<!--\\[CDATA\\[", "")
                .replaceAll("\\]\\]-->", "");
        // 使用SAXBuilder来解析XML字符串
        SAXBuilder saxBuilder = new SAXBuilder();
        Document document = saxBuilder.build(new StringReader(xmlString));

        // 获取根元素
        Element rootElement = document.getRootElement();

        // 转换所有节点名称为小写
        convertElementNameToLowercase(rootElement);

        // 将修改后的Document转换回字符串
        XMLOutputter xmlOutputter = new XMLOutputter(Format.getPrettyFormat());
        return xmlOutputter.outputString(document);
    }

    private static void convertElementNameToLowercase(Element element) {
        // 将当前节点名称转换为小写
        element.setName(element.getName().toLowerCase());

        // 递归处理所有子元素
        List<Element> children = element.getChildren();
        for (Element child : children) {
            convertElementNameToLowercase(child);
        }
    }


    //endregion

    /**
     * 开票回调
     *
     * @param request
     * @return
     */
    public OpenInvoiceNotifyResponse openInvoiceNotify(OpenInvoiceNotifyRequest request) {
        if (StringUtils.isBlank(request.invguid) && StringUtils.isBlank(request.orderNo)) {
            return new OpenInvoiceNotifyResponse(0, "无效的发票");
        }
        InvoiceOrder order = null;
        if (StringUtils.isNotBlank(request.invguid)) {
            order = invoiceOrderRepository.get(Criteria.where("InvoiceID").is(request.invguid));
        }
        if (StringUtils.isNotBlank(request.orderNo)) {
            order = invoiceOrderRepository.get(Criteria.where("InvoiceOrderNo").is(request.orderNo));
        }
        if (order == null) {
            return new OpenInvoiceNotifyResponse(0, "无效的开票申请");
        }

        if (order.getPlatform() == 8) {
            request.status = "2";
            request.fileType = 2;
            request.url = request.pdfUrl;
        }
        if (request.status.equals("2")) {
            addOrderLog(order, OrderLogEventEnum.InvoiceSuccess, "", "第三方回写状态");
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
            InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
            invoiceDetailModel.setInvoiceNo(request.fphm);
            invoiceDetailModel.setInvoiceCode(request.fpdm);
            invoiceDetailModel.setDrawerID(request.kprId);
            order.setInvoiceDetail(invoiceDetailModel);
            order.setInvoiceUrl(request.url);
            order.setHasInvoiceUrl(true);
            if (request.fileType == 2)//上传
            {
                var ret = fileUploadService.uploadPdfToOss(order);
                if (ret.getKey()) {
                    order.setInvoiceUrl(ret.getValue());
                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, ret.getValue(),
                            "上传发票文件");
                } else {
                    order.setHasInvoiceUrl(false);
                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail, ret.getValue(),
                            "上传发票文件");
                }
            }
            // 更新订单
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            stringObjectMap.put("InvoiceDetail", order.getInvoiceDetail());
            stringObjectMap.put("InvoiceUrl", order.getInvoiceUrl());
            stringObjectMap.put("HasInvoiceUrl", order.isHasInvoiceUrl());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        } else {
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceFail, request.reson,
                    "第三方回写状态");
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                new InvoiceOrderStatusChangeModel(order));

        return new OpenInvoiceNotifyResponse(1, "成功");
    }

    /**
     * 用户插卡授权回调
     *
     * @param request
     * @return
     */
    public BaseResult wxAuth(WxAuthRequest request) {
        if (StringUtils.isBlank(request.InvoiceOrderNo)) {
            return BaseResultUtil.fail("开票单号有误");
        }
        var order = invoiceOrderRepository.get(Criteria.where("InvoiceOrderNo").is(request.InvoiceOrderNo));
        if (order == null) {
            return BaseResultUtil.fail(1007, "无对应开票单");
        }

        Map<String, Object> stringObjectMap = new HashMap<>();
        stringObjectMap.put("WxCardStatus", request.AuthStatus == 1 ?
                WeChatCardStatusEnum.InsertingCard : WeChatCardStatusEnum.UnAuth);
        invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);

        // 记录日志
        addOrderLog(order, request.AuthStatus == 1 ? OrderLogEventEnum.WxAuthSuccess : OrderLogEventEnum.WxAuthFail, "",
                "授权状态订阅服务");
        return BaseResultUtil.success();
    }

    /**
     * 票通开票回调
     *
     * @param request
     * @return
     */
    public PTRegisterNotifyResult invoiceNotify(PtCommonRequest request) {
        var result = trdMallcardClient.AnyMallCard(new AnyRequest("InvoiceNotify",
                new ArrayList<>() {{
                    add(JsonUtil.obj2String(request));
                }}, 701));
        PTInvoiceNotifyModel invoiceNotify = result.getFormatData(PTInvoiceNotifyModel.class);
        if (result.getCode() != 1 || invoiceNotify == null) {
            return new PTRegisterNotifyResult("9999", "发票数据解析失败");
        }
        var order = invoiceOrderRepository.get(Criteria.where("InvoiceID")
                .is(invoiceNotify.content.invoiceReqSerialNo)
                .and("SalesTaxNo").is(invoiceNotify.content.taxpayerNum));

        if (order == null) {
            return new PTRegisterNotifyResult("9999", "无对应开票单");
        }
        if (!invoiceNotify.issuccess) {
            // 不成功，如果是指定的状态码，则为开票中
            if (invoiceNotify.content != null && invoiceNotify.content.code.equals("3999")) {
                // 记录日志
                addOrderLog(order, OrderLogEventEnum.Opening, invoiceNotify.msg,
                        "第三方回写状态");
                return invoiceNotify.res;
            }
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceFail, invoiceNotify.msg,
                    "第三方回写状态");
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        } else {
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceSuccess, "",
                    "第三方回写状态");
            InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
            invoiceDetailModel.setInvoiceNo(invoiceNotify.content.invoiceNo);
            invoiceDetailModel.setInvoiceCode(invoiceNotify.content.invoiceCode);
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            stringObjectMap.put("InvoiceDetail", invoiceDetailModel);
            stringObjectMap.put("HasInvoiceUrl", false);
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                new InvoiceOrderStatusChangeModel(order));

        return invoiceNotify.res;
    }

    public JDCInvoiceNotifyResponse invoiceJDCNotify(JDCInvoiceNotifyRequest request) {
        if (StringUtils.isBlank(request.data)) {
            return new JDCInvoiceNotifyResponse("9999", "无效的发票信息");
        }
        byte[] decodedBytes = Base64.getDecoder().decode(request.data);
        String decodedString = new String(decodedBytes, StandardCharsets.UTF_8);
        JDCInvoiceNotifyRequest.JDCInvoiceDetail jdcInvoiceDetail = JsonUtil.string2Obj(decodedString, JDCInvoiceNotifyRequest.JDCInvoiceDetail.class);
        var order = invoiceOrderRepository.get(Criteria.where("InvoiceID")
                .is(jdcInvoiceDetail.serialNo)
                .and("SalesTaxNo").is(jdcInvoiceDetail.sellerTaxpayerId));
        if (order == null) {
            return new JDCInvoiceNotifyResponse("9999", "无对应开票单");
        }
        if (request.returnCode != "0") {
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceFail, request.returnMsg,
                    "第三方回写状态");
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        } else {
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceSuccess, "",
                    "第三方回写状态");
            InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
            invoiceDetailModel.setInvoiceNo(jdcInvoiceDetail.invoiceNum);
            invoiceDetailModel.setInvoiceCode(jdcInvoiceDetail.invoiceCode);
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            stringObjectMap.put("InvoiceDetail", invoiceDetailModel);
            order.setHasInvoiceUrl(false);
            if (StringUtils.isNotBlank(jdcInvoiceDetail.invoiceFileUrl)) {
                order.setInvoiceUrl(jdcInvoiceDetail.invoiceFileUrl);
                AbstractMap.SimpleEntry<Boolean, String> ret = fileUploadService.uploadPdfToOss(order);
                if (ret.getKey()) {
                    order.setInvoiceUrl(ret.getValue());
                    order.setHasInvoiceUrl(true);

                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, ret.getValue(),
                            "上传发票文件");
                } else {
                    order.setHasInvoiceUrl(false);
                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail, ret.getValue(),
                            "上传发票文件");
                }
            }
            stringObjectMap.put("InvoiceUrl", order.getInvoiceUrl());
            stringObjectMap.put("HasInvoiceUrl", order.isHasInvoiceUrl());
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }

        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                new InvoiceOrderStatusChangeModel(order));

        return new JDCInvoiceNotifyResponse("0", "", true);
    }

    public InvoicePYTNotifyResponse invoicePYTNotify(InvoicePYTNotifyRequest request) {
        if (request == null || request.invoiceMain == null) {
            return new InvoicePYTNotifyResponse("1", "无效的开票参数");
        }
        var order = invoiceOrderRepository.get(Criteria.where("InvoiceID")
                .is(request.invoiceMain.salesbillNo)
                .and("SalesTaxNo").is(request.invoiceMain.sellerTaxNo)
                .and("Platform").is(25));
        if (order == null) {
            return new InvoicePYTNotifyResponse("1", "无对应开票单");
        }
        if (order.getInvoiceStatus() == InvoiceStatusEnum.InvoiceSuccess && order.isHasInvoiceUrl()) {
            return new InvoicePYTNotifyResponse("1", "");
        }
        if (request.invoiceMain.status == 0) {//作废
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceFail, "该发票已作废",
                    "第三方回写状态");
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        } else if (request.invoiceMain.redFlag == 5) {//红冲
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceFail, "该发票已红冲",
                    "第三方回写状态");
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        } else {
            // 记录日志
            addOrderLog(order, OrderLogEventEnum.InvoiceSuccess, "",
                    "第三方回写状态");
            InvoiceDetailModel invoiceDetailModel = new InvoiceDetailModel();
            invoiceDetailModel.setInvoiceNo(request.invoiceMain.invoiceNo);
            invoiceDetailModel.setInvoiceCode(request.invoiceMain.invoiceCode);
            Map<String, Object> stringObjectMap = new HashMap<>();
            order.setInvoiceStatus(InvoiceStatusEnum.InvoiceSuccess);
            stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());

            stringObjectMap.put("InvoiceDetail", invoiceDetailModel);
            order.setHasInvoiceUrl(false);
            if (StringUtils.isNotBlank(request.invoiceMain.pdfPath)) {
                order.setInvoiceUrl(request.invoiceMain.pdfPath);
                AbstractMap.SimpleEntry<Boolean, String> ret = fileUploadService.uploadPdfToOss(order);
                if (ret.getKey()) {
                    order.setInvoiceUrl(ret.getValue());
                    order.setHasInvoiceUrl(true);

                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcSuccess, ret.getValue(),
                            "上传发票文件");
                } else {
                    order.setHasInvoiceUrl(false);
                    // 记录日志
                    addOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToMcFail, ret.getValue(),
                            "上传发票文件");
                    return new InvoicePYTNotifyResponse("0", ret.getValue());
                }
            }
            stringObjectMap.put("InvoiceUrl", order.getInvoiceUrl());
            stringObjectMap.put("HasInvoiceUrl", order.isHasInvoiceUrl());
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        // 此处发出事件
        rabbitMQClient.sendMessage("invoice.orderstatus.change",
                new InvoiceOrderStatusChangeModel(order));

        return new InvoicePYTNotifyResponse("1", "");
    }

    public InvoicePYTNotifyResponse invoicePYTCancel(InvoicePYTCancelRequest request) {
        if (request == null || request.main == null || request.main.size() == 0) {
            return new InvoicePYTNotifyResponse("1", "无效的开票参数");
        }
        for (InvoicePYTCancelRequest.InvoiceMainCancelModel item : request.main) {
            if (StringUtils.isNotBlank(item.processRemark) && item.processRemark.equals("作废成功")) {
                // 订单
                var order = invoiceOrderRepository.get(Criteria.where("InvoiceID").is(item.salesbillNo)
                        .and("InvoiceStatus").is(InvoiceStatusEnum.InvoiceOpening)
                        .and("Platform").is(25));
                if (order == null) {
                    return new InvoicePYTNotifyResponse("1", "无对应开票单");
                }
                if (order.getInvoiceStatus() == InvoiceStatusEnum.InvoiceSuccess
                        && order.isHasInvoiceUrl()) {
                    return new InvoicePYTNotifyResponse("1", "");
                }
                // 记录日志
                addOrderLog(order, OrderLogEventEnum.InvoiceFail, "该发票已作废",
                        "第三方回写状态");
                Map<String, Object> stringObjectMap = new HashMap<>();
                order.setInvoiceStatus(InvoiceStatusEnum.InvoiceFail);
                stringObjectMap.put("InvoiceStatus", order.getInvoiceStatus());
                invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
                // 此处发出事件
                rabbitMQClient.sendMessage("invoice.orderstatus.change",
                        new InvoiceOrderStatusChangeModel(order));
            }
        }
        return new InvoicePYTNotifyResponse("1", "");
    }

    public BaseResult invoiceOrderDeal(QueryInvoiceStatusRequest request) {
        // 订单
        var order = invoiceOrderRepository.get(Criteria.where("InvoiceOrderNo").is(request.InvoiceOrderNo)
                .and("InvoiceStatus").is(InvoiceStatusEnum.InvoiceSuccess));
        if (order != null) {
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceOpening);
            stringObjectMap.put("RetryCount", 2);
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        return BaseResultUtil.success();
    }

    public BaseResult OrdersDeal(OrdersDealRequest request) {
        if (request.Platform == 14) {
            var criteria = Criteria.where("Platform").is(request.Platform)
                    .and("InvoiceStatus").is(InvoiceStatusEnum.InvoiceOpening);
            var orderList = invoiceOrderRepository.getList(criteria);
            for (var order : orderList) {
                Map<String, Object> stringObjectMap = new HashMap<>();
                stringObjectMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceOpening);
                stringObjectMap.put("RetryCount", 2);
                if (StringUtils.isNotBlank(order.getInvoiceUrl())
                        && order.getInvoiceUrl().contains(".pdf")) {
                    stringObjectMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceSuccess);
                }
                if (StringUtils.isNotBlank(order.getEmail())) {
                    stringObjectMap.put("EmailStatus", EmailStatusEnum.BeenSent);
                }
                invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
            }
            return BaseResultUtil.success();
        }
        var criteria = Criteria.where("Platform").is(request.Platform)
                .and("InvoiceStatus").is(InvoiceStatusEnum.InvoiceSuccess);
        // 增加日期过滤
        if (StringUtils.isNotBlank(request.StartTime)
                && StringUtils.isNotBlank(request.EndTime)) {
            var startTime = MyStrUtil.parseDateTime(request.StartTime);
            var endTime = MyStrUtil.parseDateTime(request.EndTime);
            Criteria startTime1 = Criteria.where("InvoiceTime").gte(startTime); //申请时间 大于等于 搜索开始时间
            Criteria endTime1 = Criteria.where("InvoiceTime").lte(endTime); //申请时间 小于【等于】 搜索结束时间
            criteria.andOperator(startTime1, endTime1);
        } else {
            return BaseResultUtil.fail("参数有误");
        }
        var orderList = invoiceOrderRepository.getList(criteria);
        for (var order : orderList) {
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceOpening);
            stringObjectMap.put("RetryCount", 2);
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            if (StringUtils.isNotBlank(order.getInvoiceUrl()) && order.getInvoiceUrl().contains(".pdf")) {
                continue;
            }
            if (order.getEmailStatus() == EmailStatusEnum.BeenSent) {
                // 重新发送
                stringObjectMap.put("EmailStatus", EmailStatusEnum.ToBeSent);
            }
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        return BaseResultUtil.success();
    }

    public BaseResult RefreshInvoiceStatus(OrdersDealRequest request) {
        if(request.SrcInvoiceStatus == null)
            request.SrcInvoiceStatus = 2;
        InvoiceStatusEnum anEnum = CommonEnum.getEnum(request.SrcInvoiceStatus, InvoiceStatusEnum.class);
        var criteria = Criteria.where("Platform").is(request.Platform)
                .and("InvoiceStatus").is(anEnum);
        if(request.MallID>0)
        {
            criteria = criteria.and("MallID").in(request.MallID);
        }
        if(!CollectionUtil.isEmpty(request.SrcInvoiceOrderNos)){
            criteria = criteria.and("InvoiceOrderNo").in(request.SrcInvoiceOrderNos);
        }
        // 增加日期过滤
        if (StringUtils.isNotBlank(request.StartTime)
                && StringUtils.isNotBlank(request.EndTime)) {
            var startTime = MyStrUtil.parseDateTime(request.StartTime);
            var endTime = MyStrUtil.parseDateTime(request.EndTime);
            Criteria startTime1 = Criteria.where("CreateTime").gte(startTime); //申请时间 大于等于 搜索开始时间
            Criteria endTime1 = Criteria.where("CreateTime").lte(endTime); //申请时间 小于【等于】 搜索结束时间
            criteria.andOperator(startTime1, endTime1);
        } else {
            return BaseResultUtil.fail("参数有误");
        }
        var orderList = invoiceOrderRepository.getList(criteria);
        for (var order : orderList) {
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("InvoiceStatus", InvoiceStatusEnum.InvoiceOpening);
            stringObjectMap.put("RetryCount", 2);
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        return BaseResultUtil.success();
    }

    public BaseResult RefreshPTPDFFile() {
        var criteria = Criteria.where("Platform").in(2, 23).and("InvoiceStatus").is(3)
                .and("HasInvoiceUrl").is(false)
                .and("InvoiceTime").gte(LocalDateTime.now().minusDays(5));
        var orderList = invoiceOrderRepository.getList(criteria);
        for (var order : orderList) {
            Map<String, Object> stringObjectMap = new HashMap<>();
            stringObjectMap.put("RetryCount", 1);
            stringObjectMap.put("InvoiceTime", LocalDateTime.now());
            invoiceOrderRepository.updateFieldsById(order.getId(), stringObjectMap);
        }
        return BaseResultUtil.success();
    }

    public BaseResult InitLastUpdateTime() {
        CompletableFuture.runAsync(()->{
            var minId = 0L;
            while (minId>=0)
            {
                Query query = new Query(Criteria.where(DBConst.ID).gt(minId));
                // 通过数量按批次处理
                query.limit(1000).with(Sort.by(Sort.Direction.ASC, "_id"));
                List<InvoiceOrder> orderList = invoiceOrderRepository.getList(query);
                if(orderList.stream().count()==0||orderList.stream().count()<1000){
                    minId = -1;
                }
                else
                {
                    var ids = orderList.stream()
                            .map(InvoiceOrder::getId).collect(Collectors.toList());
                    minId = ids.stream().max(Comparator.comparingLong(e->e)).get();
                    // 更新时间
                    Query oQuery = new Query(Criteria.where(DBConst.ID).in(ids));
                    Update oUpdate = new Update();
                    oUpdate.set("LastUpdateTime", LocalDateTime.now());
                    invoiceOrderRepository.updateMany(oQuery,oUpdate);
                }
                // 根据mallid分组
                if(CollectionUtil.isNotEmpty(orderList)){
                    Map<Long, List<InvoiceOrder>> groupByMids = orderList.stream().collect(Collectors.groupingBy(InvoiceOrder::getMallID));
                    groupByMids.forEach((mid,orders)->{
                        var orderIds = orders.stream()
                                .map(InvoiceOrder::getId).collect(Collectors.toList());
                        // 更新日志表
                        Query logQuery = new Query(Criteria.where("OrderID").in(orderIds));
                        Update update = new Update();
                        update.set("MallID",mid);
                        invoiceOrderLogRepository.updateMany(logQuery,update);
                    });
                }
            }
        });
        return BaseResultUtil.success();
    }
}
