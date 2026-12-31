package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketNotifyRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQActivityTicketRefundNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityTicketNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.CYDYCMQActivityTicketRefundNotifyRequest;
import com.jd.mallcoo.custom.contract.dto.cddyc.GetIdCheckV2Request;
import com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng.*;
import com.jd.mallcoo.custom.contract.dto.comm.ModuleRequest;
import com.jd.mallcoo.custom.contract.dto.henglong.BonusConfigResponse;
import com.jd.mallcoo.custom.core.client.promotion.PromotionClient;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetActivityBatchByIDRequest;
import com.jd.mallcoo.custom.core.client.promotion.dto.GetOrderByOrderNoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSmsRequest;
import com.jd.mallcoo.custom.core.repository.mongo.chaoyangdayuecheng.ShopRentalApplyRepository;
import com.jd.mallcoo.custom.core.repository.mongo.chaoyangdayuecheng.ShopRentalConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.chaoyangdayuecheng.ShopRentalContentRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.DYCActivitySignNotify;
import com.jd.mallcoo.custom.pojo.mongo.custom.cydyc.ShopRentalApply;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * @author liupeng
 * @date 2022/1/13, 0007 16:05
 */
@Service
public class CYDYCService extends ServiceBase {

    @Autowired
    private ShopRentalApplyRepository shopRentalApplyRepository;

    @Autowired
    private ShopRentalConfigRepository shopRentalConfigRepository;

    @Autowired
    private ShopRentalContentRepository shopRentalContentRepository;

    @Resource
    private BaseRepository<DYCActivitySignNotify> DYCActivitySignNotifyRepository;
    @Autowired
    private PromotionClient promotionClient;
    @Autowired
    private ThirdApi thirdApi;
    @Resource
    private CustomPageService customPageService;
    @Resource
    private SmsClinet smsClinet;

    /*报错租赁申请*/
    public boolean saveShopRentalApply(ShopRentalApplyRequest request) {
        ShopRentalApply apply = ShopRentalApply.CreateEntity(ShopRentalApply.class);
        copyProperties(request, apply);
        apply = shopRentalApplyRepository.saveEntity(apply);
        return true;
    }

    /*获取全局配置大图*/
    public String getBigPhoto(BaseMallIDRequest request) {
        Criteria criteria = Criteria.where("ShopRentalType").is(0).and("MallID")
                .is(request.getMallID());
        var config = shopRentalConfigRepository.queryOne(criteria);
        if (config != null) {
            return config.getImage();
        }
        return "";
    }

    /*获取配置列表*/
    public List<ShopRentalConfigResponse> getShopRentalConfig(BaseMallIDRequest request) {
        Criteria criteria = Criteria.where("ShopRentalType").ne(0).and("MallID")
                .is(request.getMallID()).and("IsDel").is(false);
        Query query = new Query(criteria);
        query.with(Sort.by(Sort.Direction.DESC, "Rank"));
        var configs = shopRentalConfigRepository.query(query);
        if (!configs.isEmpty()) {
            List<ShopRentalConfigResponse> shopRentalConfigList = new ArrayList<>();
            for (var item : configs) {
                ShopRentalConfigResponse e = new ShopRentalConfigResponse();
                BeanUtils.copyProperties(item, e);
                shopRentalConfigList.add(e);
            }
            return shopRentalConfigList;
        }
        throw new BizException(0, "未找到配置信息");

    }

    /*获取内容列表*/
    public Pager<ShopRentalContentResponse> getShopRentalContentByConfigID(ShopRentalContentRequest request) {
        Criteria criteria = Criteria.where("ConfigID").is(request.getConfigID()).and("MallID")
                .is(request.getMallID());
        return shopRentalContentRepository.getPage(request.getPage(), criteria, ShopRentalContentResponse.class, "Rank");
    }


    /*获取内容详情*/
    public ShopRentalContentResponse getShopRentalContentDetailByID(ShopRentalContentDetailRequest request) {
        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getContentID()).and("MallID")
                .is(request.getMallID());
        var content = shopRentalContentRepository.queryOne(criteria);
        ShopRentalContentResponse result = ModelConverterUtil.toVo(content, ShopRentalContentResponse.class);// new ShopRentalContentResponse();
//        BeanUtils.copyProperties(content, result);

        return result;
    }


    public BonusConfigResponse getShopRentalApply(BaseMallIDRequest request) {
        var config = shopRentalApplyRepository.getShopRentalApplyByMallID(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到信息");
        }
        BonusConfigResponse result = new BonusConfigResponse();
        BeanUtils.copyProperties(config, result);
        return result;
    }


    public Boolean activitySignNotify(CYDYCMQActivityTicketNotifyRequest request) {
//        if (request.IsAudit) {
        var promotion = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(new ArrayList<>() {{
            add(request.PromotionID);
        }}));
        if (promotion.getCode() == 1
                && promotion.getData().get(0) != null
                && Objects.equals(promotion.getData().get(0).CategoryID, request.getCategoryID())
                && Objects.equals(promotion.getData().get(0).SubCategoryID, request.getSubCategoryID())) {

            asyncService.asyncDo(() -> {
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
                            setMallID(request.MallID);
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
                    DYCActivitySignNotifyRepository.saveEntity(dycActivitySignNotify);
                }
            });
        }
//        }
        return true;
    }

    public Boolean activityCancelNotify(CYDYCMQActivityTicketRefundNotifyRequest request) {
        var promotion = promotionClient.GetActivityBatchByIDList(new GetActivityBatchByIDRequest(new ArrayList<>() {{
            add(request.ActID);
        }}));
        if (promotion.getCode() == 1
                && promotion.getData().get(0) != null
                && Objects.equals(promotion.getData().get(0).CategoryID, request.getCategoryID())
                && Objects.equals(promotion.getData().get(0).SubCategoryID, request.getSubCategoryID())) {
            var dycActivitySignNotify = DYCActivitySignNotifyRepository.queryOne(createMallIdCriteria(new BaseMallIDRequest() {{
                setMallID(request.MallID);
            }}).and("UserId").is(request.UserID).and("PromotionId").is(request.ActID).and("OrderId").is(request.OrderID));
            if (dycActivitySignNotify != null) {
                dycActivitySignNotify = dycActivitySignNotify.CreateEntity();
                dycActivitySignNotify.setBizStatus(-1);
                DYCActivitySignNotifyRepository.saveEntity(dycActivitySignNotify);
            }
        }
        return true;

    }

    public Boolean activityNotify(CYDYCMQActivityNotifyRequest request) {

        if (Objects.equals(request.CategoryID, request.getmTLcategoryID())
                && Objects.equals(request.SubCategoryID, request.getmTLsubCategoryID())) {
            var modules = customPageService.getModulsByName(new ModuleRequest() {{
                setConfigNo("MTL_Active_Mobiles");
                setMallID(request.MallID);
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
        asyncService.asyncDo(() -> {
            var now = LocalDateTime.now();
            var list = DYCActivitySignNotifyRepository.query(Criteria.where("BizStatus").is(0).and("EnterSessionTime").lte(now), q -> q.with(Sort.by(Sort.Direction.ASC, "EnterSessionTime")));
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
                dycActivitySignNotify = dycActivitySignNotify.CreateEntity();
                dycActivitySignNotify.setBizStatus(1);
                if (resp.getCode() == 1) {
                    dycActivitySignNotify.setSuccess(true);
                } else {
                    dycActivitySignNotify.setSuccess(false);
                    dycActivitySignNotify.setMsg(resp.getMessage());
                }
                DYCActivitySignNotifyRepository.saveEntity(dycActivitySignNotify);
            }
        });
        return true;
    }

    public Boolean GetIdCheckV2(GetIdCheckV2Request request) {
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetIdCheckV2");
            setArgs(new ArrayList<>() {{
                add(request.getName());
                add(request.getIdCard());
                add("");
            }});
        }});
        return resp.success();
    }
}
