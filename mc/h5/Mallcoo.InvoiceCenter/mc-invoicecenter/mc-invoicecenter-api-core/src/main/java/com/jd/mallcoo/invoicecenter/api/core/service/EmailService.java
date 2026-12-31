package com.jd.mallcoo.invoicecenter.api.core.service;

import cn.hutool.db.sql.Order;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResult;
import com.jd.mallcoo.invoicecenter.api.contract.base.BaseResultUtil;
import com.jd.mallcoo.invoicecenter.api.contract.request.SendEmailRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.mall.MallClient;
import com.jd.mallcoo.invoicecenter.api.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.invoicecenter.api.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.TrdAnyClient;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyHttpRequest;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.AnyInvokeBaseModel;
import com.jd.mallcoo.invoicecenter.api.core.client.thirdapi.dto.base.ApiResult;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderLogRepository;
import com.jd.mallcoo.invoicecenter.api.core.repository.mongo.InvoiceOrderRepository;
import com.jd.mallcoo.invoicecenter.common.enums.OrderLogEventEnum;
import com.jd.mallcoo.invoicecenter.common.enums.SMSStatusEnum;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrder;
import com.jd.mallcoo.invoicecenter.pojo.mongo.InvoiceOrderLog;
import com.jd.mallcoo.invoicecenter.pojo.mongo.base.DBConst;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 16:09
 * @desc : 文件描述
 */
@Service
public class EmailService {
    @Autowired
    private InvoiceOrderRepository invoiceOrderRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private TrdAnyClient trdAnyClient;
    @Autowired
    private InvoiceOrderLogRepository invoiceOrderLogRepository;


    public BaseResult sendEmail(SendEmailRequest request) {
        InvoiceOrder invoiceOrder = invoiceOrderRepository.get(Criteria.where("MallID").is(request.getMallID())
                .and("InvoiceOrderNo").is(request.getInvoiceOrderNo()));
        if(invoiceOrder == null)
        {
            return BaseResultUtil.fail("开票订单无效");
        }
        if(!invoiceOrder.isHasInvoiceUrl()|| StringUtils.isBlank(invoiceOrder.getInvoiceUrl()))
        {
            return BaseResultUtil.fail("发票文件未生成");
        }
        if(StringUtils.isBlank(request.getEmail()))
        {
            return BaseResultUtil.fail("邮箱不能为空");
        }
        // 更新email状态
        invoiceOrderRepository.updateEmailStatus(invoiceOrder.getId(),SMSStatusEnum.Sending,
                request.getEmail());

        ResponseModel<MallInfoModel> mallInfo = mallClient.GetMallInfo(new GetMallInfoRequest(invoiceOrder.getMallID()));
        var emailContent = procEmailContent(mallInfo.getData().MallName,invoiceOrder.getInvoiceUrl());
        ApiResult sendEmailRes = trdAnyClient.Any(new AnyHttpRequest(10000L, "SendEmailV2",
                Stream.of(emailContent, "1", mallInfo.getData().MallName + "电子发票",
                        request.getEmail(),invoiceOrder.getInvoiceOrderNo()).collect(Collectors.toList())));
        if(sendEmailRes.getCode() == 1)
        {
            var mb_res = sendEmailRes.getFormatData(AnyInvokeBaseModel.class);
            if (mb_res.getSuccess()) {
                AddInvoiceOrderLog(invoiceOrder,OrderLogEventEnum.SendEmailSuccess,request.getEmail()+"发送成功","用户端发送");
                // 更新email状态
                invoiceOrderRepository.updateEmailStatus(invoiceOrder.getId(),SMSStatusEnum.BeenSent,
                        request.getEmail());
                return BaseResultUtil.success();
            }
            if(StringUtils.isNotBlank(mb_res.getExceptionMessage())
                    &&mb_res.getExceptionMessage().contains("自动重试")) {
                AddInvoiceOrderLog(invoiceOrder,OrderLogEventEnum.SendEmailing,request.getEmail()+"重试发送中，请稍后查看结果","用户端发送");
                // 更新email状态
                invoiceOrderRepository.updateEmailStatus(invoiceOrder.getId(),SMSStatusEnum.Sending,
                        request.getEmail());
                return BaseResultUtil.success();
            }
        }

        // 更新email状态
        invoiceOrderRepository.updateEmailStatus(invoiceOrder.getId(),SMSStatusEnum.SendFail,
                request.getEmail());
        var failMsg = "";
        if(StringUtils.isBlank(sendEmailRes.getData())){
            failMsg= sendEmailRes.getMessage();
        }
        else{
            var mb_res = sendEmailRes.getFormatData(AnyInvokeBaseModel.class);
            failMsg = mb_res.getExceptionMessage();
        }
        AddInvoiceOrderLog(invoiceOrder,OrderLogEventEnum.SendEmailFail,failMsg,"用户端发送");
        return BaseResultUtil.fail(failMsg);
    }

    private String procEmailContent(String mallName, String InvoiceUrl){
        StringBuilder mailBody = new StringBuilder();
        mailBody.append("<p style='text-align: center;'><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 32px;'>您申请的电子发票已开出</span></p>");
        mailBody.append("<p style='text-align: center;'><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 15px;'>请点击下方链接查看并核对发票明细</span><span style='font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 16px;'><br/></span></p>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span></p>");
        mailBody.append("<hr/><span style='font-size: 20px;font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: 30px; background-color: rgb(255, 255, 255);'>尊敬的" + mallName + "用户:</span>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-variant-numeric: normal; font-variant-east-asian: normal; font-weight: bold; line-height: normal; text-align: center; background-color: rgb(255, 255, 255); font-size: 18px;'></span><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'>感谢您使用" + mallName + "开票业务，查看发票对应的开票内容请单击下方“点我查看/下载发票”。</span></p><br/>");
        mailBody.append("<p><span style='color: rgb(51, 51, 51); font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; background-color: rgb(255, 255, 255);'><a href='" + InvoiceUrl + "' class='' style='font-family: 黑体; font-size: 14px; font-variant-numeric: normal; font-variant-east-asian: normal; line-height: normal; white-space: normal; background-color: rgb(255, 255, 255); text-decoration-line: none !important;'>点我查看/下载发票</a></span></p>");
        return mailBody.toString();
    }


    /// <summary>
    /// 添加日志
    /// </summary>
    /// <param name="order"></param>
    /// <param name="evt"></param>
    /// <param name="thirdLog"></param>
    /// <returns></returns>
    public void AddInvoiceOrderLog(InvoiceOrder order, OrderLogEventEnum evt, String errLog, String op) {
        var log = new InvoiceOrderLog();
        log.setOrderID(order.getId());
        log.setMallID(order.getMallID());
        log.setOrderNo(order.getInvoiceOrderNo());
        log.setOrderTime(LocalDateTime.now());
        log.setLogEvent(evt);
        log.setInterfaceLog(errLog);
        log.setLogMsg(evt.getDesc());
        log.setLogTime(LocalDateTime.now());
        if (StringUtils.isNotBlank(op)) {
            log.setOperator(op);
        }
        invoiceOrderLogRepository.save(log);
    }

}
