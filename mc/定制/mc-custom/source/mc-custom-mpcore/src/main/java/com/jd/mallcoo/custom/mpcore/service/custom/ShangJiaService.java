package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.date.DateTime;
import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.shangjia.*;
import com.jd.mallcoo.custom.mp.contract.response.huiju.GetMallTagModel;
import com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel;
import com.jd.mallcoo.custom.mp.contract.response.shangjia.*;
import com.jd.mallcoo.custom.mpcore.client.bi.ClientBI;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagsResponse;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.CancelByVCodesParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetPutListByIDsParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.QuerySingleCouponParam;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.shangjia.*;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.CommonUploadUtil;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.shangjia.*;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.io.File;
import java.time.LocalDateTime;
import java.util.*;
import java.util.concurrent.*;
import java.util.stream.Collectors;

@Service
public class ShangJiaService extends ServiceBase {

    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;

    @Autowired
    private ParkPointDeductionRuleRepository parkPointDeductionRuleRepository;

    @Autowired
    private ParkPlateNoBindingRecordRepository parkPlateNoBindingRecordRepository;

    @Autowired
    private ParkUserBindingRecordRepository parkUserBindingRecordRepository;

    @Autowired
    private CancelCouponRecordRepository cancelCouponRecordRepository;

    @Autowired
    private ParkPlateNoBindingConfigRepository parkPlateNoBindingConfigRepository;
    @Autowired
    private IRepository<SJPhotoPointConfig> sjPhotoPointConfigRepository;

    @Autowired
    ClientUser clientUser;

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private CommonUploadUtil commonUploadUtil;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private ClientBI clientBI;

    /* 获取 积分规则 列表*/
    public BizResult<Pager<ParkPointDeductionRuleModelRes>> getPointRuleList(ParkPointDeductionRuleListReq request){
        Pager<ParkPointDeductionRuleModelRes> pageInfo = parkPointDeductionRuleRepository.qryPointDeductionRulePage(request);
        return new BizResult<>(pageInfo);
    }

    /**
     * 修改积分规则 状态
     */
    public BizResult<Boolean> changePointRuleStatus(UpdateRuleStatusReq request){
        ParkPointDeductionRule entity = ParkPointDeductionRule.CreateEntity(ParkPointDeductionRule.class);
        if (request.getRuleStatus() != null) {
            if (request.getRuleStatus() == 1) {
                //上架
                entity.setRuleStatus(1);
            } else if (request.getRuleStatus() == 2) {
                //下架
                entity.setRuleStatus(2);
            } else if (request.getRuleStatus() == 3) {
                //删除
                entity.setRuleStatus(3);
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            ParkPointDeductionRule queryById = parkPointDeductionRuleRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此活动信息不存在！");
            }
            defaualVal(entity);

            if(request.getRuleStatus() == 1){
                //上架操作，需下架其他同卡级规则
                List<ParkPointDeductionRule> rules = parkPointDeductionRuleRepository.qryPointDeductionRuleList(queryById.getMallid(), 1, queryById.getCardLevel());
                if(!rules.isEmpty()){
                    for (var model : rules) {
                        ParkPointDeductionRule dbModel = model.CreateEntity();
                        dbModel.setRuleStatus(2);
                        defaualVal(dbModel);
                        parkPointDeductionRuleRepository.updateById(dbModel);
                    }
                }
            }

            if (parkPointDeductionRuleRepository.updateById(entity)) {
                return new BizResult<>(true);
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");
    }

    /**
     * 获取 商场卡级配置
     * @param request
     * @return
     */
    public BizResult<List<MemberCardReceiveModel>> getMemberCardConfig(BaseMallIDRequest request) {
        //region 获取用户信息
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() != 1) {
            throw new BizException(cardData.getCode(), cardData.getMessage());
        }
        //endregion
        List<com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel> result = ModelConverterUtil.toVos(cardData.getData(), com.jd.mallcoo.custom.mp.contract.response.huiju.MemberCardReceiveModel.class);
        return new BizResult<>(result);
    }

    public BizResult<ParkPointDeductionRuleModelRes> getPointRule(BaseIdRequest request){
        var info = parkPointDeductionRuleRepository.queryById(request.getId());
        var ruleInfo = ModelConverterUtil.toVo(info, ParkPointDeductionRuleModelRes.class);
        return new BizResult<>(ruleInfo);
    }

    public BizResult<Boolean> savePointRule(ParkPointDeductionRuleReq request){
        ParkPointDeductionRule rule = ParkPointDeductionRule.CreateEntity(ParkPointDeductionRule.class);
        BeanUtils.copyProperties(request, rule);
        rule.setMallid(request.getMallID());
        if(rule.getMaxAmount() == null || rule.getMaxAmount() <= 0){
            throw new BizException(0, "请配置单日最大抵扣金额！");
        }
        if(request.getId()<= 0){
            var ruleNo = autoIncrementedStringRepository.getNextCode("No", request.getMallID(), ParkPointDeductionRule.class.getName(),
                    "RuleNo", "000000");
            rule.setRuleNo(ruleNo);
        }
        rule.setRuleStatus(2);//默认 下架
        defaualVal(rule);
        //修改或新增
        ParkPointDeductionRule newRule = parkPointDeductionRuleRepository.saveEntity(rule);
        return new BizResult<>(true);
    }


    /* 获取 车牌绑定 列表*/
    public BizResult<Pager<ParkPlateNoRecordModelRes>> getPlateNoList(ParkPlateNoListReq request){
        Pager<ParkPlateNoRecordModelRes> pageInfo = parkPlateNoBindingRecordRepository.qryParkPlateNoPage(request);
        return new BizResult<>(pageInfo);
    }


    /* 获取 车牌绑定 列表*/
    public BizResult<String> exportPlateNoList(ParkPlateNoListReq request){
        // 全量查询
        request.setPageSize(0);
        Pager<ParkPlateNoRecordModelRes> pageInfo = parkPlateNoBindingRecordRepository.qryParkPlateNoPage(request);
        List<ParkPlateNoRecordModelRes> exDatas = pageInfo.getData();
        if (exDatas == null && exDatas.size() == 0) {
            throw new BizException(0, "导出数据为空");
        }
        AddExportRequest addExportRequest = new AddExportRequest();
        addExportRequest.setUserID(getCurrUser().getId());
        addExportRequest.setUserName(getCurrUser().getName());
        addExportRequest.setMallID(request.getMallID());
        addExportRequest.setExportType(20047);//尚嘉 车牌绑定记录导出
        addExportRequest.setFilterExp("");
        addExportRequest.setGroupID(0L);

        commonUploadUtil.exportExcel(exDatas, addExportRequest,
                "车牌号绑定记录" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx",
                ExcelUtil.XLSX, ParkPlateNoRecordModelRes.class);

        return new BizResult<>("");

    }


    /**
     * 解绑车牌
     * @param request
     * @return
     */
    public BizResult<Boolean> unbindingPlateNo(UnbindingPlateNoRequest request){
        var record = parkPlateNoBindingRecordRepository.queryById(request.getId());
        if(record == null){
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        //region 同步信息 至 用户中心
        Map<String, String> map = new HashMap<>();
        if(record.getType() == 2){
            map.put("Remark10", "");
        }else {
            map.put("CarNO", "");
        }
        PostUserRequest postUserRequest = new PostUserRequest();
        postUserRequest.setUserInfo(JsonUtil.obj2String(map));
        UserPostCModel userPostCModel = new UserPostCModel();
        userPostCModel.setMallID(request.getMallID());
        userPostCModel.setID(record.getUserId());
        postUserRequest.setUserPostCModel(userPostCModel);
        var updateCardRes = clientUser.postUser(postUserRequest);
        if (updateCardRes.getCode() == 1) {
            //同步成功，修改记录状态
            PlateNoBindingRecord dbRecord = record.CreateEntity();
            dbRecord.setUnbindingType(2);
            dbRecord.setBindingStatus(2);
            dbRecord.setUnbindingTime(LocalDateTime.now());
            dbRecord.setUpdateTime(LocalDateTime.now());
            dbRecord.setUpdatorId(getCurrUser().getId());
            dbRecord.setUpdator(getCurrUser().getName());
            dbRecord.setCertificateImage(request.getPhoto());
            dbRecord.setRemark(request.getRemark());
            parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
            return new BizResult<>(true);
        }
        //endregion

        throw new BizException(0, "解绑失败，请稍后重试！");
    }

    /**
     * 管理员绑定车牌
     * @param request
     * @return
     */
    public Boolean adminBindPlateNo(AddAdminBindPlateNoReq request){
        //region 参数校验
        if(StringUtils.isEmpty(request.getPlateNo())){
            throw new BizException(0, "车牌号参数异常");
        }
        if(StringUtils.isEmpty(request.getCardNo()) && StringUtils.isEmpty(request.getMobile())){
            throw new BizException(0, "会员信息参数异常");
        }
        //endregion

        // 获取车牌绑定配置
//        PlateNoBindingConfig bindingConfig = parkPlateNoBindingConfigRepository.queryOneByMallId(request.getMallID());
//        if (bindingConfig == null) {
//            throw new BizException(0, "未找到车牌绑定配置");
//        }

        //region 查询会员信息
        var mallCard = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, request.getCardNo(), request.getMobile()));
        if (mallCard.getCode() != 1 || mallCard.getData() == null) {
            throw new BizException(mallCard.getCode(), mallCard.getMessage());
        }
        if(mallCard.getData().getUID() == 0){
            throw new BizException(-3, "用户信息异常");
        }
        if(request.getType() == 2) {
            //查询当前用户等级
            var cardLevelConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("SJZXCarPlateBCardIds", request.getMallID()));
            if (cardLevelConfig.getCode() == 1 && cardLevelConfig.getData() != null && StringUtils.isNotEmpty(cardLevelConfig.getData().getConfigValue())) {
                List<Integer> levels = JsonUtil.json2ObjectList(cardLevelConfig.getData().getConfigValue(), Integer.class);
                if(!CollectionUtils.isEmpty(levels)){
                   Integer userLevel = levels.stream().filter(x -> x.intValue() == mallCard.getData().getCardLevel()).findFirst().orElse(null);
                    if(userLevel == null){
                        throw new BizException(0, "当前会员等级，不支持绑定至尊车牌");
                    }
                }
            }
        }
        var userData = clientUser.getUser(new GetUserRequest(request.getMallID(), mallCard.getData().getMobile()));
        if(userData.getCode() != 1){
            throw new BizException(userData.getCode(), userData.getMessage());
        }

        //endregion

        // 查询绑定信息
        var criteria = Criteria.where("PlateNo").is(request.getPlateNo()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);//.and("Type").is(request.getType());
        var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(criteria);
        if(!plateNoBindingRecordList.isEmpty()){
            //当前车牌号已有绑定记录
            var userPlate = plateNoBindingRecordList.stream().filter(x -> x.getUserId() != mallCard.getData().getUID()).collect(Collectors.toList());
            if(!userPlate.isEmpty()){
                throw new BizException(0, "当前车牌号已被其他会员绑定");
            }
            throw new BizException(0, "当前车牌号已被绑定");
        }

        // 查询用户绑定启用状态的车牌数量
//        if(request.getType() == 1){
//            var userBindingCriteria = Criteria.where("MallID").is(request.getMallID())
//                    .and("UserId").is(mallCard.getData().getUID())
//                    .and("BindingStatus").is(1);
//            long userBindingCount = parkUserBindingRecordRepository.count(userBindingCriteria);
//
//            if (bindingConfig.getLifetimeLimitCount() > 0 && userBindingCount >= bindingConfig.getLifetimeLimitCount()) {
//                throw new BizException(0, "用户绑定车牌数量已达生命周期上限");
//            }
//            //region 高级配置限制
//            if(bindingConfig.isAdvancedCondition()){
//                boolean conditionMet = false;
//
//                if (bindingConfig.getConditionType() == 1) {
//                    // 需要满足所有条件
//                    if (bindingConfig.isMemberCardLevel() && !CollectionUtils.isEmpty(bindingConfig.getSelectedCardLevels())) {
//                        conditionMet = bindingConfig.getSelectedCardLevels().contains(mallCard.getData().getCardLevel());
//                    }
//
//                    if (conditionMet && bindingConfig.isUserTagCondition() && !CollectionUtils.isEmpty(bindingConfig.getSelectedTagNames())) {
//                        // 获取用户标签
//                        List<String> userTags = getUserTags(request.getMallID(), mallCard.getData().getUID());
//
//                        switch (bindingConfig.getTagLogic()) {
//                            case 1: // 有以上任意标签时
//                                conditionMet = userTags.stream().anyMatch(bindingConfig.getSelectedTagNames()::contains);
//                                break;
//                            case 2: // 需拥有以上全部时
//                                conditionMet = userTags.containsAll(bindingConfig.getSelectedTagNames());
//                                break;
//                            case 3: // 需拥有指定数量时
//                                long matchedTagCount = userTags.stream().filter(bindingConfig.getSelectedTagNames()::contains).count();
//                                conditionMet = matchedTagCount >= bindingConfig.getTagCount();
//                                break;
//                        }
//                    }
//                } else {
//                    // 需要满足任一条件
//                    if (bindingConfig.isMemberCardLevel() && !CollectionUtils.isEmpty(bindingConfig.getSelectedCardLevels()) && bindingConfig.getSelectedCardLevels().contains(mallCard.getData().getCardLevel())) {
//                        conditionMet = true;
//                    }
//
//                    if (!conditionMet && bindingConfig.isUserTagCondition() && !CollectionUtils.isEmpty(bindingConfig.getSelectedTagNames())) {
//                        List<String> userTags = getUserTags(request.getMallID(), mallCard.getData().getUID());
//
//                        switch (bindingConfig.getTagLogic()) {
//                            case 1: // 有以上任意标签时
//                                conditionMet = userTags.stream().anyMatch(bindingConfig.getSelectedTagNames()::contains);
//                                break;
//                            case 2: // 需拥有以上全部时
//                                conditionMet = userTags.containsAll(bindingConfig.getSelectedTagNames());
//                                break;
//                            case 3: // 需拥有指定数量时
//                                long matchedTagCount = userTags.stream().filter(bindingConfig.getSelectedTagNames()::contains).count();
//                                conditionMet = matchedTagCount >= bindingConfig.getTagCount();
//                                break;
//                        }
//                    }
//                }
//
//                if (conditionMet) {
//                    if (bindingConfig.getChildLifetimeLimitCount() > 0 && userBindingCount >= bindingConfig.getChildLifetimeLimitCount()) {
//                        throw new BizException(0, "用户绑定车牌数量已达高级配置上限");
//                    }
//                }
//                // 如果conditionMet为false，高级配置不限制本次绑定操作
//            }
//            //endregion 高级配置限制
//        }


        //region 生成绑定记录
        //绑定车牌
        PlateNoBindingRecord nowRecord = PlateNoBindingRecord.CreateEntity(PlateNoBindingRecord.class);
        nowRecord.setMobile(mallCard.getData().getMobile());
        nowRecord.setUserName(StringUtils.isNotEmpty(userData.getData().getUserName())?userData.getData().getUserName():userData.getData().getNickName());
        nowRecord.setPlateNo(request.getPlateNo());
        nowRecord.setMallid(request.getMallID());
        nowRecord.setUserId(mallCard.getData().getUID());
        nowRecord.setBindingTime(LocalDateTime.now());
        nowRecord.setCreateTime(LocalDateTime.now());
        nowRecord.setBindingStatus(1);
        nowRecord.setCardNo(mallCard.getData().getCardNo());
        nowRecord.setCardTitle(mallCard.getData().getCardTitle());
        nowRecord.setCardLevel(mallCard.getData().getCardLevel());
        nowRecord.setCardTypeID(mallCard.getData().getCardTypeID());
        //endregion

        // 校验会员当前绑定情况，校验车牌号是否已绑定  //根据用户查，已绑定车牌；
        var userCriteria = Criteria.where("UserId").is(mallCard.getData().getUID()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
        var userRecordList = parkPlateNoBindingRecordRepository.query(userCriteria);
        if(request.getType() == 2) {
            PlateNoBindingRecord userTRecord = null;
            if(!userRecordList.isEmpty()){
                userTRecord = userRecordList.stream().filter(x -> x.getType().equals(2)).findFirst().orElse(null);
            }
            if(userTRecord != null){
                //至尊会员车牌已绑定：不允许执行绑定操作；
                throw new BizException(0, "当前会员至尊车牌已绑定，请先解绑再换绑");
            }
            nowRecord.setType(2);
        } else {
            PlateNoBindingRecord userORecord = null;
            if (!userRecordList.isEmpty()) {
                userORecord = userRecordList.stream().filter(x -> x.getType().equals(1)).findFirst().orElse(null);
            }
            if(userORecord != null){
                //普通会员车牌已绑定；
                throw new BizException(0, "当前会员普通车牌已绑定，请先解绑再换绑");
            }
            nowRecord.setType(1);
        }

        var recordNo = autoIncrementedStringRepository.getNextCode("PN"+request.getMallID(), request.getMallID(), "ParkPlateNoBindingRecord", "RecordNo", "0000000");
        nowRecord.setRecordNo(recordNo);
        // 添加最新绑定
        var dbRecord = parkPlateNoBindingRecordRepository.saveEntity(nowRecord);

        if(request.getType() != null && request.getType() == 1){
            //添加最新用户绑定记录
            asyncService.asyncDo(() -> {

                //todo 验证车牌是否已启用
                Criteria existingCriteria = Criteria.where("MallID").is(nowRecord.getMallid())
                        .and("UserId").is(nowRecord.getUserId())
                        .and("PlateNo").is(nowRecord.getPlateNo())
                        .and("BindingStatus").is(1);

                UserBindingRecord existingRecord = parkUserBindingRecordRepository.queryOne(existingCriteria, true);

                if (existingRecord == null) {
                    UserBindingRecord userBindingRecord = UserBindingRecord.CreateEntity(UserBindingRecord.class);
                    BeanUtils.copyProperties(nowRecord, userBindingRecord);

                    var userRecordNo = autoIncrementedStringRepository.getNextCode("UPN"+nowRecord.getMallid(), nowRecord.getMallid(), UserBindingRecord.class.getName(), "RecordNo", "0000000");
                    userBindingRecord.setRecordNo(userRecordNo);
                    // 设置特定字段
                    userBindingRecord.setId(0); // 新记录，ID 设为 0
                    userBindingRecord.setBindingStatus(1); // 设置为启用状态
                    userBindingRecord.setBindingType(2);//管理启用

                    userBindingRecord.setBindingTime(LocalDateTime.now());
                    userBindingRecord.setCreateTime(LocalDateTime.now());
                    userBindingRecord.setCreatorId(getCurrUser().getId());
                    userBindingRecord.setCreator(getCurrUser().getName());
                    // 保存新记录
                    parkUserBindingRecordRepository.saveEntity(userBindingRecord);
                }
            });
        }

        //region 同步信息 至 用户中心
        Map<String, String> map = new HashMap<>();
        if(request.getType() == 2){
            map.put("Remark10", request.getPlateNo());
        }else {
            map.put("CarNO", request.getPlateNo());
        }
        PostUserRequest postUserRequest = new PostUserRequest();
        postUserRequest.setUserInfo(JsonUtil.obj2String(map));
        UserPostCModel userPostCModel = new UserPostCModel();
        userPostCModel.setMallID(request.getMallID());
        userPostCModel.setID(mallCard.getData().getUID());
        postUserRequest.setUserPostCModel(userPostCModel);
        var updateCardRes = clientUser.postUser(postUserRequest);
        if (updateCardRes.getCode() == 1) {
            //同步成功，修改记录状态
            PlateNoBindingRecord record = dbRecord.CreateEntity();
            record.setHasSync(true);
            parkPlateNoBindingRecordRepository.saveEntity(record);
        }
        //endregion
        return true;

    }


    private List<String> getUserTags(Long mallId, Long userId) {
        UserTagsRequest userTagsRequest = new UserTagsRequest();
        userTagsRequest.setUid(userId);
        userTagsRequest.setMallID(mallId);
        UserTagsResponse res = clientBI.GetUserTags(userTagsRequest);
        List<String> userTagList = new ArrayList<>();

        if (res.getStatus() == 1 && !CollectionUtils.isEmpty(res.getTags())) {
            for (UserTagsResponse.TagItem tag : res.getTags()) {
                String tagGroup = tag.getTag_group();
                String tagName = tag.getTag_name();
                String combinedTag = tagGroup + ":" + tagName;
                userTagList.add(combinedTag);
            }
        }
        return userTagList;
    }

    /**
     * 查询绑车牌配置
     * @param request
     * @return
     */
    public BizResult<GetPlateNoConfigRes> getParkPlateNoConfig(BaseMallIDRequest request){
        var record = parkPlateNoBindingConfigRepository.queryOneByMallId(request.getMallID());
        if(record == null){
            throw new BizException(0, "暂无配置");
        }
        var data = ModelConverterUtil.toVo(record, GetPlateNoConfigRes.class);
        if(CollectionUtils.isEmpty(record.getSelectedCardLevels())){
            data.setSelectedCardLevels(new ArrayList<>());
        }
        if(CollectionUtils.isEmpty(record.getSelectedTagNames())){
            data.setSelectedTagNames(new ArrayList<>());
        }
        return new BizResult<>(data);
    }

    /**
     * 更新车场绑车牌配置
     * @param request
     * @return
     */
    public BizResult<Boolean> updateParkPlateNoConfig(UpdatePlateNoConfigReq request){

        //实体构建
        PlateNoBindingConfig entity = ModelConverterUtil.toVo(request, PlateNoBindingConfig.class);
        entity = entity.CreateEntity(true);
        entity.setMallid(request.getMallID());

        defaualVal(entity);
        //判断是否是修改
        var globalConfig = parkPlateNoBindingConfigRepository.queryOneByMallId(request.getMallID());
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        PlateNoBindingConfig globalConfigSaveOrUpdate = parkPlateNoBindingConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    /**
     * 获取商场标签
     */
    public BizResult<List<GetMallTagModel>> getMallTags(com.jd.mallcoo.custom.mp.contract.request.zhuoyue.UserTagsRequest request){
        UserTagsRequest userTagsRequest = new UserTagsRequest();
        userTagsRequest.setMallID(request.getMallID());
        userTagsRequest.setGroup(request.isGroup());
        var res = clientBI.GetMallTags(userTagsRequest);
        if(res.getCode() != 1 || CollectionUtils.isEmpty(res.getTags())){
            return new BizResult<>(res.getCode(), "");
        }
        List<GetMallTagModel> userTagList = new ArrayList<>();
        
        long idIndex = 1;
        if(!CollectionUtils.isEmpty(res.getTags())){
            // 自定义标签
            if(!CollectionUtils.isEmpty(res.getTags().get(0).getCustomTags())){
                for (var item : res.getTags().get(0).getCustomTags()) {
                    // 是否包含英文冒号，含有就是有分组
                    // 有分组，用冒号切割Name,左边tag_group,右边tag_name,无分组,左边tag_group=右边tag_name=Name
                    String nameGroup = item.getName().indexOf(':') > -1 ? item.getName() : item.getName() + ":" + item.getName();
                    userTagList.add(new GetMallTagModel(idIndex++, nameGroup));
                }
            }
            // 预设标签
            if(!CollectionUtils.isEmpty(res.getTags().get(0).getDefaultTags())){
                for (var item : res.getTags().get(0).getDefaultTags()) {
                    String nameGroup = item.getName().indexOf(':') > -1 ? item.getName() : item.getName() + ":" + item.getName();
                    userTagList.add(new GetMallTagModel(idIndex++, nameGroup));
                }
            }
            // 第三方标签
            if(!CollectionUtils.isEmpty(res.getTags().get(0).getCustomTags())){
                for (var item : res.getTags().get(0).getThirdPartyTags()) {
                    userTagList.add(new GetMallTagModel(idIndex++, item.getName()));
                }
            }
        }

        return new BizResult<>(userTagList);
    }

    /* 获取 车牌绑定 列表*/
    public BizResult<Pager<ParkUserPlateNoRecordModelRes>> getUserPlateNoList(ParkPlateNoListReq request){
        Pager<ParkUserPlateNoRecordModelRes> pageInfo = parkUserBindingRecordRepository.qryParkPlateNoPage(request);
        return new BizResult<>(pageInfo);
    }


    /**
     * 禁用车牌
     */
    public BizResult<Boolean> adminDisablePlateNo(UnbindingPlateNoRequest request){
        var record = parkUserBindingRecordRepository.queryById(request.getId());
        if(record == null){
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        if(record.getBindingStatus() != 1){
            throw new BizException(0, "非启用状态，不可操作禁用！");
        }

        // 查询绑定信息
        var criteria = Criteria.where("PlateNo").is(record.getPlateNo()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1).and("UserId").is(record.getUserId());
        var plateNoRecord = parkPlateNoBindingRecordRepository.queryOne(criteria);
        if(plateNoRecord != null){
            //当前车牌号已有绑定记录
            throw new BizException(0, "该车牌当前处于正常绑定状态，请先解绑后再禁用！");
        }

        UserBindingRecord dbRecord = record.CreateEntity();
        dbRecord.setBindingStatus(2);//禁用
        dbRecord.setCertificateImage(request.getPhoto());
        dbRecord.setRemark(request.getRemark());
        dbRecord.setUnbindingTime(LocalDateTime.now());
        dbRecord.setUpdateTime(LocalDateTime.now());
        dbRecord.setUpdatorId(getCurrUser().getId());
        dbRecord.setUpdator(getCurrUser().getName());
        parkUserBindingRecordRepository.saveEntity(dbRecord);

        return new BizResult<>(true);

    }


    //region 尚佳拍照积分配置
    public Boolean savePhotoPointConfig(AddPhotoPointConfigRequest request) {
        SJPhotoPointConfig entity=null;
        if(request.getId()>0){
            entity=sjPhotoPointConfigRepository.queryById(request.getId());
        }
        if(entity!=null) {
            entity = entity.CreateEntity(true);
        }else {
            entity=SJPhotoPointConfig.CreateEntity(SJPhotoPointConfig.class);
        }
        List<OperateLog>logs=entity.getLogs();
        if(logs==null){
            logs=new ArrayList<>();
        }
        entity.clearChangeLog();

        BeanUtils.copyProperties(request,entity);
        defaualVal(entity,request);
        if(!StrUtil.isBlank(entity.getChangeLog())){
            logs.add(0,new OperateLog(getCurrUser().getId(),getCurrUser().getName(),LocalDateTime.now(), entity.getChangeLog()));
        }

        if(request.getId()<=0){
            var count= sjPhotoPointConfigRepository.count(createMallIdCriteria(request).and("ShopId").is(request.getShopId()));
            if(count>0){
                throw new BizException(0,"该商户已存在拍照积分配置");
            }
        }
        entity.setLogs(logs);
        sjPhotoPointConfigRepository.saveEntity(entity);
        return true;
    }

    public Boolean delPhotoPointConfig(IdRequest request) {
        return del(sjPhotoPointConfigRepository, SJPhotoPointConfig.class, request);
    }

    public Pager<PhotoPointConfigListResponse> photoPointConfigList(PhotoPointConfigListRequest request) {
        var where = createMallIdCriteria(request);
        if(request.getId()!=null){
            where.and("ShopId").is(request.getId());
        }else {
            where.and("ShopId").ne(0);
        }
        return sjPhotoPointConfigRepository.getPage(request.getPageModel(), where, PhotoPointConfigListResponse.class);
    }

    //endregion



    //region 券作废

    /**
     * 券信息
     * @param request
     * @return
     */
    public GetCouponInfoDto getCouponInfo(GetCouponInfoReq request) {

        if(StringUtils.isEmpty(request.getvCode())){
            throw new BizException(0, "操作失败，请输入券码稍后重试！");
        }
        try {
            var queryParam = new QuerySingleCouponParam();
            queryParam.MallID = request.getMallID();
            queryParam.ShopID = 0;
            queryParam.VCode = request.getvCode();

            var queryRes = clientCoupon.querySingleCouponBasicMessage(queryParam);
            if (queryRes.getCode() == 1 && queryRes.getData() != null)
            {
                GetCouponInfoDto couponInfo = ModelConverterUtil.toVo(queryRes.getData(), GetCouponInfoDto.class);
                if(couponInfo.getState() == 3){
                    //券状态正常
                }
                if(couponInfo.getUseState() == 3){
                    //未使用
                }
                return  couponInfo;
            }
            throw new BizException(queryRes.getCode(), queryRes.getMessage());

        }catch (Exception exception){
            throw new BizException(0, "操作失败，请稍后重试！" + exception.getMessage());
        }
    }


    /**
     * 作废券
     * @param request
     * @return
     */
    public String cancelByVCodes(CancelCouponByVCodeReq request){

        if(StringUtils.isNotEmpty(request.getvCode())){

            var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest("SJZX_CancelByVCodes", request.getMallID()));
            if (extConfig.getCode() == 1 && extConfig.getData() != null && "1".equals(extConfig.getData().getConfigValue()))
            {

                try {
                    var cancelParam = new CancelByVCodesParam();
                    cancelParam.MallID = request.getMallID();
                    cancelParam.ChangeChannel = 2;//券作废 渠道ID
                    cancelParam.ChangePeopleID = getCurrUser().getId();
                    cancelParam.ChangePeople = getCurrUser().getName();
                    cancelParam.ChangePlatform = 2;//Web端
                    cancelParam.VCodes = new ArrayList<>(){{
                        add(request.getvCode());
                    }};

                    var cancelRes = clientCoupon.CancelByVCodes(cancelParam);
                    if (cancelRes.getCode() == 1&&!CollectionUtils.isEmpty(cancelRes.getData()))
                    {
                        var cancelCoupon = cancelRes.getData().stream().findFirst().orElse(null);
                        if(cancelCoupon != null){
                            if(cancelCoupon.Code == 1){

                                //入表
                                SJCancelCouponRecord nowRecord = SJCancelCouponRecord.CreateEntity(SJCancelCouponRecord.class);
                                var recordNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), "SJCancelCouponRecord", "RecordNo", "0000000");
                                nowRecord.setRecordNo(recordNo);
                                nowRecord.setMallid(request.getMallID());
                                nowRecord.setVCode(request.getvCode());
                                nowRecord.setCouponName(request.getCouponName());
                                nowRecord.setSubtitle(request.getSubtitle());
                                nowRecord.setMobile(request.getMobile());
                                nowRecord.setUserName(request.getUserName());
                                nowRecord.setUserId(request.getUserId());
                                nowRecord.setNickName(request.getNickName());
                                nowRecord.setRemark(request.getRemark());
                                defaualVal(nowRecord);
                                cancelCouponRecordRepository.saveEntity(nowRecord);

                                return "券作废成功";
                            }
                            throw new BizException(cancelCoupon.Code, cancelCoupon.CodeMsg);
                        }
                    }
                    throw new BizException(cancelRes.getCode(), cancelRes.getMessage());

                }catch (Exception exception){
                    throw new BizException(0, "操作失败，请稍后重试！" + exception.getMessage());
                }
            }else{
                throw new BizException(0, "当前商场没有操作作废券的权限！");
            }

        }

        throw new BizException(0, "操作失败，请稍后重试！");
    }

    /* 获取 作废券 列表*/
    public Pager<CancelCouponRecordModelRes> getCancelList(GetCancelListReq request){
        Pager<CancelCouponRecordModelRes> pageInfo = cancelCouponRecordRepository.qryCancelRecordPage(request);
        return pageInfo;
    }

    //endregion



    //region 刷数据

    //region 导入车牌号
    /**
     * 导入车牌号
     * @param request
     * @return
     */
    public BizResult<Boolean> importParkPlateNo(ImportPlateNoReq request){

        //读取Excel内容
        asyncService.asyncDo(() -> {
//            relegation(request.getId());
            //region 下载
            try {
                FileUtil.downloadHttpUrl(request.getFileUrl(), "ShangJiaImportParkPlateNoTemp".concat(String.valueOf(request.getMallID())), request.getFileName());
            } catch (Exception ex) {
                throw new BizException(0, "执行失败：".concat(ex.getMessage()));
            }
            //endregion

            List<Object> data = null;
            //region 读取文件
            try {
                data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/ShangJiaImportParkPlateNoTemp".concat(String.valueOf(request.getMallID())) + "/" + request.getFileName(), null, 1, PlateNoExcelDto.class);
            } catch (Exception ex) {
                throw new BizException(0, "读取表格数据失败：".concat(ex.getMessage()));
            } finally {
                //region 删除文件
                try {
                    FileUtil.deleteDir(new File(FileUtil.dirFilePath + "/ShangJiaImportParkPlateNoTemp".concat(String.valueOf(request.getMallID()))));
                } catch (Exception ex) {

                }
                //endregion
            }
            //endregion
            if (CollectionUtils.isEmpty(data)) {
                throw new BizException(0, "读取表格数据：".concat("未读取到可用数据"));
            }

            long count = data.size();
            long successCount = 0L;
            for (var item : data) {
                PlateNoExcelDto plateNoItem = (PlateNoExcelDto) item;
                if (StringUtils.isEmpty(plateNoItem.getMobile())) {
                    count--;
                    continue;
                }
                //region 查询用户信息
                try {
                    //region 查询用户信息
                    var user = clientUser.getUser(new GetUserRequest(request.getMallID(), plateNoItem.getMobile()));
                    //endregion
                    //表示成功
                    if (user.getCode() == 1) {
                        var userId = user.getData().getId();
                        //查询车牌号  重复
                        var criteria = Criteria.where("PlateNo").is(plateNoItem.getPlateNo()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
                        var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(criteria);
                        if(!plateNoBindingRecordList.isEmpty()){
                            count--;
                            continue;
//                            var userPlate = plateNoBindingRecordList.stream().filter(x -> x.getUserId() != LoginUtil.getUserId()).collect(Collectors.toList());
//                            if(!userPlate.isEmpty()){
//                                throw new BizException(0, "车牌号已被绑定");
//                            }
                        }
                        //根据type 判断当前用户是否当前类型是否已有绑定
                        var typeCriteria = Criteria.where("UserId").is(userId).and("Type").is(Integer.valueOf(plateNoItem.getType())).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
                        var typeRecordList = parkPlateNoBindingRecordRepository.query(typeCriteria);
                        if(typeRecordList != null && !typeRecordList.isEmpty()){
                            //当前用户当前类型已存在绑定记录，不处理
                            count--;
                            continue;
                        }
                        //写入数据表  //记录 车牌信息

                        PlateNoBindingRecord nowRecord = PlateNoBindingRecord.CreateEntity(PlateNoBindingRecord.class);
                        var recordNo = autoIncrementedStringRepository.getNextCode("PN"+request.getMallID(), request.getMallID(), "ParkPlateNoBindingRecord", "RecordNo", "0000000");
                        nowRecord.setRecordNo(recordNo);
                        nowRecord.setMobile(user.getData().getMobile());
                        nowRecord.setUserName(StringUtils.isNotEmpty(user.getData().getUserName())?user.getData().getUserName():user.getData().getNickName());
                        nowRecord.setPlateNo(plateNoItem.getPlateNo().toUpperCase());
                        nowRecord.setMallid(request.getMallID());
                        nowRecord.setUserId(userId);
                        nowRecord.setBindingTime(LocalDateTime.now());
                        nowRecord.setCreateTime(LocalDateTime.now());
                        nowRecord.setBindingStatus(1);
                        nowRecord.setType(Integer.valueOf(plateNoItem.getType()));
                        parkPlateNoBindingRecordRepository.saveEntity(nowRecord);

                        //endregion
                    } else {
//                        xtdRelegationDetailedRepository.updateResult(
//                                detail.getId(),
//                                false,
//                                "获取用户信息失败".concat(user.getMessage()),
//                                new OperateLog(0, "System", LocalDateTime.now(), "获取用户信息失败:".concat(user.getMessage())));
                    }
                } catch (Exception ex) {
//                    xtdRelegationDetailedRepository.updateResult(
//                            detail.getId(),
//                            false,
//                            "添加保级记录失败".concat(ex.getMessage()),
//                            new OperateLog(0, "System", LocalDateTime.now(), "添加保级记录失败:".concat(ex.getMessage())));
                }
                //endregion

            }

        });

        return new BizResult<>(true);
    }


    //endregion

    //region 导入更新车牌号
    /**
     * 导入更新车牌号
     * @param request
     * @return
     */
    public BizResult<Boolean> importUpdateParkPlateNo(ImportPlateNoReq request){

        //读取Excel内容
        asyncService.asyncDo(() -> {

            //region 下载
            try {
                FileUtil.downloadHttpUrl(request.getFileUrl(), "ShangJiaImportUpdateParkPlateNoTemp".concat(String.valueOf(request.getMallID())), request.getFileName());
            } catch (Exception ex) {
                throw new BizException(0, "执行失败：".concat(ex.getMessage()));
            }
            //endregion

            List<Object> data = null;
            //region 读取文件
            try {
                data = ExcelUtil.excelToObject(FileUtil.dirFilePath + "/ShangJiaImportUpdateParkPlateNoTemp".concat(String.valueOf(request.getMallID())) + "/" + request.getFileName(), null, 1, PlateNoExcelDto.class);
            } catch (Exception ex) {
                throw new BizException(0, "读取表格数据失败：".concat(ex.getMessage()));
            } finally {
                //region 删除文件
                try {
                    FileUtil.deleteDir(new File(FileUtil.dirFilePath + "/ShangJiaImportUpdateParkPlateNoTemp".concat(String.valueOf(request.getMallID()))));
                } catch (Exception ex) {

                }
                //endregion
            }
            //endregion
            if (CollectionUtils.isEmpty(data)) {
                throw new BizException(0, "读取表格数据：".concat("未读取到可用数据"));
            }

            long count = data.size();
            long successCount = 0L;
            for (var item : data) {
                PlateNoExcelDto plateNoItem = (PlateNoExcelDto) item;
                if (StringUtils.isEmpty(plateNoItem.getMobile()) || StringUtils.isEmpty(plateNoItem.getPlateNo())) {
                    count--;
                    continue;
                }
                //region
                try {
                    //region 验证车牌信息，查当前车牌是否入表
                    //查询车牌号 是否入表
                    var criteria = Criteria.where("PlateNo").is(plateNoItem.getPlateNo()).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
                    var plateNoBindingRecord = parkPlateNoBindingRecordRepository.queryOne(criteria);
                    if(plateNoBindingRecord != null){
                        //已入表，老车牌  查询用户是否一致
                        PlateNoBindingRecord dbRecord = plateNoBindingRecord.CreateEntity();
                        if(plateNoBindingRecord.getMobile().equals(plateNoItem.getMobile())){
                            //用户一致，更新类型
                            dbRecord.setType(Integer.valueOf(plateNoItem.getType()));
                            parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
                            continue;
                        }
                        //用户不一致，原记录解绑，重新生成记录
                        dbRecord.setBindingStatus(2);
                        dbRecord.setUnbindingTime(LocalDateTime.now());
                        dbRecord.setUnbindingType(2);
                        parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
                        //解绑后，车牌变为新车牌
                    }else{
                        //未入表，新车牌
                    }
                    //新车牌，处理
                    //根据type 判断当前用户是否当前类型是否已有绑定
                    var typeCriteria = Criteria.where("Mobile").is(plateNoItem.getMobile()).and("Type").is(Integer.valueOf(plateNoItem.getType())).and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
                    var typeRecord = parkPlateNoBindingRecordRepository.queryOne(typeCriteria);
                    if(typeRecord != null){
                        //当前用户当前类型已存在绑定记录，更新车牌信息
                        PlateNoBindingRecord dbRecord = typeRecord.CreateEntity();
                        dbRecord.setType(Integer.valueOf(plateNoItem.getType()));
                        dbRecord.setPlateNo(plateNoItem.getPlateNo().toUpperCase());
                        parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
                        continue;
                    }
                    //写入数据表  //记录 车牌信息
                    var user = clientUser.getUser(new GetUserRequest(request.getMallID(), plateNoItem.getMobile()));
                    //表示成功
                    if (user.getCode() == 1){
                        var userId = user.getData().getId();
                        PlateNoBindingRecord nowRecord = PlateNoBindingRecord.CreateEntity(PlateNoBindingRecord.class);
                        var recordNo = autoIncrementedStringRepository.getNextCode("PN"+request.getMallID(), request.getMallID(), "ParkPlateNoBindingRecord", "RecordNo", "0000000");
                        nowRecord.setRecordNo(recordNo);
                        nowRecord.setMobile(user.getData().getMobile());
                        nowRecord.setUserName(StringUtils.isNotEmpty(user.getData().getUserName())?user.getData().getUserName():user.getData().getNickName());
                        nowRecord.setPlateNo(plateNoItem.getPlateNo().toUpperCase());
                        nowRecord.setMallid(request.getMallID());
                        nowRecord.setUserId(userId);
                        nowRecord.setBindingTime(LocalDateTime.now());
                        nowRecord.setCreateTime(LocalDateTime.now());
                        nowRecord.setBindingStatus(1);
                        nowRecord.setType(Integer.valueOf(plateNoItem.getType()));
                        parkPlateNoBindingRecordRepository.saveEntity(nowRecord);
                    }
                } catch (Exception ex) {
//                    xtdRelegationDetailedRepository.updateResult(
//                            detail.getId(),
//                            false,
//                            "添加保级记录失败".concat(ex.getMessage()),
//                            new OperateLog(0, "System", LocalDateTime.now(), "添加保级记录失败:".concat(ex.getMessage())));
                }
                //endregion
            }
        });

        return new BizResult<>(true);
    }


    //endregion

    //region 更新车牌号大小写
    /**
     * 导入更新车牌号
     * @param request
     * @return
     */
    public BizResult<Boolean> updateParkPlateNoToUpperCase(IdRequest request){

        //读取Excel内容
        asyncService.asyncDo(() -> {

            List<String> data = Arrays.asList("a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","u","v","w","x","y","z");
            for (var item : data) {
                var criteria = Criteria.where("PlateNo").regex(".*" +item+ ".*").and("MallID").is(request.getMallID()).and("BindingStatus").is(1);
                var plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(criteria);
                if(plateNoBindingRecordList != null && !plateNoBindingRecordList.isEmpty()){
                    for (var plateNoItem : plateNoBindingRecordList) {
                        //已入表，老车牌
                        PlateNoBindingRecord dbRecord = plateNoItem.CreateEntity();
                        dbRecord.setPlateNo(plateNoItem.getPlateNo().toUpperCase());
                        parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
                    }
                }
            }
        });

        return new BizResult<>(true);
    }

    //endregion

    //region 同步车牌数据

    public Boolean synchronizePlateNoToUserServiceTest(IdRequest request){
//        ExecutorService executorService = new ThreadPoolExecutor(10, 10,
//                60L, TimeUnit.SECONDS,
//                new ArrayBlockingQueue<Runnable>(10));
//        var criteria = Criteria.where("MallID").is(request.getMallID()).and("BindingStatus").is(1);
//        Query query = new Query(criteria);
//        query.skip((1 - 1) * 9);
//        query.limit(9);
//        List<PlateNoBindingRecord> plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(query);
//
//        for (int i = 0; i < 0; i++) {
//            Runnable r = new Runnable() {
//                @Override
//                public void run() {
//                    if(plateNoBindingRecordList != null && !plateNoBindingRecordList.isEmpty()) {
//                        for (PlateNoBindingRecord plateNoItem : plateNoBindingRecordList) {
//                            PlateNoBindingRecord dbRecord = plateNoItem.CreateEntity(true);
//                            dbRecord.setId(0);
//                            parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
//                        }
//                    }
//                }
//            };
//            executorService.execute(r);
//        }
//        executorService.shutdown();
        return true;
    }

    public Boolean synchronizePlateNoToUserService(IdRequest request) {

        asyncService.asyncDo(() -> {

//            ExecutorService executor = Executors.newFixedThreadPool(10); //#不建议使用# 创建一个线程池，最多同时执行10个任务
//            ExecutorService executor = new ThreadPoolExecutor(10, 10,
//                    60L, TimeUnit.SECONDS,
//                    new ArrayBlockingQueue(10));// 创建一个线程池，最多同时执行10个任务
//
//            var criteria = Criteria.where("MallID").is(request.getMallID()).and("BindingStatus").is(1);
//            long totalCount = parkPlateNoBindingRecordRepository.count(criteria);
//            int pageIndex = 1, pageSize = 200;//查询 历史未同步数据 200条
//
//            long page = totalCount / pageSize;
//            if(totalCount % pageSize > 0){
//                page += 1;
//            }
//            for (int i = 1; i <= page; i++) { // 循环100次，提交100个任务
//                executor.submit(new Task(i, pageSize, request.getMallID().longValue())); // 提交任务
//            }
//
//            executor.shutdown(); // 关闭线程池


//            var criteria = Criteria.where("MallID").is(request.getMallID()).and("BindingStatus").is(1).and("IsDel").ne(true);
//            var totalCount = parkPlateNoBindingRecordRepository.count(criteria);
//
//            Query query = new Query(criteria);
//            query.skip((pageIndex - 1) * pageSize);
//            query.limit(pageSize);
//
//            List<PlateNoBindingRecord> plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(query);
//            if(plateNoBindingRecordList != null && !plateNoBindingRecordList.isEmpty()){
//                for (PlateNoBindingRecord plateNoItem : plateNoBindingRecordList) {
//                    //根据 车牌类型，同步用户中心
//                    if(plateNoItem.getType() != null){
//                        Map<String, String> map = new HashMap<>();
//                        if(plateNoItem.getType().intValue() == 1){
//                            map.put("CarNO", plateNoItem.getPlateNo());
//                        }else if(plateNoItem.getType().intValue() == 2){
//                            map.put("Remark10", plateNoItem.getPlateNo());
//                        }
//                        PostUserRequest postUserRequest = new PostUserRequest();
//                        postUserRequest.setUserInfo(JsonUtil.obj2String(map));
//                        UserPostCModel userPostCModel = new UserPostCModel();
//                        userPostCModel.setMallID(request.getMallID());
//                        userPostCModel.setID(plateNoItem.getUserId());
//                        postUserRequest.setUserPostCModel(userPostCModel);
//                        var updateCardRes = clientUser.postUser(postUserRequest);
//                        if (updateCardRes.getCode() == 1) {
//                            //同步成功，修改记录状态
//                            PlateNoBindingRecord dbRecord = plateNoItem.CreateEntity();
//                            dbRecord.setHasSync(true);
//                            parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
//                        }
//                    }
//                }
//                if(plateNoBindingRecordList.stream().count() == pageSize){
////                    synchronizePlateNoToUserService(request);
//                }
//            }
        });
        return true;
    }

    
    /**
     * 将 PlateNoBindingRecord 表中的数据复制到 UserBindingRecord 表中
     * @param request
     * @return
     */
    public BizResult<Boolean> copyPlateNoBindingRecordsToUserBindingRecords(IdRequest request) {
        asyncService.asyncDo(() -> {
            var criteria = Criteria.where("Type").is(1).and("BindingStatus").is(1);
            long totalCount = parkPlateNoBindingRecordRepository.count(criteria);
            int pageSize = 200;
            long totalPages = (totalCount + pageSize - 1) / pageSize;

            for (int pageIndex = 1; pageIndex <= totalPages; pageIndex++) {
                Query query = new Query(criteria);
                query.skip((pageIndex - 1) * pageSize);
                query.limit(pageSize);

                List<PlateNoBindingRecord> plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(query);
                if (plateNoBindingRecordList != null && !plateNoBindingRecordList.isEmpty()) {
                    for (PlateNoBindingRecord plateNoItem : plateNoBindingRecordList) {
                        //todo 验证车牌是否已启用
                        Criteria existingCriteria = Criteria.where("MallID").is(plateNoItem.getMallid())
                                .and("UserId").is(plateNoItem.getUserId())
                                .and("PlateNo").is(plateNoItem.getPlateNo())
                                .and("BindingStatus").is(1);

                        UserBindingRecord existingRecord = parkUserBindingRecordRepository.queryOne(existingCriteria, true);
                        
                        if (existingRecord == null) {
                            UserBindingRecord userBindingRecord = UserBindingRecord.CreateEntity(UserBindingRecord.class);
                            BeanUtils.copyProperties(plateNoItem, userBindingRecord);

                            var recordNo = autoIncrementedStringRepository.getNextCode("UPN"+plateNoItem.getMallid(), plateNoItem.getMallid(), UserBindingRecord.class.getName(), "RecordNo", "0000000");
                            userBindingRecord.setRecordNo(recordNo);
                            // 设置特定字段
                            userBindingRecord.setId(0); // 新记录，ID 设为 0
                            userBindingRecord.setBindingStatus(1); // 设置为启用状态
                            userBindingRecord.setBindingType(0);//初始数据，不分启用类型
                            
                            // 保存新记录
                            parkUserBindingRecordRepository.saveEntity(userBindingRecord);
                        } else {
                            System.out.println("Skipped duplicate record: MallID=" + plateNoItem.getMallid() + ", UserId=" + plateNoItem.getUserId() + ", PlateNo=" + plateNoItem.getPlateNo());
                        }
                    }
                }
                System.out.println("Processed page " + pageIndex + " of " + totalPages);
            }
        });
        return new BizResult<>(true);
    }
    //endregion

    public class Task implements Runnable {
        private int pageIndex;
        private int pageSize;
        private long mallID;

        public Task(int pageIndex, int pageSize, long mid) {
            this.pageIndex = pageIndex;
            this.mallID = mid;
            this.pageSize = pageSize;
        }

        @Override
        public void run() {
            try {
                var criteria = Criteria.where("MallID").is(mallID).and("BindingStatus").is(1);
                Query query = new Query(criteria);
                query.skip((pageIndex - 1) * pageSize);
                query.limit(pageSize);

                List<PlateNoBindingRecord> plateNoBindingRecordList = parkPlateNoBindingRecordRepository.query(query);
                if(plateNoBindingRecordList != null && !plateNoBindingRecordList.isEmpty()) {
                    for (PlateNoBindingRecord plateNoItem : plateNoBindingRecordList) {
                        //根据 车牌类型，同步用户中心
                        if (plateNoItem.getType() != null) {
                            Map<String, String> map = new HashMap<>();
                            if (plateNoItem.getType().intValue() == 1) {
                                map.put("CarNO", plateNoItem.getPlateNo());
                            } else if (plateNoItem.getType().intValue() == 2) {
                                map.put("Remark10", plateNoItem.getPlateNo());
                            }
                            PostUserRequest postUserRequest = new PostUserRequest();
                            postUserRequest.setUserInfo(JsonUtil.obj2String(map));
                            UserPostCModel userPostCModel = new UserPostCModel();
                            userPostCModel.setMallID(plateNoItem.getMallid());
                            userPostCModel.setID(plateNoItem.getUserId());
                            postUserRequest.setUserPostCModel(userPostCModel);
                            var updateCardRes = clientUser.postUser(postUserRequest);
                            if (updateCardRes.getCode() == 1) {
                                //同步成功，修改记录状态
                                PlateNoBindingRecord dbRecord = plateNoItem.CreateEntity();
                                dbRecord.setHasSync(true);
                                parkPlateNoBindingRecordRepository.saveEntity(dbRecord);
                            }
                        }
                    }
                }
                System.out.println("Task " + pageIndex + " completed.");
            } catch (Exception e) {
                System.out.println("Task " + pageIndex + " interrupted.");
            }
        }
    }

    //endregion

}











