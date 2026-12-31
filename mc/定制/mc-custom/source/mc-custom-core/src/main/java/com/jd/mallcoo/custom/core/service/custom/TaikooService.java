package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.google.common.base.Splitter;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.tgl.ExchangePayType;
import com.jd.mallcoo.custom.common.enums.tgl.TglBonusExchangeStatusEnum;
import com.jd.mallcoo.custom.common.enums.tgl.TglExchangeStatusEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.Pager;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.taikoo.*;
import com.jd.mallcoo.custom.contract.dto.xadyc.CardLevelMappingResponse;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.*;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetRegionListByNameRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.custom.core.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.QueryMemberParam;
import com.jd.mallcoo.custom.core.client.thirdapi.response.AnyObjectResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.response.MemberInfoModel;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.PurchaseStatisticsRepository;
import com.jd.mallcoo.custom.core.repository.mongo.sanlitun.OneIdUserRelationRepository;
import com.jd.mallcoo.custom.core.repository.mongo.sanlitun.TaikooMemberSynchronizeRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.time.OffsetDateTime;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.stream.Collectors;

@Service
public class TaikooService extends ServiceBase {

    @Autowired
    private TaikooMemberSynchronizeRepository taikooMemberSynchronizeRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private CustomClient customClient;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private TglMemberLevelConfigRepository tglMemberLevelConfigRepository;
    @Autowired
    private OneIdUserRelationRepository oneIdUserRelationRepository;

    @Autowired
    private ThirdApi thirdApi;

    //region V1 会员同步接口
    public MemberSynchronizeResponse memberSynchronize(MemberSynchronizeRequest request) {

        if (StringUtils.isEmpty(request.getMobile())) {
            throw new BizException(-2, "参数异常");
        }

        MemberSynchronizeResponse result = new MemberSynchronizeResponse();

        TaikooMemberSynchronize entity = TaikooMemberSynchronize.CreateEntity(TaikooMemberSynchronize.class);
        copyProperties(request, entity);
        var recordNo = autoIncrementedStringRepository.getNextCode("" + request.getMallID(), request.getMallID(), TaikooMemberSynchronize.class.getName(), "RecordNo", "00000000");
        entity.setRecordNo(recordNo);
        List<OperateLog> logs = new ArrayList<>();

        //查询 打标签 配置
        List<TaikooTagConfigModel> configModelList = new ArrayList<>();
        try {
            var tagConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                    request.getMallID(), "Taikoo_TagConfig"));
            if (tagConfig.getCode() == 1) {
                configModelList = com.jd.mallcoo.framework.utils.JsonUtil.json2List(tagConfig.getData().getConfigValue(), TaikooTagConfigModel.class);
            }
        } catch (Exception exception) {

        }
        //查询会员信息
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
        if (cardData.getCode() != 1) {
            //无会员，创建会员，指定卡级
            try {
                Map<String, String> map = new HashMap<>();
                map.put("NickName", request.getNickName());
                map.put("UserName", request.getNickName());
                map.put("Gender", request.getGender().toString());
                PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
                postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
                MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
                mallCardPostCModel.setMallID(request.getMallID());
                mallCardPostCModel.setMobile(request.getMobile());
                mallCardPostCModel.setCardTypeID(request.getCardTypeID());
                mallCardPostCModel.setBusinessSourceID(20023);
                mallCardPostCModel.setBusinessSourceData("运通卡会员数据同步");
                postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
                UserBaseResponse<UserLoginCModel> response = clientUser.postMallCard(postMallCardRequest);
                if (response.getCode() != 1) { //|| response.getData() == null
                    throw new BizException(0, "开卡失败：".concat(response.getMessage()));
                }
                entity.setUserID(response.getData().getUID());//新会员 存UID

                //region 更新用户昵称信息
                try {
                    PostUserRequest postUserRequest = new PostUserRequest();
                    UserPostCModel userPostCModel = new UserPostCModel();
                    userPostCModel.setMallID(request.getMallID());
                    userPostCModel.setMobile(request.getMobile());
                    userPostCModel.setID(response.getData().getUID());
                    userPostCModel.setNickName(request.getNickName());
                    userPostCModel.setBusinessSourceID(20023);
                    userPostCModel.setBusinessSourceData("运通卡会员信息同步");
                    postUserRequest.setUserPostCModel(userPostCModel);
                    UserBaseResponse userResponse = clientUser.postUser(postUserRequest);

                } catch (Exception exception) {

                }
                //endregion

            } catch (Exception exception) {
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "操作失败：".concat(exception.getMessage())));
                entity.setLogs(logs);
                entity.setStatus(2);//开卡失败
                taikooMemberSynchronizeRepository.saveEntity(entity);
                throw new BizException(-1, "操作失败:".concat(exception.getMessage()));
            }
            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "创建用户成功"));
            result.setStatus("0000");
            result.setCardTypeID(request.getCardTypeID().intValue());

        } else {
            //线下卡信息
            var memberInfo = cardData.getData();

            //有会员，比较卡级，升级 or 延长有效期 or 不处理
            logs.add(new OperateLog(memberInfo.getUID(), "", LocalDateTime.now(), "已有会员"));
            entity.setUserID(memberInfo.getUID());//老会员 存UID

            result.setCardNo(memberInfo.getCardNo());
            result.setOriginalTypeID(memberInfo.getCardTypeID());
            result.setCardTypeID(request.getCardTypeID().intValue());

            //查询卡级相关映射
            var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                    request.getMallID(), "Taikoo_CardLevelMappingConfig"));
            if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
                var cardLevelList = com.jd.mallcoo.framework.utils.JsonUtil.json2List(cardLevelConfig.getData().getConfigValue(), CardLevelMappingResponse.class);
                var mpCardInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().equals(memberInfo.getCardTypeID())).findFirst().orElse(null);
                var amCardInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().equals(request.getCardTypeID().intValue())).findFirst().orElse(null);
                //region 更新线上卡级 及 会员信息
                if (mpCardInfo != null && amCardInfo != null) {
                    var compareValue = mpCardInfo.getCardLevel().compareTo(amCardInfo.getCardLevel());

                    //更新线上卡级 及 会员信息
                    if (compareValue == -1) {

                        //region 更新线上卡级
                        try {
                            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                            updateMallCardRequest.setMallId(request.getMallID());
                            updateMallCardRequest.setuId(cardData.getData().getUID());
                            updateMallCardRequest.setDesc("定制:运通卡会员卡级信息同步");
                            Map<String, String> map = new HashMap<>();
                            map.put("MemberCardConfigID", amCardInfo.getCardTypeID().toString());
                            map.put("GraderecordRemark", "定制功能：更新线上卡等级及会员信息");
                            updateMallCardRequest.setUpdateDic(map);
                            var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
                            if (updateCardRes.getCode() != 1) {
                                throw new BizException(-3, updateCardRes.getMessage());
                            }
                            //原卡级较低升级
                            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "更新线上卡等级信息，成功"));
                            result.setStatus("0004");//原卡级较低升级

                        } catch (Exception exception) {

                            String message = "更新线上卡等级信息，失败:".concat(exception.getMessage());
                            entity.setStatus(3);//升级失败
                            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), message));
                            entity.setLogs(logs);
                            taikooMemberSynchronizeRepository.saveEntity(entity);
                            throw new BizException(-3, message);
                        }
                        //endregion

                    } else if (compareValue == 0) {
                        //region 相同卡级，指定商场，添加保级记录
                        try {
                            var addProtectionRecordConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                                    request.getMallID(), "Taikoo_AddProtectionRecordConfig"));
                            if (addProtectionRecordConfig.getCode() == 1 && addProtectionRecordConfig.getData() != null && StringUtils.isNotEmpty(addProtectionRecordConfig.getData().getConfigValue())) {
                                //验证商场，执行的商场
                                List<String> midList = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(addProtectionRecordConfig.getData().getConfigValue());
                                if (midList != null && !midList.isEmpty()) {
                                    String mid = midList.stream().filter(x -> x.equals(String.valueOf(request.getMallID()))).findFirst().orElse(null);
                                    if (mid != null) {
                                        //卡级相同，更新有效期
                                        var addProtectionRecordRes = clientUser.addProtectionRecord(new AddProtectionRecordRequest(request.getMallID(), memberInfo.getUID()));
                                        if (addProtectionRecordRes.getCode() == 1) {
                                            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "添加保级记录成功"));
                                        } else {
                                            throw new BizException(-4, addProtectionRecordRes.getMessage());
                                        }
                                        result.setStatus("0001");
                                    }
                                }
                            }
                        } catch (Exception exception) {
                            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "添加保级记录失败:".concat(exception.getMessage())));
                            entity.setLogs(logs);
                            entity.setStatus(4);//保级失败
                            taikooMemberSynchronizeRepository.saveEntity(entity);
                            throw new BizException(-4, "添加保级记录失败,失败：".concat(exception.getMessage()));
                        }
                        //endregion
                    }

                    //region 更新用户信息
                    try {
                        Map<String, String> map = new HashMap<>();
                        map.put("UserName", request.getNickName());
                        map.put("Gender", request.getGender().toString());
                        PostUserRequest postUserRequest = new PostUserRequest();
                        postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                        UserPostCModel userPostCModel = new UserPostCModel();
                        userPostCModel.setMallID(request.getMallID());
                        userPostCModel.setMobile(request.getMobile());
                        userPostCModel.setID(cardData.getData().getUID());
                        userPostCModel.setNickName(request.getNickName());
                        userPostCModel.setBusinessSourceID(20023);
                        userPostCModel.setBusinessSourceData("运通卡会员信息同步");
                        postUserRequest.setUserPostCModel(userPostCModel);
                        UserBaseResponse response = clientUser.postUser(postUserRequest);
                        if (response.getCode() != 1 || response.getData() == null) {
                            throw new BizException(-7, response.getMessage());
                        }
                        String message = "更新用户信息";
                        if (compareValue == -1) {
                            //原卡级较低升级
                            message = "更新线上会员信息，成功";
                            result.setStatus("0004");//原卡级较低升级
                        } else if (compareValue == 0) {
                            //卡级相同
                            message = "卡级相同，更新线上会员信息，成功";
                            result.setStatus("0001");
                        } else if (compareValue == 1) {
                            //MP卡级 大于 am卡级
                            message = "MP卡级高，更新线上会员信息，成功";
                            result.setStatus("0002");
                        }
                        logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), message));

                    } catch (Exception exception) {
                        String message = exception.getMessage();
                        if (compareValue == -1) {
                            //原卡级较低升级
                            message = "更新线上会员信息，失败:".concat(exception.getMessage());
                        } else if (compareValue == 0) {
                            //卡级相同
                            message = "卡级相同，更新线上会员信息，失败:".concat(exception.getMessage());
                        } else if (compareValue == 1) {
                            //MP卡级 大于 am卡级
                            message = "MP卡级高，更新线上会员信息，失败:".concat(exception.getMessage());
                        }
                        logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), message));
                        entity.setLogs(logs);
                        entity.setStatus(7);//更新会员信息失败
                        taikooMemberSynchronizeRepository.saveEntity(entity);
                        throw new BizException(-7, message);

                    }
                    //endregion

                    //

                } else {
                    throw new BizException(-2, "卡级参数异常");
                }
                //endregion
            } else {
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "卡级信息校验异常"));
                entity.setLogs(logs);
                entity.setStatus(3);//升级失败
                taikooMemberSynchronizeRepository.saveEntity(entity);

                throw new BizException(-3, "卡级信息校验异常");
            }
        }

        logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "运通卡会员数据同步成功"));
        entity.setLogs(logs);

        // 统一打标签
        if (!configModelList.isEmpty()) {
            var tagModel = configModelList.stream().filter(x -> x.getPartner().equals(request.getPartner())).findFirst().orElse(null);
            if (tagModel != null) {

                entity.setStatus(5);//有 标签配置，默认打标签失败
                entity = taikooMemberSynchronizeRepository.saveEntity(entity);

                TaikooMemberSynchronize dbEntity = entity.CreateEntity();
                List<OperateLog> dbLogs = entity.getLogs();
                try {
                    if (StringUtils.isEmpty(result.getCardNo())) {
                        //无卡号，查询会员卡号之后，打标签
                        var memberInfo = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
                        if (memberInfo.getCode() == 1) {
                            result.setCardNo(memberInfo.getData().getCardNo());
                        } else if (memberInfo.getCode() == 403) {
                            //加延迟
                            Thread.sleep(1500);
                            var memberInfoN = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
                            if (memberInfoN.getCode() == 1) {
                                result.setCardNo(memberInfoN.getData().getCardNo());
                            } else {
                                throw new BizException(-5, "未获取到卡号");
                            }
                        } else {
                            throw new BizException(-5, "未正常获取卡号");
                        }
                    }
                    //异步打标签
                    CompletableFuture.runAsync(() -> {
//                asyncService.asyncDo(() -> {
                        var tagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                                request.getMallID(), tagModel.getTagName(), result.getCardNo()));

                        if (tagConfig.getCode() == 1) {

                            dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签成功"));
                            dbEntity.setStatus(1);

                        } else {
                            //重试一次
                            dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签失败：".concat(tagConfig.getMessage())));

                            var retryTagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                                    request.getMallID(), tagModel.getTagName(), result.getCardNo()));

                            if (retryTagConfig.getCode() != 1) {
                                dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "重试打标签失败：".concat(retryTagConfig.getMessage())));
                                dbEntity.setStatus(5);//打标签失败

                            } else {
                                dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "重试打标签成功"));
                                dbEntity.setStatus(1);
                            }
                        }

                        dbEntity.setLogs(dbLogs);
                        taikooMemberSynchronizeRepository.saveEntity(dbEntity);

                    });

                } catch (Exception exception) {
                    dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签异常：".concat(exception.getMessage())));
                    dbEntity.setLogs(dbLogs);
                    dbEntity.setStatus(5);//打标签失败
                    taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                    return result;
                }

            } else {
                entity.setStatus(1);//
                taikooMemberSynchronizeRepository.saveEntity(entity);
            }
        } else {
            entity.setStatus(1);//
            taikooMemberSynchronizeRepository.saveEntity(entity);
        }

        return result;
    }

    //endregion

    //region V2 会员同步接口

    /**
     * 优化 新开卡部分，同步返回耗时问题
     *
     * @param request
     * @return
     */
    public MemberSynchronizeResponse memberSynchronizeV2(MemberSynchronizeRequest request) {

        if (StringUtils.isEmpty(request.getMobile())) {
            throw new BizException(-2, "参数异常");
        }

        //查询运通卡配置
        var expressCardConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                request.getMallID(), "Taikoo_ExpressCardConfig"));
        if (expressCardConfig.getCode() != 1 || expressCardConfig.getData() == null) {
            throw new BizException(-2, "相关配置为空");
        }
        var expressCardConfigModel = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(expressCardConfig.getData().getConfigValue(), TaikooExpressCardConfigModel.class);
        String PartnerName;
        Boolean enableAddProtectionRecord;
        if (expressCardConfigModel.getPartnerConfig() != null && expressCardConfigModel.getPartnerConfig().containsKey(request.getPartner())) {
            PartnerName = expressCardConfigModel.getPartnerConfig().get(request.getPartner()).getPartnerName();
            enableAddProtectionRecord = expressCardConfigModel.getPartnerConfig().get(request.getPartner()).getEnableAddProtectionRecord();
        } else {
            PartnerName = "运通卡";
            enableAddProtectionRecord = true;
        }
        String cityObj = "";
        String addressInfo = "";
        if (StringUtils.isNotEmpty(request.getProvince()) && StringUtils.isNotEmpty(request.getCity()) && StringUtils.isNotEmpty(request.getDistricts())) {
            //省市区 不为空‘
            // 处理 映射 省市区 code
            // 直辖市 == 直辖 eg: 猫酷：省级上海市、市级上海市；   运通：省级上海、市级上海市
            int requestDepth = 3;
            if (request.getProvince().contains("香港特别行政区") || request.getProvince().contains("香港特别行政区")) {
                // 澳门特别行政区  香港特别行政区 ，运通三等级区县，查询猫酷二等级市级
                requestDepth = 2;
            }
            var regionRequest = new GetRegionListByNameRequest(request.getDistricts(), requestDepth);
            var regionResponse = mallClient.GetRegionListByName(regionRequest);
            if (regionResponse.getCode() == 1 && regionResponse.getData() != null && !regionResponse.getData().isEmpty()) {
                //查询不为空
                var provinceList = regionResponse.getData().stream().filter(x -> x.ParentID == 0 && x.Depth == 1).collect(Collectors.toList());
                if (provinceList != null && !provinceList.isEmpty()) {
                    var pModel = provinceList.stream().filter(x -> x.Name.contains(request.getProvince())).findFirst().orElse(null);
                    if (pModel != null) {
                        var cityModel = regionResponse.getData().stream().filter(x -> x.ParentID == pModel.ID && x.Depth == 2).findFirst().orElse(null);
                        if (cityModel != null) {
                            if (requestDepth == 3) {
                                var disModel = regionResponse.getData().stream().filter(x -> x.ParentID == cityModel.ID && x.Depth == 3).findFirst().orElse(null);
                                if (disModel != null) {
                                    cityObj = JsonUtil.obj2String(new ProvincialAreasModel() {{
                                        ProvinceID = String.valueOf(pModel.ID);
                                        CityID = String.valueOf(cityModel.ID);
                                        DistrictsID = String.valueOf(disModel.ID);
                                        Province = pModel.Name;
                                        City = cityModel.Name;
                                        Districts = disModel.Name;
                                    }});
                                }
                            } else {
                                cityObj = JsonUtil.obj2String(new ProvincialAreasModel() {{
                                    ProvinceID = String.valueOf(pModel.ID);
                                    CityID = String.valueOf(cityModel.ID);
                                    Province = pModel.Name;
                                    City = cityModel.Name;
                                }});
                            }
                        }
                    }
                }
            }
            //查不到 对应省市区 - 存入详细地址字段
            if (StringUtils.isEmpty(cityObj)) {
                addressInfo = request.getProvince() + ";" + request.getCity() + ";" + request.getDistricts();
            }
        }
        String birthday = "";
        if (request.getBirthday() != null) {
            birthday = DateTimeUtil.getDateToStr(request.getBirthday(), "yyyy-MM-dd");
            //前滩处理 2000年
            var birthdayConfig = expressCardConfigModel.getBirthdayConfig();
            if (StringUtils.isNotEmpty(birthdayConfig)) {
                //特殊生日配置不为空 //验证商场，执行的商场
                List<String> midList = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(birthdayConfig);
                if (midList != null && !midList.isEmpty()) {
                    String mid = midList.stream().filter(x -> x.equals(String.valueOf(request.getMallID()))).findFirst().orElse(null);
                    if (mid != null) {
                        birthday = DateTimeUtil.getDateToStr(request.getBirthday(), "2000-MM-dd");
                    }
                }
            }
        }
        MemberSynchronizeResponse result = new MemberSynchronizeResponse();
        TaikooMemberSynchronize entity = TaikooMemberSynchronize.CreateEntity(TaikooMemberSynchronize.class);
        copyProperties(request, entity);
        var recordNo = autoIncrementedStringRepository.getNextCode("" + request.getMallID(), request.getMallID(), TaikooMemberSynchronize.class.getName(), "RecordNo", "00000000");
        entity.setRecordNo(recordNo);
        List<OperateLog> logs = new ArrayList<>();

        //查询会员信息
        var cardData = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
        if (cardData.getCode() == 416) {
            logs.add(new OperateLog(0, "", LocalDateTime.now(), "操作失败：开卡失败：黑名单会员卡"));
            entity.setLogs(logs);
            entity.setStatus(2);//开卡失败
            taikooMemberSynchronizeRepository.saveEntity(entity);
            throw new BizException(-1, "操作失败:开卡失败：黑名单会员卡");
        }
        if (cardData.getCode() != 1) {
            //无会员，创建会员，指定卡级
            try {
                Map<String, String> map = new HashMap<>();
                map.put("NickName", request.getNickName());//创建会员接口，不可以直接指定昵称，需要单独的接口修改；
                map.put("UserName", request.getNickName());
                map.put("Gender", request.getGender().toString());
                if (StringUtils.isNotEmpty(birthday)) {
                    map.put("Birthday", birthday);
                }
                if (StringUtils.isNotEmpty(cityObj)) {
                    map.put("ProvincialAreas", cityObj);
                }
                if (StringUtils.isNotEmpty(addressInfo)) {
                    map.put("Address", addressInfo);
                }
                PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
                postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
                MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
                mallCardPostCModel.setMallID(request.getMallID());
                mallCardPostCModel.setMobile(request.getMobile());
                if (!expressCardConfigModel.getDefaultCard()) {
                    mallCardPostCModel.setCardTypeID(request.getCardTypeID());
                }
                mallCardPostCModel.setBusinessSourceID(20023);
                mallCardPostCModel.setBusinessSourceData(String.format("%s会员数据同步", PartnerName));
                postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
                UserBaseResponse<UserLoginCModel> response = clientUser.postMallCard(postMallCardRequest);
                if (response.getCode() != 1) { //|| response.getData() == null
                    throw new BizException(0, "开卡失败：".concat(response.getMessage()));
                }
                entity.setUserID(response.getData().getUID());//新会员 存UID

                //region 异步 更新用户昵称信息
                CompletableFuture.runAsync(() -> {
//                asyncService.asyncDo(() -> {
                    try {
                        PostUserRequest postUserRequest = new PostUserRequest();
                        UserPostCModel userPostCModel = new UserPostCModel();
                        userPostCModel.setMallID(request.getMallID());
                        userPostCModel.setMobile(request.getMobile());
                        userPostCModel.setID(response.getData().getUID());
                        userPostCModel.setNickName(request.getNickName());
                        userPostCModel.setBusinessSourceID(20023);
                        userPostCModel.setBusinessSourceData(String.format("%s会员信息同步", PartnerName));
                        postUserRequest.setUserPostCModel(userPostCModel);
                        UserBaseResponse userResponse = clientUser.postUser(postUserRequest);

                    } catch (Exception exception) {

                    }
                });
                //endregion
            } catch (Exception exception) {
                logs.add(new OperateLog(0, "", LocalDateTime.now(), "操作失败：".concat(exception.getMessage())));
                entity.setLogs(logs);
                entity.setStatus(2);//开卡失败
                taikooMemberSynchronizeRepository.saveEntity(entity);
                throw new BizException(-1, "操作失败:".concat(exception.getMessage()));
            }

            logs.add(new OperateLog(0, "", LocalDateTime.now(), "创建用户成功"));
            entity.setLogs(logs);
            entity.setStatus(5);//有 标签配置,新开卡用户，默认打标签失败
            taikooMemberSynchronizeRepository.saveEntity(entity);

            result.setStatus("0000");
            result.setCardTypeID(request.getCardTypeID().intValue());
            return result;
        }
        //region 线下有卡情况
        // 线下卡信息
        var memberInfo = cardData.getData();

        logs.add(new OperateLog(memberInfo.getUID(), "", LocalDateTime.now(), "当前用户已有会员"));
        entity.setUserID(memberInfo.getUID());//记录UID

        result.setCardNo(memberInfo.getCardNo());
        result.setOriginalTypeID(memberInfo.getCardTypeID());
        result.setCardTypeID(request.getCardTypeID().intValue());

        //验证卡级相关映射
        var cardLevelList = expressCardConfigModel.getCardLevelMappingConfig();
        if (cardLevelList == null || cardLevelList.isEmpty()) {
            throw new BizException(-2, String.format("%s卡级映射配置为空", PartnerName));
        }
        var mpCardInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().equals(memberInfo.getCardTypeID())).findFirst().orElse(null);
        var amCardInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().equals(request.getCardTypeID().intValue())).findFirst().orElse(null);
        if (mpCardInfo == null || amCardInfo == null) {
            throw new BizException(-2, String.format("%s卡级映射参数异常", PartnerName));
        }
        var compareValue = mpCardInfo.getCardLevel().compareTo(amCardInfo.getCardLevel());
        if (compareValue == -1) {
            //region 更新线上卡级
            try {
                UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                updateMallCardRequest.setMallId(request.getMallID());
                updateMallCardRequest.setuId(cardData.getData().getUID());
                updateMallCardRequest.setDesc(String.format("定制:%s会员卡级信息同步", PartnerName));
                Map<String, String> map = new HashMap<>();
                map.put("MemberCardConfigID", amCardInfo.getCardTypeID().toString());
                map.put("GraderecordRemark", String.format("定制功能：%s更新线上卡等级及会员信息", PartnerName));
                updateMallCardRequest.setUpdateDic(map);
                var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
                if (updateCardRes.getCode() != 1) {
                    throw new BizException(-3, updateCardRes.getMessage());
                }
                //原卡级较低升级
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "更新线上卡等级信息，成功"));
                result.setStatus("0004");//原卡级较低升级

            } catch (Exception exception) {

                String message = "更新线上卡等级信息，失败:".concat(exception.getMessage());
                entity.setStatus(3);//升级失败
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), message));
                entity.setLogs(logs);
                taikooMemberSynchronizeRepository.saveEntity(entity);
                throw new BizException(-3, message);
            }
            //endregion
        } else if (compareValue == 0) {
            //region 相同卡级，指定商场，添加保级记录
            try {
                //保级配置
                var addProtectionRecordConfig = expressCardConfigModel.getAddProtectionRecordConfig();
                if (enableAddProtectionRecord && StringUtils.isNotEmpty(addProtectionRecordConfig)) {
                    //保级配置不为空，执行添加保级记录
                    //验证商场，执行的商场
                    List<String> midList = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(addProtectionRecordConfig);
                    if (midList != null && !midList.isEmpty()) {
                        String mid = midList.stream().filter(x -> x.equals(String.valueOf(request.getMallID()))).findFirst().orElse(null);
                        if (mid != null) {
                            //卡级相同，更新有效期
                            var addProtectionRecordRes = clientUser.addProtectionRecord(new AddProtectionRecordRequest(request.getMallID(), memberInfo.getUID()));
                            if (addProtectionRecordRes.getCode() != 1) {
                                throw new BizException(-4, addProtectionRecordRes.getMessage());
                            }
                            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "添加保级记录成功"));
                        }
                    }
                }
                result.setStatus("0001");
            } catch (Exception exception) {
                logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "添加保级记录失败:".concat(exception.getMessage())));
                entity.setLogs(logs);
                entity.setStatus(4);//保级失败
                taikooMemberSynchronizeRepository.saveEntity(entity);
                throw new BizException(-4, "添加保级记录失败,失败：".concat(exception.getMessage()));
            }
            //endregion
        } else if (compareValue == 1) {
            logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "MP卡级更高"));
            result.setStatus("0002");
        }

        logs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), String.format("%s会员数据同步成功", PartnerName)));
        entity.setLogs(logs);
        entity.setStatus(7);//默认记录更新用户信息失败
        entity = taikooMemberSynchronizeRepository.saveEntity(entity);

        TaikooMemberSynchronize dbEntity = entity.CreateEntity();
        List<OperateLog> dbLogs = entity.getLogs();

        //异步处理  更新用户信息、打标签
        String finalCityObj = cityObj;
        String finalBirthday = birthday;
        String finalAddressInfo = addressInfo;
        CompletableFuture.runAsync(() -> {
//                asyncService.asyncDo(() -> {
            //region 更新用户信息

            String message = "更新用户信息";
            if (compareValue == -1) {
                //原卡级较低升级
                message = "更新线上会员信息，";
            } else if (compareValue == 0) {
                //卡级相同
                message = "卡级相同，更新线上会员信息，";
            } else if (compareValue == 1) {
                //MP卡级 大于 am卡级
                message = "MP卡级高，更新线上会员信息，";
            }

            try {
                Map<String, String> map = new HashMap<>();
                map.put("UserName", request.getNickName());
                map.put("Gender", request.getGender().toString());
                if (StringUtils.isNotEmpty(finalBirthday)) {
                    map.put("Birthday", finalBirthday);
                }
                if (StringUtils.isNotEmpty(finalCityObj)) {
                    map.put("ProvincialAreas", finalCityObj);
                }
                if (StringUtils.isNotEmpty(finalAddressInfo)) {
                    map.put("Address", finalAddressInfo);
                }
                PostUserRequest postUserRequest = new PostUserRequest();
                postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                UserPostCModel userPostCModel = new UserPostCModel();
                userPostCModel.setMallID(request.getMallID());
                userPostCModel.setMobile(request.getMobile());
                userPostCModel.setID(cardData.getData().getUID());
                userPostCModel.setNickName(request.getNickName());
                userPostCModel.setBusinessSourceID(20023);
                userPostCModel.setBusinessSourceData(String.format("%s会员信息同步", PartnerName));
                postUserRequest.setUserPostCModel(userPostCModel);
                UserBaseResponse response = clientUser.postUser(postUserRequest);
                if (response.getCode() != 1 || response.getData() == null) {
                    throw new BizException(-7, response.getMessage());
                }
                message = message.concat("成功");
                dbEntity.setStatus(5);//更新用户信息成功，默认打标签失败
                dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), message));

            } catch (Exception exception) {
                String msg = StringUtils.join(message, "失败：", exception.getMessage());

                dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), msg));
                dbEntity.setLogs(dbLogs);
                dbEntity.setStatus(7);//更新会员信息失败
                taikooMemberSynchronizeRepository.saveEntity(dbEntity);

                return;
            }
            //endregion

            //region 异步统一打标签
            var configModelList = expressCardConfigModel.getTagConfig();
            if (configModelList != null && !configModelList.isEmpty()) {
                var tagModel = configModelList.stream().filter(x -> x.getPartner().equals(request.getPartner())).findFirst().orElse(null);
                if (tagModel == null) {
                    //不需要打标签
                    dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "该用户不用打标签"));
                    dbEntity.setLogs(dbLogs);
                    dbEntity.setStatus(1);//执行成功
                    taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                    return;
                }

                try {
                    //异步打标签
                    var tagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                            request.getMallID(), tagModel.getTagName(), result.getCardNo()));

                    if (tagConfig.getCode() == 1) {

                        dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签成功"));
                        dbEntity.setStatus(1);

                    } else {
                        //重试一次
                        dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签失败：".concat(tagConfig.getMessage())));

                        var retryTagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                                request.getMallID(), tagModel.getTagName(), result.getCardNo()));

                        if (retryTagConfig.getCode() != 1) {
                            dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "重试打标签失败：".concat(retryTagConfig.getMessage())));
                            dbEntity.setStatus(5);//打标签失败

                        } else {
                            dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "重试打标签成功"));
                            dbEntity.setStatus(1);
                        }
                    }
                    dbEntity.setLogs(dbLogs);
                    taikooMemberSynchronizeRepository.saveEntity(dbEntity);

                    return;
                } catch (Exception exception) {
                    dbLogs.add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "打标签异常：".concat(exception.getMessage())));
                    dbEntity.setLogs(dbLogs);
                    dbEntity.setStatus(5);//打标签失败
                    taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                    return;
                }
            }

            //endregion

        });

        //endregion

        return result;
    }

    //endregion

    //region 开卡成功通知事件

    public Boolean openAndBindMallCard(MQOpenOrBindingMallCardModel request) {

        //查询 同步表 记录
        var criteria = Criteria.where("UserID").is(request.UID).and("MallID").is(request.MallID).and("Mobile").is(request.Mobile);
        var recordList = taikooMemberSynchronizeRepository.query(criteria);
        if (recordList == null || recordList.isEmpty()) {
            return true;
        }
        //查询运通卡配置
        var expressCardConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                request.MallID, "Taikoo_ExpressCardConfig"));
        if (expressCardConfig.getCode() != 1 || expressCardConfig.getData() == null) {
            throw new BizException(-2, "相关配置为空");
        }

        //region 异步 打标签
        CompletableFuture.runAsync(() -> {
//        asyncService.asyncDo(() -> {
            var expressCardConfigModel = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(expressCardConfig.getData().getConfigValue(), TaikooExpressCardConfigModel.class);
            for (TaikooMemberSynchronize item : recordList) {
                TaikooMemberSynchronize dbEntity = item.CreateEntity();
                List<OperateLog> dbLogs = item.getLogs();
                Boolean needUpdata = false;

                if (expressCardConfigModel.getDefaultCard()) {
                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                    updateMallCardRequest.setMallId(request.getMallID());
                    updateMallCardRequest.setuId(request.getUID());
                    String PartnerName = expressCardConfigModel.getPartnerConfig().get(item.getPartner()).getPartnerName();
                    updateMallCardRequest.setDesc(String.format("%s会员卡等级变更", PartnerName));
                    Map<String, String> map = new HashMap<>();
                    map.put("MemberCardConfigID", item.getCardTypeID().toString());
                    map.put("GraderecordRemark", String.format("定制功能：%s更新线上卡等级", PartnerName));
                    updateMallCardRequest.setUpdateDic(map);

                    UserBaseResponse<UserLoginCModel> response = clientUser.updateMallCard(updateMallCardRequest);
                    if (response.getCode() == 1) {
                        dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), String.format("%s会员卡等级更新成功", PartnerName)));
                    } else {
                        dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), String.format("%s会员卡等级更新失败:%s", PartnerName, response.getMessage())));
                    }
                    needUpdata = true;
                }


                //region 异步统一打标签
                var configModelList = expressCardConfigModel.getTagConfig();
                if (configModelList != null && !configModelList.isEmpty()) {
                    var tagModel = configModelList.stream().filter(x -> x.getPartner().equals(item.getPartner())).findFirst().orElse(null);

                    if (tagModel == null) {
                        //不需要打标签
                        dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "该用户不用打标签"));
                        dbEntity.setLogs(dbLogs);
                        dbEntity.setStatus(1);//执行成功
                        taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                        continue;
                    }

                    try {
                        //异步打标签
                        var tagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                                item.getMallid(), tagModel.getTagName(), request.CardNo));

                        if (tagConfig.getCode() == 1) {
                            dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "打标签成功"));
                            dbEntity.setStatus(1);
                        } else {
                            //重试一次
                            dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "打标签失败：".concat(tagConfig.getMessage())));

                            var retryTagConfig = customClient.AddMemberTag(new com.jd.mallcoo.custom.core.client.custom.dto.AddMemberTagRequest(
                                    item.getMallid(), tagModel.getTagName(), request.CardNo));

                            if (retryTagConfig.getCode() != 1) {
                                dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "重试打标签失败：".concat(retryTagConfig.getMessage())));
                                dbEntity.setStatus(5);//打标签失败
                            } else {
                                dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "重试打标签成功"));
                                dbEntity.setStatus(1);
                            }
                        }
                        dbEntity.setLogs(dbLogs);
                        needUpdata = true;

                    } catch (Exception exception) {
                        dbLogs.add(new OperateLog(item.getUserID(), "", LocalDateTime.now(), "打标签异常：".concat(exception.getMessage())));
                        dbEntity.setLogs(dbLogs);
                        dbEntity.setStatus(5);//打标签失败
                        needUpdata = true;
                    }
                }
                if (needUpdata) {
                    taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                }

                //endregion
            }

        });
        //endregion

        return true;
    }

    //endregion

    //region 运通卡 有效期处理

    /**
     * 运通卡有效期到期处理
     *
     * @return
     */
    public Boolean updateMemberValidity() {

//        String nowStr1 = "2021-03-02 01:00:00"; //2021.2.28 2020.2.29;
//        LocalDateTime nowLocalTime = DateTimeUtil.getLocalDateTimeFromStr(nowStr1, null);
//        Date nowDate = DateTimeUtil.LocalDateTimeToDate(nowLocalTime);
        //如果今天是2.29号，则不处理
        if (DateTimeUtil.getNowMonthByServer() == 2 && DateTimeUtil.getNowDayByServer() == 29) {
            return true;
        }

        var validityConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                10000L, "Taikoo_ValidityConfig"));

        if (validityConfig.getCode() == 1 && validityConfig.getData() != null && StringUtils.isNotEmpty(validityConfig.getData().getConfigValue())) {
            //执行的商场
            List<String> midList = Splitter.on(",").omitEmptyStrings().trimResults().splitToList(validityConfig.getData().getConfigValue());
            if (midList.isEmpty()) {
                return false;
            }
            CompletableFuture.runAsync(() -> {
//                asyncService.asyncDo(() -> {
                for (String mid : midList) {
                    Criteria criteria = Criteria.where("MallID").is(Long.valueOf(mid));
                    criteria.and("Status").in(new ArrayList<>() {{
                        add(1);
                        add(5);
                    }});//执行成功

                    LocalDateTime now = LocalDateTime.now();
                    String yesterdayStr = DateTimeUtil.getLocalDateTimeToStr(now.minusYears(1).minusDays(1), "yyyy-MM-dd 00:00:00");
                    Date yesterdayDate = DateTimeUtil.getStrToDate(yesterdayStr, "yyyy-MM-dd HH:mm:ss");
                    //如果一年前的昨天是2.29号，则处理两天
                    LocalDateTime sTime = null;
                    LocalDateTime eTime = null;
                    if (DateTimeUtil.getMonthByDate(yesterdayDate) == 2 && DateTimeUtil.getDayByDate(yesterdayDate) == 29) {
                        sTime = DateTimeUtil.dateToLocalDateTime(yesterdayDate);
                        eTime = sTime.plusDays(2).minusSeconds(1);
                    } else {
                        String yearStr = DateTimeUtil.getLocalDateTimeToStr(now.minusYears(1), "yyyy-MM-dd 00:00:00");
                        sTime = DateTimeUtil.getLocalDateTimeFromStr(yearStr, "yyyy-MM-dd HH:mm:ss");
                        eTime = sTime.plusDays(1).minusSeconds(1);
                    }

//                    String dayStr = DateTimeUtil.getLocalDateTimeToStr(now.minusYears(1), "yyyy-MM-dd 00:00:00");
//                    LocalDateTime startTime = DateTimeUtil.getLocalDateTimeFromStr(dayStr, null);
//                    LocalDateTime endTime = startTime.plusDays(1).minusSeconds(1);

                    Criteria endTimeCriteria = Criteria.where("CreateTime").gte(sTime);
                    Criteria startTimeCriteria = Criteria.where("CreateTime").lte(eTime);
                    criteria.andOperator(endTimeCriteria, startTimeCriteria);
                    long count = taikooMemberSynchronizeRepository.count(criteria);

                    if (count > 0) {
                        //查询卡级相关映射
                        var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                                Long.valueOf(mid), "Taikoo_CardLevelMappingConfig"));
                        if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
                            var cardLevelList = com.jd.mallcoo.framework.utils.JsonUtil.json2List(cardLevelConfig.getData().getConfigValue(), CardLevelMappingResponse.class);
                            if (cardLevelList.isEmpty()) {
                                return;
                            }
                            var pageSize = 1000;
                            var totalPage = count / pageSize + 1;
                            for (int i = 1; i <= totalPage; i++) {
                                var records = taikooMemberSynchronizeRepository.getPage(i, pageSize, criteria, TaikooMemberSynchronize.class);
                                if (!records.getData().isEmpty()) {
                                    for (var record : records.getData()) {
                                        //查询 会员基本信息
                                        var cardData = clientUser.getMallCard(new GetMallCardRequest(record.getMallid(), 0, "", record.getMobile()));
                                        if (cardData.getCode() == 1) {
                                            if (record.getCardTypeID().equals(cardData.getData().getCardTypeID().longValue())) {
                                                //卡级相同，降级处理，获取前一个卡级
                                                var recordCardInfo = cardLevelList.stream().filter(x -> x.getCardTypeID().equals(cardData.getData().getCardTypeID())).findFirst().orElse(null);
                                                int index = cardLevelList.indexOf(recordCardInfo);
                                                ListIterator<CardLevelMappingResponse> iterator = cardLevelList.listIterator(index);
                                                if (iterator.hasPrevious()) {
                                                    var demote = iterator.previous();
                                                    //降级，更新线上会员卡级
                                                    UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
                                                    updateMallCardRequest.setMallId(record.getMallid());
                                                    updateMallCardRequest.setuId(cardData.getData().getUID());
                                                    updateMallCardRequest.setDesc("定制:运通卡会员有效期到期降级");
                                                    Map<String, String> map = new HashMap<>();
                                                    map.put("MemberCardConfigID", demote.getCardTypeID().toString());
                                                    map.put("GraderecordRemark", "定制功能：更新线上卡等级信息（降级）");
                                                    updateMallCardRequest.setUpdateDic(map);
                                                    var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
                                                    if (updateCardRes.getCode() != 1) {
                                                        TaikooMemberSynchronize dbEntity = record.CreateEntity();
                                                        dbEntity.setLogs(record.getLogs());
                                                        dbEntity.getLogs().add(new OperateLog(cardData.getData().getUID(), "", LocalDateTime.now(), "更新线上卡等级信息-降级，失败:".concat(updateCardRes.getMessage())));
                                                        dbEntity.setStatus(6);//降级失败
                                                        taikooMemberSynchronizeRepository.saveEntity(dbEntity);
                                                    }
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }

            });

        }
        return true;
    }

    //endregion


    //region service api
    public CouponRuleGetAllResponse couponRuleGetAll(CouponRuleGetAllRequest request) {

        var result = new CouponRuleGetAllResponse();

        GetRulesParam rulesParam = new GetRulesParam();
        rulesParam.MallID = request.getMallID();
        rulesParam.BlevelType = 4;
        rulesParam.PlatformType = 1;
        rulesParam.isOnlyValidData = false;
        if (request.getPageIndex() != null && request.getPageSize() != null) {
            rulesParam.pageIndex = request.getPageIndex();
            rulesParam.pageSize = request.getPageSize();
        }
        if (request.getCouponType() != null && request.getCouponType() > 0) {
            rulesParam.Type = request.getCouponType().toString();
        }
        if (request.getStartTime() != null && request.getStartTime() != null) {
            rulesParam.updateTimeStart = DateTimeUtil.getDateToStr(request.getStartTime(), null);
            rulesParam.updateTimeEnd = DateTimeUtil.getDateToStr(request.getEndTime(), null);
        }
        var ruleRes = clientCoupon.CouponGetRules(rulesParam);

        if (ruleRes.getCode() == 1 && ruleRes.getData() != null && ruleRes.getData().Count > 0) {
            result.setCount(ruleRes.getData().Count);
            result.setCouponRuleList(ruleRes.getData().GetRulesList.stream().map(o -> new CouponRuleGetAllResponse.CouponRuleModel() {{
                setCouponName(o.Name);
                setCouponRuleNo(o.RuleNo);
                setStoreCount(o.StoreCount);
                setStoreOverCount(o.StoreOverCount);
                setCouponSubtitle(o.Subtitle);
                setVerification((int) o.Verification);
                setCreateTime(DateTimeUtil.getLocalDateTimeFromStr(o.CreateTime, DateTimeUtil.yyyy_MM_ddHHmmss));
                setUpdateTime(DateTimeUtil.getLocalDateTimeFromStr(o.UpdateTime, DateTimeUtil.yyyy_MM_ddHHmmss));
            }}).collect(Collectors.toList()));

            return result;

        } else {
            throw new BizException(0, "券模板查询失败");
        }
    }

    public WXCouponRuleGetAllResponse getWXCouponList(CouponRuleGetAllRequest request) {

        var result = new WXCouponRuleGetAllResponse();

        GetRulesParam rulesParam = new GetRulesParam();
        rulesParam.MallID = request.getMallID();
        rulesParam.BlevelType = 2; //微信券，值固定为 2
        rulesParam.PlatformType = 3; //微信券
        rulesParam.isOnlyValidData = false;
        if (request.getPageIndex() != null && request.getPageSize() != null) {
            rulesParam.pageIndex = request.getPageIndex();
            rulesParam.pageSize = request.getPageSize();
            if (request.getPageSize() > 100) {
                throw new BizException(0, "券模板查询单页数量不能超过100");
            }
        }
        if (request.getCouponType() != null && request.getCouponType() > 0) {
            rulesParam.Type = request.getCouponType().toString();
        }
        if (request.getStartTime() != null && request.getStartTime() != null) {
            rulesParam.updateTimeStart = DateTimeUtil.getDateToStr(request.getStartTime(), null);
            rulesParam.updateTimeEnd = DateTimeUtil.getDateToStr(request.getEndTime(), null);
        }
        var ruleRes = clientCoupon.CouponGetRules(rulesParam);

        if (ruleRes.getCode() == 1 && ruleRes.getData() != null && ruleRes.getData().Count > 0) {
            result.setCount(ruleRes.getData().Count);
            result.setCouponRuleList(ruleRes.getData().GetRulesList.stream().map(o -> new WXCouponRuleGetAllResponse.WXCouponRuleModel() {{
                setCouponName(o.Name);
                setCouponRuleNo(o.RuleNo);
                setStoreCount(o.StoreCount);
                setStoreOverCount(o.StoreOverCount);
                setCouponSubtitle(o.Subtitle);
                setVerification((int) o.Verification);
                setCreateTime(DateTimeUtil.getLocalDateTimeFromStr(o.CreateTime, DateTimeUtil.yyyy_MM_ddHHmmss));
                setUpdateTime(DateTimeUtil.getLocalDateTimeFromStr(o.UpdateTime, DateTimeUtil.yyyy_MM_ddHHmmss));
                setFixedDateBegin(DateTimeUtil.getLocalDateTimeFromStr(o.FixedDateBegin, DateTimeUtil.yyyy_MM_ddHHmmss));
                setFixedDateEnd(DateTimeUtil.getLocalDateTimeFromStr(o.FixedDateEnd, DateTimeUtil.yyyy_MM_ddHHmmss));
            }}).collect(Collectors.toList()));

            return result;

        } else {
            throw new BizException(0, "券模板查询失败");
        }
    }

    //endregion


    //region 报表处理接口
    public Boolean tryUpdateQTMonthlyMemberReport() {

        CompletableFuture.runAsync(() -> {
            //执行时间为目标月，当前月份，-1
            var mallName = customClient.TryUpdateQTMonthlyMemberReport(11453L, LocalDateTime.now().minusMonths(1), false);
            if (mallName.getCode() != 1) {

            }
        });

        return true;
    }

    /**
     * 卡等级变更事件
     *
     * @param request
     * @return
     */
    public BizResult gradeChange(MQGradeChangeModel request) {
        var syncConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                request.MallID, "TaikooSyncCardLevelChange"));
        if (syncConfig.getCode() != 1 || syncConfig.getData() == null)
            return BizResultUtil.successMsg("该商场不支持同步");
        // 查询运通卡信息
        var memberSync = taikooMemberSynchronizeRepository.queryMemberSyncByUserId(request.UserID);
        if (memberSync == null)
            return BizResultUtil.fail("运通卡信息不存在");
        // 查询会员信息
        GetMallCardResponse mallcard = getMallcard(new BaseUserIdRequest(request.UserID, request.MallID), false);
        if (mallcard == null)
            return BizResultUtil.fail("会员信息不存在");
        ResponseModel<MallInfoModel> mallInfoResponse = mallClient.GetMallInfo(new GetMallInfoRequest(request.MallID));
        if (mallInfoResponse.getCode() != 1)
            return BizResultUtil.fail(mallInfoResponse.getMessage());
        // 日期转化
        LocalDateTime changeTime = LocalDateTime.now();
        try {
            changeTime = OffsetDateTime.parse(request.CreateTime).toLocalDateTime();
        } catch (Exception ex) {
        }
        SyncCardLevelModel syncCardLevelModel = new SyncCardLevelModel();
        syncCardLevelModel.setPhoneNumber(mallcard.getMobile());
        syncCardLevelModel.setMemberSource(mallInfoResponse.getData().MallName);
        syncCardLevelModel.setChangeTime(LocalDateTimeUtil.formatNormal(changeTime));
        syncCardLevelModel.setOriginalLevel(request.TitleBefore);
        syncCardLevelModel.setCurrentLevel(request.TitleAfter);
        syncCardLevelModel.setDescription(request.Desc);
        // 同步至第三方
        ArrayList<String> inputs = new ArrayList<>();
        inputs.add(request.CardNo);
        inputs.add(JsonUtil.obj2String(syncCardLevelModel));
        var syncRes = thirdApi.AnyMallCard(new AnyRequest("MNS_PublishMessage", inputs, request.MallID));
        if (syncRes.success())
            return BizResultUtil.successMsg(syncRes.getData());
        return BizResultUtil.fail(syncRes.getMessage());
    }

    //endregion


    //region 积分兑券定制需求
    @Autowired
    private PointExchangeCouponCategoryRepository categoryRepository;
    @Autowired
    private PointExchangeCouponSettingRepository couponSettingRepository;
    @Autowired
    private PointExchangeCouponOrderRepository couponOrderRepository;
    @Autowired
    private PointExchangeCouponOrderLogRepository couponOrderLogRepository;
    @Autowired
    private PointExchangeCouponRefundOrderRepository couponRefundOrderRepository;
    @Autowired
    private PurchaseStatisticsRepository purchaseStatisticsRepository;


    @Autowired
    @Qualifier("CustomRedissonClient")
    private RedissonClient redissonClient;

    public List<GiftCategoryModel> giftCategoryList(CategoryListRequest request) {
        List<PointExchangeCouponCategory> categoryList = categoryRepository.getCategoryListByMallId(request.getMallID());
        if (request.getCategoryId() != null && request.getCategoryId() > 0) {
            categoryList = categoryList.stream()
                    .filter(e -> e.getId() == request.getCategoryId() || (e.getParentId() != null && e.getParentId().equals(request.getCategoryId())))
                    .collect(Collectors.toList());
        }
        // 转换
        List<PointExchangeCouponCategory> parentCategoryList = categoryList.stream().filter(e -> e.getParentId() == null).collect(Collectors.toList());
        List<PointExchangeCouponCategory> finalCategoryList = categoryList;
        return parentCategoryList.stream().map(e -> {
            GiftCategoryModel giftCategoryModel = new GiftCategoryModel(e.getId(), e.getCategoryName());
            List<PointExchangeCouponCategory> subCategoryList = finalCategoryList.stream()
                    .filter(f -> f.getParentId() != null && f.getParentId() == e.getId()).collect(Collectors.toList());
            var subCategorysModel = subCategoryList.stream().map(f -> new GiftCategoryModel(f.getId(), f.getCategoryName())).collect(Collectors.toList());
            giftCategoryModel.setSubCategoryList(subCategorysModel);
            return giftCategoryModel;
        }).collect(Collectors.toList());
    }

    public Pager<GiftInfoModel> giftInfoList(GiftInfoListRequest request) {
        Pager<GiftInfoModel> giftInfoList = couponSettingRepository.giftInfoList(request);
        // 转换图片地址
        if (!CollectionUtils.isEmpty(giftInfoList.getData())) {
            giftInfoList.getData().stream().forEach(e -> {
                // 转换成网络地址
                e.setListPic(formatImgUrl(e.getListPic()));
            });
        }
        return giftInfoList;
    }

    public GiftExchangeModel giftExchange(GiftExchangeRequest request) {
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("BusinessId需必传且唯一");
        }
        PointExchangeCouponSetting couponSetting = getPointExchangeCouponSetting(request.getId(), request.getMallID(),true);
        if (couponSetting.getExchangeStartTime().compareTo(LocalDateTime.now()) > 0) {
            throw new BizException("未到开始兑换时间");
        }
        if (couponSetting.getExchangeEndTime().compareTo(LocalDateTime.now()) < 0) {
            throw new BizException("礼品兑换活动已结束");
        }
        // 用户中心判断用户是否存在，不存在创建用户
        long userId = getOrInitUser(request.getMallID(), request.getMobile());
        boolean inc_flag = couponSetting.getExLimit() > 0;
        var purchase_statistic_key = String.format("%sp%se%s", "PESC", couponSetting.getId(), userId);
        if (inc_flag)// 限购
        {
            inc_flag = purchaseStatisticsRepository.incPurchaseCount(purchase_statistic_key, request.getCount(), couponSetting.getExLimit());
            if (!inc_flag) {
                throw new BizException("已超过最大兑换数" + couponSetting.getExLimit() + "个");
            }
        }

        boolean exchange_flag = true;
        try {
            // 库存扣减
            exchange_flag = couponSettingRepository.exchangeCoupon(couponSetting.getId(), request.getCount());
            if (!exchange_flag) {
                throw new BizException("库存不足");
            }

            GiftExchangeModel giftExchangeModel = new GiftExchangeModel();
            giftExchangeModel.setBusinessId(request.getBusinessId());
            if (couponSetting.getUseCouponType() == 0) {
                List<GiftExchangeModel.SendCouponModel> sendCouponModels = sendCoupon(couponSetting, request, userId);
                giftExchangeModel.setSendCouponList(sendCouponModels);
            }
            // 修改录入券的库存信息
            updateCouponStock(request.getCount(), couponSetting);
            // 生成订单
            exchangeGenOrder(request);
            return giftExchangeModel;
        } catch (Exception ex) {
            if (inc_flag)// 限购
            {
                purchaseStatisticsRepository.resetPurchaseCount(purchase_statistic_key,
                        request.getCount());
            }
            if (exchange_flag) {
                couponSettingRepository.exchangeCoupon(couponSetting.getId(), -request.getCount());
            }
            throw new BizException(ex.getMessage());
        }
    }

    private void exchangeGenOrder(GiftExchangeRequest request) {
        SyncExchangeOrderRequest syncExchangeOrderRequest = new SyncExchangeOrderRequest();
        syncExchangeOrderRequest.setId(request.getId());
        syncExchangeOrderRequest.setCount(request.getCount());
        syncExchangeOrderRequest.setBusinessId(request.getBusinessId());
        syncExchangeOrderRequest.setOrderNo("");
        syncExchangeOrderRequest.setMobile(request.getMobile());
        syncExchangeOrderRequest.setExchangeTime(LocalDateTime.now());
        syncExchangeOrderRequest.setPayType(1);
        syncExchangeOrderRequest.setPayPoint(0);
        syncExchangeOrderRequest.setExchangeStatus(0);
        syncExchangeOrderRequest.setMallID(request.getMallID());
        syncExchangeOrder(syncExchangeOrderRequest);
    }

    /**
     * 礼品兑换撤销
     *
     * @param request
     * @return
     */
    public Boolean giftExchangeCancel(GiftExchangeCancelRequest request) {
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("BusinessId需必传且唯一");
        }
        // 兑换订单
        PointExchangeCouponOrder pointExchangeCouponOrder = couponOrderRepository.getOrderByBusinessId(request.getMallID(), request.getBusinessId());
        if (pointExchangeCouponOrder == null) {
            throw new BizException("兑换订单不存在");
        }
        PointExchangeCouponSetting couponSetting = getPointExchangeCouponSetting(pointExchangeCouponOrder.getSettingId(), request.getMallID(),false);
        // 用户中心判断用户是否存在，不存在创建用户
        boolean inc_flag = couponSetting.getExLimit() > 0;
        var purchase_statistic_key = String.format("%sp%se%s", "PESC", couponSetting.getId(), pointExchangeCouponOrder.getUserId());
        if (inc_flag)// 限购
        {
            // 还原限购
            purchaseStatisticsRepository.resetPurchaseCount(purchase_statistic_key,
                    pointExchangeCouponOrder.getExchangeCount());
        }

        try {
            // 库存扣减还原
            couponSettingRepository.exchangeCoupon(couponSetting.getId(), -pointExchangeCouponOrder.getExchangeCount());
            // 已发放券进行退还
            if (pointExchangeCouponOrder.getUseCouponType() == 0) {
                CancelByBusinessIDParam cancelByBusinessIDParam = new CancelByBusinessIDParam();
                cancelByBusinessIDParam.MallID = pointExchangeCouponOrder.getMallid();
                cancelByBusinessIDParam.BussinessID = request.getBusinessId();
                cancelByBusinessIDParam.UID = pointExchangeCouponOrder.getUserId();
                cancelByBusinessIDParam.ChangePeopleID = pointExchangeCouponOrder.getUserId();
                cancelByBusinessIDParam.ChangePeople = pointExchangeCouponOrder.getMobile();
                cancelByBusinessIDParam.ChangeChannel = 46;
                cancelByBusinessIDParam.ChangePlatform = 11;
                cancelByBusinessIDParam.IsAllSuccess = false;
                clientCoupon.CancelByBusinessID(cancelByBusinessIDParam);
            }
            // 修改录入券的库存信息
            updateCouponStock(-pointExchangeCouponOrder.getExchangeCount(), couponSetting);
            return true;
        } catch (Exception ex) {
            throw new BizException(ex.getMessage());
        }
    }

    private void updateCouponStock(int exCount, PointExchangeCouponSetting couponSetting) {
        RLock lock = redissonClient.getLock("PESC:" + couponSetting.getId());
        lock.lock();
        try {
            couponSetting.getCoupons()
                    .forEach(e -> {
                        e.setRemainCount(e.getRemainCount() - e.getSendCount() * exCount);
                    });
            couponSettingRepository.updateCoupons(couponSetting.getId(), couponSetting.getCoupons());
        } finally {
            lock.unlock();
        }
    }


    private List<GiftExchangeModel.SendCouponModel> sendCoupon(PointExchangeCouponSetting couponSetting, GiftExchangeRequest request, long userId) {
        List<SendCouponUserInfo> userCouponList = createUserCouponList(couponSetting, request, userId);
        SendCouponRequest sendCouponRequest = createSendCouponRequest(request, userCouponList);
        List<GiftExchangeModel.SendCouponModel> sendCoupons = new ArrayList<>();
        boolean isException = true;

        try {
            var sendCouponResponse = clientCoupon.SendCoupon(sendCouponRequest);
            if (sendCouponResponse.getCode() != 1) {
                isException = false;
                throw new BizException(sendCouponResponse.getMessage());
            }
            sendCoupons = processSendCouponResponse(couponSetting, sendCouponResponse.getData());
        } catch (Exception ex) {
            if (isException) {
                sendCoupons = compensateCouponQuery(couponSetting, request);
            } else {
                throw new BizException(ex.getMessage());
            }
        }
        return sendCoupons;
    }

    private List<GiftExchangeModel.SendCouponModel> processSendCouponResponse(PointExchangeCouponSetting couponSetting, List<SendCouponModel> sendCouponList) {
        List<GiftExchangeModel.SendCouponModel> sendCoupons = new ArrayList<>();
        Map<Long, List<SendCouponModel>> groupCoupons = sendCouponList.stream()
                .collect(Collectors.groupingBy(e -> e.CVRID));

        groupCoupons.forEach((ruleId, coupons) -> {
            SendCouponModel defaultSend = coupons.stream().findFirst().orElse(null);
            var couponSettingOpt = couponSetting.getCoupons().stream().filter(e -> e.getRuleID() == ruleId).findFirst();
            couponSettingOpt.ifPresent(couponSett -> {
                GiftExchangeModel.SendCouponModel sendCouponModel = new GiftExchangeModel.SendCouponModel();
                sendCouponModel.setCouponRuleId(couponSett.getRuleID());
                sendCouponModel.setCouponRuleNo(couponSett.getRuleNo());
                sendCouponModel.setCouponName(couponSett.getCouponName());
                sendCouponModel.setEnableTime(defaultSend.EnableTime);
                sendCouponModel.setOverdueTime(defaultSend.OverdueTime);
                sendCouponModel.setvCodes(coupons.stream().map(e -> e.VCode).collect(Collectors.toList()));
                sendCoupons.add(sendCouponModel);
            });
        });

        return sendCoupons;
    }

    private List<SendCouponUserInfo> createUserCouponList(PointExchangeCouponSetting couponSetting, GiftExchangeRequest request, long userId) {
        List<SendCouponUserInfo> userCouponList = new ArrayList<>();
        for (CouponInfoModel coupon : couponSetting.getCoupons()) {
            for (int i = 1; i <= request.getCount() * coupon.getSendCount(); i++) {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.PICMID = coupon.getPutID();
                userCoupon.UserID = userId;
                userCoupon.TraceID = request.getBusinessId() + coupon.getPutID() + "_" + i;
                userCoupon.BussinessID = request.getBusinessId();
                userCouponList.add(userCoupon);
            }
        }
        return userCouponList;
    }

    private SendCouponRequest createSendCouponRequest(GiftExchangeRequest request, List<SendCouponUserInfo> userCouponList) {
        SendCouponRequest sendCouponRequest = new SendCouponRequest();
        sendCouponRequest.MallID = request.getMallID();
        sendCouponRequest.ReceiveState = 1;
        sendCouponRequest.ChangeChannel = 46;
        sendCouponRequest.IsAllSuccess = true;
        sendCouponRequest.ChangePlatform = 11;
        sendCouponRequest.UserList = userCouponList;
        return sendCouponRequest;
    }

    private List<GiftExchangeModel.SendCouponModel> compensateCouponQuery(PointExchangeCouponSetting couponSetting, GiftExchangeRequest request) {
        List<GiftExchangeModel.SendCouponModel> sendCoupons = new ArrayList<>();
        List<String> businessIDList = Collections.singletonList(request.getBusinessId());

        var couponResponse = clientCoupon.ByBusinessIDs(new ByBusinessIDRequest() {{
            setMallid(request.getMallID());
            setBusinessIDList(businessIDList);
        }});

        if (couponResponse.getCode() == 1) {
            List<ByBusinessIDResponse.ByBusinessID> byBusinessIDS = couponResponse.getData().getGetCouponListByBusinessIDsDic().get(request.getBusinessId());
            Map<Long, List<ByBusinessIDResponse.ByBusinessID>> groupCoupons = byBusinessIDS.stream()
                    .collect(Collectors.groupingBy(ByBusinessIDResponse.ByBusinessID::getCouponRuleID));

            groupCoupons.forEach((ruleId, couponList) -> {
                ByBusinessIDResponse.ByBusinessID defaultSend = couponList.stream().findFirst().orElse(null);
                var couponSettingOpt = couponSetting.getCoupons().stream().filter(e -> e.getRuleID() == ruleId).findFirst();
                couponSettingOpt.ifPresent(couponSett -> {
                    GiftExchangeModel.SendCouponModel sendCouponModel = new GiftExchangeModel.SendCouponModel();
                    sendCouponModel.setCouponRuleId(couponSett.getRuleID());
                    sendCouponModel.setCouponRuleNo(couponSett.getRuleNo());
                    sendCouponModel.setCouponName(couponSett.getCouponName());
                    sendCouponModel.setEnableTime(DateTimeUtil.parseManyTypeDateTime(defaultSend.getEnableTime()));
                    sendCouponModel.setOverdueTime(DateTimeUtil.parseManyTypeDateTime(defaultSend.getOverdueTime()));
                    sendCouponModel.setvCodes(couponList.stream().map(ByBusinessIDResponse.ByBusinessID::getvCode).collect(Collectors.toList()));
                    sendCoupons.add(sendCouponModel);
                });
            });
        }

        return sendCoupons;
    }


    private long getOrInitUser(long mallId, String mobile) {
        UserBaseResponse<UserCModel> user_res = clientUser.getUser(new GetUserRequest(mallId, mobile, 0));
        if (user_res.getCode() == 311) {//用户不存在或已冻结，创建
            PostUserRequest postUserRequest = new PostUserRequest();
            UserPostCModel userPostCModel = new UserPostCModel();
            userPostCModel.setMobile(mobile);
            userPostCModel.setMallID(mallId);
            postUserRequest.setUserPostCModel(userPostCModel);
            postUserRequest.setMallID(mallId);

            UserBaseResponse userBaseResponse = clientUser.postUser(postUserRequest);
            if (userBaseResponse.getCode() != 1) {
                throw new BizException(userBaseResponse.getMessage());
            }
            return Long.valueOf(userBaseResponse.getData().toString());
        } else if (user_res.getCode() != 1) {
            throw new BizException(user_res.getMessage());
        }
        return user_res.getData().getID();
    }

    public Boolean syncRefundOrder(SyncRefundOrderRequest request) {
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("BusinessId需必传且唯一");
        }
        // 查询订单
        PointExchangeCouponOrder order = couponOrderRepository.getOrderByBusinessId(request.getMallID(), request.getBusinessId());
        if (order == null) {
            throw new BizException("退单对应的兑换单不存在");
        }
        String lock_key = request.getMallID() + ":" + request.getBusinessId();
        RLock lock = redissonClient.getLock(lock_key);
        lock.lock();

        try {
            PointExchangeCouponRefundOrder refundOrder = couponRefundOrderRepository.getRefundOrderByBusinessId(request.getMallID(), request.getBusinessId());
            if (refundOrder != null)
                throw new BizException("退单已存在，请勿重复创建");
            refundOrder = new PointExchangeCouponRefundOrder();
            refundOrder.setOrderNo(order.getOrderNo());
            refundOrder.setRefundOrderNo(request.getRefundOrderNo());
            refundOrder.setSettingId(order.getSettingId());
            refundOrder.setSettingName(order.getSettingName());
            refundOrder.setCategoryName(order.getCategoryName());
            refundOrder.setCategoryId(order.getCategoryId());
            refundOrder.setSubCategoryId(order.getSubCategoryId());
            refundOrder.setSubCategoryName(order.getSubCategoryName());
            refundOrder.setUserId(order.getUserId());
            refundOrder.setMobile(order.getMobile());
            refundOrder.setRelatedCode(order.getRelatedCode());
            refundOrder.setRelatedName(order.getRelatedName());
            refundOrder.setExchangeCount(order.getExchangeCount());
            refundOrder.setExchangeTime(order.getExchangeTime());
            refundOrder.setPayType(order.getPayType());
            refundOrder.setBonus(order.getBonus());
            refundOrder.setExchangeStatus(CommonEnum.getEnum(request.getExchangeStatus(), TglExchangeStatusEnum.class));
            refundOrder.setSettingNo(order.getSettingNo());
            refundOrder.setRemark(request.getRemark());
            refundOrder.setBusinessId(order.getBusinessId());
            refundOrder.setCardType(order.getCardType());
            refundOrder.setMallid(request.getMallID());
            refundOrder.setDel(false);
            refundOrder.setCreateTime(LocalDateTime.now());
            refundOrder.setUpdateTime(LocalDateTime.now());
            refundOrder.setIsDel(false);
            couponRefundOrderRepository.saveEntity(refundOrder);
        } finally {
            lock.unlock();
        }
        return true;
    }

    public Boolean syncExchangeOrder(SyncExchangeOrderRequest request) {
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("BusinessId需必传且唯一");
        }

        // 用户中心判断用户是否存在，不存在创建用户
        long userId = getOrInitUser(request.getMallID(), request.getMobile());

        PointExchangeCouponSetting couponSetting = getPointExchangeCouponSetting(request.getId(), request.getMallID(),true);

        String lock_key = request.getMallID() + ":" + request.getBusinessId();
        RLock lock = redissonClient.getLock(lock_key);
        lock.lock();
        try {
            // 是否已同步,已同步的不接收
            PointExchangeCouponOrder pointExchangeCouponOrder = couponOrderRepository.getOrderByBusinessId(request.getMallID(), request.getBusinessId());
            if (pointExchangeCouponOrder == null) {
                // 新增
                pointExchangeCouponOrder = new PointExchangeCouponOrder();
            }
            pointExchangeCouponOrder = pointExchangeCouponOrder.CreateEntity();
            pointExchangeCouponOrder.setOrderNo(request.getOrderNo());
            pointExchangeCouponOrder.setSettingId(couponSetting.getId());
            pointExchangeCouponOrder.setSettingName(couponSetting.getSettingName());
            pointExchangeCouponOrder.setCategoryName(couponSetting.getCategoryName());
            pointExchangeCouponOrder.setCategoryId(couponSetting.getCategoryId());
            pointExchangeCouponOrder.setSubCategoryId(couponSetting.getSubCategoryId());
            pointExchangeCouponOrder.setSubCategoryName(couponSetting.getSubCategoryName());
            pointExchangeCouponOrder.setUserId(userId);
            pointExchangeCouponOrder.setMobile(request.getMobile());
            pointExchangeCouponOrder.setRelatedCode(request.getMallCode());
            pointExchangeCouponOrder.setRelatedName(request.getMallName());
            if (StringUtils.isNotBlank(request.getMallCode()) && StringUtils.isNotBlank(request.getMobile())) {
                // attach project
                attachProject(pointExchangeCouponOrder,request,userId);
            }
            pointExchangeCouponOrder.setExchangeCount(request.getCount());
            pointExchangeCouponOrder.setExchangeTime(request.getExchangeTime());
            pointExchangeCouponOrder.setPayType(CommonEnum.getEnum(request.getPayType(), ExchangePayType.class));
            pointExchangeCouponOrder.setBonus(request.getPayPoint());
            pointExchangeCouponOrder.setExchangeStatus(CommonEnum.getEnum(request.getExchangeStatus(), TglExchangeStatusEnum.class));
            pointExchangeCouponOrder.setPostageAddress(request.getPostageAddress());
            pointExchangeCouponOrder.setUseCouponType(couponSetting.getUseCouponType());
            pointExchangeCouponOrder.setGroupCode(couponSetting.getGroupCode());
            // 查询券
            if (couponSetting.getUseCouponType() == 0) {
                List<String> businessIDList = new ArrayList<>();
                businessIDList.add(request.getBusinessId());
                var coupon_res = clientCoupon.ByBusinessIDs(new ByBusinessIDRequest() {{
                    setMallid(request.getMallID());
                    setBusinessIDList(businessIDList);
                }});
                List<PointExchangeCouponAbstractOrder.SendCouponInfo> sendCouponInfos = new ArrayList<>();
                if (coupon_res.getCode() == 1) {
                    List<ByBusinessIDResponse.ByBusinessID> byBusinessIDS = coupon_res.getData().getGetCouponListByBusinessIDsDic().get(request.getBusinessId());
                    // TODO byBusinessIDS.stream()
                    Map<Long, List<ByBusinessIDResponse.ByBusinessID>> groupCoupons = byBusinessIDS.stream().collect(Collectors.groupingBy(ByBusinessIDResponse.ByBusinessID::getCouponRuleID));
                    groupCoupons.forEach((ruleId, couponList) -> {
                        CouponInfoModel couponInfoModel = couponSetting.getCoupons().stream().filter(e -> e.getRuleID() == ruleId).findFirst().orElse(null);
                        if (couponInfoModel != null) {
                            PointExchangeCouponAbstractOrder.SendCouponInfo sendCouponInfo = new PointExchangeCouponAbstractOrder.SendCouponInfo();
                            sendCouponInfo.setRuleNo(couponInfoModel.getRuleNo());
                            sendCouponInfo.setCouponName(couponInfoModel.getCouponName());
                            sendCouponInfo.setRuleID(ruleId);
                            sendCouponInfo.setSendCount(couponList.size());
                            sendCouponInfo.setvCodes(couponList.stream().map(e -> e.getvCode()).collect(Collectors.toList()));
                            sendCouponInfos.add(sendCouponInfo);
                        }
                    });
                }
                pointExchangeCouponOrder.setCoupons(sendCouponInfos);
            }

            pointExchangeCouponOrder.setSettingNo(couponSetting.getSettingNo());
            pointExchangeCouponOrder.setRemark(request.getRemark());
            pointExchangeCouponOrder.setBusinessId(request.getBusinessId());
            pointExchangeCouponOrder.setMallid(request.getMallID());
            pointExchangeCouponOrder.setDel(false);
            pointExchangeCouponOrder.setCreateTime(LocalDateTime.now());
            pointExchangeCouponOrder.setUpdateTime(LocalDateTime.now());
            pointExchangeCouponOrder.setIsDel(false);
            if (request.getCardType() != null) {
                TglCardLevelEntity tglCardLevelEntity = new TglCardLevelEntity();
                tglCardLevelEntity.setCardTypeName(request.getCardType().getCardTypeName());
                tglCardLevelEntity.setCardTypeCode(request.getCardType().getCardTypeCode());
                pointExchangeCouponOrder.setCardType(tglCardLevelEntity);
            }
            couponOrderRepository.saveEntity(pointExchangeCouponOrder);
        } finally {
            lock.unlock();
        }
        return true;
    }

    private void attachProject(PointExchangeCouponOrder pointExchangeCouponOrder, SyncExchangeOrderRequest request, long userId) {
        // 验证并获取会员配置
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository
                .getMemberLevelConfigByMallCode(request.getMallID(), request.getMallCode());
        if (memberLevelConfig == null && memberLevelConfig.getRelatedMallId() != null) {
            return;
        }
        pointExchangeCouponOrder.setRelatedMallId(memberLevelConfig.getRelatedMallId());
        // 查询会员信息
        var pocCardData = clientUser.getMallCard(new GetMallCardRequest(memberLevelConfig.getRelatedMallId(), 0, null, request.getMobile()));
        if (pocCardData.getCode() == 1 && pocCardData.getData() != null) {
            pointExchangeCouponOrder.setProjectUserId(pocCardData.getData().getUID());
            pointExchangeCouponOrder.setProjectCardNo(pocCardData.getData().getCardNo());
        }
    }

    /**
     * 礼品详情
     *
     * @param request
     * @return
     */
    public GiftInfoDetailModel giftInfoDetail(GiftInfoDetailRequest request) {
        PointExchangeCouponSetting couponSetting = couponSettingRepository.queryById(request.getId());
        if (couponSetting == null || !couponSetting.getMallid().equals(request.getMallID())) {
            throw new BizException("礼品信息不存在");
        }
        // 转换成网络地址
        couponSetting.setListPic(formatImgUrl(couponSetting.getListPic()));
        List<String> detailPics = new ArrayList<>();
        couponSetting.getDetailPics().stream().forEach(e -> {
            detailPics.add(formatImgUrl(e));
        });
        couponSetting.setDetailPics(detailPics);
        return ModelConverterUtil.toVo(couponSetting, GiftInfoDetailModel.class);
    }

    private PointExchangeCouponSetting getPointExchangeCouponSetting(long id, long mallId,boolean check) {
        PointExchangeCouponSetting couponSetting = couponSettingRepository.queryById(id);
        if (couponSetting == null || !couponSetting.getMallid().equals(mallId)) {
            throw new BizException("礼品信息不存在");
        }
        if(check)
        {
            if (couponSetting.getBizStatus() != 1) {
                throw new BizException("礼品未启用");
            }
            if (!couponSetting.isShow()) {
                throw new BizException("礼品不支持C端展示");
            }
            if (couponSetting.getShowStartTime().compareTo(LocalDateTime.now()) > 0) {
                throw new BizException("礼品未到展示时间");
            }
            if (couponSetting.getShowEndTime().compareTo(LocalDateTime.now()) < 0) {
                throw new BizException("礼品已过展示时间");
            }
        }
        return couponSetting;
    }

    public List<PartnerModel> partnerList(BaseMallIDRequest request) {
        List<PointExchangeCouponCategory> categoryList = categoryRepository.getCategoryListByMallId(request.getMallID());
        categoryList = categoryList.stream().filter(e -> e.getLevel() == 2
                && !e.isRelatedMall() && e.getPartner() != null).collect(Collectors.toList());
        if (CollectionUtils.isEmpty(categoryList)) {
            return new ArrayList<>();
        }
        return categoryList.stream().map(e -> {
                    PartnerModel partnerModel = new PartnerModel();
                    partnerModel.setSubCategoryId(e.getId());
                    partnerModel.setSubCategoryName(e.getCategoryName());
                    partnerModel.setName(e.getPartner().getName());
                    partnerModel.setCode(e.getPartner().getCode());
                    partnerModel.setOverview(e.getPartner().getOverview());
                    partnerModel.setIntroduction(e.getPartner().getIntroduction());
                    if (StringUtils.isNotBlank(e.getPartner().getCoverImageUrl()))
                        partnerModel.setCoverImageUrl(formatImgUrl(e.getPartner().getCoverImageUrl()));
                    return partnerModel;
                }
        ).collect(Collectors.toList());
    }

    public Pager<UserOrderModel> userOrderList(UserOrderListRequest request) {
        if (StringUtils.isEmpty(request.getMobile())) {
            throw new BizException("手机号不能为空");
        }
        Pager<PointExchangeCouponOrder> giftInfoList = couponOrderRepository.userOrderList(request);
        List<UserOrderModel> collects = giftInfoList.getData().stream().map(e -> {
            UserOrderModel userOrderModel = new UserOrderModel();
            userOrderModel.setOrderNo(e.getOrderNo());
            userOrderModel.setBusinessId(e.getBusinessId());
            userOrderModel.setGiftId(e.getSettingId());
            userOrderModel.setGiftNo(e.getSettingNo());
            userOrderModel.setGiftName(e.getSettingName());
            userOrderModel.setCategoryId(e.getCategoryId());
            userOrderModel.setCategoryName(e.getCategoryName());
            userOrderModel.setSubCategoryId(e.getSubCategoryId());
            userOrderModel.setSubCategoryName(e.getSubCategoryName());
            userOrderModel.setGroupCode(e.getGroupCode());
            userOrderModel.setUseCouponType(e.getUseCouponType());
            userOrderModel.setRelatedCode(e.getRelatedCode());
            userOrderModel.setRelatedName(e.getRelatedName());
            userOrderModel.setExchangeCount(e.getExchangeCount());
            userOrderModel.setExchangeTime(e.getExchangeTime());
            userOrderModel.setBonus(e.getBonus());
            userOrderModel.setExchangeStatus(e.getExchangeStatus().getCode());
            userOrderModel.setExchangeStatusDesc(e.getExchangeStatus().getDesc());
            return userOrderModel;
        }).collect(Collectors.toList());
        return new Pager<UserOrderModel>(giftInfoList.getPageIndex(), giftInfoList.getPageSize(), (int) giftInfoList.getTotalCount(), collects);
    }

    /**
     * 查询联系人手机号
     *
     * @param request
     * @return
     */
    public ContractsModel contractMobiles(ContractMobilesRequest request) {
        if(StringUtils.isBlank(request.getMallCode())){
            throw new BizException("mallCode不能为空");
        }
        ContractsModel contractsModel = new ContractsModel();
        contractsModel.setEmails(new ArrayList<>());
        contractsModel.setMobiles(new ArrayList<>());
        List<TglMemberLevelConfig> levelList = tglMemberLevelConfigRepository.getMemberLevelConfigByMallId(request.getMallID());
        TglMemberLevelConfig levelConfig = levelList.stream()
                .filter(e -> StringUtils.isNotBlank(e.getRelatedMallCode()) && e.getRelatedMallCode().equals(request.getMallCode()))
                .findFirst().orElse(null);
        if(levelConfig == null) {
            return contractsModel;
        }
        if(!CollectionUtils.isEmpty(levelConfig.getContractMobiles()))
            contractsModel.setMobiles(levelConfig.getContractMobiles());
        if(!CollectionUtils.isEmpty(levelConfig.getContractEmails()))
            contractsModel.setEmails(levelConfig.getContractEmails());
        return contractsModel;
    }

    /**
     * 查询联系人手机号
     * @param request
     * @return
     */
    public ContractsModel contracts(ContractsRequest request) {
        if(StringUtils.isBlank(request.getMallCode())){
            throw new BizException("mallCode不能为空");
        }
        ContractsModel contractsModel = new ContractsModel();
        List<TglMemberLevelConfig> levelList = tglMemberLevelConfigRepository.getMemberLevelConfigByMallId(request.getMallID());
        TglMemberLevelConfig levelConfig = levelList.stream()
                .filter(e->StringUtils.isNotBlank(e.getRelatedMallCode())&&e.getRelatedMallCode().equals(request.getMallCode()))
                .findFirst().orElse(null);
        if(levelConfig == null) {
            return contractsModel;
        }
        if(!CollectionUtils.isEmpty(levelConfig.getContractMobiles()))
            contractsModel.setMobiles(levelConfig.getContractMobiles());
        if(!CollectionUtils.isEmpty(levelConfig.getContractEmails()))
            contractsModel.setEmails(levelConfig.getContractEmails());
        return contractsModel;
    }

    public List<GiftInfoDetailModel> giftInfoDetailList(GiftInfoDetailListRequest request) {
        if (CollectionUtils.isEmpty(request.getGiftIds())) {
            throw new BizException("礼品id参数不能为空");
        }
        if (request.getGiftIds().size() > 100) {
            throw new BizException("礼品id参数不能超过100个");
        }
        List<PointExchangeCouponSetting> couponSettings = couponSettingRepository.query(Criteria.where(DBConsts.ID).in(request.getGiftIds())
                .and(DBConsts.MAll_ID).is(request.getMallID()));
        List<GiftInfoDetailModel> retGiftList = new ArrayList<>();
        for (PointExchangeCouponSetting couponSetting : couponSettings) {
            // 转换成网络地址
            couponSetting.setListPic(formatImgUrl(couponSetting.getListPic()));
            List<String> detailPics = new ArrayList<>();
            couponSetting.getDetailPics().stream().forEach(e -> {
                detailPics.add(formatImgUrl(e));
            });
            couponSetting.setDetailPics(detailPics);
            GiftInfoDetailModel vo = ModelConverterUtil.toVo(couponSetting, GiftInfoDetailModel.class);
            retGiftList.add(vo);
        }
        return retGiftList;
    }

    /**
     * 重置礼品库存
     *
     * @param request
     * @return
     */
    public Boolean resetStock(ChangeStockRequest request) {
        if (StringUtils.isEmpty(request.getTagName())) {
            throw new BizException("标签名称不能为空");
        }

        List<PointExchangeCouponSetting> couponSettings = couponSettingRepository
                .queryByTag(request.getMallID(), request.getTagName());
        if (CollectionUtils.isEmpty(couponSettings)) {
            throw new BizException("礼品信息不存在");
        }
        long mc_count = couponSettings.stream().filter(e -> e.getUseCouponType() == 0)
                .count();
        if (mc_count > 0) {
            throw new BizException("仅支持‘购物中心权益’重置库存");
        }
        for (PointExchangeCouponSetting couponSetting : couponSettings) {
            if (couponSetting.getInitCount() != 0) {
                // 重置库存
                RLock lock = redissonClient.getLock("PESC:" + couponSetting.getId());
                lock.lock();
                try {
                    couponSetting.getCoupons()
                            .forEach(e -> {
                                e.setRemainCount(e.getSendCount() * couponSetting.getInitCount());
                            });
                    couponSettingRepository.updateCoupons(couponSetting.getId(),
                            couponSetting.getCoupons(), couponSetting.getInitCount());
                } finally {
                    lock.unlock();
                }
            }
        }
        return true;
    }
    //endregion

    //region 积分通兑业务
    @Autowired
    private TglBonusExchangeOrderRepository tglBonusExchangeOrderRepository;
    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;

    /**
     * 积分通兑业务操作类型
     */
    private static final int BONUS_ACTION = 2000;

    /**
     * 积分兑换
     * 将项目积分兑换为集团积分
     *
     * @param request 积分兑换请求
     * @return 兑换结果
     */
    public boolean bonusExchange(BonusExchangeRequest request) {
        try {
            // 1. 参数验证
            validateExchangeRequest(request);

            // 2. 获取会员配置
            TglMemberLevelConfig memberLevelConfig = getMemberLevelConfig(request.getMallID(), request.getMallCode());
            if (memberLevelConfig.getExchangeRate() <= 0) {
                throw new BizException("兑换比例须大于0");
            }
            // 2.1 businessId校验
            checkBusinessIdExist(memberLevelConfig.getMallid(), request.getBusinessId());

            // 3. 并发获取会员信息
            MemberInfoPair memberInfo = fetchMemberInfoConcurrently(request, memberLevelConfig);

            // 4. 执行积分交换
            double earnedBonus = processPointsExchange(request, memberLevelConfig, memberInfo);

            // 5. 创建并保存兑换订单
            createExchangeOrder(request, memberLevelConfig, memberInfo, earnedBonus);

            return true;
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException("积分兑换处理失败: " + e.getMessage());
        }
    }

    private void checkBusinessIdExist(long mallID, String businessId) {
        if (tglBonusExchangeOrderRepository
                .businessIdExist(mallID, businessId)) {
            throw new BizException("兑换单号已存在");
        }
    }

    /**
     * 积分通兑退还
     * 将已兑换的积分退还到原账户
     *
     * @param request 积分退还请求
     * @return 退还结果
     */
    public boolean bonusExchangeRefund(BonusExchangeRefundRequest request) {
        try {
            // 1. 参数验证
            validateRefundRequest(request);

            // 2. 获取会员配置并检查是否支持退还
            TglMemberLevelConfig memberLevelConfig = getMemberLevelConfig(request.getMallID(), request.getMallCode());
            if (!memberLevelConfig.isRefundable()) {
                throw new BizException("该项目不支持积分兑换退还");
            }

            // 3. 查询并验证兑换单
            TglBonusExchangeOrder exchangeOrder = getAndValidateExchangeOrder(memberLevelConfig, request);

            // 4. 执行积分退还
            processPointsRefund(exchangeOrder, request);

            // 5. 更新订单状态
            updateOrderStatusToRefunded(exchangeOrder, request);

            return true;
        } catch (BizException e) {
            throw e;
        } catch (Exception e) {
            throw new BizException("积分退还处理失败: " + e.getMessage());
        }
    }

    /**
     * 验证积分兑换请求参数
     */
    private void validateExchangeRequest(BonusExchangeRequest request) {
        if (request.getPaidBonus() <= 0) {
            throw new BizException("积分不能小于或等于0");
        }
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("业务id不能为空");
        }
        if (StringUtils.isBlank(request.getMallCode())) {
            throw new BizException("商场编码不能为空");
        }
    }

    /**
     * 验证积分退还请求参数
     */
    private void validateRefundRequest(BonusExchangeRefundRequest request) {
        if (StringUtils.isBlank(request.getBusinessId())) {
            throw new BizException("业务id不能为空");
        }
        if (StringUtils.isBlank(request.getRefundBusinessId())) {
            throw new BizException("退单业务id不能为空");
        }
        if (StringUtils.isBlank(request.getMallCode())) {
            throw new BizException("商场编码不能为空");
        }
    }

    /**
     * 获取会员等级配置
     */
    private TglMemberLevelConfig getMemberLevelConfig(long mallId, String mallCode) {
        TglMemberLevelConfig config = tglMemberLevelConfigRepository.getMemberLevelConfigByMallCode(
                mallId, mallCode);
        if (config == null) {
            throw new BizException("商场编码不存在");
        }
        return config;
    }

    /**
     * 会员信息对
     * 包含集团会员和项目会员信息
     */
    private static class MemberInfoPair {
        final UserBaseResponse<GetMallCardResponse> groupMember;
        final UserBaseResponse<GetMallCardResponse> mallMember;

        MemberInfoPair(UserBaseResponse<GetMallCardResponse> groupMember,
                       UserBaseResponse<GetMallCardResponse> mallMember) {
            this.groupMember = groupMember;
            this.mallMember = mallMember;
        }
    }

    /**
     * 并发获取会员信息
     * 同时获取集团会员和项目会员信息以提高性能
     */
    private MemberInfoPair fetchMemberInfoConcurrently(BonusExchangeRequest request,
                                                       TglMemberLevelConfig memberLevelConfig) throws Exception {
        // 创建并发任务获取集团会员信息
        CompletableFuture<UserBaseResponse<GetMallCardResponse>> groupMemberFuture =
                CompletableFuture.supplyAsync(() ->
                                clientUser.getMallCard(new GetMallCardRequest(
                                        request.getMallID(), 0, "", request.getMobile())),
                        threadPoolExecutor);

        // 创建并发任务获取项目会员信息
        CompletableFuture<UserBaseResponse<GetMallCardResponse>> mallMemberFuture =
                CompletableFuture.supplyAsync(() ->
                                clientUser.getMallCard(new GetMallCardRequest(
                                        memberLevelConfig.getRelatedMallId(), 0, "", request.getMobile(), true)),
                        threadPoolExecutor);

        // 等待所有Future完成
        CompletableFuture.allOf(groupMemberFuture, mallMemberFuture).join();

        // 获取结果
        UserBaseResponse<GetMallCardResponse> groupMemberResponse = groupMemberFuture.get();
        UserBaseResponse<GetMallCardResponse> mallMemberResponse = mallMemberFuture.get();

        // 验证会员是否存在
        validateMemberResponses(groupMemberResponse, mallMemberResponse, request);

        return new MemberInfoPair(groupMemberResponse, mallMemberResponse);
    }

    /**
     * 验证会员响应
     * 检查会员是否存在及积分是否充足
     */
    private void validateMemberResponses(UserBaseResponse<GetMallCardResponse> groupMemberResponse,
                                         UserBaseResponse<GetMallCardResponse> mallMemberResponse,
                                         BonusExchangeRequest request) {
        if (groupMemberResponse.getCode() != 1) {
            throw new BizException("集团会员不存在");
        }

        if (mallMemberResponse.getCode() != 1) {
            throw new BizException("项目会员不存在");
        }

        if (mallMemberResponse.getData().getBonus() < request.getPaidBonus()) {
            throw new BizException("积分不足");
        }
    }

    /**
     * 处理积分兑换
     * 扣减项目积分并增加集团积分
     */
    private double processPointsExchange(BonusExchangeRequest request,
                                         TglMemberLevelConfig memberLevelConfig,
                                         MemberInfoPair memberInfo) {
        // 1. 扣减项目积分
        modifyMallBonus(
                memberLevelConfig.getRelatedMallId(),
                request.getBusinessId(),
                memberInfo.mallMember.getData().getUID(),
                -request.getPaidBonus(),
                request.getRemark()
        );

        // 2. 增加集团积分
        double earnedBonus = 0;
        try {
            earnedBonus = request.getPaidBonus() * memberLevelConfig.getExchangeRate();
            modifyMallBonus(
                    request.getMallID(),
                    request.getBusinessId(),
                    memberInfo.groupMember.getData().getUID(),
                    earnedBonus,
                    request.getRemark()
            );
            return earnedBonus;
        } catch (Exception e) {
            // 发生异常时回滚积分
            rollbackProjectPoints(memberLevelConfig, request, memberInfo);
            throw e;
        }
    }

    /**
     * 回滚项目积分
     * 当集团积分增加失败时，恢复扣减的项目积分
     */
    private void rollbackProjectPoints(TglMemberLevelConfig memberLevelConfig,
                                       BonusExchangeRequest request,
                                       MemberInfoPair memberInfo) {
        try {
            modifyMallBonus(
                    memberLevelConfig.getRelatedMallId(),
                    request.getBusinessId(),
                    memberInfo.mallMember.getData().getUID(),
                    request.getPaidBonus(),
                    "积分回滚：" + request.getRemark()
            );
        } catch (Exception rollbackEx) {
            // 记录回滚失败，但不抛出异常，避免掩盖原始异常
            // 实际项目中应该记录日志或通知管理员
        }
    }

    /**
     * 修改会员积分
     */
    private void modifyMallBonus(long mallId,
                                 String businessId,
                                 long userId,
                                 double bonus,
                                 String remark) {
        BonusPostRequest modifyRequest = new BonusPostRequest();
        modifyRequest.setBonusTime(LocalDateTime.now());
        modifyRequest.setReason(remark);
        modifyRequest.setBonusAction(BONUS_ACTION);
        modifyRequest.setRefID(businessId);
        modifyRequest.setTradeSerialNo(businessId);
        modifyRequest.setBonus(bonus);
        modifyRequest.setUserID(userId);
        modifyRequest.setMallID(mallId);

        UserBaseResponse<BonusPostModel> response = clientUser.ModifyVipBonus(modifyRequest);
        if (response.getCode() != 1) {
            throw new BizException("修改积分失败: " + response.getMessage());
        }
    }

    /**
     * 创建积分兑换订单
     */
    private void createExchangeOrder(BonusExchangeRequest request,
                                     TglMemberLevelConfig memberLevelConfig,
                                     MemberInfoPair memberInfo,
                                     double earnedBonus) {
        // 生成订单号
        String orderNo = generateOrderNumber(request.getMallID());

        // 创建订单对象
        TglBonusExchangeOrder order = new TglBonusExchangeOrder();

        // 设置订单基本信息
        order.setOrderNo(orderNo);
        order.setBusinessId(request.getBusinessId());
        order.setMobile(request.getMobile());
        order.setRemark(request.getRemark());
        order.setMallid(request.getMallID());

        // 设置项目信息
        order.setProjectId(memberLevelConfig.getRelatedMallId());
        order.setProjectName(memberLevelConfig.getRelatedMallName());
        order.setProjectCode(memberLevelConfig.getRelatedMallCode());

        // 设置用户信息
        order.setGroupUserId(memberInfo.groupMember.getData().getUID());
        order.setProjectUserId(memberInfo.mallMember.getData().getUID());
        order.setProjectCardNo(memberInfo.mallMember.getData().getCardNo());
        order.setGroupCardNo(memberInfo.groupMember.getData().getCardNo());

        // 设置积分信息
        order.setPaidBonus(request.getPaidBonus());
        order.setEarnedBonus(earnedBonus);

        // 设置订单状态
        order.setOrderStatus(TglBonusExchangeStatusEnum.SUCCESS);
        order.setExchangeTime(LocalDateTime.now());
        order.setDel(false);

        // 设置创建和更新时间
        LocalDateTime now = LocalDateTime.now();
        order.setCreateTime(now);
        order.setUpdateTime(now);
        order.setIsDel(false);

        // 保存订单
        tglBonusExchangeOrderRepository.saveEntity(order);
    }

    /**
     * 生成订单号
     */
    private String generateOrderNumber(long mallId) {
        return autoIncrementedStringRepository.getNextCode(
                "TBEO" + mallId,
                mallId,
                TglBonusExchangeOrder.class.getName(),
                "OrderNo",
                "00000000"
        );
    }

    /**
     * 获取并验证兑换订单
     */
    private TglBonusExchangeOrder getAndValidateExchangeOrder(TglMemberLevelConfig memberLevelConfig,
                                                              BonusExchangeRefundRequest request) {
        TglBonusExchangeOrder exchangeOrder = tglBonusExchangeOrderRepository.getOrderByBusinessId(
                memberLevelConfig.getRelatedMallId(), request.getBusinessId(), TglBonusExchangeStatusEnum.SUCCESS);

        if (exchangeOrder == null) {
            throw new BizException("未查询到有效的积分兑换记录");
        }

        return exchangeOrder;
    }

    /**
     * 处理积分退还
     * 扣减集团积分并增加项目积分
     */
    private void processPointsRefund(TglBonusExchangeOrder exchangeOrder, BonusExchangeRefundRequest request) {
        // 1. 扣减集团积分
        modifyMallBonus(
                exchangeOrder.getMallid(),
                request.getRefundBusinessId(),
                exchangeOrder.getGroupUserId(),
                -exchangeOrder.getEarnedBonus(),
                request.getRemark()
        );

        // 2. 增加项目积分
        try {
            modifyMallBonus(
                    exchangeOrder.getProjectId(),
                    request.getRefundBusinessId(),
                    exchangeOrder.getProjectUserId(),
                    exchangeOrder.getPaidBonus(),
                    request.getRemark()
            );
        } catch (Exception e) {
            // 回滚集团积分
            rollbackGroupPoints(exchangeOrder, request);
            throw e;
        }
    }

    /**
     * 回滚集团积分
     * 当项目积分增加失败时，恢复扣减的集团积分
     */
    private void rollbackGroupPoints(TglBonusExchangeOrder exchangeOrder, BonusExchangeRefundRequest request) {
        try {
            modifyMallBonus(
                    exchangeOrder.getMallid(),
                    request.getRefundBusinessId(),
                    exchangeOrder.getGroupUserId(),
                    exchangeOrder.getEarnedBonus(),
                    "积分回滚：" + request.getRemark()
            );
        } catch (Exception rollbackEx) {
            // 记录回滚失败，但不抛出异常，避免掩盖原始异常
        }
    }

    /**
     * 更新订单状态为已退还
     */
    private void updateOrderStatusToRefunded(TglBonusExchangeOrder exchangeOrder, BonusExchangeRefundRequest request) {
        TglBonusExchangeOrder updatedOrder = exchangeOrder.CreateEntity();
        updatedOrder.setRefundBusinessId(request.getRefundBusinessId());
        updatedOrder.setRefundTime(LocalDateTime.now());
        updatedOrder.setOrderStatus(TglBonusExchangeStatusEnum.REFUND);
        updatedOrder.setRemark(request.getRemark());
        updatedOrder.setUpdateTime(LocalDateTime.now());
        tglBonusExchangeOrderRepository.saveEntity(updatedOrder);
    }
    //endregion

    //region OneID用户关系
    public BizResult<GetMallCardResponse> getProjectUser(OneIdUserRelationRequest request) {
        // 验证并获取会员配置
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository.getMemberLevelConfigByMallCode(request.getMallId(), request.getMallCode());
        if (memberLevelConfig == null) {
            return BizResultUtil.fail(CodeEnum.NO_MALL_ID);
        }

        // 检查已有关联关系并返回会员卡信息
        BizResult<GetMallCardResponse> existingCardResult = checkExistingUserRelation(memberLevelConfig, request.getMobile());
        if (existingCardResult != null) {
            return existingCardResult;
        }

        // 查询项目会员信息
        var res = queryThirdPartyUser(memberLevelConfig.getRelatedMallId(), request.getMobile());
        if (res.getCode() == 1 && res.getData() != null) {
            return BizResultUtil.fail(CodeEnum.CARD_AUTHORIZATION);
        }

        return BizResultUtil.fail(CodeEnum.MALL_CARD_OPEN);
    }

    public BizResult<GetMallCardResponse> bindOneId(UnbindOneIdUserRequest request) {
        // 参数验证
        if (request.getMallId() == null) {
            return new BizResult<>(0, "mallId必传");
        }
        if (request.getMobile() == null) {
            return new BizResult<>(0, "mobile必传");
        }

        // 验证并获取会员配置
        TglMemberLevelConfig memberLevelConfig = tglMemberLevelConfigRepository.getMemberLevelConfigByMallCode(request.getMallId(), request.getMallCode());
        if (memberLevelConfig == null) {
            return BizResultUtil.fail(CodeEnum.NO_MALL_ID);
        }

        // 检查已有关联关系并返回会员卡信息
        BizResult<GetMallCardResponse> existingCardResult = checkExistingUserRelation(memberLevelConfig, request.getMobile());
        if (existingCardResult != null) {
            return existingCardResult;
        }

        // 处理第三方应用场景
        if (StringUtils.isBlank(request.getOpenUserId())) {
            return handleThirdPartyBinding(memberLevelConfig, request);
        }

        // 处理直接绑定场景
        return handleDirectBinding(memberLevelConfig, request);
    }

    // 检查已存在的用户关系
    private BizResult<GetMallCardResponse> checkExistingUserRelation(TglMemberLevelConfig config, String mobile) {
        // 查询是不是集团用户
        var userData = clientUser.getUser(new GetUserRequest(config.getMallid(), mobile, 0));
        if (userData.getCode() == 1 && userData.getData() != null) {
            // 判断是否存在项目下用户关系
            OneIdUserRelation relation = oneIdUserRelationRepository.findUserRelation(config.getRelatedMallId(), userData.getData().getID(), mobile);
            if (relation != null) {
                // 查询会员卡
                var cardRes = clientUser.getMallCard(new GetMallCardRequest(relation.getProjectMallId(), relation.getProjectUId()));
                if (cardRes.getCode() == 1 && cardRes.getData() != null) {
                    return new BizResult<>(cardRes.getCode(), cardRes.getMessage(), cardRes.getData());
                }
            }
        }
        return null;
    }

    // 查询第三方用户
    private AnyObjectResponse<MemberInfoModel> queryThirdPartyUser(Long mallId, String mobile) {
        return thirdApi.QueryUser(new QueryMemberParam() {{
            setMallID(mallId);
            setQueryType(0);
            setQuery(mobile);
        }});
    }

    // 处理第三方应用绑定
    private BizResult<GetMallCardResponse> handleThirdPartyBinding(TglMemberLevelConfig config, UnbindOneIdUserRequest request) {
        // 查询项目会员信息
        var res = queryThirdPartyUser(config.getRelatedMallId(), request.getMobile());
        if (res.getCode() == 1 && res.getData() != null) {
            // 获取或创建集团用户ID
            Long groupUserId = getOrCreateMemberUserId(request.getMallId(), request.getMobile());
            if (groupUserId == null) {
                return BizResultUtil.fail(CodeEnum.POC_CARD_OPEN_FAILED);
            }

            // 获取或创建项目用户ID
            Long projectUserId = getOrCreateMemberUserId(config.getRelatedMallId(), request.getMobile());
            if (projectUserId == null) {
                return BizResultUtil.fail(CodeEnum.USER_CARD_OPEN_FAILED);
            }

            // 创建用户关联关系
            createUserRelation(
                    request.getOpenUserId(),
                    groupUserId,
                    projectUserId,
                    config,
                    request.getMobile());

            // 异步开卡,可能此时卡信息不存在
            var pocCardData = clientUser.getMallCard(new GetMallCardRequest(config.getRelatedMallId(), projectUserId));
            // 返回项目下会员卡信息
            return new BizResult<>(res.getCode(), res.getMessage(), pocCardData.getData());
        }

        // 不存在，处理返回结果重新进入应用端授权流程
        return BizResultUtil.fail(CodeEnum.NO_MEMBER);
    }

    // 处理直接绑定
    private BizResult<GetMallCardResponse> handleDirectBinding(TglMemberLevelConfig config, UnbindOneIdUserRequest request) {
        // 查询用户会员信息
        var mallCardData = clientUser.getMallCard(new GetMallCardRequest(config.getRelatedMallId(), 0, null, request.getMobile()));
        if (mallCardData.getCode() == 1 && mallCardData.getData() != null) {
            // 获取或创建集团用户ID
            Long groupUserId = getOrCreateMemberUserId(request.getMallId(), request.getMobile());
            if (groupUserId == null) {
                return BizResultUtil.fail(CodeEnum.POC_CARD_OPEN_FAILED);
            }

            // 创建用户关联关系
            createUserRelation(
                    null,
                    groupUserId,
                    mallCardData.getData().getUID(),
                    config,
                    request.getMobile());

            // 返回项目下会员卡信息
            return new BizResult<>(mallCardData.getCode(), mallCardData.getMessage(), mallCardData.getData());
        }

        return BizResultUtil.fail(CodeEnum.PRIVILEGE_GRANT_FAILED);
    }

    // 获取或创建会员
    private Long getOrCreateMemberUserId(Long mallId, String mobile) {
        var pocCardData = clientUser.getMallCard(new GetMallCardRequest(mallId, 0, null, mobile));
        if (pocCardData.getCode() == 1 && pocCardData.getData() != null) {
            return pocCardData.getData().getUID();
        } else {
            UserBaseResponse<UserLoginCModel> pocResponse = postMallCard(mallId, mobile);
            if (pocResponse.getCode() != 1) {
                return null;
            }
            return pocResponse.getData().getUID();
        }
    }

    // 创建用户关联关系
    private void createUserRelation(String openUserId, Long groupUserId, Long projectUserId,
                                    TglMemberLevelConfig config, String mobile) {
        OneIdUserRelation relation = new OneIdUserRelation();
        relation.setOpenUserId(openUserId);
        relation.setGroupUserId(groupUserId);
        relation.setProjectUId(projectUserId);
        relation.setProjectName(config.getRelatedMallName());
        relation.setProjectMallId(config.getRelatedMallId());
        relation.setMallCode(config.getRelatedMallCode());
        relation.setVirtualMallId(config.getMallid());
        relation.setMobile(mobile);
        relation.setCorrelationTime(LocalDateTime.now());
        relation.setStatus(1);
        oneIdUserRelationRepository.saveEntity(relation);
    }

    // 创建会员卡
    public UserBaseResponse<UserLoginCModel> postMallCard(Long mallId, String mobile) {
        Map<String, String> map = new HashMap<>();
        PostMallCardRequest request = new PostMallCardRequest();
        request.setUserInfo(JsonUtil.obj2String(map));

        MallCardPostCModel cardModel = new MallCardPostCModel();
        cardModel.setMallID(mallId);
        cardModel.setMobile(mobile);
        cardModel.setBusinessSourceID(20000);
        cardModel.setBusinessSourceData("定制业务");

        request.setMallCardPostCModel(cardModel);
        return clientUser.postMallCard(request);
    }
    //endregion
}
