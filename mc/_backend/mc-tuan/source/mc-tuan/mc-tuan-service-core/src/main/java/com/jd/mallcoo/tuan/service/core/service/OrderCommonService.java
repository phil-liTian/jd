package com.jd.mallcoo.tuan.service.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.service.contract.dto.MallOrderListViewModel;
import com.jd.mallcoo.tuan.service.contract.dto.OrderDetailModel;
import com.jd.mallcoo.tuan.service.contract.dto.OrderListEntity;
import com.jd.mallcoo.tuan.service.contract.dto.OrderListItem;
import com.jd.mallcoo.tuan.service.contract.request.GetOrderListParam;
import com.jd.mallcoo.tuan.service.contract.request.OrderDetailParam;
import com.jd.mallcoo.tuan.service.contract.request.OrderListParam;
import com.jd.mallcoo.tuan.service.contract.response.OrderDetailResponse;
import com.jd.mallcoo.tuan.service.contract.response.OrderListModel;
import com.jd.mallcoo.tuan.service.contract.response.OrderListResponse;
import com.jd.mallcoo.tuan.service.core.client.MallApiClient;
import com.jd.mallcoo.tuan.service.core.client.UserApiClient;
import com.jd.mallcoo.tuan.service.core.client.dto.GetUserBatchModel;
import com.jd.mallcoo.tuan.service.core.client.dto.MallModel;
import com.jd.mallcoo.tuan.service.core.client.dto.UserBatchCModel;
import com.jd.mallcoo.tuan.service.core.client.request.GetMallInfoListRequest;
import com.jd.mallcoo.tuan.service.core.client.request.GetUserBatchRequest;
import com.jd.mallcoo.tuan.service.core.client.response.UserBatchDicCModel;
import com.jd.mallcoo.tuan.service.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.service.core.repository.mongo.TuanRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.service.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItem;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class OrderCommonService {

    @Autowired
    private OrderExtendRepository orderExtendRepository;
    @Autowired
    private TuanRepository tuanRep;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private UserApiClient userApiClient;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private MallApiClient mallApiClient;

    /**
     * 获取订单扩展表
     * @param orderId 订单ID
     * @return 订单扩展信息
     */
    public OrderExtend getOrderExtend(String orderId) {
        if (StringUtils.isEmpty(orderId))
            return null;
        return orderExtendRepository.getById(orderId);
    }

    /**
     * 分页查询订单列表
     * @param request 订单列表查询参数
     * @return 订单列表响应结果
     */
    public ResponseModel<OrderListModel> orderList(OrderListParam request) {
        OrderListModel data = new OrderListModel();
        data.setOrders(new ArrayList<>());
        // 参数判断
        if (request == null || request.getMallId() < 1 || (request.getUserId() < 1 && StringUtils.isEmpty(request.getMobile()) && StringUtils.isEmpty(request.getCardNO()))) {
            return new ResponseModel<>(CodeEnum.UserDataError);
        }

        if (request.getUserId() < 1) {
            if (!StringUtils.isEmpty(request.getMobile())) {
                request.setUserId(getUserId(request.getMallId(), 2, request.getMobile()));
            }
            if (request.getUserId() < 1 && !StringUtils.isEmpty(request.getCardNO())) {
                request.setUserId(getUserId(request.getMallId(), 3, request.getCardNO()));
            }
            if (request.getUserId() < 1) {
                return new ResponseModel<>(CodeEnum.UserDataError, data);
            }
        }

        // 团购Id
        List<TuanOffer> tuans = new ArrayList<>();
        if (request.getCategoryIDs() != null && !request.getCategoryIDs().isEmpty()) {
            // 先根据catrgoryid查询所有的tuanid
            tuans = tuanRep.getTuanList(request.getMallId(), request.getCategoryIDs());
        }

        // 增加订单状态筛选
        List<Integer> orderStatusList = new ArrayList<>();
        if (!StringUtils.isEmpty(request.getOrderStatus())) {
            String[] statuses = request.getOrderStatus().split("-");
            for (String item : statuses) {
                try {
                    orderStatusList.add(Integer.valueOf(item));
                } catch (Exception e) {
                    // 忽略无效的枚举值
                }
            }
        }

        // 执行sql查询，查询团购订单数据
        List<Order> orders = orderRepository.getUserOrders(request.getMallId(), request.getUserId(), request.getPreviousID(), tuans, orderStatusList, request.getCount());
        if (orders == null) {
            // 没有查询到数据，依然认为成功，只是返回数据为空
            return new ResponseModel<>(data);
        }

        List<OrderListEntity> orderListEntities = new ArrayList<>();
        for (Order order : orders) {
            OrderListEntity entity = new OrderListEntity();
            entity.setCashPayStatus(order.getCashPayStatus());
            entity.setCount(order.getBuyCount());
            entity.setCreateTimestamp(order.getCreateTimestamp());
            entity.setExpireTimestamp(order.getExpireTime().atZone(ZoneId.systemDefault()).toEpochSecond());
            entity.setPayTimestamp(order.getPayTime().atZone(ZoneId.systemDefault()).toEpochSecond());
            entity.setId(order.getId());
            entity.setMarketPrice(order.getMarketPrice());
            entity.setOrderStatus(order.getOrderStatus());
            entity.setPayCash(order.getPayCash());
            entity.setTotalPrice(order.getTotalPrice());
            entity.setTuanBigImage(order.getTuanBigImage());
            entity.setTuanBuyLimit(order.getTuanBuyLimit());
            entity.setTuanId(order.getTuanId());
            entity.setTuanName(order.getTuanName());
            entity.setTuanPrice(order.getTuanPrice());
            entity.setTuanSmallImage(order.getTuanSmallImage());
            entity.setTuanType(order.getTuanType());
            entity.setTuanVersion(order.getTuanVersion());
            entity.setPayOrderCreated(order.isPayOrderCreated());
            entity.setScorePrice(order.getScorePrice());
            entity.setUsedScore(BigDecimal.valueOf(order.getUsedScore()));
            orderListEntities.add(entity);
        }
        data.setOrders(orderListEntities);
        return new ResponseModel<>(data);
    }

    /**
     * 查询团购订单明细信息
     * @param request 订单详情参数
     * @return 订单详情响应结果
     */
    public ResponseModel<OrderDetailResponse> queryOrderDetail(OrderDetailParam request) {
        OrderDetailResponse data = new OrderDetailResponse();
        data.setOrder(new OrderDetailModel());

        // 参数判断
        if (request == null || request.getMallId() < 1 || StringUtils.isEmpty(request.getOrderItemId())) {
            return new ResponseModel<>(CodeEnum.SYSTEM_PARAM_ERROR);
        }

        // 获取这条订单明细
        OrderItem orderItem = orderItemRepository.getOrderItemByIdAndMallId(request.getOrderItemId(), request.getMallId());

        if (orderItem == null || StringUtils.isEmpty(orderItem.getOrderId())) {
            // 没有查询到数据，依然认为成功，只是返回数据为空
            return new ResponseModel<>(data);
        }

        // 执行sql查询，查询团购订单数据
        Order order = orderRepository.getOrder(orderItem.getOrderId());
        if (order == null || StringUtils.isEmpty(order.getId()) || order.getMallId() != request.getMallId()) {
            // 没有查询到数据，依然认为成功，只是返回数据为空
            return new ResponseModel<>(data);
        }

        OrderDetailModel orderDetail = new OrderDetailModel();
        orderDetail.setCashPayStatus(order.getCashPayStatus());
        orderDetail.setCount(order.getBuyCount());
        orderDetail.setCreateTimestamp(order.getCreateTimestamp());
        orderDetail.setPayTimestamp(order.getPayTime().atZone(ZoneId.systemDefault()).toEpochSecond());
        orderDetail.setId(order.getId());
        orderDetail.setPayChannel(orderItem.getPayChannel());
        orderDetail.setOrderStatus(order.getOrderStatus());
        orderDetail.setPayCash(order.getPayCash());
        orderDetail.setTotalPrice(order.getTotalPrice());
        orderDetail.setTuanId(order.getTuanId());
        orderDetail.setOrderName(order.getTuanName());
        orderDetail.setTuanType(order.getTuanType());
        orderDetail.setGroupStatus(order.getGroupStatus());
        orderDetail.setScorePrice(order.getScorePrice());
        orderDetail.setUsedScore(BigDecimal.valueOf(order.getUsedScore()));
        orderDetail.setScoreStatus(order.getScoreStatus());
        orderDetail.setUserId(order.getUserId());
        orderDetail.setUserMobile(order.getUserMobile());
        orderDetail.setNickName(order.getNickName());
        orderDetail.setMallId(order.getMallId());
        orderDetail.setRefundOrderId(orderItem.getRefundOrderId());

        data.setOrder(orderDetail);
        return new ResponseModel<>(data);
    }

    /**
     * 查询订单
     * @param orderId 订单号
     * @return 订单信息
     */
    public Order getOrder(String orderId) {
        if (orderId == null || orderId.isEmpty()) {
            return null;
        }
        return orderRepository.getOrder(orderId);
    }

    /**
     * 根据订单号查询订单详情
     * @param orderId 订单号
     * @return 订单项列表
     */
    public List<OrderItem> getOrderItems(String orderId) {
        if (orderId == null || orderId.isEmpty()) {
            return null;
        }
        return orderItemRepository.getOrderItemsByOrderId(orderId);
    }

    public ResponseModel<OrderListResponse> getOrderList(GetOrderListParam request) {
        OrderListResponse result = new OrderListResponse();
        if (request == null) {
            return new ResponseModel<>(CodeEnum.SYSTEM_PARAM_ERROR, result);
        }
        List<Long> mallIdList = new ArrayList<>();
        if (request.getMallID() < 1) {
            if (request.getMainID() != null && !request.getMainID().isEmpty()) {
                GetMallInfoListRequest mallRequest = new GetMallInfoListRequest();
                mallRequest.setMainID(request.getMainID());
                var mallResult = mallApiClient.getMallInfoList(mallRequest);
                if (mallResult.code != 1 || mallResult.data == null || mallResult.data.isEmpty()) {
                    return new ResponseModel<>(CodeEnum.SYSTEM_PARAM_ERROR, result);
                }
                mallIdList = mallResult.data.stream().map(MallModel::getMallID).collect(Collectors.toList());
            }
        } else {
            mallIdList.add(request.getMallID());
        }
        if (mallIdList.isEmpty()) {
            return new ResponseModel<>(CodeEnum.MallIdEmpty, result);
        }
        List<MallOrderListViewModel> orderList = orderRepository.getMallOrderList(mallIdList, request.getPayStartTime(), request.getPayEndTime(), request.getPreviousID(), request.getTuanID(), request.getOrderID(), request.getOrderItemID(), request.getCount());
        if (orderList != null && !orderList.isEmpty()) {
            String previousID = "";
            List<OrderListItem> list = new ArrayList<>();
            OrderListItem orderListItem = null;
            for (MallOrderListViewModel item : orderList) {
                boolean isHasRefund = item.getRefundOrderId() != null && !item.getRefundOrderId().isEmpty();
                orderListItem = new OrderListItem();
                orderListItem.setMallId(item.getMallId());
                orderListItem.setTuanId(item.getTuanId());
                orderListItem.setTuanName(item.getTuanName());
                orderListItem.setOrderID(item.getOrderID());
                orderListItem.setItemNo(item.getID());
                orderListItem.setPayTime(item.getPayTime());
                orderListItem.setBuyQuantity(1);
                orderListItem.setMobile(item.getUserMobile());
                orderListItem.setUserName(item.getUserName() == null || item.getUserName().isEmpty() ? item.getNickName() : item.getUserName());
                orderListItem.setPayAmount(item.getItemCash());
                orderListItem.setPayBonus(item.getItemScore());
                orderListItem.setPayStatus((item.getOrderStatus() == 40 || item.getOrderStatus() == 60) ? 20 : 10);
                orderListItem.setHasRefund(isHasRefund);
                orderListItem.setRefundOrderId(item.getRefundOrderId());
                orderListItem.setRefundBouns(0.0);
                orderListItem.setRefundAmount(0.0);
                orderListItem.setRefundTime("");
                if (isHasRefund) {
                    orderListItem.setRefundBouns(item.getItemScore());
                    orderListItem.setRefundAmount(item.getItemCash());
                    orderListItem.setRefundTime(item.getRefundTime().isAfter(TimeUtil.MinValue) ? item.getRefundTime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) : "");
                }
                previousID = item.getID();
                list.add(orderListItem);
            }
            result.setPreviousID(previousID);
            result.setOrders(list);
            return new ResponseModel<>(result);
        }

        return new ResponseModel<>(result);
    }


    /**
     * 获取用户Id
     * @param mallID 商城ID
     * @param paraType 参数类型：1：用户ID，2：手机号，3：会员卡号,6:微信OpenID
     * @param paraValue 参数值
     * @return 用户ID
     */
    private long getUserId(long mallID, int paraType, String paraValue) {
        GetUserBatchRequest userReq = new GetUserBatchRequest();
        userReq.setGetList(new ArrayList<>());

        GetUserBatchModel batchModel = new GetUserBatchModel();
        batchModel.setMallID(mallID);
        batchModel.setParaType(paraType);
        batchModel.setParaValue(paraValue);
        batchModel.setRefID(String.valueOf(paraType));
        userReq.getGetList().add(batchModel);

        ResultVO<UserBatchDicCModel> userInfo = userApiClient.getUserBatch(userReq);

        if (userInfo.code != 1 || userInfo.data == null || userInfo.data.getUserBatchDic() == null) {
            return 0;
        }
        return userInfo.data.getUserBatchDic().values().stream()
                .findFirst()
                .map(UserBatchCModel::getUserID)
                .orElse(0L);
    }


}
