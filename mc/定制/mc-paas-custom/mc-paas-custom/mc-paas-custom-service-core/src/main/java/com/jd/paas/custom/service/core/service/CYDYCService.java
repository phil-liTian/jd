package com.jd.paas.custom.service.core.service;

import cn.hutool.core.util.StrUtil;
import com.jd.paas.custom.pojo.mongo.rental.DYCActivitySignNotify;
import com.jd.paas.custom.service.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityNotifyRequest;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityTicketNotifyRequest;
import com.jd.paas.custom.service.contract.request.CYDYCMQActivityTicketRefundNotifyRequest;
import com.jd.paas.custom.service.contract.request.ModuleRequest;
import com.jd.paas.custom.service.core.client.custom.CustomExtConfigClient;
import com.jd.paas.custom.service.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.paas.custom.service.core.client.promotion.PromotionClient;
import com.jd.paas.custom.service.core.client.promotion.dto.GetActivityBatchByIDRequest;
import com.jd.paas.custom.service.core.client.promotion.dto.GetOrderByOrderNoRequest;
import com.jd.paas.custom.service.core.client.thirdapi.SmsClinet;
import com.jd.paas.custom.service.core.client.thirdapi.ThirdApi;
import com.jd.paas.custom.service.core.client.thirdapi.request.AnyRequest;
import com.jd.paas.custom.service.core.client.thirdapi.request.SendSmsRequest;
import com.jd.paas.custom.service.core.repository.mongo.page.DYCActivitySignNotifyRepository;
import com.jd.paas.custom.service.core.service.comm.CustomPageService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Objects;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;
import java.util.stream.Collectors;

/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:05
 */
@Service
public class CYDYCService {

    @Autowired
    protected CustomExtConfigClient customExtConfigClient;

    @Resource
    private DYCActivitySignNotifyRepository dycActivitySignNotifyRepository;
    @Autowired
    private PromotionClient promotionClient;
    @Autowired
    private ThirdApi thirdApi;
    @Resource
    private CustomPageService customPageService;
    @Resource
    private SmsClinet smsClinet;

    @Autowired
    private ExecutorService threadPoolExecutor;


    public Boolean activitySignNotify(CYDYCMQActivityTicketNotifyRequest request) {
        var promotion = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(new ArrayList<>() {{
            add(request.PromotionID);
        }}));
        if (promotion.getCode() == 1
                && promotion.getData().get(0) != null
                && Objects.equals(promotion.getData().get(0).CategoryID, request.getCategoryID())
                && Objects.equals(promotion.getData().get(0).SubCategoryID, request.getSubCategoryID())) {

            CompletableFuture.runAsync(()->{saveDYCActivitySignNotify(request);},threadPoolExecutor);
        }
        return true;
    }

    public void saveDYCActivitySignNotify(CYDYCMQActivityTicketNotifyRequest request){
        GetOrderByOrderNoRequest orderByOrderNoRequest = new GetOrderByOrderNoRequest();
        orderByOrderNoRequest.OrderID = request.OrderID;
        orderByOrderNoRequest.UserID = request.UID;
        orderByOrderNoRequest.IsSearchSignInfo = true;
        var orderInfo = promotionClient.GetOrderDetailByOrderID(orderByOrderNoRequest);
        if (orderInfo.getCode() == 1) {

            var DYC_Skywheel = getExtConfig(orderInfo.getData().MallID, "DYC_Skywheel").split("\\|");
            String contentKey = DYC_Skywheel[0];
            String colorKey = DYC_Skywheel[1];
            String defaultColor = DYC_Skywheel[2];
            String fontStyle = DYC_Skywheel[3];
            String defaultfontStyle = DYC_Skywheel[4];
            String bgColor = DYC_Skywheel[5];
            String defaultbgColor = DYC_Skywheel[6];
            if (orderInfo.getData().SignItems.stream().anyMatch(x -> x.Question.equals(colorKey))) {
                defaultColor = orderInfo.getData().SignItems.stream().filter(x -> x.Question.equals(colorKey)).findFirst().get().Answer;
            }
            if (orderInfo.getData().SignItems.stream().anyMatch(x -> x.Question.equals(fontStyle))) {
                defaultfontStyle = orderInfo.getData().SignItems.stream().filter(x -> x.Question.equals(fontStyle)).findFirst().get().Answer;
            }
            if (orderInfo.getData().SignItems.stream().anyMatch(x -> x.Question.equals(bgColor))) {
                defaultbgColor = orderInfo.getData().SignItems.stream().filter(x -> x.Question.equals(bgColor)).findFirst().get().Answer;
            }

            var DYC_Skywheel_StyleKey = getExtConfig(orderInfo.getData().MallID, "DYC_Skywheel_StyleKey");

            if (orderInfo.getData().SignItems.stream().anyMatch(x -> x.Question.equals(DYC_Skywheel_StyleKey))) {
                String DYC_Skywheel_StyleKeyVal =
                        orderInfo.getData().SignItems.stream().filter(x -> x.Question.equals(DYC_Skywheel_StyleKey)).findFirst().get().Answer;
                var modules = customPageService.getModulsByName(new ModuleRequest() {{
                    setConfigNo("SkywheelConfig");
                    setMallId(request.MallID);
                }});
                var module = modules.stream().filter(x -> x.getModuleId().equals("module2")).findFirst();
                var styleEle = module.get().getElementList().stream().filter(x -> x.getName().equals(DYC_Skywheel_StyleKeyVal)).findFirst();
                if (styleEle.isPresent()) {
                    if (styleEle.get().getProperty().containsKey("fontColor") && !StrUtil.isEmpty(styleEle.get().getProperty().get("fontColor").getValue())) {
                        defaultColor = styleEle.get().getProperty().get("fontColor").getValue();
                    }
                    if (styleEle.get().getProperty().containsKey("fontStyle") && !StrUtil.isEmpty(styleEle.get().getProperty().get("fontStyle").getValue())) {
                        defaultfontStyle = styleEle.get().getProperty().get("fontStyle").getValue();
                    }
                    if (styleEle.get().getProperty().containsKey("bgColor") && !StrUtil.isEmpty(styleEle.get().getProperty().get("bgColor").getValue())) {
                        defaultbgColor = styleEle.get().getProperty().get("bgColor").getValue();
                    }
                }
            }

            DYCActivitySignNotify dycActivitySignNotify = DYCActivitySignNotify.CreateEntity(DYCActivitySignNotify.class);
            dycActivitySignNotify.setMallid(request.MallID);
            dycActivitySignNotify.setUserId(orderInfo.getData().UserID);
            dycActivitySignNotify.setEnterSessionTime(orderInfo.getData().SignSessionItems.get(0).SessionStartTime);
            dycActivitySignNotify.setContent(orderInfo.getData().SignItems.stream().filter(x -> x.Question.equals(contentKey)).findFirst().get().Answer);
            dycActivitySignNotify.setColor(defaultColor);
            dycActivitySignNotify.setOrderId(orderInfo.getData().ID);
            dycActivitySignNotify.setPromotionId(request.PromotionID);
            dycActivitySignNotify.setSessionID(orderInfo.getData().SessionID);
            dycActivitySignNotify.setBizStatus(0);
            dycActivitySignNotify.setBgColor(defaultbgColor);
            dycActivitySignNotify.setFontStyle(defaultfontStyle);
            dycActivitySignNotifyRepository.insert(dycActivitySignNotify);
        }
    }

    protected  String getExtConfig(Long MallID, String ConfigKey) {
        var configData = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(MallID, ConfigKey));
        if (configData.getCode() == 1 && configData.getData()!=null) {
            return configData.getData().getConfigValue();
        }
        return null;
    }

    public Boolean activityCancelNotify(CYDYCMQActivityTicketRefundNotifyRequest request) {
        var promotion = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(new ArrayList<>() {{
            add(request.ActID);
        }}));
        if (promotion.getCode() == 1
                && promotion.getData().get(0) != null
                && Objects.equals(promotion.getData().get(0).CategoryID, request.getCategoryID())
                && Objects.equals(promotion.getData().get(0).SubCategoryID, request.getSubCategoryID())) {
            var dycActivitySignNotify = dycActivitySignNotifyRepository.queryOne(createMallIdCriteria(new BaseMallIdRequest() {{
                setMallId(request.MallID);
            }}).and("UserId").is(request.UserID).and("PromotionId").is(request.ActID).and("OrderId").is(request.OrderID));
            if (dycActivitySignNotify != null) {
                dycActivitySignNotify.setBizStatus(-1);
                dycActivitySignNotifyRepository.insert(dycActivitySignNotify);
            }
        }
        return true;

    }

    protected Criteria createMallIdCriteria(BaseMallIdRequest request) {
        return Criteria.where("MallID").is(request.getMallId());

    }

    public Boolean activityNotify(CYDYCMQActivityNotifyRequest request) {

        if (Objects.equals(request.CategoryID, request.getmTLcategoryID())
                && Objects.equals(request.SubCategoryID, request.getmTLsubCategoryID())) {
            var modules = customPageService.getModulsByName(new ModuleRequest() {{
                setConfigNo("MTL_Active_Mobiles");
                setMallId(request.MallID);
            }});

            var msg = modules.stream().filter(x -> x.getModuleId().equals("module2")).findFirst().get().getElementList().get(0).getProperty().get("msgContent").getValue();
            msg = msg.replace("${ActName}", request.ActName).
                    replace("${ActStartTime}", request.ActStartTime).
                    replace("${ActEndTime}", request.ActEndTime).
                    replace("${UserName}", request.UserName);
            var mobiles = modules.stream().filter(x -> x.getModuleId().equals("module1")).findFirst().get().getElementList().stream().map(x -> x.getName()).collect(Collectors.toList());
            var smsResult = smsClinet.Sends(new SendSmsRequest(
                    request.MallID,
                    "",
                    mobiles,
                    msg,
                    0,
                    "",
                    1
            ));
            return smsResult.success();
        }
        return false;
    }


    public Boolean skywheelPlay() {
        CompletableFuture.runAsync(this::saveDYCActivity,threadPoolExecutor);
        return true;
    }

    public void saveDYCActivity(){
        var now = LocalDateTime.now();
        Query query = new Query();
        query.addCriteria(Criteria.where("BizStatus").is(0).and("EnterSessionTime").lte(now));
        query.with(Sort.by(Sort.Direction.ASC, "EnterSessionTime"));
        var list = dycActivitySignNotifyRepository.query(query);
        for (DYCActivitySignNotify dycActivitySignNotify : list) {
            DYCActivitySignNotify finalDycActivitySignNotify = dycActivitySignNotify;
            var resp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(finalDycActivitySignNotify.getMallid());
                setMethod("skywheelPlay");
                setArgs(new ArrayList<>() {{
                    add(finalDycActivitySignNotify.getContent());
                    add(finalDycActivitySignNotify.getColor());
                    add(finalDycActivitySignNotify.getFontStyle());
                    add(finalDycActivitySignNotify.getBgColor());
                }});
            }});
            dycActivitySignNotify.setBizStatus(1);
            if (resp.getCode() == 1) {
                dycActivitySignNotify.setSuccess(true);
            } else {
                dycActivitySignNotify.setSuccess(false);
                dycActivitySignNotify.setMsg(resp.getMessage());
            }
            dycActivitySignNotifyRepository.insert(dycActivitySignNotify);
        }
    }

}
