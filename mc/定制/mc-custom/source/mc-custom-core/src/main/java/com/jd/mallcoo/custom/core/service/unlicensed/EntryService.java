package com.jd.mallcoo.custom.core.service.unlicensed;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.request.unlicensed.EntryRequest;
import com.jd.mallcoo.custom.contract.response.unlicensed.EntryResponse;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetParkFeeV2Request;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

/**
 * 入场管理服务
 * 
 * @author mallcoo
 */
@Service
public class EntryService {

    private static final Logger logger = LoggerFactory.getLogger(EntryService.class);
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientPark clientPark;
    @Autowired
    private VirtualPlateService virtualPlateService;

    /**
     * 扫码入场
     * @return 入场响应
     */
    public BizResult<Boolean> scanEntry(EntryRequest request) {

        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("NullCarCodeScanCodeService");
            setArgs(new ArrayList<>() {{
                add(request.getOpenId());
                add(String.valueOf(request.getChannelId()));
            }});
        }});
        logger.info("扫码入场, ChannelId={}, OpenId={}, syncSuccess={}",
                request.getChannelId(), request.getOpenId(), resp.getMessage());

        if (resp.getCode() == 1) {
            return BizResultUtil.success(true);
        } else {
            return BizResultUtil.fail(0, resp.getMessage());
        }
    }

    /**
     * 查询入场结果
     * 
     * @return 车辆信息
     */
    public EntryResponse queryEntryResult(EntryRequest request) {

        EntryResponse response = new EntryResponse();

        //查询车辆是否入场
        var parkFeeRequest = new GetParkFeeV2Request();
        parkFeeRequest.setBarCode(request.getOpenId() + "_");
        parkFeeRequest.setMallId(request.getMallID());
        var parkFeeInfo = clientPark.GetParkFeeV2(parkFeeRequest);
        if(parkFeeInfo.getCode() != 1 || parkFeeInfo.getData() == null){
            return null;
        }
        if(StringUtils.isEmpty(parkFeeInfo.getData().getEntryTime())){
            return null;
        }
        response.setInTime(parkFeeInfo.getData().getEntryTime());
        response.setCarCode(parkFeeInfo.getData().getPlateNo());
        response.setChargeMoney(parkFeeInfo.getData().getParkingFee());
        return response;

        //查询无牌车信息
//        var carInfoRes = thirdApi.AnyMallCard(new AnyRequest() {{
//            setMallID(request.getMallID());
//            setMethod("GetCarInfoByChannelId");
//            setArgs(new ArrayList<>() {{
//                add(request.getOpenId());
//                add(String.valueOf(request.getChannelId()));
//            }});
//        }});
//        if (carInfoRes.getCode() != 1 || carInfoRes.getData() == null){
//            return null;
//        }
//        var carInfo = carInfoRes.getFormatData(EntryResponse.class);
//        if(carInfo == null){
//            return null;
//        }
//
//        return carInfo;
    }


    /**
     * 扫码出场
     * @return 出场场响应
     */
    public BizResult<EntryResponse> scanLeave(EntryRequest request) {

        // 入参校验 channelId 不能为空
        if (request.getChannelId() == null) {
            return BizResultUtil.fail(0, "channelId不能为空");
        }
        EntryResponse response = new EntryResponse();

        //查询车辆是否入场
        var parkFeeRequest = new GetParkFeeV2Request();
        // barCode 赋值，格式：{openid}_{channelid}
        parkFeeRequest.setBarCode(request.getOpenId() + "_" + request.getChannelId());
        parkFeeRequest.setMallId(request.getMallID());
        var parkFeeInfo = clientPark.GetParkFeeV2(parkFeeRequest);
        if(parkFeeInfo.getCode() != 1 || parkFeeInfo.getData() == null){
            return BizResultUtil.fail(0, parkFeeInfo.getMessage());
        }

        response.setInTime(parkFeeInfo.getData().getEntryTime());
        response.setCarCode(parkFeeInfo.getData().getPlateNo());
        if(request.getOpenId().equals(parkFeeInfo.getData().getPlateNo())){
            response.setCarCode(null);
        }
        response.setChargeMoney(parkFeeInfo.getData().getParkingFee());
        return BizResultUtil.success(response);

    }

}