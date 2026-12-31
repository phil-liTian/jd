package com.jd.mallcoo.custom.core.service.custom;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.jd.mallcoo.custom.common.enums.PayStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.dto.yidigang.PayNotifyResponse;
import com.jd.mallcoo.custom.contract.request.tgl.GetShopListByIDsRequest;
import com.jd.mallcoo.custom.contract.request.tgl.GetTagsInfoByTGLRequest;
import com.jd.mallcoo.custom.contract.request.tgl.OpenDoorByIDRequest;
import com.jd.mallcoo.custom.contract.request.xingheCZK.RegisterByLoginIdTypePara;
import com.jd.mallcoo.custom.contract.response.jinguanghua.StoreSaleResponse;
import com.jd.mallcoo.custom.contract.response.tgl.DeviceOpenDoorRes;
import com.jd.mallcoo.custom.contract.response.tgl.DoorConfigByIDRes;
import com.jd.mallcoo.custom.core.client.discount.DiscountClient;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsResponse;
import com.jd.mallcoo.custom.core.client.paycenter.dto.OrderQueryRequest;
import com.jd.mallcoo.custom.core.client.paycenter.dto.RefundRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.BonusPostRequest;
import com.jd.mallcoo.custom.core.client.user.dto.ModifyVipBonusRevokeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.VIPDoorConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.VIPDoorRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.jinguanghua.JGHStoredRefundOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TaikooLiOpenDoorRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;


@Service
public class TGLService extends ServiceBase {
    @Autowired
    private MallClient mallClient;
    @Resource
    private DiscountClient discountClient;
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private VIPDoorConfigRepository doorConfigRepository;
    @Autowired
    private VIPDoorRecordRepository doorRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    public BizResult<List<GetShopListByIDsResponse.GetShopListByIDs>> getShopListByIDs(GetShopListByIDsRequest request) {

        var shopRes = mallClient.GetShopListByIDs(new com.jd.mallcoo.custom.core.client.mall.dto.GetShopListByIDsRequest(request.getMallID(), request.getShopIds()));
        if (shopRes.getCode() == 1 && shopRes.getData() != null && !CollectionUtils.isEmpty(shopRes.getData().ShopList)) {
            return new BizResult<List<GetShopListByIDsResponse.GetShopListByIDs>>(shopRes.getData().ShopList);
        }
        throw new BizException(0, "未查询到商户信息");

    }

    public List<String> GetTagsInfoByTGL(GetTagsInfoByTGLRequest request) {
        var data = discountClient.GetTagsInfoByTGL(new com.jd.mallcoo.custom.core.client.discount.dto.GetTagsInfoByTGLRequest() {{
            setBusiType(request.getBusiType());
            setBusinessID(request.getBusinessID());
            setMallID(request.getMallID());
            setSceneID(request.getSceneID());
        }});
        if (data.getCode() != 1) {
            throw new BizException(0, data.getMessage());
        }
        return data.getData();

    }



    public DoorConfigByIDRes DoorConfigByID(OpenDoorByIDRequest request) {

        Criteria whereDoor = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DoorID").is(request.getDoorID());
        var doorConfig = doorConfigRepository.queryOne(whereDoor);
        if (doorConfig == null) {
            throw new BizException(0, "未查到门信息配置");
        }
        return ModelConverterUtil.toVo(doorConfig, DoorConfigByIDRes.class);
    }


    public Boolean OpenDoorByID(OpenDoorByIDRequest request) {

        var doorConfig = doorConfigRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("DoorID").is(request.getDoorID()));
        if (doorConfig == null) {
            throw new BizException(0, "未查到门信息配置");
        }
        if(CollectionUtils.isEmpty(doorConfig.getCardRules())){
            throw new BizException(0, "未查到门信息配置");
        }
        var cardInfo = getCurrUserCard(request, true);

        var doorCardRule = doorConfig.getCardRules().stream().filter(x -> x.getCardID() == cardInfo.getCardTypeID().intValue() && x.isHasSelect() == true).findFirst().orElse(null);
        if(doorCardRule == null){
            throw new BizException(0, "用户会员卡等级不支持开门操作");
        }

        var userInfo = getCurrUser(request,true);


        if(doorCardRule.getBonus() > 0 && cardInfo.getBonus() < doorCardRule.getBonus()){
            throw new BizException(0, "用户积分不足");
        }

        //创建 记录表
        TaikooLiOpenDoorRecord doorRecord = TaikooLiOpenDoorRecord.CreateEntity(TaikooLiOpenDoorRecord.class);
        var recordNo = autoIncrementedStringRepository.getNextCode("R"+request.getMallID(), request.getMallID(), TaikooLiOpenDoorRecord.class.getName(), "RecordNo", "0000000000");
        List<OperateLog> recordLogs = new ArrayList<>() {{
            add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "用户申请开门"));
        }};
        doorRecord.setRecordNo(recordNo);
        doorRecord.setMallid(request.getMallID());
        doorRecord.setDoorID(request.getDoorID());
        doorRecord.setDoorConfigID(doorConfig.getId());
        doorRecord.setDoorName(doorConfig.getDoorName());
        doorRecord.setNickName(StringUtils.isNotEmpty(userInfo.getUserName()) ? userInfo.UserName : userInfo.NickName);
        doorRecord.setUserID(request.getUserId());
        doorRecord.setCardNo(cardInfo.getCardNo());
        doorRecord.setMallCardTypeID(cardInfo.getCardTypeID());
        doorRecord.setMobile(cardInfo.getMobile());
        doorRecord.setMallCardTitle(cardInfo.getCardTitle());
        doorRecord.setStatus(0);//开门失败
        doorRecord.setUseBonus(doorCardRule.getBonus());

        //扣减积分
        if(doorCardRule.getBonus() > 0){

            recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "发起扣减积分"));
            //region 扣减积分
            ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
            String reduceFeeMsg = "";
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-doorCardRule.getBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(LoginUtil.getUserId());
            bonusPost.setCreator(doorRecord.getNickName());
            bonusPost.setMallID(request.getMallID());
            bonusPost.setReason("定制门禁-".concat(doorConfig.getDoorName()).concat(recordNo));
            bonusPost.setUserID(request.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(request.getMallID() + "_" + request.getUserId() + "_" + doorConfig.getDoorID() + "_" + recordNo);

            doorRecord.setRefID(bonusPost.getRefID());
            doorRecord.setUseBonus(doorCardRule.getBonus());

            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                    reduceFeeMsg = bonusResult.getMessage();
                }
            } catch (Exception ex) {
                reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
                reduceFeeMsg = ex.getMessage();
            }

            if (reduceFeeStatus == ReduceFeeStatusEnum.Failed || reduceFeeStatus == ReduceFeeStatusEnum.Timeout) {
                recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "积分扣减失败".concat(reduceFeeMsg)));
                doorRecord.setLogs(recordLogs);
                doorRecordRepository.saveEntity(doorRecord);

                throw new BizException(0, "开门失败，积分扣减失败");
            } else{
                recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "积分扣减成功"));
            }
            //endregion
        }


        //开门
        var openRes = thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.getMallID());
            setMethod("DeviceOpenDoor");
            setArgs(new ArrayList<>() {{
                add(request.getDoorID());
            }});
        }});

        if (openRes.getCode() != 1 || openRes.getData() == null){
            recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "开门失败-".concat(openRes.getMessage())));
            if(doorCardRule.getBonus() > 0){
                //region 回滚积分
                try {
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(request.getMallID());
                    modifyVipBonusRevokeRequest.setUserID(request.getUserId());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(doorCardRule.getBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(doorRecord.getRefID()+"_Revoke");
                    modifyVipBonusRevokeRequest.setRefID(doorRecord.getRefID());
                    var revokeResult= clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode()==1){
                        recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分成功"));
                    }else{
                        recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分失败-".concat(revokeResult.getMessage())));
                    }
                }catch (Exception ex){
                    recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分失败-".concat(ex.getMessage())));
                }
                //endregion
            }
            doorRecord.setLogs(recordLogs);
            doorRecordRepository.saveEntity(doorRecord);

            throw new BizException(0, openRes.getMessage());
        }

        DeviceOpenDoorRes doorRes = openRes.getFormatData(DeviceOpenDoorRes.class);
        if(doorRes == null || doorRes.getResultCode() != 0){
            //开门失败
            recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "开门失败-".concat(doorRes.getMessage())));
            if(doorCardRule.getBonus() > 0){
                //region 回滚积分
                try {
                    ModifyVipBonusRevokeRequest modifyVipBonusRevokeRequest=new ModifyVipBonusRevokeRequest();
                    modifyVipBonusRevokeRequest.setMallID(request.getMallID());
                    modifyVipBonusRevokeRequest.setUserID(request.getUserId());
                    modifyVipBonusRevokeRequest.setBonusAction(2000);
                    modifyVipBonusRevokeRequest.setBonus(doorCardRule.getBonus());
                    modifyVipBonusRevokeRequest.setRollBackRefID(doorRecord.getRefID()+"_Revoke");
                    modifyVipBonusRevokeRequest.setRefID(doorRecord.getRefID());
                    var revokeResult= clientUser.ModifyVipBonusRevoke(modifyVipBonusRevokeRequest);
                    if(revokeResult.getCode()==1){
                        recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分成功"));
                    }else{
                        recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分失败-".concat(revokeResult.getMessage())));
                    }
                }catch (Exception ex){
                    recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "回滚积分失败-".concat(ex.getMessage())));
                }
                //endregion
            }
            doorRecord.setLogs(recordLogs);
            doorRecordRepository.saveEntity(doorRecord);

            throw new BizException(0, doorRes.getMessage());

        }

        //开门成功
        recordLogs.add(new OperateLog(request.getUserId(), userInfo.getUserName(), LocalDateTime.now(), "开门成功"));
        doorRecord.setLogs(recordLogs);
        doorRecord.setStatus(1);

        doorRecordRepository.saveEntity(doorRecord);

        return true;

    }

}
