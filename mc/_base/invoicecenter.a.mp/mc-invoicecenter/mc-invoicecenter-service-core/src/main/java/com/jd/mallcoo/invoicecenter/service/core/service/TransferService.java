package com.jd.mallcoo.invoicecenter.service.core.service;

import com.jd.mallcoo.invoicecenter.common.enums.*;
import com.jd.mallcoo.invoicecenter.common.utils.JsonUtil;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceConfig;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.WeChatCardDetail;
import com.jd.mallcoo.invoicecenter.pojo.mongo.model.WxInvoiceConfig;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.service.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.service.contract.dto.WxInvoiceInsertModel;
import com.jd.mallcoo.invoicecenter.service.contract.dto.WxInvoiceTemplateModel;
import com.jd.mallcoo.invoicecenter.service.contract.request.MailSendResultRequest;
import com.jd.mallcoo.invoicecenter.service.contract.response.UploadImageResponse;
import com.jd.mallcoo.invoicecenter.service.contract.response.UploadPdfResponse;
import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseAliAPIResponse;
import com.jd.mallcoo.invoicecenter.service.core.client.base.BaseWXAPIResponse;
import com.jd.mallcoo.invoicecenter.service.core.client.mall.MallClient;
import com.jd.mallcoo.invoicecenter.service.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.invoicecenter.service.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.invoicecenter.service.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.invoicecenter.service.core.client.op.OpServiceClient;
import com.jd.mallcoo.invoicecenter.service.core.client.op.dto.*;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.TrdAnyClient;
import com.jd.mallcoo.invoicecenter.service.core.client.thirdapi.dto.base.*;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceConfigRepository;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceOrderLogRepository;
import com.jd.mallcoo.invoicecenter.service.core.mongo.InvoiceOrderRepository;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.sql.Array;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.UUID;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:09
 * @desc : 发送邮件、微信插卡、上传文件
 */
@Service
public class TransferService {
    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private TrdAnyClient trdAnyClient;
    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;
    @Autowired
    private OpServiceClient opServiceClient;
    @Autowired
    private InvoiceConfigRepository invoiceConfigRepository;

    @Autowired
    private FileUploadService fileUploadService;

    /**
     * 添加日志
     *
     * @param order
     * @param evt
     * @param thirdLog
     * @param op
     */
    public void AddInvoiceOrderLog(InvoiceOrder order, OrderLogEventEnum evt, String thirdLog, String op) {
        var log = new InvoiceOrderLog();
        log.setOrderID(order.getId());
        log.setMallID(order.getMallID());
        log.setOrderNo(order.getInvoiceOrderNo());
        log.setOrderTime(LocalDateTime.now());
        log.setLogEvent(evt);
        log.setInterfaceLog(thirdLog);
        log.setLogMsg(evt.getDesc());
        log.setLogTime(LocalDateTime.now());
        if (StringUtils.isNotBlank(op)) {
            log.setOperator(op + "(tsp)");
        }
        invoiceOrderLogRepository.save(log);
    }

    //region 发送邮件
    public void sendEmail(InvoiceOrder invoiceOrder) {
        ResponseModel<MallInfoModel> mallInfo = mallClient.GetMallInfo(
                new GetMallInfoRequest(invoiceOrder.getMallID()));
        var emailContent = procEmailContent(mallInfo.getData().MallName, invoiceOrder.getInvoiceUrl());
        try {
            ApiResult sendEmailRes = trdAnyClient.Any(new AnyHttpRequest(10000L, "SendEmailV2", Stream.of(emailContent, "1",
                    mallInfo.getData().MallName + "电子发票",
                    invoiceOrder.getEmail(), invoiceOrder.getInvoiceOrderNo()).collect(Collectors.toList())));
            var errmsg = sendEmailRes.getMessage();
            if (sendEmailRes.getCode() == 1) {
                var mb_res = sendEmailRes.getFormatData(AnyInvokeBaseModel.class);
                errmsg = mb_res.getExceptionMessage();
                if (mb_res.getSuccess()) {
                    // 发送成功
                    invoiceOrder.setEmailStatus(EmailStatusEnum.BeenSent);
                    AddInvoiceOrderLog(invoiceOrder, OrderLogEventEnum.SendEmailSuccess, invoiceOrder.getEmail(), "发送邮件服务");
                }
                else if(StringUtils.isNotBlank(errmsg)
                        && errmsg.contains("自动重试"))
                {
                    invoiceOrder.setEmailStatus(EmailStatusEnum.Sending);
                    AddInvoiceOrderLog(invoiceOrder, OrderLogEventEnum.SendEmailing,invoiceOrder.getEmail()+"重试发送中，请稍后查看结果",  "发送邮件服务");
                }
            }
            if(invoiceOrder.getEmailStatus() == EmailStatusEnum.ToBeSent){
                invoiceOrder.setEmailStatus(EmailStatusEnum.SendFail);
                AddInvoiceOrderLog(invoiceOrder, OrderLogEventEnum.SendEmailFail,errmsg,  "发送邮件服务");
            }
        } catch (Exception ex) {
            invoiceOrder.setEmailStatus(EmailStatusEnum.SendFail);
            AddInvoiceOrderLog(invoiceOrder, OrderLogEventEnum.SendEmailFail, ex.getMessage(), "发送邮件服务");
        }
        invoiceOrderRepository.updateSendEmailStatus(invoiceOrder);
    }

    private String procEmailContent(String mallName, String InvoiceUrl) {
        StringBuilder mailBody = new StringBuilder();
        mailBody.append("<p style='text-align: center;'><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 32px;'>您申请的电子发票已开出</span></p>");
        mailBody.append("<p style='text-align: center;'><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 15px;'>请点击下方链接查看并核对发票明细</span><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 16px;'><br/></span></p>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span></p>");
        mailBody.append("<hr/><span style='font-size: 20px;font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: 30px; background-color: rgb(255, 255, 255);'>尊敬的" + mallName + "用户:</span>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>感谢您使用" + mallName + "开票业务，查看发票对应的开票内容请单击下方“点我查看/下载发票”。</span></p><br/>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + InvoiceUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载发票</a></span></p>");
        return mailBody.toString();
    }

    public BaseResult timedSend() {
        var cri = Criteria.where("InvoiceStatus").is(InvoiceStatusEnum.InvoiceSuccess.getCode())
                .and("EmailStatus").is(EmailStatusEnum.ToBeSent.getCode())
                .and("HasInvoiceUrl").is(true);
        Query query = new Query(cri);
        query.limit(15).with(Sort.by(Sort.Direction.DESC, "InvoiceTime"));
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList == null || orderList.stream().count() == 0) {
            return BaseResultUtil.success();
        }
        for (InvoiceOrder order : orderList) {
            sendEmail(order);
        }
        return BaseResultUtil.success();
    }

    /**
     * 更新邮件发送状态
     *
     * @param request
     * @return
     */
    public BaseResult updateEmailStatus(MailSendResultRequest request) {
        if (StringUtils.isBlank(request.getOrderNo())) {
            return BaseResultUtil.fail("来源单号为空");
        }
        // 非发票订单
        if (!request.getOrderNo().toLowerCase().startsWith("inv"))
            return BaseResultUtil.success("非发票订单");
        InvoiceOrder invoiceOrder = invoiceOrderRepository.get(Criteria.where("InvoiceOrderNo").is(request.getOrderNo()));
        if (invoiceOrder == null) {
            return BaseResultUtil.fail("来源订单不存在");
        }
        if (invoiceOrder.getEmailStatus() == EmailStatusEnum.BeenSent) {
            return BaseResultUtil.success("发送成功");
        }
        if (invoiceOrder.getEmailStatus() == EmailStatusEnum.SendFail) {
            return BaseResultUtil.success("发送失败");
        }
        invoiceOrder.setEmailStatus(request.isSendSuccess() ? EmailStatusEnum.BeenSent : EmailStatusEnum.SendFail);
        invoiceOrderRepository.updateSendEmailStatus(invoiceOrder);

        AddInvoiceOrderLog(invoiceOrder,
                invoiceOrder.getEmailStatus() == EmailStatusEnum.BeenSent
                        ? OrderLogEventEnum.SendEmailSuccess : OrderLogEventEnum.SendEmailFail,
                request.getErrMsg(), "邮件发送结果通知");
        return BaseResultUtil.success();
    }
    //endregion

    //region 插卡服务
    public BaseResult timedInsertCard() {
        var currentNow = LocalDateTime.now();
        var cri = Criteria.where("InvoiceStatus").is(InvoiceStatusEnum.InvoiceSuccess.getCode())
                .andOperator(Criteria.where("InvoiceTime").gte(currentNow.minusMonths(2)).lt(currentNow))
                .orOperator(Criteria.where("WxCardStatus").is(WeChatCardStatusEnum.InsertingCard), Criteria.where("AliCardStatus").is(AliCardStatusEnum.InsertingCard));
        Query query = new Query(cri);
        query.limit(30).with(Sort.by(Sort.Direction.DESC, "InvoiceTime"));
        var orderList = invoiceOrderRepository.getList(query);
        if (orderList == null || orderList.stream().count() == 0) {
            return BaseResultUtil.success();
        }
        for (InvoiceOrder order : orderList) {
            if (StringUtils.isNotBlank(order.getInvoiceUrl())) {
                // 开票配置
                var invoiceConfig = invoiceConfigRepository.getInvoiceConfig(order.getMallID(), order.getBusinessType(), order.getBusinessNumber());
                if (invoiceConfig == null) {
                    // 无效的开票配置
                    continue;
                }
                // 更新开票配置信息
                var updateFields = new HashMap<String, Object>();

                if (order.getWxCardStatus() == WeChatCardStatusEnum.InsertingCard) {
                    // 微信插卡
                    var result = weChatCard(order, invoiceConfig);
                    updateFields.put("WxCardStatus", result.getCode() == 1 ? WeChatCardStatusEnum.InsertedCard : WeChatCardStatusEnum.InsertFail);
                    updateFields.put("WxCardDetail", order.getWxCardDetail());
                } else if (order.getAliCardStatus() == AliCardStatusEnum.InsertingCard && order.getAliCardDetail() != null && StringUtils.isNotBlank(order.getAliCardDetail().getUserID())) {
                    //支付宝插卡
                    var result = aliCard(order, invoiceConfig);
                    updateFields.put("AliCardStatus", result.getCode() == 1 ? AliCardStatusEnum.InsertedCard : AliCardStatusEnum.InsertFail);
                }
                invoiceOrderRepository.updateFieldsById(order.getId(), updateFields);
            }
        }
        return BaseResultUtil.success();
    }

    public BaseResult weChatCard(InvoiceOrder order, InvoiceConfig config) {
        var mallid = order.getMallID();
        if (order.getBusinessType() == 8)// 商圈收付通
            mallid = 10000;
        try {
            BaseWXAPIResponse<String> appIDRes = opServiceClient.GetMPAppID(new MPConfigRequest(mallid, 1));
            if (appIDRes.getCode() != 1) {
                return BaseResultUtil.fail(appIDRes.getCode(), appIDRes.getMessage());
            }
            BaseWXAPIResponse<String> accessTokenRes = opServiceClient.GetAccessToken(new AccessTokenRequest(mallid));
            if (accessTokenRes.getCode() != 1) {
                return BaseResultUtil.fail(accessTokenRes.getCode(), accessTokenRes.getMessage());
            }
            var accessToken = accessTokenRes.getData();

            if (config.getWxInvoiceConfig() == null || !config.getWxInvoiceConfig().getAppID().equals(appIDRes.getData())) {
                WxInvoiceConfig wxInvoiceConfig = new WxInvoiceConfig();
                wxInvoiceConfig.setAppID(appIDRes.getData());
                config.setWxInvoiceConfig(wxInvoiceConfig);
            }
            // 判断微信开票平台标识
            if (StringUtils.isBlank(config.getWxInvoiceConfig().getS_pappid())) {
                ApiResult getS_pappid = trdAnyClient.Any(new AnyHttpRequest(888L,
                        "GetS_pappid", new ArrayList<>() {{
                    add(accessToken);
                }}));
                if (getS_pappid.getCode() != 1) {
                    return BaseResultUtil.fail(getS_pappid.getMessage());
                }
                var s_pappidRes = JsonUtil.string2Obj(getS_pappid.getFormatData(AnyInvokeBaseModel.class).getResponse(), S_pappidResModel.class);
                if (s_pappidRes.errcode != 0) {
                    AddInvoiceOrderLog(order, OrderLogEventEnum.GetWxInvoiceS_PappidFail, getS_pappid.getData(), "发票插卡服务");
                    return BaseResultUtil.fail(s_pappidRes.errmsg);
                }
                config.getWxInvoiceConfig().setS_pappid(s_pappidRes.invoice_url.substring(s_pappidRes.invoice_url.indexOf("s_pappid=") + 9));
            }
            if (!config.getWxInvoiceConfig().isSetContract()) {
                var ips = "{\"contact\":{\"time_out\":3600,\"phone\":\"" + config.getSalesTaxPhone() + "\"}}";
                ApiResult contract_Res = trdAnyClient.Any(new AnyHttpRequest(888L,
                        "SetBizattr", new ArrayList<>() {{
                    add(accessToken);
                    add(ips);
                }}));
                if (contract_Res.getCode() != 1) {
                    AddInvoiceOrderLog(order, OrderLogEventEnum.SetWxContractFail, JsonUtil.obj2String(contract_Res), "发票插卡服务");
                    return BaseResultUtil.fail(contract_Res.getMessage());
                }
                config.getWxInvoiceConfig().setSetContract(true);
            }
            UploadPdfResponse uploadPdfRes = fileUploadService.uploadMediaToWx("https://api.weixin.qq.com/card/invoice/platform/setpdf?access_token=" + accessToken, order.getInvoiceUrl(),
                    "application/pdf", "pdf", UploadPdfResponse.class);
            var s_media_id = "";
            if (uploadPdfRes.errcode == 0)//成功
            {
                AddInvoiceOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToWxSuccess, uploadPdfRes.s_media_id, "上传发票至微信服务器服务");
                // 文件ID
                s_media_id = uploadPdfRes.s_media_id;
            } else {
                AddInvoiceOrderLog(order, OrderLogEventEnum.UploadInvoicPDFToWxFail, JsonUtil.obj2String(uploadPdfRes), "上传发票至微信服务器服务");
                return BaseResultUtil.fail(uploadPdfRes.errmsg);
            }

            // 创建开票模板ID
            if (StringUtils.isBlank(config.getWxInvoiceConfig().getWxInvoiceTemplateID())) {
                ResponseModel<MallInfoModel> mallInfoRes = mallClient.GetMallInfo(new GetMallInfoRequest(mallid));
                if (mallInfoRes.getCode() == 0) {
                    return BaseResultUtil.fail(mallInfoRes.getMessage());
                }

                // 上传商家logo素材
                UploadImageResponse uploadImgRes = fileUploadService.uploadMediaToWx("https://api.weixin.qq.com/cgi-bin/media/uploadimg?access_token=" + accessToken, "http://i1.mallcoo.cn/sp_mall/55q3x3bf-ab6a-4cf7-b11b-3d001bec12e1.png",
                        "application/octet-stream", "media", UploadImageResponse.class);
                //
                if (StringUtils.isBlank(uploadImgRes.url) || (uploadImgRes.errcode != null && uploadImgRes.errcode != 0)) {
                    AddInvoiceOrderLog(order, OrderLogEventEnum.UploadLogoFail, JsonUtil.obj2String(uploadImgRes), "发票插卡服务");
                    return BaseResultUtil.fail(uploadImgRes.errmsg);
                }
                // 创建发票模板
                var template = new WxInvoiceTemplateModel();
                template.invoice_info = new WxInvoiceTemplateModel.InvoiceInfoModel(config.getSalesTaxName(),
                        "增值税普通发票", new WxInvoiceTemplateModel.TemplateBaseInfoModel(uploadImgRes.url, config.getSalesTaxShorter()));

                ApiResult createcard_res = trdAnyClient.Any(new AnyHttpRequest(888L,
                        "CreateCardTemplate", new ArrayList<>() {{
                    add(accessToken);
                    add(JsonUtil.obj2String(template));
                }}));
                if (createcard_res.getCode() != 1) {
                    return BaseResultUtil.fail(createcard_res.getMessage());
                }
                var cardRes = JsonUtil.string2Obj(createcard_res
                        .getFormatData(AnyInvokeBaseModel.class)
                        .getResponse(), TemplateResModel.class);
                if (cardRes.errcode != 0) {
                    AddInvoiceOrderLog(order, OrderLogEventEnum.CreateInvoiceTemplateFail, JsonUtil.obj2String(cardRes), "发票插卡服务");
                    return BaseResultUtil.fail(cardRes.errmsg);
                }
                config.getWxInvoiceConfig().setWxInvoiceTemplateID(cardRes.card_id);
            }
            // 更新开票配置信息
            var updateFields = new HashMap<String, Object>();
            updateFields.put("WxInvoiceConfig", config.getWxInvoiceConfig());
            invoiceConfigRepository.updateFieldsById(config.getId(), updateFields);
            // 插卡动作
            var fee_without_taxs = (int) (order.getProjectList().stream().mapToDouble(e -> e.getJe()).sum());
            var taxs = (int) (order.getProjectList().stream().mapToDouble(e -> e.getSe()).sum());
            // 执行微信插卡
            var wxInsertData = new WxInvoiceInsertModel();
            wxInsertData.appid = config.getWxInvoiceConfig().getAppID();
            wxInsertData.card_id = config.getWxInvoiceConfig().getWxInvoiceTemplateID();
            wxInsertData.order_id = order.getInvoiceOrderNo();

            var card_ext = new WxInvoiceInsertModel.CardExtModel();
            card_ext.nonce_str = UUID.randomUUID().toString().replaceAll("-", "");
            var user_card = new WxInvoiceInsertModel.WxUserCardModel();
            user_card.invoice_user_data = new WxInvoiceInsertModel.InvoiceUserDataModel();
            if (order.getInvoiceDetail() != null) {
                user_card.invoice_user_data.billing_no = order.getInvoiceDetail().getInvoiceCode();
                if (StringUtils.isBlank(user_card.invoice_user_data.billing_no)) {
                    user_card.invoice_user_data.billing_no = order.getInvoiceDetail().getInvoiceNo();
                }
                if (StringUtils.isNotBlank(user_card.invoice_user_data.billing_no)
                        && user_card.invoice_user_data.billing_no.length() != 20) {// 全电票
                    user_card.invoice_user_data.billing_code = order.getInvoiceDetail().getInvoiceNo();
                    user_card.invoice_user_data.check_code = order.getInvoiceDetail()
                            .getInvoiceCheckCode();
                }
            }
            user_card.invoice_user_data.fee = order.getInvoiceAmount();
            user_card.invoice_user_data.s_pdf_media_id = s_media_id;
            user_card.invoice_user_data.title = order.getPurchaser().getInvoiceTitle();
            user_card.invoice_user_data.billing_time = order.getInvoiceTime().toEpochSecond(ZoneOffset.UTC);
            user_card.invoice_user_data.fee_without_tax = fee_without_taxs;
            user_card.invoice_user_data.tax = taxs;
            user_card.invoice_user_data.buyer_number = order.getPurchaser().getTaxPayerNo();
            user_card.invoice_user_data.buyer_address_and_phone = order.getPurchaser().getAddress();
            user_card.invoice_user_data.buyer_bank_account = order.getPurchaser().getDepositBank() + "" + order.getPurchaser().getBankAccount();
            user_card.invoice_user_data.seller_number = order.getSalesTaxNo();
            user_card.invoice_user_data.seller_bank_account = order.getSalesTaxName();
            user_card.invoice_user_data.info = order.getProjectList().stream().map(e -> new WxInvoiceInsertModel.ProduceModel(e.getSpmc(), e.getSl(), (int) e.getDj(), e.getDw()))
                    .collect(Collectors.toList());
            card_ext.user_card = user_card;
            wxInsertData.card_ext = card_ext;
            // 执行插卡
            ApiResult insertcard_res = trdAnyClient.Any(new AnyHttpRequest(888L,
                    "InsertCard", new ArrayList<>() {{
                add(accessToken);
                add(JsonUtil.obj2String(wxInsertData));
            }}));
            if (insertcard_res.getCode() != 1) {
                return BaseResultUtil.fail(insertcard_res.getMessage());
            }
            var insertCardRes = JsonUtil.string2Obj(insertcard_res
                    .getFormatData(AnyInvokeBaseModel.class)
                    .getResponse(), InsertInvoiceResModel.class);
            if (insertCardRes.errcode != 0) {
                AddInvoiceOrderLog(order, OrderLogEventEnum.InsertInvoiceToWxFail,
                        JsonUtil.obj2String(insertCardRes), "发票插卡服务");
                return BaseResultUtil.fail(insertCardRes.errmsg);
            }
            WeChatCardDetail weChatCardDetail = new WeChatCardDetail();
            weChatCardDetail.setWxInvoiceID(config.getWxInvoiceConfig().getWxInvoiceTemplateID());
            weChatCardDetail.setWxInvoiceCode(insertCardRes.code);
            weChatCardDetail.setOpenID(insertCardRes.openid);
            order.setWxCardDetail(weChatCardDetail);
            AddInvoiceOrderLog(order, OrderLogEventEnum.InsertInvoiceToWxSuccess, JsonUtil.obj2String(insertCardRes), "发票插卡服务");
            return BaseResultUtil.success();
        } catch (Exception ex) {
            AddInvoiceOrderLog(order, OrderLogEventEnum.InsertInvoiceToWxFail,
                    ex.toString(), "发票插卡服务");
            return BaseResultUtil.fail(ex.getMessage());
        }
    }


    public BaseResult aliCard(InvoiceOrder order, InvoiceConfig invoiceConfig) {
        var param = "{\"m_short_name\":\"%s\",\"sub_m_short_name\":\"%s\",\"invoice_info\":{\"user_id\":\"%s\",\"out_invoice_id\":\"%s\",\"file_download_url\":\"%s\",\"file_download_type\":\"%s\"}}";
        var input = String.format(param, "2021002180678840", "2021002180678840", order.getAliCardDetail().getUserID(), order.getInvoiceOrderNo(),
                order.getInvoiceUrl(), invoiceConfig.getPlatform() != 10 ? "PDF" : "JPG");
        var mallid = order.getMallID();
        if (order.getBusinessType() == 8)
            mallid = 10000;

        AliRequest aliRequest = new AliRequest();
        aliRequest.BizContent = input;
        aliRequest.MallID = mallid;
        aliRequest.PlatForm = 2;
        BaseAliAPIResponse baseAliAPIResponse = opServiceClient.InvoiceSyncSimpleSend(aliRequest);

        order.setAliCardStatus(AliCardStatusEnum.InsertFail);
        // 更新
        AddInvoiceOrderLog(order, baseAliAPIResponse.Code == 1 ? OrderLogEventEnum.InsertInvoiceToAliPaySuccess : OrderLogEventEnum.InsertInvoiceToAliPayFail,
                baseAliAPIResponse.Body, "发票插卡服务");
        if (baseAliAPIResponse.Code == 1) {
            order.setAliCardStatus(AliCardStatusEnum.InsertedCard);
            return BaseResultUtil.success();
        }

        return BaseResultUtil.fail(baseAliAPIResponse.Body);
    }


    //endregion

}
