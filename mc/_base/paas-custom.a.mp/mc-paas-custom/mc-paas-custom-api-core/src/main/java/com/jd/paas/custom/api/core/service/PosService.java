package com.jd.paas.custom.api.core.service;

import com.jd.paas.custom.api.contract.request.PayRefundCompensateOrderRequest;
import com.jd.paas.custom.api.contract.request.RefundCompensateOrderListRequest;
import com.jd.paas.custom.api.contract.request.RefundCompensateOrderRequest;
import com.jd.paas.custom.api.contract.response.PayRefundCompensateOrderDTO;
import com.jd.paas.custom.api.contract.response.RefundCompensateOrderDTO;
import com.jd.paas.custom.api.contract.response.RefundCompensateOrderListDTO;
import com.jd.paas.custom.api.core.client.mall.ClientMall;
import com.jd.paas.custom.api.core.client.mall.dto.GetShopInfoRequest;
import com.jd.paas.custom.api.core.client.mall.dto.MallResponseModel;
import com.jd.paas.custom.api.core.client.mall.dto.ShopInfoModel;
import com.jd.paas.custom.api.core.client.paycenter.ClientPay;
import com.jd.paas.custom.api.core.client.paycenter.dto.PayOrderRequest;
import com.jd.paas.custom.api.core.client.usercenter.ClientUser;
import com.jd.paas.custom.api.core.client.usercenter.dto.BonusPostRequest;
import com.jd.paas.custom.api.core.client.usercenter.dto.GetMallCardRequest;
import com.jd.paas.custom.api.core.client.usercenter.dto.GetMallCardResponse;
import com.jd.paas.custom.api.core.client.usercenter.dto.UserBaseResponse;
import com.jd.paas.custom.api.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.api.core.repository.mongo.RefundCompensateOrderLogRepository;
import com.jd.paas.custom.api.core.repository.mongo.RefundCompensateOrderRepository;
import com.jd.paas.custom.common.Pager;
import com.jd.paas.custom.common.enums.CodeEnum;
import com.jd.paas.custom.common.enums.CommonEnum;
import com.jd.paas.custom.common.enums.CompensateStatusEnum;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.utils.BizResultUtil;
import com.jd.paas.custom.common.utils.MyStrUtil;
import com.jd.paas.custom.pojo.mongo.pos.PayInfoEntity;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrder;
import com.jd.paas.custom.pojo.mongo.pos.RefundCompensateOrderLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/2/13 13:54
 * @Desc pos逻辑
 */
@Service
public class PosService {

    @Autowired
    private RefundCompensateOrderRepository refundCompensateOrderRepository;

    @Autowired
    private RefundCompensateOrderLogRepository refundCompensateOrderLogRepository;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientPay clientPay;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private ClientMall clientMall;

    /**
     * 查询退货补偿单
     * @param request
     * @return
     */
    public BizResult<RefundCompensateOrderDTO> refundCompensateOrder(RefundCompensateOrderRequest request) {
        if(request.getMallId() == 0 || StringUtils.isBlank(request.getOrderNo())){
            throw new BizException("退货补偿单不存在");
        }
        RefundCompensateOrder refundCompensateOrder = refundCompensateOrderRepository.findByCompensateOrderNo(request.getMallId(), request.getOrderNo());
        if(refundCompensateOrder == null)
            throw new BizException("退货补偿单不存在");
        RefundCompensateOrderDTO refundCompensateOrderDTO = new RefundCompensateOrderDTO();
        refundCompensateOrderDTO.setMallId(refundCompensateOrder.getMallId());
        refundCompensateOrderDTO.setOrderNo(refundCompensateOrder.getOrderNo());
        refundCompensateOrderDTO.setTradeId(refundCompensateOrder.getTradeId());
        refundCompensateOrderDTO.setTradeSerialNo(refundCompensateOrder.getTradeSerialNo());
        refundCompensateOrderDTO.setShopName(refundCompensateOrder.getShopName());
        refundCompensateOrderDTO.setAmount(refundCompensateOrder.getAmount());
        refundCompensateOrderDTO.setConsumeTime(refundCompensateOrder.getConsumeTime());
        refundCompensateOrderDTO.setMobile(refundCompensateOrder.getMobile());
        refundCompensateOrderDTO.setCardNo(refundCompensateOrder.getCardNo());
        CompensateStatusEnum anEnum = CommonEnum.getEnum(refundCompensateOrder.getCompensateStatus(), CompensateStatusEnum.class);
        refundCompensateOrderDTO.setCompensateStatus(anEnum.getCode());
        refundCompensateOrderDTO.setCompensateStatusDesc(anEnum.getDesc());
        refundCompensateOrderDTO.setRealAmount(MyStrUtil.getAmount(refundCompensateOrder.getRealAmount()));
        refundCompensateOrderDTO.setBonusAmount(BigDecimal.ZERO);
        if(refundCompensateOrder.getCompensateBonus()!=null)
        {
            refundCompensateOrderDTO.setBonusAmount(MyStrUtil.getAmount(refundCompensateOrder.getCompensateBonus().getRealBonusAmount()));
        }
        refundCompensateOrderDTO.setCouponAmount(refundCompensateOrderDTO.getRealAmount()
                .subtract(refundCompensateOrderDTO.getBonusAmount()));
        refundCompensateOrderDTO.setCompensateRemark(refundCompensateOrder.getCompensateRemark());
        refundCompensateOrderDTO.setCreateTime(refundCompensateOrder.getCreateTime());
        if(refundCompensateOrder.getPayStatus() == 0)
            refundCompensateOrder.setPayStatus(1);
        refundCompensateOrderDTO.setPayStatus(refundCompensateOrder.getPayStatus());
        refundCompensateOrderDTO.setPayStatusDesc(transPayStatus(refundCompensateOrder.getPayStatus()));
        MallResponseModel<ShopInfoModel> shopInfo_res = clientMall.GetShopInfo(new GetShopInfoRequest(refundCompensateOrder.getMallId(), refundCompensateOrder.getShopId()));
        if(shopInfo_res.getCode() == 1 && shopInfo_res.getData()!=null)
        {
            refundCompensateOrderDTO.setShopIcon(shopInfo_res.getData().Logo);
        }

        return BizResultUtil.success(refundCompensateOrderDTO);
    }

    private String transPayStatus(int payStatus) {
        switch (payStatus){
            case 2:
                return "支付中";
            case 3:
                return "已支付";
            default:
                return "待支付";
        }
    }

    /**
     * 支付单创建
     * @param request
     * @return
     */
    public BizResult<PayRefundCompensateOrderDTO> payRefundCompensateOrder(PayRefundCompensateOrderRequest request) {
        if(request.getMallId() == 0 || StringUtils.isBlank(request.getOrderNo())){
            throw new BizException("退货补偿单不存在");
        }
        RefundCompensateOrder refundCompensateOrder = refundCompensateOrderRepository.findByCompensateOrderNo(request.getMallId(), request.getOrderNo());
        if(refundCompensateOrder == null)
            throw new BizException("退货补偿单不存在");
        if(!refundCompensateOrder.getCompensateStatus().equals(CompensateStatusEnum.WAIT_CONFIRM.getCode())){
            throw new BizException("只有待确认的补偿单才能支付");
        }
        // 存在支付中的无需重复创建
        if(refundCompensateOrder.getPayStatus() ==3){
            throw new BizException("补偿单已支付完成，无需重复支付");
        }
        if(refundCompensateOrder.getPayStatus() ==2 && refundCompensateOrder.getPayInfo()!=null
            && refundCompensateOrder.getPayInfo().getExpireTime().compareTo(LocalDateTime.now())>0){
            return BizResultUtil.success(CodeEnum.ORDER_PAYING,new PayRefundCompensateOrderDTO(refundCompensateOrder.getOrderNo(),refundCompensateOrder.getPayInfo().getPayOrderId()));
        }

        PayInfoEntity payInfoEntity = new PayInfoEntity();
        payInfoEntity.setUserId(LoginUtil.getUserId());
        // 查询会员信息
        UserBaseResponse<GetMallCardResponse> mallCard_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallId(), payInfoEntity.getUserId()));
        if(mallCard_res.getCode()!=1 || mallCard_res.getData() == null)
            throw new BizException(mallCard_res.getMessage());
        payInfoEntity.setMobile(mallCard_res.getData().getMobile());
        payInfoEntity.setCardNo(mallCard_res.getData().getCardNo());
        payInfoEntity.setPayAmount(refundCompensateOrder.getRealAmount());
        payInfoEntity.setCreatePayTime(LocalDateTime.now());
        payInfoEntity.setExpireTime(LocalDateTime.now().plusMinutes(15));
        String payOrderNo = autoIncrementedRepository.getNextCode("RCOP","RefundCompensateOrder","PayOrderNo","0000000");
        payInfoEntity.setPayOrderNo(payOrderNo);
        // 创建支付单(0元直接支付成功)
        if(refundCompensateOrder.getRealAmount() == 0)
        {
            // 添加日志
            createLog(refundCompensateOrder.getOrderNo(), "支付金额为0，无需支付", "", payInfoEntity.getMobile());
            payInfoEntity.setRealPayTime(LocalDateTime.now());
            // 补偿积分
            compensateBonus(refundCompensateOrder);

            refundCompensateOrder = refundCompensateOrder.ProxyClass();
            refundCompensateOrder.setPayStatus(3);//支付完成
            refundCompensateOrder.setCompensateStatus(CompensateStatusEnum.SUCCESS.getCode());
            refundCompensateOrder.setPayInfo(payInfoEntity);
            refundCompensateOrderRepository.updateOne(refundCompensateOrder.getId(),refundCompensateOrder.getChangeMap());

            return BizResultUtil.success(CodeEnum.ORDER_PAYED,new PayRefundCompensateOrderDTO(refundCompensateOrder.getOrderNo(),""));
        }

        try {
            var payResult = clientPay
                    .createOrder(new PayOrderRequest(payInfoEntity.getPayOrderNo(),
                            refundCompensateOrder.getRealAmount(), request.getMallId(),
                            String.format("提货补偿-%s-%s", refundCompensateOrder.getShopName(),refundCompensateOrder.getMobile()),
                            payInfoEntity.getUserId(),
                            15,
                            39, //支付类型 退货补偿
                            request.getCallbackUrl() + refundCompensateOrder.getOrderNo()));
            if (payResult.getCode() == 1) {
                createLog(refundCompensateOrder.getOrderNo(), "用户创建支付订单成功,支付中心订单号:"+payResult.getData().PayOrderId, payResult.getData().PayOrderId, payInfoEntity.getMobile());
                payInfoEntity.setPayOrderId(payResult.getData().PayOrderId);
                payInfoEntity.setTransactionId(payResult.getData().TransactionId);
                refundCompensateOrder.setPayStatus(2);
            } else {
                // 创建支付单失败
                createLog(refundCompensateOrder.getOrderNo(), String.format("用户创建支付订单失败：%s", payResult.getMessage()), "", payInfoEntity.getMobile());
                refundCompensateOrder.setPayStatus(1);
                return BizResultUtil.fail("支付失败,"+payResult.getMessage());
            }
        } finally {
            refundCompensateOrder.setPayInfo(payInfoEntity);
            // 更新支付支付状态
            refundCompensateOrderRepository.updatePayStatus(refundCompensateOrder);
        }
        return BizResultUtil.success(new PayRefundCompensateOrderDTO(refundCompensateOrder.getOrderNo(),refundCompensateOrder.getPayInfo().getPayOrderId()));
    }

    /**
     * 补偿积分
     * @param compensateOrder
     */
    private void compensateBonus(RefundCompensateOrder compensateOrder) {
        if(compensateOrder.getCompensateBonus().getSurplusBonus()<0){
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-compensateOrder.getCompensateBonus().getSurplusBonus());
            bonusPost.setBonusAction(105);// 积分补偿
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(compensateOrder.getUserId());
            bonusPost.setCreator("");
            bonusPost.setMallID(compensateOrder.getMallId());
            bonusPost.setReason("积分补偿");
            bonusPost.setUserID(compensateOrder.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(compensateOrder.getOrderNo());
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            createLog(compensateOrder.getOrderNo(), "补偿积分成功，补偿积分"+bonusPost.getBonus(), "", "订单确认");
            if (bonusResult.getCode() != 1) {
                createLog(compensateOrder.getOrderNo(), "积分补偿失败："+bonusResult.getMessage(), "", "订单确认");
            }
        }
    }


    private void createLog(String orderNo, String msg, String refNo,String opName)
    {
        RefundCompensateOrderLog refundCompensateOrderLog = new RefundCompensateOrderLog();
        refundCompensateOrderLog.setOrderNo(orderNo);
        refundCompensateOrderLog.setRefNo(refNo);
        refundCompensateOrderLog.setMessage(msg);
        refundCompensateOrderLog.setOperatorID(LoginUtil.getUserId());
        refundCompensateOrderLog.setOperatorName(opName);
        refundCompensateOrderLog.setOperatorTime(LocalDateTime.now());
        refundCompensateOrderLogRepository.insert(refundCompensateOrderLog);
    }

    /**
     * 当前登录用户退货补偿单支付列表
     * @param request
     * @return
     */
    public Pager<RefundCompensateOrderListDTO> refundCompensateOrderList(RefundCompensateOrderListRequest request) {
        List<Integer> compensateStatus = new ArrayList<>();
        compensateStatus.add(CompensateStatusEnum.SUCCESS.getCode());
        compensateStatus.add(CompensateStatusEnum.WAIT_CONFIRM.getCode());
        request.setCompensateStatusList(compensateStatus);
        Pager<RefundCompensateOrder> listPage = refundCompensateOrderRepository.getListPage(LoginUtil.getUserId(),request);
        List<RefundCompensateOrderListDTO> retData = listPage.getData().stream().map(e -> {
            RefundCompensateOrderListDTO refundCompensateOrderListDTO = new RefundCompensateOrderListDTO();
            refundCompensateOrderListDTO.setOrderNo(e.getOrderNo());
            refundCompensateOrderListDTO.setShopName(e.getShopName());
            refundCompensateOrderListDTO.setAmount(e.getAmount());
            refundCompensateOrderListDTO.setConsumeTime(e.getConsumeTime());
            refundCompensateOrderListDTO.setRealAmount(MyStrUtil.getAmount(e.getRealAmount()));
            refundCompensateOrderListDTO.setCreateTime(e.getCreateTime());
            if(e.getPayStatus() == 0)
                e.setPayStatus(1);
            refundCompensateOrderListDTO.setPayStatus(e.getPayStatus());
            refundCompensateOrderListDTO.setPayStatusDesc(transPayStatus(e.getPayStatus()));
            return refundCompensateOrderListDTO;
        }).collect(Collectors.toList());
        return new Pager<>(listPage.getPageIndex(), listPage.getPageIndex(), listPage.getTotalCount(), retData);
    }
}
