//package com.jd.mallcoo.cardvoucher.taskservice.sendcouponnotice;
//
//import com.jd.mallcoo.cardvoucher.entity.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.entity.SendCouponNoticeTask;
//import com.jd.mallcoo.cardvoucher.enums.*;
//import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
//import com.jd.mallcoo.cardvoucher.mp.repository.task.SendCouponNoticeTaskRepository;
//import com.jd.mallcoo.cardvoucher.mp.repository.info.CardVoucherInfoRepository;
//import com.jd.mallcoo.cardvoucher.taskservice.ConfigHelper;
//import com.jd.mallcoo.framework.utils.JsonUtil;
//import org.slf4j.Logger;
//import org.slf4j.LoggerFactory;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Service;
//
//import java.time.LocalDateTime;
//import java.time.format.DateTimeFormatter;
//import java.util.*;
//import java.util.stream.Collectors;
//
//@Service
//public class SendSuccessService {
//
//    private static final Logger logger = LoggerFactory.getLogger(SendSuccessService.class);
//
//    private static final int PAGE_SIZE = 1000;
//    private static final int EXECUTE_COUNT = 1;
//    private static final String USE_SPAN_DESC_FORMAT = "yyyy-MM-dd HH:mm";
//
//    private static final String BUSINESS_MODULE_ID = "cardvoucher";
//    private static final String BUSINESS_NODE_ID_ONE = "cardsinglereceive";
//    private static final String BUSINESS_NODE_ID_MANY = "cardmanyreceive";
//
//    private static volatile SendSuccessService instance;
//    private static final Object lock = new Object();
//
//    public static SendSuccessService getInstance() {
//        if (instance == null) {
//            synchronized (lock) {
//                if (instance == null) {
//                    instance = new SendSuccessService();
//                }
//            }
//        }
//        return instance;
//    }
//
//    private SendSuccessService() {
//    }
//
//    @Autowired
//    private SendCouponNoticeTaskRepository sendCouponRep;
//
//    @Autowired
//    private CardVoucherInfoRepository couponRep;
//
//    private Object scOneResponse = null;
//    private Object scManyResponse = null;
//    private LocalDateTime configUpdateTime;
//
//    public void send() {
//        List<Long> mallIdList = sendCouponRep.getAllMallId();
//        if (mallIdList == null || mallIdList.isEmpty()) {
//            return;
//        }
//
//        List<Long> okMallIdList = new ArrayList<>();
//        for (int i = 0; i < mallIdList.size(); i++) {
//            okMallIdList.add(mallIdList.get(i));
//            if (okMallIdList.size() == 2 || i == (mallIdList.size() - 1)) {
//                batchNotice(okMallIdList);
//                okMallIdList.clear();
//            }
//        }
//    }
//
//    private void batchNotice(List<Long> mallIdList) {
//        getConfig();
//
//        List<SendCouponNoticeTask> taskList = sendCouponRep.getWait(mallIdList, EXECUTE_COUNT, PAGE_SIZE);
//        if (taskList == null || taskList.isEmpty()) {
//            return;
//        }
//
//        List<Long> cviIdList = taskList.stream()
//            .flatMap(x -> x.getCviList().stream())
//            .collect(Collectors.toList());
//
//        List<CardVoucherInfo> cviList = couponRep.getByIDList(cviIdList);
//        if (cviList == null || cviList.isEmpty()) {
//            processBySendConfig(taskList, "没有找到对应券信息", "没有对应券数据，直接将当前任务处理完成");
//            return;
//        }
//
//        List<SendCouponNoticeTask> taskListCopy = new ArrayList<>(taskList);
//        for (SendCouponNoticeTask item : taskListCopy) {
//            sendTask(cviList, taskList, item);
//        }
//    }
//
//    private void sendTask(List<CardVoucherInfo> cviList, List<SendCouponNoticeTask> taskList, SendCouponNoticeTask item) {
//        try {
//            Object[] scResult = sendConfigByFilter(item, taskList);
//            Object sc = scResult[0];
//            boolean isOne = (boolean) scResult[1];
//
//            if (sc == null) {
//                return;
//            }
//
//            List<CardVoucherInfo> cviListForItem = cviList.stream()
//                .filter(x -> item.getCviList().contains(x.getId()))
//                .collect(Collectors.toList());
//
//            if (cviListForItem == null || cviListForItem.isEmpty()) {
//                getOkModel(item, "没有找到对应券信息", "没有找到对应券信息，直接将任务置为完成");
//                taskList.remove(item);
//                return;
//            }
//
//            List<CardVoucherInfo> cviListForSend = cvrTypeByFilter(sc, item, taskList, cviListForItem);
//            if (cviListForSend == null || cviListForSend.isEmpty()) {
//                return;
//            }
//
//            boolean tfResult = triggerFilter(sc, item, taskList);
//            if (!tfResult) {
//                return;
//            }
//
//            Map<String, String> pars = getCviDicBySend(cviListForSend, isOne);
//            sendMsg(pars, isOne, item);
//        } catch (Exception ex) {
//            getOkModel(item, "报错", ex.toString());
//        }
//    }
//
//    private void sendMsg(Map<String, String> pars, boolean isOne, SendCouponNoticeTask item) {
//        if (pars != null && !pars.isEmpty()) {
//            // TODO: 实现消息发送
//            item.setRequest(JsonUtil.serialize(pars));
//            try {
//                // 模拟发送成功
//                item.setProcess(true);
//                item.setResponse("success");
//            } catch (Exception ex) {
//                item.setResponse(ex.toString());
//            }
//        } else {
//            item.setProcess(true);
//            item.setRequest("Parameters为空");
//            item.setResponse("Parameters为空，直接将任务置为完成");
//        }
//
//        item.setLock(false);
//        item.setUpdateTime(LocalDateTime.now());
//        sendCouponRep.updateTask(item);
//    }
//
//    private Map<String, String> getCviDicBySend(List<CardVoucherInfo> cviListForSend, boolean isOne) {
//        Map<String, String> pars = new HashMap<>();
//
//        if (isOne && !cviListForSend.isEmpty()) {
//            CardVoucherInfo cviFirst = cviListForSend.get(0);
//            pars.put("cviid", String.valueOf(cviFirst.getId()));
//            pars.put("cardname", cviFirst.getName());
//            pars.put("cardtype", cviFirst.getType() != null ? cviFirst.getType().getDescription() : "");
//            pars.put("cardexptime", formatDateTime(cviFirst.getEnableTime()) + "-" + formatDateTime(cviFirst.getOverdueTime()));
//            pars.put("cardoverduetime", formatDateTime(cviFirst.getOverdueTime()));
//            pars.put("vcode", cviFirst.getVCode());
//        } else {
//            StringBuilder sbCviContent = new StringBuilder();
//            int i = 0;
//            for (CardVoucherInfo cviSend : cviListForSend) {
//                sbCviContent.append(String.format("%s,有效期至%s、", cviSend.getName(), formatDateTime(cviSend.getOverdueTime())));
//                i++;
//                if (i >= 5) {
//                    sbCviContent.append("...");
//                    break;
//                }
//            }
//            String cviContent = sbCviContent.toString();
//            if (cviContent != null && !cviContent.isEmpty()) {
//                cviContent = cviContent.replaceAll("、$", "");
//                pars.put("cardcontent", cviContent);
//            }
//        }
//
//        return pars;
//    }
//
//    private String formatDateTime(LocalDateTime dateTime) {
//        if (dateTime == null) {
//            return "";
//        }
//        return dateTime.format(DateTimeFormatter.ofPattern(USE_SPAN_DESC_FORMAT));
//    }
//
//    private boolean triggerFilter(Object sc, SendCouponNoticeTask item, List<SendCouponNoticeTask> taskList) {
//        String tcString = getTrigger(sc);
//        if (tcString == null || tcString.isEmpty()) {
//            getOkModel(item, "没有找到触发条件", "没有找到触发条件，直接将任务置为完成");
//            taskList.remove(item);
//            return false;
//        }
//
//        String[] tcList = tcString.split(",");
//        if (!Arrays.asList(tcList).contains(String.valueOf(item.getChangeChannel()))) {
//            getOkModel(item, "不满足触发条件", "不满足触发条件，直接将任务置为完成");
//            taskList.remove(item);
//            return false;
//        }
//        return true;
//    }
//
//    private String getTrigger(Object sc) {
//        // TODO: 从配置中获取触发条件
//        return "";
//    }
//
//    private List<CardVoucherInfo> cvrTypeByFilter(Object sc, SendCouponNoticeTask item,
//            List<SendCouponNoticeTask> taskList, List<CardVoucherInfo> cviListForItem) {
//        // TODO: 实现券种类过滤
//        return cviListForItem;
//    }
//
//    private Object[] sendConfigByFilter(SendCouponNoticeTask item, List<SendCouponNoticeTask> taskList) {
//        Object sc = null;
//        boolean isOne = item.getCviList().size() <= 1;
//
//        // TODO: 根据配置获取发送配置
//        if (sc == null) {
//            getOkModel(item, "没有找到发送配置", "没有找到发送配置，直接将任务置为完成");
//            taskList.remove(item);
//        }
//        return new Object[]{sc, isOne};
//    }
//
//    private void processBySendConfig(List<SendCouponNoticeTask> taskList, String request, String response) {
//        if (taskList == null || taskList.isEmpty()) {
//            return;
//        }
//        for (SendCouponNoticeTask item : new ArrayList<>(taskList)) {
//            getOkModel(item, request, response);
//        }
//    }
//
//    private void getOkModel(SendCouponNoticeTask item, String request, String response) {
//        sendCouponRep.deleteTask(item.getId());
//    }
//
//    private void getConfig() {
//        if (configUpdateTime == null || configUpdateTime.isBefore(LocalDateTime.now().minusMinutes(10))) {
//            // TODO: 获取发送配置
//            configUpdateTime = LocalDateTime.now();
//        }
//    }
//}