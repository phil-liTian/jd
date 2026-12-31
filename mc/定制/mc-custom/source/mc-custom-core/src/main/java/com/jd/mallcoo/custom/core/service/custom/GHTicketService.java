package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.custom.common.enums.hj.ExchangeTypeEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskClassificationEnum;
import com.jd.mallcoo.custom.common.enums.hj.TaskFormEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.common.utils.mqconfig.MqMessageUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.dto.zhonghai.QPayDataRes;
import com.jd.mallcoo.custom.contract.dto.zhonghai.QPayH5Res;
import com.jd.mallcoo.custom.contract.request.ghTicket.*;
import com.jd.mallcoo.custom.contract.response.ghTicket.*;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetPresentTxnRes;
import com.jd.mallcoo.custom.contract.response.xingheCZK.GetTopCarouselAndReceiveResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.gh.GHTicketOrderConsumeRepository;
import com.jd.mallcoo.custom.core.repository.mongo.gh.GHTicketOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.gh.GHTicketReturnOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.hj.energy.HJEnergyDetailRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;

import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketConsume;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.gh.GHTicketReturnOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.energy.HJGreenEnergyDetail;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.w3c.dom.stylesheets.LinkStyle;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;


@Service
public class GHTicketService extends ServiceBase {
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Resource
    private ThirdApi thirdApi;

    @Autowired
    private ClientUser clientUser;
    @Resource
    private MqMessageUtil mqMessageUtil;

    @Autowired
    private GHTicketOrderRepository ticketOrderRepository;

    @Autowired
    private GHTicketReturnOrderRepository ticketReturnOrderRepository;

    @Autowired
    private GHTicketOrderConsumeRepository ticketOrderConsumeRepository;



    /**
     * 分页获取产品基础信息
     */
    public ProductListResponse getProductListByPage(GetProductListRequest request){

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetProductListByPage");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getPageIndex()));
                add(String.valueOf(request.getPageSize()));
                add(String.valueOf(request.getIsCurrentDate()));
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var listResponse = resp.getFormatData(ProductListResponse.class);

        if (listResponse != null) {
            return listResponse;
        }

        throw new BizException(0, "未查询到产品信息");
    }

    /**
     * 获取产品基础信息
     */
    public ProductDetailResponse getProductDetailByCode(GetProductDetailRequest request){

        if(StringUtils.isEmpty(request.getProductCode())){
            throw new BizException(-2, "参数异常");
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetProductByCode");
            setArgs(new ArrayList<>() {{
                add(request.getProductCode());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var response = resp.getFormatData(ProductDetailResponse.class);

        if (response != null) {
            return response;
        }

        throw new BizException(0, "未查询到产品信息");
    }



    /**
     * 获取产品授权日历价格
     */
    public List<GetProductPriceListResponse> getProductPriceList(GetProductPriceListRequest request){


        if(StringUtils.isEmpty(request.getProductCode()) ||StringUtils.isEmpty(request.getStartDate()) ||StringUtils.isEmpty(request.getEndDate())){
            throw new BizException(-2, "参数异常");
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetProductPriceList");
            setArgs(new ArrayList<>() {{
                add(request.getProductCode());
                add(request.getStartDate());
                add(request.getEndDate());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var response = resp.getFormatDataList(GetProductPriceListResponse.class);

        if (response != null) {
            return response;
        }

        throw new BizException(0, "未查询到产品信息");
    }

    /**
     * 获取产品分时库存
     */
    public List<GetProductDayPartStockListResponse> getProductDayPartStockList(GetProductDayPartStockListRequest request){

        if(StringUtils.isEmpty(request.getProductCode()) ||StringUtils.isEmpty(request.getDate())){
            throw new BizException(-2, "参数异常");
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetProductDayPartStockList");
            setArgs(new ArrayList<>() {{
                add(request.getProductCode());
                add(request.getDate());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var response = resp.getFormatDataList(GetProductDayPartStockListResponse.class);

        if (response != null) {
            return response;
        }

        throw new BizException(0, "未查询到产品信息");
    }

    /**
     * 创建订单
     */
    public CreateOrderResponse createOrder(CreateOrderRequest request){

        if(StringUtils.isEmpty(request.getProductCode()) ||StringUtils.isEmpty(request.getUseDate()) || request.getQuantity() <= 0){
            throw new BizException(-2, "参数异常");
        }
        //先查询用户
        var userInfo = getMallcard(request, true);
        var userData = getCurrUser(request, true);

        //查询价格
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetProductPriceList");
            setArgs(new ArrayList<>() {{
                add(request.getProductCode());
                add(request.getUseDate());
                add(request.getUseDate());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }
        var priceListResponse = resp.getFormatDataList(GetProductPriceListResponse.class);
        if (!CollectionUtils.isEmpty(priceListResponse)) {
            var priceResponse = priceListResponse.get(0);
            var orderNo = autoIncrementedStringRepository.getNextCode("TO"+request.getMallID(), request.getMallID(), "GHGWGY_TicketOrder", "OrderNo", 0L, "00000000");

            //订单进表
            GHTicketOrder ticketOrder = GHTicketOrder.CreateEntity(GHTicketOrder.class);
            ticketOrder.setMallid(request.getMallID());
            ticketOrder.setOrderNo(orderNo);
            ticketOrder.setProductCode(request.getProductCode());
            ticketOrder.setUseDate(request.getUseDate());
            ticketOrder.setDayPartName(request.getDaypartName());
            ticketOrder.setDayPartStartTime(request.getDaypartStartTime());
            ticketOrder.setDayPartEndTime(request.getDaypartEndTime());
            ticketOrder.setQuantity(request.getQuantity());
            ticketOrder.setSettlePrice(priceResponse.getSettlePrice());
            ticketOrder.setSuggestPrice(priceResponse.getSuggestPrice());
            ticketOrder.setUserID(userData.getID());
            ticketOrder.setMobile(userData.getMobile());
            ticketOrder.setNickName(userData.getNickName());
            ticketOrder.setCardNo(userInfo.getCardNo());
            ticketOrder.setContactCertNoType(0);
            ticketOrder.setContactCertNo("");
            ticketOrder.setRemark("");

            var orderRes = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.getMallID());
                setMethod("CreateOrder");
                setArgs(new ArrayList<>() {{
                    add(request.getProductCode());
                    add(orderNo);
                    add(request.getUseDate());

                    add(StringUtils.isEmpty(request.getDaypartName()) ? "" : request.getDaypartName());
                    add(StringUtils.isEmpty(request.getDaypartStartTime()) ? "" : request.getDaypartStartTime());
                    add(StringUtils.isEmpty(request.getDaypartEndTime()) ? "" : request.getDaypartEndTime());

                    add(String.valueOf(request.getQuantity()));
                    add(String.valueOf(priceResponse.getSettlePrice()));
                    add(String.valueOf(priceResponse.getSuggestPrice()));

                    add(userData.getNickName());
                    add(userInfo.getMobile());
                    add("0");
                    add("");
                    add(userInfo.getCardNo());
                }});
            }});
            if (orderRes.getCode() != 1 || orderRes.getData() == null) {
                ticketOrder.setStatus(2);
                ticketOrderRepository.saveEntity(ticketOrder);

                throw new BizException(0, orderRes.getMessage());
            }
            var response = orderRes.getFormatData(CreateOrderResponse.class);
            if (response != null) {
                ticketOrder.setPayStatus(response.getPayStatus());
                ticketOrder.setRefOrderNo(response.getOrderNo());//票务系统 订单号
                if(!CollectionUtils.isEmpty(response.getConsumeVoucherList())){
                    ticketOrder.setConsumeVoucherList(ModelConverterUtil.toVos(response.getConsumeVoucherList(), GHTicketOrder.ConsumeVoucherInfo.class));
                }
                ticketOrder.setStatus(1);
                ticketOrder = ticketOrderRepository.saveEntity(ticketOrder);

                Map<String, String> parameters = new HashMap<>();
                parameters.put("MallID", String.valueOf(request.getMallID()));
                parameters.put("UserID", String.valueOf(ticketOrder.getUserID()));
                parameters.put("RefOrderNo", ticketOrder.getRefOrderNo());
                parameters.put("UseDate", ticketOrder.getUseDate());
                parameters.put("DayPartName", ticketOrder.getDayPartName());
                parameters.put("DayPartStartTime", ticketOrder.getDayPartStartTime());
                parameters.put("DayPartEndTime", ticketOrder.getDayPartEndTime());
                parameters.put("Quantity", String.valueOf(ticketOrder.getQuantity()));
                parameters.put("Mobile", ticketOrder.getMobile());
                parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(ticketOrder.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));

                mqMessageUtil.sendMessage("GuangHuanTickeOrder", parameters);


                return response;

            }else{
                ticketOrder.setStatus(2);
                ticketOrderRepository.saveEntity(ticketOrder);
            }
        }

        throw new BizException(0, "下单失败");

    }

    /**
     * 查询订单详情
     */
    public GetOrderDetailResponse getOrder(GetOrderDetailRequest request){

        if(StringUtils.isEmpty(request.getOrderNo())){
            throw new BizException(-2, "参数异常");
        }
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetOrder");
            setArgs(new ArrayList<>() {{
                add(request.getOrderNo());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var response = resp.getFormatData(GetOrderDetailResponse.class);

        if (response != null) {
            return response;
        }

        throw new BizException(0, "未查询到订单信息");
    }

    /**
     * 查询订单列表接口
     */
    public GetOrderListResponse getOrderList(GetOrderListRequest request){

        request.setUserId(LoginUtil.getUserId());
        //先查询用户
        var userInfo = getMallcard(new BaseUserIdRequest(){{
            setUserId(request.getUserId());
            setMallID(request.getMallID());
        }}, true);

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("GetOrderList");
            setArgs(new ArrayList<>() {{
                add(String.valueOf(request.getPageIndex()));
                add(String.valueOf(request.getPageSize()));
                add(userInfo.getCardNo());
                add(String.valueOf(request.getIsCurrentDate()));
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var response = resp.getFormatData(GetOrderListResponse.class);

        if (response != null) {
            return response;
        }

        throw new BizException(0, "未查询到产品信息");
    }


    /**
     * 退单申请接口
     */
    public Boolean refundOrder(RefundOrderRequest request){

        if(StringUtils.isEmpty(request.getOrderNo()) ||StringUtils.isEmpty(request.getEticketNo()) || request.getQuantity() <= 0){
            throw new BizException(-2, "参数异常");
        }

        //先查询用户
        var userInfo = getMallcard(request, true);
        var userData = getCurrUser(request, true);

        var refundOrderNo = autoIncrementedStringRepository.getNextCode("TOR"+request.getMallID(), request.getMallID(), "GHGWGY_TicketRefundOrder", "RefundOrderNo", 0L, "00000000");

        //todo 增加 用户校验
        Criteria whereOrder = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("UserID").is(request.getUserId()).and("RefOrderNo").is(request.getOrderNo());
        GHTicketOrder dbOrder = ticketOrderRepository.queryOne(whereOrder);

        //订单进表
        GHTicketReturnOrder ticketOrder = GHTicketReturnOrder.CreateEntity(GHTicketReturnOrder.class);
        ticketOrder.setMallid(request.getMallID());
        ticketOrder.setRefundOrderNo(refundOrderNo);
        if(dbOrder != null){
            ticketOrder.setOrderNo(dbOrder.getOrderNo());
        }
        ticketOrder.setRefOrderNo(request.getOrderNo()); // 票务系统单号
        ticketOrder.setOrderNo(dbOrder.getOrderNo());
        ticketOrder.setQuantity(request.getQuantity());
        ticketOrder.setReason(request.getReason());
        ticketOrder.seteTicketNo(request.getEticketNo());
        ticketOrder.setQuantity(request.getQuantity());
        ticketOrder.setUserID(userData.getID());
        ticketOrder.setMobile(userData.getMobile());
        ticketOrder.setNickName(userData.getNickName());
        ticketOrder.setCardNo(userInfo.getCardNo());

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("RefundOrder");
            setArgs(new ArrayList<>() {{
                add(request.getOrderNo());
                add(refundOrderNo);
                add(String.valueOf(request.getQuantity()));
                add(request.getEticketNo());
                add(request.getReason());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            ticketOrder.setStatus(0);
            ticketReturnOrderRepository.saveEntity(ticketOrder);
            throw new BizException(0, resp.getMessage());
        }
        ticketOrder.setStatus(1);
        ticketReturnOrderRepository.saveEntity(ticketOrder);

        return true;

    }


    /**
     * 14、	用户待核销数统计接口
     */
    public CountCanUseResponse countCanUse(BaseUserIdRequest request){

        //先查询用户
        var userInfo = getMallcard(request, true);

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("CountCanUse");
            setArgs(new ArrayList<>() {{
                add(userInfo.getCardNo());
            }});
        }});
        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }
        throw new BizException(0, "未查询到用户订单信息");

    }



    //region service api

    /**
     * 核销通知
     * 光环 票务预约 - 回调通知
     */
    public BizResult consumeNotify(TicketConsumeRequest request) {

        //查询 订单
        Criteria whereOrder = Criteria.where("OrderNo").is(request.getDisOrderNo()).and("RefOrderNo").is(request.getOrderNo());
        GHTicketOrder dbOrder = ticketOrderRepository.queryOne(whereOrder);
        if(dbOrder != null){
            var recordNo = autoIncrementedStringRepository.getNextCode("TOC"+dbOrder.getMallid(), dbOrder.getMallid(), "GHGWGY_TicketOrderConsume", "RecordNo", 0L, "00000000");

            //订单进表
            GHTicketConsume ticketOrder = GHTicketConsume.CreateEntity(GHTicketConsume.class);
            ticketOrder.setMallid(dbOrder.getMallid());
            ticketOrder.setRecordNo(recordNo);
            ticketOrder.setUserID(dbOrder.getUserID());//核销消息订阅 增加用户标识
            ticketOrder.setOrderNo(dbOrder.getOrderNo());
            ticketOrder.setRefOrderNo(dbOrder.getRefOrderNo());
            ticketOrder.setQuantity(request.getQuantity());
            ticketOrder.seteTickets(request.getEtickets());
            ticketOrder = ticketOrderConsumeRepository.saveEntity(ticketOrder);

            Map<String, String> parameters = new HashMap<>();
            parameters.put("MallID", String.valueOf(ticketOrder.getMallid()));
            parameters.put("UserID", String.valueOf(ticketOrder.getUserID()));
            parameters.put("RecordNo", ticketOrder.getRecordNo());
            parameters.put("OrderNo", ticketOrder.getOrderNo());
            parameters.put("RefOrderNo", ticketOrder.getRefOrderNo());
            parameters.put("Quantity", String.valueOf(ticketOrder.getQuantity()));
            parameters.put("CreateTime", DateTimeUtil.getLocalDateTimeToStr(ticketOrder.getCreateTime(), DateTimeUtil.DATETIME_FORMAT));

            mqMessageUtil.sendMessage("GuangHuanTickeConsume", parameters);
            return BizResultUtil.success();

        }


        return BizResultUtil.fail(0, "未查询到订单");

    }
    //endregion

}
