package com.jd.paas.custom.api.core.service;

import cn.hutool.core.date.DatePattern;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.jd.paas.custom.api.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.api.contract.request.nolicensecar.NoLicenseCarAccessRequest;
import com.jd.paas.custom.api.contract.response.nolicensecar.*;
import com.jd.paas.custom.api.core.client.mall.dto.MallResponseModel;
import com.jd.paas.custom.api.core.client.park.ClientPark;
import com.jd.paas.custom.api.core.client.park.dto.ParkInfoDto;
import com.jd.paas.custom.api.core.client.trdHttp.ClientTrdHttp;
import com.jd.paas.custom.api.core.client.trdHttp.dto.AnyHttpRequest;
import com.jd.paas.custom.api.core.client.trdHttp.dto.AnyInvokeBaseModel;
import com.jd.paas.custom.api.core.client.trdHttp.dto.ApiResult;
import com.jd.paas.custom.api.core.repository.mongo.AutoIncrementedRepository;
import com.jd.paas.custom.common.exception.BizException;
import com.jd.paas.custom.common.exception.ResultV0Exception;
import com.jd.paas.custom.common.utils.EncryptUtil;
import com.jd.paas.custom.common.utils.JsonUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2023/7/10
 * @Desc 无牌车服务接口
 */
@Service
public class NoLicenseCarService {

    @Autowired
    private ClientTrdHttp clientTrdHttp;

    @Autowired
    private AutoIncrementedRepository autoIncrementedRepository;

    @Autowired
    private ClientPark clientPark;

    /**
     * 处理无牌车出入场
     * @param request 无牌车出入场请求
     * @return 无牌车出入场响应
     */
    public NoLicenseCarAccessDTO processAccess(NoLicenseCarAccessRequest request){
        // 校验request中必传参数不能为空
        if(StringUtils.isBlank(request.getOpenid())||StringUtils.isBlank(request.getDeviceId())){
            throw new ResultV0Exception("openid、闸机号不能为空");
        }
        // 闸机号
        if(request.getMallId() == 10023 && request.getDeviceId().contains(","))
        {
            // 去最后一个逗号后面的
            request.setDeviceId(request.getDeviceId()
                    .substring(request.getDeviceId().lastIndexOf(",")+1));
        }
        try {
            // 查询停车场
            MallResponseModel<List<ParkInfoDto>> park_list = clientPark.GetParkList(new BaseMallIdRequest(request.getMallId()));
            if(park_list.getCode()!=1 || CollectionUtils.isEmpty(park_list.getData())){
                throw new ResultV0Exception("查询停车场失败");
            }
            ParkInfoDto parkInfoDto = park_list.getData().stream()
                    .filter(e -> StringUtils.isNotBlank(e.getParkCode())
                            && e.getParkCode().equals(request.getParkCode()))
                    .findFirst().orElse(null);
            if (parkInfoDto == null && park_list.getData().size()>1)
                throw new ResultV0Exception("停车场配置有误");
            if(parkInfoDto == null && park_list.getData().size()==1)
                parkInfoDto = park_list.getData().stream().findFirst().get();
            if(StringUtils.isNotBlank(request.getSupplier())
                    &&request.getSupplier().equals("ymzh")){
                // 调用云盟智慧无牌车出入场接口
                return ymzhAccess(request,parkInfoDto);
            }
            // 根据商场查询 车场token
            String token = getParkToken(request,parkInfoDto.getId());
            // 调用无牌车出入场接口
            if(request.getType() == 1)//入场
                return accessEnter(request, token);
            NoLicenseCarAccessDTO noLicenseCarAccessDTO = accessExit(request, token);
            noLicenseCarAccessDTO.setParkId(parkInfoDto.getId());
            return noLicenseCarAccessDTO;
        } catch (Exception e) {
            throw new ResultV0Exception(0,e.getMessage());
        }
    }

    /**
     * 云盟智慧停车场-无牌车
     * @param request
     * @param parkInfoDto
     * @return
     */
    private NoLicenseCarAccessDTO ymzhAccess(NoLicenseCarAccessRequest request, ParkInfoDto parkInfoDto) {
        // 出入场参数
        String apiPara = "{" +
                "\"parkId\":\"" + parkInfoDto.getParkCode() + "\"," +
                "\"mallid\":\"" + request.getMallId() + "\"," +
                "\"deviceid\":\"" + request.getDeviceId() + "\"," +
                "\"openid\":\"" + request.getOpenid() + "\"" +
                "}";
        if(request.getType() == 1){
            invokeYmzhApi(request.getMallId(),"UnlicensedCarIn",apiPara);
            return new NoLicenseCarAccessDTO();
        }
        // 出场
        AnyInvokeBaseModel response = invokeYmzhApi(request.getMallId(), "UnlicensedCarOut", apiPara);
        YmzhLicenseCarOutDTO ymzhLicenseCarOutDTO = JsonUtil.string2Obj(response.getResponse(), YmzhLicenseCarOutDTO.class);
        if(ymzhLicenseCarOutDTO.getResCode() == 0) {
            if(!ymzhLicenseCarOutDTO.getIsWpc().equals("1"))
                throw new ResultV0Exception("仅支持有入场记录的无牌车扫码缴费出场");
            // 查询费用
            // 出入场参数
            String feePara = "{" +
                    "\"parkId\":\"" + parkInfoDto.getParkCode() + "\"," +
                    "\"barcode\":\"" + ymzhLicenseCarOutDTO.getBarcode() + "\"," +
                    "\"freeMinutes\":0," +
                    "\"freeAmount\":0" +
                    "}";
            AnyInvokeBaseModel feeResponse = invokeYmzhApi(request.getMallId(), "GetParkingPaymentInfo", feePara);
            YmzhLicenseCarFeeDTO ymzhLicenseCarFeeDTO = JsonUtil.string2Obj(feeResponse.getResponse(), YmzhLicenseCarFeeDTO.class);
            NoLicenseCarAccessDTO noLicenseCar = new NoLicenseCarAccessDTO();
            noLicenseCar.setMallId(request.getMallId());
            noLicenseCar.setPlate(ymzhLicenseCarOutDTO.getBarcode());
            noLicenseCar.setRecordID(ymzhLicenseCarFeeDTO.getFeeId());
            noLicenseCar.setFree(false);
            noLicenseCar.setParkId(parkInfoDto.getId());
            noLicenseCar.setLicenseType(2);
            // 0元出场
            if(ymzhLicenseCarFeeDTO.getUnPayAmount()==0)
            {
                noLicenseCar.setFree(true);
                // 自动抬杆放行
                YmzhParkFeeNotifyDTO ymzhParkFeeNotifyDTO = new YmzhParkFeeNotifyDTO();
                ymzhParkFeeNotifyDTO.setParkId(parkInfoDto.getParkCode());
                ymzhParkFeeNotifyDTO.setFeeId(ymzhLicenseCarFeeDTO.getFeeId());
                ymzhParkFeeNotifyDTO.setOrderNo(ymzhLicenseCarFeeDTO.getFeeId());
                ymzhParkFeeNotifyDTO.setThirdTradeNo("");
                ymzhParkFeeNotifyDTO.setBarcode(ymzhLicenseCarOutDTO.getBarcode());
                ymzhParkFeeNotifyDTO.setPayTime(LocalDateTimeUtil.formatNormal(LocalDateTime.now()));
                ymzhParkFeeNotifyDTO.setUnPayAmount(0);
                ymzhParkFeeNotifyDTO.setAmount(0);
                ymzhParkFeeNotifyDTO.setDeductionAmount(0);
                ymzhParkFeeNotifyDTO.setPayChannel(0);
                ymzhParkFeeNotifyDTO.setPayType(0);
                invokeYmzhApi(request.getMallId(), "PayParkingFee", JsonUtil.obj2String(ymzhParkFeeNotifyDTO));
            }
            // 非0元跳转车场缴费
            return noLicenseCar;
        }
        throw new BizException("无牌车出场失败,"+ymzhLicenseCarOutDTO.getResMsg());
    }

    @Value("${ymzh.appId:6809af28d042bd3d44a553e5}")
    private String ymzhAppId;
    @Value("${ymzh.publicKey:nKrkAO}")
    private String ymzhPublicKey;
    @Value("${ymzh.privateKey:31f3f9f361489caa}")
    private String ymzhPrivateKey;

    private AnyInvokeBaseModel invokeYmzhApi(long mallId,String method,String requestBody)
    {
        String timeStamp = LocalDateTimeUtil.format(LocalDateTime.now(), DatePattern.PURE_DATETIME_PATTERN);
        String encryptString = "{publicKey:" + ymzhPublicKey + ",timeStamp:" + timeStamp + ",data:" + requestBody + ",privateKey:" + ymzhPrivateKey + "}";
        String sign = EncryptUtil.md5EncryptTo16(encryptString).toLowerCase();
        ApiResult response = clientTrdHttp.Any(new AnyHttpRequest(mallId, method, new ArrayList<>() {{
            add(ymzhAppId);
            add(timeStamp);
            add(ymzhPublicKey);
            add(sign);
            add(requestBody);
        }}));
        return response.getResponse();
    }
    private NoLicenseCarAccessDTO accessExit(NoLicenseCarAccessRequest request, String token) {
        ApiResult accessExit = clientTrdHttp.Any(new AnyHttpRequest(request.getMallId(), "UnlicensedCarOut", new ArrayList<>() {{
            add("Bearer "+token);
            add(request.getOpenid());
            add(request.getDeviceId());
            add(request.getOpenid());
        }}));
        AnyInvokeBaseModel response = accessExit.getResponse();
        NoLicenseCarOutDTO carOut = JsonUtil.string2Obj(response.getResponse(), NoLicenseCarOutDTO.class);
        if(carOut.isSuccess() && carOut.getCode() == 200 && carOut.getData()!=null) {
            NoLicenseCarAccessDTO noLicenseCar = new NoLicenseCarAccessDTO();
            noLicenseCar.setMallId(request.getMallId());
            noLicenseCar.setPlate(carOut.getData().getCardNo());
            noLicenseCar.setRecordID(carOut.getData().getOrderNo());
            noLicenseCar.setFree(false);
            noLicenseCar.setLicenseType(2);
            // 0元出场
            if(carOut.getData().getServiceFee().compareTo(BigDecimal.ZERO)==0)
            {
                noLicenseCar.setFree(true);
                noLicenseCarOut(noLicenseCar,token);
            }
            // 非0元跳转车场缴费
            return noLicenseCar;
        }
        throw new BizException("无牌车出场失败,"+carOut.getMessage());
    }

    private void noLicenseCarOut(NoLicenseCarAccessDTO noLicenseCar,String token) {
        String nextCode = autoIncrementedRepository.getNextCode("NLC", "", "", "0000000");
        ApiResult carOut = clientTrdHttp.Any(new AnyHttpRequest(noLicenseCar.getMallId(), "NotifyOrderResult", new ArrayList<>() {{
            add("Bearer "+token);
            add(noLicenseCar.getRecordID());
            add(nextCode);
        }}));
        carOut.getResponse();
    }

    private NoLicenseCarAccessDTO accessEnter(NoLicenseCarAccessRequest request, String token) {
        ApiResult accessEnter = clientTrdHttp.Any(new AnyHttpRequest(request.getMallId(), "UnlicensedCarIn", new ArrayList<>() {{
            add("Bearer "+token);
            add(request.getOpenid());
            add(request.getDeviceId());
            add(request.getOpenid());
        }}));
        accessEnter.getResponse();
        return new NoLicenseCarAccessDTO();
    }

    private String getParkToken(NoLicenseCarAccessRequest request,long parkId) {
        ApiResult getParkToken = clientTrdHttp.Any(new AnyHttpRequest(request.getMallId(), "GetParkToken", new ArrayList<>() {{
            add(String.valueOf(request.getMallId()));
            add(String.valueOf(parkId));
        }}));
        AnyInvokeBaseModel response = getParkToken.getResponse();
        ParkLoginTokenResponse parkLoginToken = JsonUtil.string2Obj(response.getResponse(), ParkLoginTokenResponse.class);
        if(parkLoginToken.getCode() !=1 || parkLoginToken.getData() == null || StringUtils.isBlank(parkLoginToken.getData().getToken())){
            throw new BizException("获取车场token失败");
        }
        return parkLoginToken.getData().getToken();
    }

}
