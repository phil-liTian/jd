package com.jd.mallcoo.cardvoucher.ts.service.sendcouponinform;

import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponNoticeTask;
import com.jd.mallcoo.cardvoucher.common.JobResponse;
import com.jd.mallcoo.cardvoucher.ts.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.ts.repository.taskr.SendCouponNoticeTaskRepository;
import com.jd.mallcoo.framework.utils.JsonUtil;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class SendSuccessService {

    private static final int PAGE_SIZE = 1000;
    private static final int EXECUTE_COUNT = 1;
    private static final String USE_SPAN_DESC_FORMAT = "yyyy-MM-dd HH:mm";
    private static final String BUSINESS_MODULE_ID = "cardvoucher";
    private static final String BUSINESS_NODE_ID_ONE = "cardsinglereceive";
    private static final String BUSINESS_NODE_ID_MANY = "cardmanyreceive";

    private static volatile SendSuccessService instance;

    @Autowired
    private SendCouponNoticeTaskRepository sendCouponNoticeTaskRepository;

    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    private SendSuccessService() {
    }


//    public JobResponse<String> send() {
//        int count =batchNotice(null);
//
//        /*List<Long> mallIDList = sendCouponNoticeTaskRepository.getAllMallId();
//        if (mallIDList == null || mallIDList.isEmpty()) {
//            return JobResponse.ok(null, "未获取到任何需要处理的商场");
//        }
//
//        int count = 0;
//        List<Long> okMallIDList = new ArrayList<>();
//        for (int i = 0; i < mallIDList.size(); i++) {
//            okMallIDList.add(mallIDList.get(i));
//            if (okMallIDList.size() == 2 || i == (mallIDList.size() - 1)) {
//                count +=
//                okMallIDList.clear();
//            }
//        }*/
//
//        return JobResponse.ok(null, String.format("本次处理完毕，共处理 %d 条任务", count));
//    }

    private int batchNotice(List<Long> mallIDList) {
        List<SendCouponNoticeTask> taskList = sendCouponNoticeTaskRepository.getWait(EXECUTE_COUNT, PAGE_SIZE);
        if (taskList == null || taskList.isEmpty()) {
            return 0;
        }

        List<Long> cviIDList = taskList.stream()
                .flatMap(x -> x.getCviList().stream())
                .collect(Collectors.toList());
        List<CardVoucherInfo> cviList = cardVoucherInfoRepository.getListByIdsSend(cviIDList);
        if (cviList == null || cviList.isEmpty()) {
            processBySendConfig(taskList, "没有找到对应券信息", "没有对应券数据，直接将当前任务处理完成");
            return 0;
        }

        List<SendCouponNoticeTask> taskListC = cloneTaskList(taskList);
        for (SendCouponNoticeTask item : taskListC) {
            sendTask(cviList, taskList, item);
        }

        return taskListC.size();
    }

    private List<SendCouponNoticeTask> cloneTaskList(List<SendCouponNoticeTask> taskList) {
        String taskJson = JsonUtil.serialize(taskList);
        return JsonUtil.parseObject(taskJson, new com.fasterxml.jackson.core.type.TypeReference<List<SendCouponNoticeTask>>() {});
    }

    private void sendTask(List<CardVoucherInfo> cviList, List<SendCouponNoticeTask> taskList, SendCouponNoticeTask item) {
        try {
            List<CardVoucherInfo> cviListForItem = cviList.stream()
                    .filter(x -> item.getCviList().contains(x.getId()))
                    .collect(Collectors.toList());
            if (cviListForItem.isEmpty()) {
                getOKModel(item, "没有找到对应券信息", "没有找到对应券信息，直接将任务置为完成");
                taskList.remove(item);
                return;
            }

            getOKModel(item, "消息发送成功", "消息发送成功");

        } catch (Exception ex) {
            getOKModel(item, "报错", ex.toString());
        }
    }

    private void getOKModel(SendCouponNoticeTask item, String request, String response) {
        sendCouponNoticeTaskRepository.deleteTask(item.getId());
    }

    private void processBySendConfig(List<SendCouponNoticeTask> taskList, String request, String response) {
        if (taskList == null || taskList.isEmpty()) {
            return;
        }

        for (SendCouponNoticeTask item : new ArrayList<>(taskList)) {
            getOKModel(item, request, response);
            taskList.remove(item);
        }
    }
}