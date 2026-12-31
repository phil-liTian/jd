package com.jd.mallcoo.sms.center.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.InvokeAPIStatusEnum;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendRecordLogStatusEnum;
import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendStatusEnum;
import com.jd.mallcoo.sms.center.common.exception.AllowException;
import com.jd.mallcoo.sms.center.common.utils.JsonUtil;
import com.jd.mallcoo.sms.center.pojo.mongo.SendRecord.SendRecord;
import com.jd.mallcoo.sms.center.pojo.mongo.SmsSetting.SmsSetting;
import com.jd.mallcoo.sms.center.service.contract.request.HttpReturn;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportByAgainRequest;
import com.jd.mallcoo.sms.center.service.contract.request.SendStatusReportRequest;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SendRecordLogRepo;
import com.jd.mallcoo.sms.center.service.core.repository.mongo.SendRecordRepo;
import com.jd.mallcoo.sms.center.service.core.service.async.AsyncService;
import com.jd.mallcoo.trace.utility.MyThreadLocalHelper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.text.MessageFormat;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-07-26
 */
@Service
public class SendRecordService extends BaseService {

    @Autowired
    private SendRecordRepo sendRecordRepo;

    @Autowired
    private SendRecordLogRepo sendRecordLogRepo;

    @Autowired
    private MqSendService mqSendService;

    /**
     * 新增消息记录
     *
     * @return
     */
    public SendRecord addRecord(String request, String msgId, SmsSetting smsSetting) {
        //获取配置
        SendRecord record = new SendRecord();
        try {
            record.setMallId(smsSetting.getMallId());
            record.setTracingId(MyThreadLocalHelper.getTraceId());
            record.setMsgId(msgId);
            record.setSmsType(smsSetting.getSmsType());
            record.setSmsSendType(smsSetting.getSmsSendType());
            record.setSupplier(smsSetting.getSupplier());
            record.setSettingId(smsSetting.getId());
            record.setSendRequestStr(request);
            record.setInvokeAPIStatus(InvokeAPIStatusEnum.NONE);
            record.setSendStatus(SendStatusEnum.NONE);
            record.setHasThirdPushResults(smsSetting.getThirdPushMethod() != null);
            record.setHasSendMq(false);
            //保存数据
            sendRecordRepo.save(record);
            if (record == null || record.getId() <= 0) {
                throw new AllowException("记录数据异常");
            }
            sendRecordLogRepo.addLog(record.getMallId(), record.getId(), "", SendRecordLogStatusEnum.CREATE, "创建记录成功", "");
        } catch (Exception ex) {
            throw new AllowException("记录数据异常");
        }
        return record;
    }

    /**
     * 添加日志
     *
     * @param record
     * @param status
     * @param operationDesc
     * @param thirdLog
     */
    public void addLog(SendRecord record, SendRecordLogStatusEnum status, String operationDesc, String thirdLog) {
        sendRecordLogRepo.addLog(record.getMallId(), record.getId(), record.getThirdMsgId(), status,
                operationDesc,
                thirdLog);
    }

    /**
     * @param httpReturn
     */
    public void updateInvokeAPIStatus(SendRecord record, HttpReturn httpReturn) {
        record = sendRecordRepo.updateInvokeAPIStatus(record.getId(), httpReturn.isSuccess() ? InvokeAPIStatusEnum.SUCCESS : InvokeAPIStatusEnum.FAIL,
                StringUtils.isEmpty(httpReturn.getError()) ? "" : httpReturn.getError(), httpReturn.getThirdMsgId());
        //region  处理response的长度
        String response = httpReturn.getResponse();
        if (response.length() > 1200) {
            response = response.substring(0, 1200);
        }
        //endregion
        sendRecordLogRepo.addLog(record.getMallId(), record.getId(), record.getThirdMsgId(), SendRecordLogStatusEnum.INVOKE_THIRD_API,
                MessageFormat.format("调用第三方接口:{0}{1}", (httpReturn.isSuccess() ? "成功" : "失败,"), httpReturn.getError()),
                response);
        sendMq(record);
    }

    /**
     * 状态报告推送
     */
    public void SendStatusReport(SendStatusReportRequest request) {
        var record = sendRecordRepo.getRecordByThirdMsgIdAndSupplier(request.getSupplier(), request.getThirdMsgId(),request.getMallId());
        if (record != null) {
            if (record.getSendStatus() != SendStatusEnum.UN_CONFIRMED) {
                sendRecordLogRepo.addLog(record.getMallId(), record.getId(), request.getThirdMsgId(), SendRecordLogStatusEnum.UPDATE_SEND_STATUS,
                        "更新状态失败：当前数据状态不支持更新", request.getThirdParameter());
                return;
            }
            if (request.isSuccess()) {
                record = sendRecordRepo.updateSendStatus(record.getId(), SendStatusEnum.SEND_SUCCESS, request.getErrorMessage(), request.getLength());
            } else {
                record = sendRecordRepo.updateSendStatus(record.getId(), SendStatusEnum.SEND_FAIL, request.getErrorMessage(), 0);
            }
            sendRecordLogRepo.addLog(request.getMallId(), record.getId(), request.getThirdMsgId(), SendRecordLogStatusEnum.UPDATE_SEND_STATUS,
                    MessageFormat.format("更新状态成功:{0}", request.isSuccess()?SendStatusEnum.SEND_SUCCESS.getDesc():SendStatusEnum.SEND_FAIL.getDesc()), request.getThirdParameter());
            sendMq(record);
        } else {
            //没有，则新增记录,并执行锁定
            sendRecordLogRepo.addLog(request.getMallId(), 0, request.getThirdMsgId(), SendRecordLogStatusEnum.NOT_FOUND,
                    MessageFormat.format("未获取到记录:{0}", request.getThirdMsgId()), request.getThirdParameter());
        }
    }

    /**
     * 补偿状态报告推送
     */
    public void SendStatusReport_Again(SendStatusReportByAgainRequest request) {
        var record = sendRecordRepo.getRecordByThirdMsgIdAndSupplier(request.getSupplier(), request.getThirdMsgId(),request.getMallId(),request.getMsgId());
        if (record != null) {
            if (record.getSendStatus() != SendStatusEnum.UN_CONFIRMED&&record.getSendStatus() != SendStatusEnum.NONE) {
                if(request.isRePush()){//重推
                    sendMq(record);
                }else{
                    sendRecordLogRepo.addLog(record.getMallId(), record.getId(), request.getThirdMsgId(), SendRecordLogStatusEnum.UPDATE_SEND_STATUS,
                            "更新状态失败：当前数据状态不支持更新", request.getThirdParameter());
                }
                return;
            }
            if (request.isSuccess()) {
                record = sendRecordRepo.updateSendStatus(record.getId(), SendStatusEnum.SEND_SUCCESS, request.getErrorMessage(), request.getLength());
            } else {
                record = sendRecordRepo.updateSendStatus(record.getId(), SendStatusEnum.SEND_FAIL, request.getErrorMessage(), 0);
            }
            sendRecordLogRepo.addLog(request.getMallId(), record.getId(), request.getThirdMsgId(), SendRecordLogStatusEnum.UPDATE_SEND_STATUS,
                    MessageFormat.format("更新状态成功:{0}", request.isSuccess()?SendStatusEnum.SEND_SUCCESS.getDesc():SendStatusEnum.SEND_FAIL.getDesc()), request.getThirdParameter());
            sendMq(record);
        } else {
            //没有，则新增记录,并执行锁定
            sendRecordLogRepo.addLog(request.getMallId(), 0, request.getThirdMsgId(), SendRecordLogStatusEnum.NOT_FOUND,
                    MessageFormat.format("未获取到记录:{0}", request.getThirdMsgId()), request.getThirdParameter());
        }
    }

    /**
     * 发送mq消息
     */
    public void sendMq(SendRecord record) {
        if(!record.isHasThirdPushResults())
        {
             if(record.getInvokeAPIStatus()==InvokeAPIStatusEnum.SUCCESS){
                 record.setSendStatus(SendStatusEnum.SEND_SUCCESS);
             }else if(record.getInvokeAPIStatus()==InvokeAPIStatusEnum.FAIL){
                   record.setSendStatus(SendStatusEnum.SEND_FAIL);
             }else{
                 return;
             }
             sendMqV2(record);
        }
        else if (record.getSendStatus() != SendStatusEnum.UN_CONFIRMED && record.getSendStatus() != SendStatusEnum.NONE) {
            sendMqV2(record);
        }
    }

    /**
     * 根据id获取详情
     */
    public SendRecord getRecordByMallIdAndId(long mallId, long recordId) {
        return sendRecordRepo.getRecordByMallIdAndId(mallId, recordId);
    }

    @Autowired
    private AsyncService asyncService;

    /**
     * 定时程序（调用接口之后，四天没回调就自行回调）
     *
     * @return
     */
    public BizResult sendSMSStatusNoticeJob() {
        asyncService.asyncDo(() -> {
            //region 发送失败
            var recordList1 = sendRecordRepo.getToBePushedRecordListByInvokeAPIFail();
            for (var record : recordList1) {
                sendMqV2(record);
            }
            //endregion
            //region 超时未推送
            var recordList2 = sendRecordRepo.getToBePushedRecordList();
            for (var record : recordList2) {
                sendMqV2(record);
            }
            //endregion
            //region 发送成功没有回调
            var recordList3 = sendRecordRepo.getToBePushedRecordListByInvokeAPISUCCESS();
            for (var record : recordList3) {
                sendMqV2(record);
            }
            //endregion
        });
        return new BizResult();
    }

    public void sendMqV2(SendRecord record) {
         try {
                Map<String, Object> result = new HashMap<>();
                result.put("MsgId", record.getMsgId());
                result.put("MallID", record.getMallId());
                result.put("SendStatus", record.getSendStatus().getCode());
                result.put("Message", record.getRemarks());
                result.put("ThirdMsgId", record.getThirdMsgId());
                mqSendService.sendMessage("SmsCenter.SendNotify", result);
                sendRecordRepo.UpdateSendMqStatus(record.getMallId(), record.getId(), true);
                sendRecordLogRepo.addLog(record.getMallId(), record.getId(), record.getThirdMsgId(), SendRecordLogStatusEnum.PULL_MQ,
                        "推送mq消息成功", JsonUtil.obj2String(result));
            } catch (Exception ex) {
                sendRecordLogRepo.addLog(record.getMallId(), record.getId(), record.getThirdMsgId(), SendRecordLogStatusEnum.PULL_MQ,
                        MessageFormat.format("推送mq消息失败:{0}", ex.getMessage()), "");
            }
    }
}
