package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.date.LocalDateTimeUtil;
import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONArray;
import com.alibaba.fastjson.JSONObject;
import com.fasterxml.jackson.core.JsonProcessingException;
import com.fasterxml.jackson.core.type.TypeReference;
import com.fasterxml.jackson.databind.ObjectMapper;
import com.fasterxml.jackson.databind.JsonNode;
import com.fasterxml.jackson.databind.node.ArrayNode;
import com.fasterxml.jackson.databind.node.ObjectNode;
import com.jd.mallcoo.custom.common.enums.dlsdgc.ReduceFeeStatusEnum;
import com.jd.mallcoo.custom.common.enums.xtd.IntegralChangeTypeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.*;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.contract.dto.xtd.MemberHjProjectDto;
import com.jd.mallcoo.custom.contract.dto.xtd.VipBindCardDto;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDDoExChangeRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDExChangeRuleResponse;
import com.jd.mallcoo.custom.contract.dto.xtd.exchangePoints.XTDExchangeRecordPageRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.*;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopExtraFieldDto;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopCategoryCountDto;
import com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopExtraFieldListItemDto;
import com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.contract.dto.xtd.contentconfig.XTDContentConfigDto;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.contentconfig.XTDContentConfigRepository;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.contentconfig.XTDContentConfig;
import com.jd.mallcoo.custom.contract.request.common.ComponentRequest;
import com.jd.mallcoo.custom.contract.request.xtd.*;
import com.jd.mallcoo.custom.contract.request.xtd.langting.GetMemberHasJoinActivityRequest;
import com.jd.mallcoo.custom.contract.request.xtd.langting.QueryLTMemberInfoRequest;
import com.jd.mallcoo.custom.contract.request.xtd.langting.QueryMemberHasJoinActivityRequest;
import com.jd.mallcoo.custom.contract.request.xtd.langting.SyncMemberInfoRequest;
import com.jd.mallcoo.custom.contract.request.xtd.shop.GetShopRecommendRequest;
import com.jd.mallcoo.custom.contract.request.xtd.shop.ShopExtraFieldListRequest;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopExtraField;
import com.jd.mallcoo.custom.contract.request.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.contract.response.xtd.LTSwitchMallListConfigDTO;
import com.jd.mallcoo.custom.contract.response.xtd.QueryLTMemberInfoResponse;
import com.jd.mallcoo.custom.contract.response.xtd.iTiandiBrilliantMemberConfigDTO;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.SendCouponUserInfo;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.fun.FunClient;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChance;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChanceItem;
import com.jd.mallcoo.custom.core.client.fun.dto.UserAddChanceParam;
import com.jd.mallcoo.custom.core.client.liteapp.LiteAppClient;
import com.jd.mallcoo.custom.core.client.liteapp.dto.DecryptWeChatDataRequest;
import com.jd.mallcoo.custom.core.client.liteapp.dto.StepInfoListResponse;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.GetGroupMallRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallCateListRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.GetShopInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.MallCategoryModel;
import com.jd.mallcoo.custom.core.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.core.repository.mongo.IRepository;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.ShopExtraFieldRepository;
import com.jd.mallcoo.custom.core.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.XTDBrilliantMemberRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.XTDHJAuditRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.XTDServiceConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.bindcar.XTDBindCarRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.employee.EmployeeReceiveCouponRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.employee.EmployeeRepository;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.greenintegral.*;
import com.jd.mallcoo.custom.core.repository.mongo.xtd.styleinvitenew.*;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.MqSendService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.HJAuditRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDBrilliantMemberRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.XTDServiceConfig;
import com.jd.mallcoo.custom.contract.response.xtd.XTDModuleRefResponse;
import com.jd.mallcoo.custom.contract.response.xtd.XTDServiceResponse;
import com.jd.mallcoo.custom.contract.response.xtd.XTDSubServiceResponse;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.employee.EmployeeReceiveCouponRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.exchangePoints.XTDExchangePointsRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.greenintegral.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.InviteNewRewardRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew.RewardGame;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.BaseRequest;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuple3;
import reactor.util.function.Tuples;

import java.math.BigDecimal;
import java.time.Duration;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
@Service
public class XTDService extends ServiceBase {
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private XTDBrilliantMemberRecordRepository memberRecordRepository;
    @Autowired
    private XTDServiceConfigRepository xtdServiceConfigRepository;
    //region 绿色值
    @Autowired
    private DonationProjectRepository donationProjectRepository;
    @Autowired
    private DonationRecordRepository donationRecordRepository;
    @Autowired
    private DonationCertificateRepository donationCertificateRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private GreenConventionShopRepository greenConventionShopRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private GreenUserRepository greenUserRepository;
    @Autowired
    private GreenIntegralChangeRecordRepository greenIntegralChangeRecordRepository;
    @Autowired
    private  GreenIntegralRuleRepository greenIntegralRuleRepository;
    @Autowired
    private UserConsumeRecordRepository userConsumeRecordRepository;
    @Autowired
    private  GreenComponentConfigRepository greenComponentConfigRepository;
    @Autowired
    private GreenIntegralExchangeRuleRepository greenIntegralExchangeRuleRepository;
    @Autowired
    private GreenIntegralExchangeRecordRepository greenIntegralExchangeRecordRepository;
    @Autowired
    private  WeeklyIntegralRecordRepository weeklyIntegralRecordRepository;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private XTDContentConfigRepository xtdContentConfigRepository;
    @Autowired
    private RedisUtils redisTemplate;
    //region 用户信息
    /**
     * 获取用户信息
     * @param request
     * @return
     */
    public BizResult<GreenUserDto> getGreenUserInfo(BaseMallIDRequest request)
    {
        //读取缓存中的数据
        var cacheKey=String.format("XTDGreenIntegral:GreenUserInfo_%s_%s",request.getMallID(),LoginUtil.getUserId());
        var cacheResult=getGreenUserInfo(cacheKey);
        var greenUser=getGreenUser(null,request.getMallID(),LoginUtil.getUserId(),false);
        var result=ModelConverterUtil.toVo(greenUser,GreenUserDto.class);
        result.setCertificateNum(greenUser.getCertificate());
        result.setIntegral(greenUser.getIntegral());
        result.setUsableIntegral(greenUser.getUsableIntegral());
        result.setDonateIntegral(greenUser.getDonateIntegral());
        if(cacheResult==null)
        {
            result.setIntegralRanking(greenUserRepository.getIntegralRanking(greenUser.getGroupId(),greenUser.getIntegral(),greenUser.getCreateTime(),greenUser.getUserId()));
            result.setWeeklyIntegralRanking(weeklyIntegralRecordRepository.getWeeklyIntegralRanking(greenUser.getGroupId(),greenUser.getUserId()));
            result.setDonateIntegralRanking(greenUserRepository.getDonateIntegralRanking(greenUser.getGroupId(),greenUser.getDonateIntegral(),greenUser.getCreateTime(),greenUser.getUserId()));
            result.setJoinTotal(greenUserRepository.getJoinTotal(greenUser.getGroupId()));
            redisTemplate.set(cacheKey, JsonUtil.obj2String(result),60 * 60L);
        }else
        {
            result.setIntegralRanking(cacheResult.getIntegralRanking());
            result.setWeeklyIntegralRanking(cacheResult.getWeeklyIntegralRanking());
            result.setDonateIntegralRanking(cacheResult.getDonateIntegralRanking());
            result.setJoinTotal(cacheResult.getJoinTotal());
        }
        return new BizResult(result);
    }
    /**
     * 获取用户信息
     *
     * @param cacheKey
     * @return
     */
    private GreenUserDto getGreenUserInfo(String cacheKey) {
        try {
            var cache = redisTemplate.get(cacheKey);
            if (cache != null) {
                return JsonUtil.string2Obj(cache.toString(),GreenUserDto.class);
            } else {
                return null;
            }
        }catch (Exception ex){
            return null;
        }
    }
    /**
     * 获取用户信息
     * @return
     */
    public GreenUser getGreenUser(Long groupId,long mallId,long userId,boolean isOnlyQuery) {
        var mallINfo=getMallInfoByMallId(mallId);
        groupId = mallINfo.GroupID;
        var greenUser = greenUserRepository.getGreenUserByUserIdAndGroupId(userId, groupId);
        if (isOnlyQuery) {
            return greenUser;
        }
        if (greenUser == null) {
            greenUser = new GreenUser(mallId, userId);
            greenUser.setMallName(mallINfo.MallName);
            greenUser.setGroupId(groupId);
            var createRes = createGreenUser(greenUser);
            greenUser = createRes.getT3();
        } else {
            if (greenUser.getUpdateUserInfoTime() == null || Duration.between(LocalDateTime.now(), greenUser.getUpdateUserInfoTime()).toMillis() >= 30) {
                var greenUserId = greenUser.getId();
                asyncService.asyncDo(() -> {
                    //region 会员信息
                    var userRes = getCurrUser(new BaseUserIdRequest(userId, mallId));
                    //endregion
                    greenUserRepository.updateUserInfo(greenUserId, userRes.getNickName(), userRes.getAvatar());
                });
            }
        }
        var weeklyIntegralRecord=weeklyIntegralRecordRepository.getWeeklyIntegralRecord(greenUser.getGroupId(),greenUser.getUserId());
        if(weeklyIntegralRecord==null){
            weeklyIntegralRecord=new WeeklyIntegralRecord(
                    greenUser.getUserId(),greenUser.getGroupId(),greenUser.getNickName(),greenUser.getAvatar(),0,LocalDateTime.now(),greenUser.getCreateTime());
            weeklyIntegralRecordRepository.saveEntity(weeklyIntegralRecord);
        }
        return greenUser;
    }
    /**
     * 创建用户
     * @return
     */
    public Tuple3<Boolean,String,GreenUser> createGreenUser(GreenUser user){
        var redisKey = String.format("XTDGreenUser:%d_%d", user.getGroupId(), user.getUserId());
        if(!redisTemplate.getLock(redisKey,user.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        if(StringUtils.isEmpty(user.getNickName())||StringUtils.isEmpty(user.getAvatar())){
            //region 会员信息
            var userRes=getCurrUser(new BaseUserIdRequest(user.getUserId(),user.getMallId()));
            //endregion
            user.setNickName(userRes.getNickName());
            user.setAvatar(userRes.getAvatar());
        }
        if(StringUtils.isEmpty(user.getCardNo())||StringUtils.isEmpty(user.getMobile())){
            //region 会员信息
            var mallRes=getMallcard(new BaseUserIdRequest(user.getUserId(),user.getMallId()));
            //endregion
            user.setCardNo(mallRes.getCardNo());
            user.setMobile(mallRes.getMobile());
        }
        user.setCreateTime(LocalDateTime.now());
        user.setUpdateTime(LocalDateTime.now());
        user.setUpdateUserInfoTime(LocalDateTime.now());
        user.setIntegral(0);
        user.setUsableIntegral(0);
        user.setCertificate(0);
        user.setDonateIntegral(0);
        user.setIsDel(false);
        user=greenUserRepository.saveEntity(user);
        redisTemplate.remove(redisKey);
        return Tuples.of(true,"",user);
    }
    //endregion
    //region 首页接口
    /**
     * 获取首页配置
     * @return
     */
    public BizResult getGreenPage(BaseMallIDRequest request) {
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-HomePage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置首页信息");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }

    /**
     * 获取个人中心配置
     * @param request
     * @return
     */
    public BizResult getGreenCenterPage(BaseMallIDRequest request){
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-CenterPage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置个人中心广告位");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }

    /**
     * 会员权益页配置
     * @param request
     * @return
     */
    public BizResult getGreenStrategyPage(BaseMallIDRequest request){
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-StrategyPage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置攻略");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }
    //endregion
    //region 捐赠活动
    /**
     * 分页捐赠活动
     * @param request
     * @return
     */
    public BizResult<Pager<DonationProjectDto>> getDonationProjectList(BasePageRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1)
                .and("ShowStartTime").lte(LocalDateTime.now()).and("ShowEndTime").gt(LocalDateTime.now());
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, "ShowStartTime"));
        return new BizResult(donationProjectRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                DonationProjectDto.class, sort,null));
    }

    /**
     * 获取捐赠项目详情
     * @return
     */
    public BizResult<DonationProjectDto> GetDonationProject(IdRequest request){
        var project=donationProjectRepository.getProject(request.getId(), request.getMallID());
        if(project==null){
           return new BizResult<>(0,"");
        }
        var result= ModelConverterUtil.toVo(project, DonationProjectDto.class);
        //获取证书
        var certificate=donationCertificateRepository.getCertificate(project.getId(),LoginUtil.getUserId());
        if(certificate!=null){
            result.setUserIntegral(certificate.getIntegral());
        }
        return new BizResult<>(result);
    }

    /**
     *捐赠
     * @return
     */
    public BizResult donate(DonateRequest request){
        var project=donationProjectRepository.getProject(request.getProjectId(), request.getMallID());
        if(project==null){
            return new BizResult<>(0,"未知道捐赠活动");
        }
        if(project.getMaxIntegral()>0&& project.getIntegral()>=project.getMaxIntegral()){
            return new BizResult<>(0,"活动结束，不再接受捐赠");
        }
        var now=LocalDateTime.now();
        if(project.getStartTime().isAfter(now)){
            return new BizResult<>(0,"活动未开始");
        }
        if(project.getEndTime().isBefore(now)){
            return new BizResult<>(0,"活动已结束");
        }
        //region 查询用户信息
        var userRes = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var cardRes=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //region
        //获取证书
        if(project.getUserMaxIntegral()>0){
            var certificate=donationCertificateRepository.getCertificate(project.getId(),LoginUtil.getUserId());
            if(certificate!=null){
                if(certificate.getIntegral()>=project.getUserMaxIntegral()){
                    return new BizResult<>(0,"您本次活动的助力值已达上限，感谢参与！");
                }
            }
        }

        DonationRecord record=DonationRecord.CreateEntity(DonationRecord.class);
        //endregion 插入数据
        record.setMallid(request.getMallID());
        record.setUserId(LoginUtil.getUserId());
        record.setProjectId(request.getProjectId());
        record.setProjectName(project.getName());
        record.setMobile(userRes.Mobile);
        record.setCardNo(cardRes.getCardNo());
        record.setIntegral(request.getIntegral());
        record.setIsDel(false);
        record.setStatus(0);
        record=donationRecordRepository.saveEntity(record);
        //endregion
        //region 扣减积分
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setMallid(record.getMallid());
        greenIntegralChangeRecord.setUserId(record.getUserId());
        greenIntegralChangeRecord.setType(3);
        greenIntegralChangeRecord.setIntegral(-record.getIntegral());
        greenIntegralChangeRecord.setRefId("DONATE_"+String.valueOf(record.getId()));
        greenIntegralChangeRecord.setReason(project.getName());
        greenIntegralChangeRecord.setCardNo(cardRes.getCardNo());
        greenIntegralChangeRecord.setMobile(userRes.getMobile());
        var reduceGreenIntegralRes=modifyGreenIntegral(greenIntegralChangeRecord);
        if(!reduceGreenIntegralRes.getT1()){
            donationRecordRepository.updateStatus(record.getId(),-1,"扣减能量值失败："+reduceGreenIntegralRes.getT2());
            return new BizResult<>(0,reduceGreenIntegralRes.getT2());
        }

        //endregion
        //region 项目累计值
        donationProjectRepository.updateIntegral(request.getIntegral(),request.getProjectId());
        //endregion
        //region 证书
        donationCertificateRepository.updateCertificate(project, request.getIntegral(), LoginUtil.getUserId(),userRes.getNickName());
        //endregion
        donationRecordRepository.updateStatus(record.getId(),1,"");
        return new BizResult();
    }
    //endregion
    //region 证书

    /**
     * 获取证书
     * @param request
     * @return
     */
    public BizResult<Pager<DonationCertificateDto>> getDonationCertificateList(DonationCertificateRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("UserId").is(LoginUtil.getUserId());
        if(request.getType()!=null){
            if(request.getType()==0){
                where=where.orOperator(Criteria.where("Type").is(0),Criteria.where("Type").exists(false));
            }else{
                where=where.and("Type").is(request.getType());
            }

        }else{
            where=where.orOperator(Criteria.where("Type").is(0),Criteria.where("Type").exists(false));
        }
        return new BizResult(donationCertificateRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                where,
                DonationCertificateDto.class));
    }
    //endregion
    //region  绿色公约

    /**
     * 获取绿色公约商场
     * @param request
     * @return
     */
    public BizResult<Pager<BaseGreenConventionShopDto>> getGreenConventionShopList(GreenConventionShopListRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1);
        if(!StringUtils.isEmpty(request.getShopName())){
            Pattern pattern = Pattern.compile("^.*" + request.getShopName() + ".*$", Pattern.CASE_INSENSITIVE);
            where=where.and("ShopName").regex(pattern);
        }
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        return new BizResult(greenConventionShopRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                BaseGreenConventionShopDto.class, sort,null));
    }

    /**
     * 获取公约商户详情
     * @param request
     * @return
     */
    public BizResult<GreenConventionShopDto> getGreenConventionShop(IdRequest request){
        var conventionShop=greenConventionShopRepository.getShop(request.getId(),request.getMallID());
        var result=ModelConverterUtil.toVo(conventionShop, GreenConventionShop.class);
//        var mallRequest=new GetMallInfoRequest();
//        mallRequest.setMallid(request.getMallID());
//        mallRequest.set
//        var mallRes=mallClient.GetMallInfo(mallRequest);
        return new BizResult(result);
    }

    /**
     * 获取公约商户名称
     * @param request
     * @return
     */
    public BizResult<List<String>> getGreenConventionShopNameList(BaseMallIDRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1);
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank")).with(Sort.by(Sort.Direction.DESC, "CreateTime"));
        var list=greenConventionShopRepository.query(where);
        return new BizResult( list.stream().map(x -> x.getShopName()).collect(Collectors.toList()));
    }

    /**
     * 获取公约全局配置
     * @return
     */
    public BizResult getGreenConventionShopPageConfig(BaseMallIDRequest request){
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-ShopPage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置公约商户广告位");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }
    //endregion
    //region 排行榜
    /**
     * 贡献排行榜
     * @param request
     * @return
     */
     public BizResult<Pager<UserRankingDto>> getContributeRankingList(BaseMallIDRequest request){

         var groupId=getGroupIdByMallId(request.getMallID());
         return new BizResult<>(greenUserRepository.getContributeRankingList(groupId,"DonateIntegral"));
         //var where = Criteria.where("GroupId").is(groupId).and("IsDel").ne(true);
         //return new BizResult();
     }

    /**
     * 积分排行榜
     * @param request
     * @return
     */
     public BizResult<Pager<UserRankingDto>> getGreenIntegralRankingList(GreenIntegralRankingListRequest request){
         var groupId=getGroupIdByMallId(request.getMallID());
         var where = Criteria.where("GroupId").is(groupId).and("IsDel").ne(true);
         if(request.getType()==1){
             Calendar calendar = Calendar.getInstance();
             calendar.setFirstDayOfWeek(Calendar.MONDAY);
             calendar.setTime(new Date());
             var year= calendar.get(Calendar.YEAR);
             var weekOfYear= calendar.get(Calendar.WEEK_OF_YEAR);
             where=where.and("Year").is(year).and("WeekOfYear").is(weekOfYear);
             return new BizResult<>(weeklyIntegralRecordRepository.getUserRankingList(new Query(where).with(Sort.by(Sort.Direction.DESC, "Integral"))
                     ,request.getPageIndex(),request.getPageSize()));
         }else if(request.getType()==2){
             if(request.getPageSize()<10){
                 var result=greenUserRepository.getRankingListByField(groupId,"Integral");
                 result.setData(result.getData().stream().limit(request.getPageSize()).collect(Collectors.toList()));
                 return new BizResult<>(result);
             }
             return new BizResult<>(greenUserRepository.getRankingListByField(groupId,"Integral"));
         }else{
             return  new BizResult<>(0,"参数异常，请重试！");
         }

     }
    //endregion
    //region 积分明细

    /**
     * 获取积分明细
     * @param request
     * @return
     */
    public BizResult<Pager<BaseGreenIntegralChangeRecordDto>> getGreenIntegralChangeRecordList(BasePageRequest request){
        var where=Criteria.where("GroupId").is(getGroupIdByMallId(request.getMallID()))
                .and("UserId").is(LoginUtil.getUserId()).and("Status").gte(1);
        return new BizResult(greenIntegralChangeRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                where,
                BaseGreenIntegralChangeRecordDto.class));
    }

    /**
     * 获取积分明细详情
     * @param request
     * @return
     */
    public BizResult<GreenIntegralChangeRecordDto> getGreenIntegralChangeRecord(IdRequest request){
        var where=Criteria.where(DBConsts.ID).is(request.getId()).and("UserId").is(LoginUtil.getUserId());
        var record=greenIntegralChangeRecordRepository.queryOne(where);
        if(record==null){
            return new BizResult<>(0,"获取积分变更记录异常");
        }
        var result=ModelConverterUtil.toVo(record,GreenIntegralChangeRecordDto.class);
        if(record.getType()==1){
            try{
                int index = record.getRefId().lastIndexOf("_");
                String recordId = record.getRefId().substring((index + 1));
                var consumeRecord=userConsumeRecordRepository.getRecord(Long.valueOf(recordId));
                if(consumeRecord!=null){
                    result.setAmount(consumeRecord.getAmount());
                    result.setShopName(consumeRecord.getShopName());
                    result.setTradeSerialNo(consumeRecord.getTradeSerialNo());
                    result.setTradeID(consumeRecord.getTradeID());
                    result.setTradeNo(consumeRecord.getTradeNo());
                }

            }catch (Exception e){

            }
        }
        return new BizResult<>(result);
    }
    //endregion
    //region 兑换绿心

    /**
     * 获取绿心兑换规则
     * @param request
     * @return
     */
    public BizResult<GreenIntegralExchangeRuleDto> getGreenIntegralExchangeRule(BaseMallIDRequest request){
        var rule= greenIntegralExchangeRuleRepository.getRule(request.getMallID());
        if(rule==null){
            return new BizResult<>(0,"当前无绿心兑换活动");
        }
        return  new BizResult<>(ModelConverterUtil.toVo(rule,GreenIntegralExchangeRuleDto.class));
    }

    /**
     * 兑换绿心
     * @param request
     * @return
     */
    public BizResult greenIntegralExchange(GreenIntegralExchangeRequest request){
        var rule= greenIntegralExchangeRuleRepository.getRule(request.getMallID());
        if(rule==null){
            return new BizResult<>(0,"当前无兑换活动");
        }
        if(rule.getEffectiveTime().isAfter(LocalDateTime.now())){
            return new BizResult<>(0,"兑换活动未开始");
        }
        if(rule.getLimitType()==1){
            if(greenIntegralExchangeRecordRepository.getRecordCountByDay(request.getMallID(),LoginUtil.getUserId())>= rule.getLimitNum()){
                return new BizResult<>(0,"本次兑换已达到上限，具体可参考兑换规则");
            }
        }
        if(request.getIntegral()>rule.getMaxIntegral()){
            return new BizResult<>(0,"超过兑换最大值，具体可参考兑换规则");
        }
        if(request.getIntegral()<rule.getMinIntegral()){
            return new BizResult<>(0,"低于兑换最小值，具体可参考兑换规则");
        }
        var greenIntegral=(request.getIntegral()/rule.getIntegral())*rule.getGreenIntegral();
        if(greenIntegral<=0){
            return new BizResult<>(0,"参数异常");
        }

        //region 查询用户信息
        var userRes = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var cardRes=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        //region 插入兑换记录
        GreenIntegralExchangeRecord record=GreenIntegralExchangeRecord.CreateEntity(GreenIntegralExchangeRecord.class);
        record.setGreenIntegral(greenIntegral);
        record.setIntegral(request.getIntegral());
        record.setMallid(request.getMallID());
        record.setMobile(userRes.getMobile());
        record.setCardNo(cardRes.getCardNo());
        record.setUserId(LoginUtil.getUserId());
        record.setStatus(0);
        record=greenIntegralExchangeRecordRepository.saveEntity(record);
        //endregion
        //region 增加绿色能量值
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setMallid(request.getMallID());
        greenIntegralChangeRecord.setUserId(LoginUtil.getUserId());
        greenIntegralChangeRecord.setType(2);
        greenIntegralChangeRecord.setIntegral(greenIntegral);
        DateTimeFormatter df = DateTimeFormatter.ofPattern("yyyyMMddHHmmssSSS");
        greenIntegralChangeRecord.setRefId("EXCHANGE"+"_"+record.getId());
        greenIntegralChangeRecord.setReason("iTiandi积分兑换");
        greenIntegralChangeRecord.setStatus(0);
        greenIntegralChangeRecord.setCardNo(cardRes.getCardNo());
        greenIntegralChangeRecord.setMobile(userRes.getMobile());
        var modifyGreenIntegralRes=modifyGreenIntegral(greenIntegralChangeRecord);
        if(!modifyGreenIntegralRes.getT1()){
            record=greenIntegralExchangeRecordRepository.updateStatus(record.getId(),-1,modifyGreenIntegralRes.getT2());
        }
        //endregion
        //region 扣减积分
        ReduceFeeStatusEnum reduceFeeStatus = ReduceFeeStatusEnum.Reduced;
        String reduceFeeMsg = "";
        BonusPostRequest bonusPost = new BonusPostRequest();
        bonusPost.setBonus(-request.getIntegral());
        bonusPost.setBonusAction(1000);
        bonusPost.setBonusTime(LocalDateTime.now());
        bonusPost.setCreatorID(LoginUtil.getUserId());
        bonusPost.setCreator(userRes.getUserName());
        bonusPost.setMallID(request.getMallID());
        bonusPost.setReason("定制绿色积分值-".concat("iTiandi积分兑换"));
        bonusPost.setUserID(LoginUtil.getUserId());
        bonusPost.setCost(0);
        bonusPost.setPwd("");
        bonusPost.setRefID(request.getMallID() + "_" + LoginUtil.getUserId() + "_" + record.getId());
        try
        {
            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                reduceFeeStatus = ReduceFeeStatusEnum.Failed;
                reduceFeeMsg = bonusResult.getMessage();
            }
        } catch (Exception ex) {
            reduceFeeStatus = ReduceFeeStatusEnum.Timeout;
            reduceFeeMsg = ex.getMessage();
        }
        if (reduceFeeStatus == ReduceFeeStatusEnum.Failed) {
            //扣减积分异常
            //回退绿色能量值
             rollBackIntegral(greenIntegralChangeRecord,"扣减ITIANDI积分失败，兑换绿色能量值失败");
             record=greenIntegralExchangeRecordRepository.updateStatus(record.getId(),-1,reduceFeeMsg);
        }
        record=greenIntegralExchangeRecordRepository.updateStatus(record.getId(),1,reduceFeeMsg);
        //endregion
        return new BizResult();
    }
    //endregion
    //region 消费积分
    /**
     * 可领取的绿心
     * @param request
     * @return
     */
    public BizResult<List<CanReceiveIntegralDto>> getCanReceiveIntegral(BaseMallIDRequest request){
        var where=Criteria.where("GroupId").is(getGroupIdByMallId(request.getMallID()))
                .and("UserId").is(LoginUtil.getUserId()).and("Status").is(0);
        var list=userConsumeRecordRepository.query(where);
        return  new BizResult(ModelConverterUtil.toVos(list,CanReceiveIntegralDto.class));
    }

    /**
     * 领取绿色能量值
     * @return
     */
    public BizResult  receiveIntegral(IdRequest request){
        var record=userConsumeRecordRepository.getRecord(request.getId());
        if(record==null){
            return new BizResult(0,"领取异常");
        }
        if(!record.getUserId().equals(LoginUtil.getUserId())){
            return new BizResult(0,"领取异常");
        }
        if(record.getStatus()!=0)
        {
            return new BizResult(0,"网络异常，刷新页面重试");
        }
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setGroupId(record.getGroupId());
        greenIntegralChangeRecord.setMallid(record.getMallid());
        greenIntegralChangeRecord.setUserId(record.getUserId());
        greenIntegralChangeRecord.setCardNo(record.getCardNo());
        greenIntegralChangeRecord.setMobile(record.getMobile());
        greenIntegralChangeRecord.setType(1);
        greenIntegralChangeRecord.setIntegral(record.getIntegral());
        greenIntegralChangeRecord.setRefId(record.getTradeID()+"_"+String.valueOf(record.getId()));
        greenIntegralChangeRecord.setReason(record.getShopName()+"消费");
        greenIntegralChangeRecord.setMallName(record.getMallName());
        var result=modifyGreenIntegral(greenIntegralChangeRecord);
        if(!result.getT1()){
            return new BizResult(0,result.getT2());
        }
        userConsumeRecordRepository.updateStatus(record.getId(),1);
        return new BizResult();
    }
    /**
     * 消费积分队列推送
     * @param request
     * @return
     */
    public BizResult consumeBonus(MQConsumeBonus request) {
        var record = new UserConsumeRecord();
        //region 消费积分数据
        record.setAmount(request.Amount);
        record.setMallid(request.MallID);
        record.setGroupId(getGroupIdByMallId(request.MallID));
        record.setTradeID(request.TradeID);
        record.setTradeNo(request.TradeNo);
        record.setTradeSerialNo(request.TradeSerialNo);
        record.setCardNo(request.CardNo);
        record.setMobile(request.Mobile);
        record.setCommercialTypeID(request.CommercialTypeID);
        record.setCommercialTypeName(request.CommercialTypeName);
        record.setShopID(request.ShopID);
        record.setShopName(request.ShopName);
        record.setShopCode(request.ShopCode);
        record.setTradeTime(request.TradeTime);
        record.setConsBonusOrigin(request.ConsBonusOrigin);
        record.setPayType(request.PayType);
        record.setMallName(request.MallName);
        record.setUserId(request.UserID);
        record.setRawData(JSONArray.toJSON(request).toString());
        //endregion
        if(userConsumeRecordRepository.existsByTradeId(request.MallID,request.TradeID,record.getUserId())){
            return new BizResult(0,"该笔消费已积分过，请勿重复积分");
        }
        //region 获取商户业态
        var shopRes=mallClient.GetShopInfo(new GetShopInfoRequest(request.MallID,request.ShopID));
        if(shopRes.getCode()!=1){
            return new BizResult(shopRes.getCode(),shopRes.getMessage());
        }
        //endregion
        //region 计算积分
        var rule=greenIntegralRuleRepository.getShopRuleLevel(record.getMallid(),record.getShopID());
        if(rule==null){
            rule=greenIntegralRuleRepository.getTypeRuleLevel(record.getMallid(),shopRes.getData().SubCommercialTypeID,shopRes.getData().CommercialTypeID);
        }
        if(rule==null){
            rule=greenIntegralRuleRepository.getMallRuleLevel(record.getMallid());
        }
        if(rule==null){
            return new BizResult(0,"没有匹配到消费积分规则");
        }
        record.setIntegral(rule.getIntegral());
        record.setStatus(0);//待领取
        record= userConsumeRecordRepository.saveEntity(record);
        if(record.getId()<=0){
            return  new BizResult(0,"数据插入失败");
        }
        //endregion
        return  new BizResult();
    }
    //endregion
    //region 积分操作
    /**
     * 扣减积分
     * @return
     */
    public Tuple3<Boolean,String,GreenIntegralChangeRecord> modifyGreenIntegral(GreenIntegralChangeRecord record){
        //region 判断数据是否重复提交
        var existsRecord=greenIntegralChangeRecordRepository.getRecord(record.getMallid(),record.getRefId());
        if(existsRecord!=null){
            return  Tuples.of(false,"请勿重复提交数据",new GreenIntegralChangeRecord());
        }
        //endregion
        if(record.getGroupId()==null||StringUtils.isEmpty(record.getMallName())){
            //商场信息
            var getMallInfoRequest=new GetMallInfoRequest();
            getMallInfoRequest.setMallid(record.getMallid());
            var mallRes=mallClient.GetMallInfo(getMallInfoRequest);
            if(mallRes.getCode()!=1){
                return  Tuples.of(false,"获取商场信息失败",new GreenIntegralChangeRecord());
            }
            //endregion
            record.setGroupId(mallRes.getData().GroupID);
            record.setMallName(mallRes.getData().MallName);
        }
        if(StringUtils.isEmpty(record.getCardNo())){
            //region 会员信息
            var cardRes=getMallcard(new BaseUserIdRequest(record.getUserId(),record.getMallid()));
            //endregion
            record.setCardNo(cardRes.getCardNo());
        }
        if(StringUtils.isEmpty(record.getMobile())){
            var userRes=getCurrUser(new BaseUserIdRequest(record.getUserId(),record.getMallid()));
            record.setMobile(userRes.getMobile());
        }
        //region 获取用户信息
        GreenUser greenUser=getGreenUser(record.getGroupId(),record.getMallid(),record.getUserId(),false);
        if((greenUser.getUsableIntegral()+record.getIntegral())<0){
            return  Tuples.of(false,"能量值不足，扣减失败",new GreenIntegralChangeRecord());
        }
        //endregion
        record.setStatus(1);
        record.setIsDel(false);
        record.setTradeTime(LocalDateTime.now());
        //region 增减积分
        greenUserRepository.modifyGreenIntegral(greenUser.getId(), record.getIntegral(),false,record.getTradeTime());
        //endregion
        //region 插入积分变更记录
        record=greenIntegralChangeRecordRepository.saveEntity(record);
        //endregion
        return Tuples.of(true,"",record);
    }

    /**
     * 回滚积分
     * @return
     */
    public Tuple2<Boolean,String> rollBackIntegral(GreenIntegralChangeRecord record,String rollBackRemarks){
        //region 获取用户信息
        GreenUser greenUser=getGreenUser(record.getGroupId(),record.getMallid(),record.getUserId(),true);
        if(greenUser==null){
            return  Tuples.of(false,"未查询到用户信息");
        }else if((greenUser.getUsableIntegral()-record.getIntegral())<0){
            return  Tuples.of(false,"绿心回滚失败，请移步客服台处理");
        }
        //endregion
        //region 增减积分
        greenUserRepository.modifyGreenIntegral(record.getId(), -record.getIntegral(),true,record.getTradeTime());
        //endregion
        //region 插入变更记录
        record= greenIntegralChangeRecordRepository.updateStatus(record.getId(),-2,rollBackRemarks);
        if(record==null){
            return  Tuples.of(false,"绿心回滚失败，请移步客服台处理");
        }
        //endregion
        return Tuples.of(true,"");
    }

    /**
     * 根据mallId获取groupId
     * @param mallId
     * @return
     */
    public Long getGroupIdByMallId(long mallId){
        var getMallInfoRequest=new GetMallInfoRequest();
        getMallInfoRequest.setMallid(mallId);
        var mallRes=mallClient.GetMallInfo(getMallInfoRequest);
        if(mallRes.getCode()!=1){
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }else{
            return mallRes.getData().GroupID;
        }
    }

    /**
     * 根据mallId获取groupId
     * @param mallId
     * @return
     */
    public MallInfoModel getMallInfoByMallId(long mallId){
        var getMallInfoRequest=new GetMallInfoRequest();
        getMallInfoRequest.setMallid(mallId);
        var mallRes=mallClient.GetMallInfo(getMallInfoRequest);
        if(mallRes.getCode()!=1){
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }else{
            return mallRes.getData();
        }
    }
    //endregion
    //region 定时程序

    /**
     * 初始化周排行数据
     * @return
     */
    @Async
    public BizResult initWeeklyIntegralRecord(BaseRequest request){
        var pageIndex=0;
        var pageSize=100;
        var count=0;
        do {
            pageIndex++;
            var listData=greenUserRepository.getGreenUserList(pageIndex,pageSize);
            if(CollectionUtils.isEmpty(listData)){
                count=0;
            }else{
                count=listData.size();
                for (var user:
                        listData) {
                    var weeklyIntegralRecord=weeklyIntegralRecordRepository.getWeeklyIntegralRecord(user.getGroupId(),user.getUserId());
                    if(weeklyIntegralRecord==null){
                        weeklyIntegralRecord=new WeeklyIntegralRecord(
                                user.getUserId(),user.getGroupId(),user.getNickName(),user.getAvatar(),0,LocalDateTime.now(),user.getCreateTime());
                        weeklyIntegralRecordRepository.saveEntity(weeklyIntegralRecord);
                    }
                }
            }
        }while (count>=pageSize);
        return new BizResult();
    }

    /**
     * 自动领取
     * @param request
     * @return
     */
    @Async
    public BizResult autoReceivePointsJob(BaseRequest request) {
        var now=LocalDateTime.now();
        var endTime= LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        var where=Criteria.where("Status").is(0).and(DBConsts.CREATE_TIME).lt(endTime).gte(endTime.plusDays(-1));
        var pageIndex=1;
        var pageSize=100;
        var count=0;
        do {
            var list=userConsumeRecordRepository.getPage(pageIndex,pageSize,where,UserConsumeRecord.class);
            var data=list.getData();
            if(CollectionUtils.isEmpty(data)){
                count=0;
            }else{
                count=data.size();
                for (var record:
                        data) {
                    autoReceiveIntegral(record.getId());
                }
            }
        }while (count>=pageSize);
        return new BizResult();
    }

    /**
     * 领取绿色能量值
     * @return
     */
    public BizResult  autoReceiveIntegral(long id){
        var record=userConsumeRecordRepository.getRecord(id);
        if(record==null){
            return new BizResult(0,"领取异常");
        }
        if(record.getStatus()!=0)
        {
            return new BizResult(0,"领取异常");
        }
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setGroupId(record.getGroupId());
        greenIntegralChangeRecord.setMallid(record.getMallid());
        greenIntegralChangeRecord.setUserId(record.getUserId());
        greenIntegralChangeRecord.setCardNo(record.getCardNo());
        greenIntegralChangeRecord.setMobile(record.getMobile());
        greenIntegralChangeRecord.setType(1);
        greenIntegralChangeRecord.setIntegral(record.getIntegral());
        greenIntegralChangeRecord.setRefId(record.getTradeID()+"_"+String.valueOf(record.getId()));
        greenIntegralChangeRecord.setReason(record.getShopName()+"消费");
        greenIntegralChangeRecord.setMallName(record.getMallName());
        var result=modifyGreenIntegral(greenIntegralChangeRecord);
        if(!result.getT1()){
            return new BizResult(0,result.getT2());
        }
        userConsumeRecordRepository.updateStatus(record.getId(),2);
        return new BizResult();
    }
    //endregion
    //region 内部接口
    /**
     * 刷新周数据
     * @param request
     * @return
     */
    public BizResult refreshWeeklyIntegralRecord(BaseUserIdRequest request){
        var greenUser=getGreenUser(null,request.getMallID(),request.getUserId(),true);
        if(greenUser==null){
            return new BizResult(0,"为找到用户");
        }
        var weeklyIntegralRecord=weeklyIntegralRecordRepository.getWeeklyIntegralRecord(greenUser.getGroupId(),greenUser.getUserId());
        if(weeklyIntegralRecord==null){
            weeklyIntegralRecord=new WeeklyIntegralRecord(
                    greenUser.getUserId(),greenUser.getGroupId(),greenUser.getNickName(),greenUser.getAvatar(),0,LocalDateTime.now(),greenUser.getCreateTime());
            weeklyIntegralRecordRepository.saveEntity(weeklyIntegralRecord);
        }
        weeklyIntegralRecordRepository.updateIntegral(weeklyIntegralRecord.getId(), greenIntegralChangeRecordRepository.integralSum(weeklyIntegralRecord.getGroupId(), weeklyIntegralRecord.getUserId(), LocalDateTime.now()));
        return new BizResult();
    }
    /**
     * 删除用户
     * @param request
     * @return
     */
    public BizResult deleteGreenUser(IdRequest request){
         return new BizResult(greenUserRepository.deleteGreenUser(request.getId()));
    }

    /**
     * 删除用户
     * @param request
     * @return
     */
    public BizResult deleteWeeklyIntegralRecord(IdRequest request){
        return new BizResult(weeklyIntegralRecordRepository.deleteWeeklyIntegralRecord(request.getId()));
    }


    /**
     * 初始化周排行数据
     * @return
     */
    @Async
    public BizResult InitIntegralUser(){
        var pageIndex=0;
        var pageSize=100;
        var count=0;
        List<MallInfoModel> mallList=new ArrayList<>();
        do {
            pageIndex++;
            var listData=greenUserRepository.getGreenUserList(pageIndex,pageSize);
            if(CollectionUtils.isEmpty(listData)){
                count=0;
            }else{
                count=listData.size();
                for (var user:
                        listData) {
                    try {
                        if(StringUtils.isEmpty(user.getCardNo())||StringUtils.isEmpty(user.getMobile())||StringUtils.isEmpty(user.getMallName())){
                            var mallInfo=mallList.stream().filter(item->item.MallID.equals(user.getMallId())).findAny().orElse(null);
                            if(mallInfo==null){
                                mallInfo=getMallInfoByMallId(user.getMallId());
                            }
                            if(mallInfo!=null){
                                mallList.add(mallInfo);
                                var cardRes=getCurrUserCard(new BaseUserIdRequest(user.getUserId(),user.getMallId()));
                                if(cardRes!=null){
                                    greenUserRepository.updateUserInfo(user.getId(),cardRes.getCardNo(),cardRes.getMobile(),mallInfo.MallName);
                                }
                            }
                        }

                    }catch (Exception e)
                    {

                    }
                }
            }
        }while (count>=pageSize);
        return new BizResult();
    }
    //endregion
    //region IMS规则引擎
    @Autowired
    private GreenMemberQuestRepository greenMemberQuestRepository;
    @Autowired
    private GreenMemberQuestRecordRepository greenMemberQuestRecordRepository;
    /**
     * IMS自动化规则引擎触达通知
     * @param request
     * @return
     */
    public BizResult marketingRule(MQMarketingRuleRequest request){
        if(request.PlanID<=0){
            return new BizResult(0,"参数异常：规则ID不存在");
        }
        if(request.MallID<=0){
            return new BizResult(0,"参数异常：商场ID不存在");
        }
        if(request.UserID<=0){
            return new BizResult(0,"参数异常：用户ID不存在");
        }
        var quest=greenMemberQuestRepository.getMemberQuest(request.MallID,request.PlanID);
        if(quest==null){
            return new BizResult(0,"未配置该规则引擎的奖励");
        }
        if(quest.getRewardNumber()!=0){
           if(greenMemberQuestRecordRepository.getCountByUserId(quest.getId(),request.UserID,request.MallID)>=quest.getRewardNumber()){
               return new BizResult(0,"奖励已达上线");
           }
        }
        var userRes = getCurrUser(new BaseUserIdRequest(request.UserID,request.MallID));
        var cardRes=getMallcard(new BaseUserIdRequest(request.UserID,request.MallID));
        GreenMemberQuestRecord record=GreenMemberQuestRecord.CreateEntity(GreenMemberQuestRecord.class);
        record.setMallid(request.MallID);
        record.setUserId(request.UserID);
        record.setCardNo(cardRes.getCardNo());
        record.setMobile(userRes.getMobile());
        record.setQuestId(quest.getId());
        record.setPlanId(quest.getPlanId());
        record.setPlanName(quest.getPlanName());
        record.setHasRewardBonus(quest.isHasRewardBonus());
        record.setRewardBonus(quest.getRewardBonus());
        record.setHasRewardGreenBonus(quest.isHasRewardGreenBonus());
        record.setRewardGreenBonus(quest.getRewardGreenBonus());
        record.setHasCertificate(quest.isHasCertificate());
        record.setCertificate(quest.getCertificate());
        record=greenMemberQuestRecordRepository.saveEntity(record);
        if(record.isHasRewardBonus()&&record.getRewardBonus()!=null&&record.getRewardBonus()>0){
            //发送积分
            //region 扣减积分
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(record.getRewardBonus());
            bonusPost.setBonusAction(1000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(record.getUserId());
            bonusPost.setCreator(userRes.getUserName());
            bonusPost.setMallID(record.getMallid());
            bonusPost.setReason("定制绿心任务-".concat("IMS规则引擎触发奖励"));
            bonusPost.setUserID(record.getUserId());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID("GREEN_QUEST_"+record.getMallid() + "_" + record.getUserId() + "_" + record.getId());
            try
            {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    //扣减积分异常
                    record=greenMemberQuestRecordRepository.UpdateRewardBonusStatus(record.getId(),-1,bonusResult.getMessage(),
                            new com.jd.mallcoo.custom.pojo.mongo.base.OperateLog(0,"IMS触发",LocalDateTime.now(),"奖励积分失败：".concat(bonusResult.getMessage())));
                    //endregion
                }else{
                    //扣减积分异常
                    record=greenMemberQuestRecordRepository.UpdateRewardBonusStatus(record.getId(),1,"奖励积分成功",
                            new com.jd.mallcoo.custom.pojo.mongo.base.OperateLog(0,"IMS触发",LocalDateTime.now(),"奖励积分成功"));
                    //endregion
                }
            } catch (Exception ex) {
                //扣减积分异常
                record=greenMemberQuestRecordRepository.UpdateRewardBonusStatus(record.getId(),-2,"奖励积分超时",
                        new com.jd.mallcoo.custom.pojo.mongo.base.OperateLog(0,"IMS触发",LocalDateTime.now(),"奖励积分超时"));
                //endregion
            }

        }
        if(record.isHasRewardGreenBonus()&&record.getRewardGreenBonus()!=null&&record.getRewardGreenBonus()>0){
            //region 奖励绿心
            GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
            greenIntegralChangeRecord.setMallid(record.getMallid());
            greenIntegralChangeRecord.setUserId(record.getUserId());
            greenIntegralChangeRecord.setType(4);
            greenIntegralChangeRecord.setIntegral(record.getRewardGreenBonus());
            greenIntegralChangeRecord.setRefId("GREEN_QUEST_"+String.valueOf(record.getId()));
            greenIntegralChangeRecord.setReason(record.getPlanName());
            greenIntegralChangeRecord.setCardNo(cardRes.getCardNo());
            greenIntegralChangeRecord.setMobile(userRes.getMobile());
            var modifyGreenIntegralRes=modifyGreenIntegral(greenIntegralChangeRecord);
            if(modifyGreenIntegralRes.getT1()){
                record=greenMemberQuestRecordRepository.UpdateRewardGreenBonusStatus(record.getId(),1,"奖励绿心成功",
                        new com.jd.mallcoo.custom.pojo.mongo.base.OperateLog(0,"IMS触发",LocalDateTime.now(),"奖励绿心成功"));
            }else{
                record=greenMemberQuestRecordRepository.UpdateRewardGreenBonusStatus(record.getId(),-1,"奖励绿心失败",
                        new OperateLog(0,"IMS触发",LocalDateTime.now(),"奖励绿心失败：".concat(modifyGreenIntegralRes.getT2())));
            }
        }
        if(record.isHasCertificate()){
            //region 证书
            donationCertificateRepository.updateCertificate(record, record.getUserId(),userRes.getNickName());
            //endregion
        }
        return new BizResult();
    }
    //endregion
    //region 积分换礼
    /**
     * 获取积分换礼全局配置
     * @return
     */
    public BizResult getGreenGiftPageConfig(BaseMallIDRequest request){
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-GiftPage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置积分换礼页面配置");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }
    //endregion
    //region 活动
    /**
     * 获取活动全局配置
     * @return
     */
    public BizResult getGreenActivityPageConfig(BaseMallIDRequest request){
        var config=greenComponentConfigRepository.getConfigByCode(request.getMallID(),"GreenIntegral-ActivityPage-Config");
        if(config==null|| StringUtils.isEmpty(config.getContent())){
            return new BizResult<>(0,"该商场未配置活动页面配置");
        }
        return new BizResult(JSONObject.parse(config.getContent()));
    }
    //endregion
    //region 优惠核心优惠规则
    @Autowired
    private  AmountExchangeRuleRepository amountExchangeRuleRepository;
    /**
     *获取金额兑换比列
     * @param request
     * @return
     */
    public BizResult<AmountExchangeRuleDto> getAmountExchangeRule(BaseMallIDRequest request){

        var rule=getAmountExchangeRule(request.getMallID());
        if(rule==null){
            return new BizResult<>(0,"未配置规则");
        }
        return new BizResult<>(ModelConverterUtil.toVo(rule,AmountExchangeRuleDto.class));
    }

    /**
     * 获取金额兑换比列规则
     * @param mallId
     * @return
     */
    public AmountExchangeRule getAmountExchangeRule(long mallId){

        return amountExchangeRuleRepository.getAmountExchangeRule(mallId);
    }
    /**
     * 获取优惠
     * @param request
     * @return
     */
    public ResultVO<RightsRuleModel>  getDiscounts(GetStandardRightsRequest request) {
        //region 获取用户信息
        GreenUser greenUser = getGreenUser(0L, request.MallID, request.UID, true);
        if (greenUser == null) {
            return new ResultVO(0, "该用户没有绿心");
        }
        //endregion
        //region 获取兑换比例
        var rule = getAmountExchangeRule(request.MallID);
        if (rule == null) {
            return new ResultVO(0, "没有配置绿心兑换金额的规则");
        }
        BigDecimal needPayAmount = new BigDecimal(Double.toString(request.NeedPayAmount));
        BigDecimal b2 = new BigDecimal(Double.toString(100L));
        BigDecimal payAmount=needPayAmount.divide(b2);
        BigDecimal proportion=new BigDecimal(Double.toString( rule.getProportion()));
        var greenIntegral =payAmount.multiply(proportion).longValue();
        if(greenIntegral<=0){
            return new ResultVO(0, "计算绿心异常");
        }
        if((greenUser.getUsableIntegral()-greenIntegral)<0)
        {
            return new ResultVO(0, "绿心不够");
        }
        //endregion
        RightsRuleModel rightsRuleModel = new RightsRuleModel();
        rightsRuleModel.RuleName = request.DiscountName;
        rightsRuleModel.ShowType = 0;
        rightsRuleModel.Status = true;
        rightsRuleModel.IsIntellegent = true;
        rightsRuleModel.IsShow = true;
        rightsRuleModel.Checked=true;
        List<RightsRuleModel.RightsModel> rightsList = new ArrayList<>();
        RightsRuleModel.RightsModel rightsModel = new RightsRuleModel.RightsModel();
        rightsModel.OrderRecord = request.OrderRecord;
        rightsModel.RightsID = "XTD_GreenIntegral_" + greenIntegral;
        rightsModel.RightsType = 0;//必填 优惠类型 0|金额
                rightsModel.RightsName = "抵扣" +greenIntegral + "绿心";//必填 优惠项名称 例：5元代金券

        rightsModel.Amount =payAmount.multiply(b2).intValue();//必填 优惠金额（分）
        rightsList.add(rightsModel);
        rightsRuleModel.RightsList=rightsList;
        return new ResultVO(rightsRuleModel);
    }

    /**
     * 核销礼品优惠
     * @return
     */
    public ResultVO<DeductRightsModel> deductGiftDiscounts(DeductStandardRightsRequest request){
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID))
        {
           return new ResultVO(0,"订单ID不能为空");
        }
        String rightIds = request.RightID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=1){
            return new ResultVO(0,"优惠ID异常");
        }
        rightsIdList= Arrays.asList(rightIds.split("_").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=3){
            return new ResultVO(0,"优惠ID错误");
        }
        long greenIntegral=0;
        try{
            greenIntegral=Long.parseLong(rightsIdList.get(2));
        }catch (Exception ex){
            return new ResultVO(0,"优惠绿心异常");
        }
        if(greenIntegral<=0){
            return new ResultVO(0,"优惠绿心不能为0");
        }
        //endregion
        //region 获取用户信息
        GreenUser greenUser = getGreenUser(0L, request.MallID, request.UID, true);
        if (greenUser == null) {
            return new ResultVO(0, "该用户没有绿心");
        }
        if((greenUser.getUsableIntegral()-greenIntegral)<0)
        {
            return new ResultVO(0, "绿心不够");
        }
        //endregion
        String name="";
        if(!StringUtils.isEmpty(request.ExtendFields)){
            try {
                Map maps = (Map) JSON.parse(request.ExtendFields);
                if(maps.containsKey("Name")){
                    name=maps.get("Name").toString();
                }
            }catch (Exception ex)
            {
                name="";
            }

        }
        //region 奖励绿心
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setMallid(request.MallID);
        greenIntegralChangeRecord.setUserId(request.UID);
        greenIntegralChangeRecord.setType(5);
        greenIntegralChangeRecord.setIntegral(-greenIntegral);
        greenIntegralChangeRecord.setRefId("GREEN_DISCOUNT_GIFT_"+String.valueOf(request.BusinessID));
        greenIntegralChangeRecord.setReason(name);
        greenIntegralChangeRecord.setCardNo(request.CardNo);
        greenIntegralChangeRecord.setMobile(request.Mobile);
        var modifyGreenIntegralRes
                =modifyGreenIntegral(greenIntegralChangeRecord);
        if(!modifyGreenIntegralRes.getT1()){
            return new ResultVO<>(0,modifyGreenIntegralRes.getT2());
        }
        //endregion
        var model = new DeductRightsModel();
        model.OrderRecord = request.OrderRecord;
        model.RightsID = request.RightID;
        model.DeductStates = 1;
        model.IsSuc = true;
        return new ResultVO(model);
    }
    /**
     * 回滚礼品权益
     * @param request
     * @return
     */
    public ResultVO<RollbackRightsModel> rollbackGiftDiscounts(RollbackStandardRightsRequest request)
    {
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID))
        {
            return new ResultVO(0,"订单ID不能为空");
        }
        String rightIds = request.RightsID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=1){
            return new ResultVO(0,"优惠ID异常");
        }
        rightsIdList= Arrays.asList(rightIds.split("_").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=3){
            return new ResultVO(0,"优惠ID错误");
        }
        long greenIntegral=0;
        try{
            greenIntegral=Long.parseLong(rightsIdList.get(2));
        }catch (Exception ex){
            return new ResultVO(0,"优惠绿心异常");
        }
        if(greenIntegral<=0){
            return new ResultVO(0,"优惠绿心不能为0");
        }
        //endregion
        var record=greenIntegralChangeRecordRepository
                .getRecord(request.MallID,
                        "GREEN_DISCOUNT_GIFT_"+String.valueOf(request.BusinessID));
        if(record==null){
            return new ResultVO(0,"未查询到扣减记录");
        }
        var  result=rollBackIntegral(record,"业务方回滚绿心");
        if(!result.getT1()){
            return new ResultVO(0,result.getT2());
        }
        RollbackRightsModel rollbackRightsModel=new RollbackRightsModel();
        rollbackRightsModel.IsSuc=true;
        rollbackRightsModel.RightsID=request.RightsID;
        rollbackRightsModel.OrderRecord=request.OrderRecord;
        return new ResultVO(rollbackRightsModel);
    }
    /**
     * 核销活动优惠
     * @return
     */
    public ResultVO<DeductRightsModel> deductActivityDiscounts(DeductStandardRightsRequest request){
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID))
        {
            return new ResultVO(0,"订单ID不能为空");
        }
        String rightIds = request.RightID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=1){
            return new ResultVO(0,"优惠ID异常");
        }
        rightsIdList= Arrays.asList(rightIds.split("_").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=3){
            return new ResultVO(0,"优惠ID错误");
        }
        long greenIntegral=0;
        try{
            greenIntegral=Long.parseLong(rightsIdList.get(2));
        }catch (Exception ex){
            return new ResultVO(0,"优惠绿心异常");
        }
        if(greenIntegral<=0){
            return new ResultVO(0,"优惠绿心不能为0");
        }
        //endregion
        //region 获取用户信息
        GreenUser greenUser = getGreenUser(0L, request.MallID, request.UID, true);
        if (greenUser == null) {
            return new ResultVO(0, "该用户没有绿心");
        }
        if((greenUser.getUsableIntegral()-greenIntegral)<0)
        {
            return new ResultVO(0, "绿心不够");
        }
        //endregion
        String name="";
        if(!StringUtils.isEmpty(request.ExtendFields)){
            try {
                Map maps = (Map) JSON.parse(request.ExtendFields);
                if(maps.containsKey("Name")){
                    name=maps.get("Name").toString();
                }
            }catch (Exception ex)
            {
                name="";
            }

        }
        //region 奖励绿心
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setMallid(request.MallID);
        greenIntegralChangeRecord.setUserId(request.UID);
        greenIntegralChangeRecord.setType(6);
        greenIntegralChangeRecord.setIntegral(-greenIntegral);
        greenIntegralChangeRecord.setRefId("GREEN_DISCOUNT_ACTIVITY_"+String.valueOf(request.BusinessID));
        greenIntegralChangeRecord.setReason(name);
        greenIntegralChangeRecord.setCardNo(request.CardNo);
        greenIntegralChangeRecord.setMobile(request.Mobile);
        var modifyGreenIntegralRes
                =modifyGreenIntegral(greenIntegralChangeRecord);
        if(!modifyGreenIntegralRes.getT1()){
            return new ResultVO(0,modifyGreenIntegralRes.getT2());
        }
        //endregion
        var model = new DeductRightsModel();
        model.OrderRecord = request.OrderRecord;
        model.RightsID = request.RightID;
        model.DeductStates = 1;
        model.IsSuc = true;
        return new ResultVO(model);
    }

    /**
     * 回滚活动权益
     * @param request
     * @return
     */
    public ResultVO<RollbackRightsModel> rollbackActivityDiscounts(RollbackStandardRightsRequest request)
    {
        //region 判断
        if (StringUtils.isEmpty(request.BusinessID))
        {
            return new ResultVO(0,"订单ID不能为空");
        }
        String rightIds = request.RightsID;
        List<String> rightsIdList = Arrays.asList(rightIds.split(",").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=1){
            return new ResultVO(0,"优惠ID异常");
        }
        rightsIdList= Arrays.asList(rightIds.split("_").clone());
        if(CollectionUtils.isEmpty(rightsIdList)||rightsIdList.size()!=3){
            return new ResultVO(0,"优惠ID错误");
        }
        long greenIntegral=0;
        try{
            greenIntegral=Long.parseLong(rightsIdList.get(2));
        }catch (Exception ex){
            return new ResultVO(0,"优惠绿心异常");
        }
        if(greenIntegral<=0){
            return new ResultVO(0,"优惠绿心不能为0");
        }
        //endregion
        var record=greenIntegralChangeRecordRepository
                .getRecord(request.MallID,
                        "GREEN_DISCOUNT_ACTIVITY_"+String.valueOf(request.BusinessID));
        if(record==null){
            return new ResultVO(0,"未查询到扣减记录");
        }
        var  result=rollBackIntegral(record,"业务方回滚绿心");
        if(!result.getT1()){
            return new ResultVO(0,result.getT2());
        }
        RollbackRightsModel rollbackRightsModel=new RollbackRightsModel();
        rollbackRightsModel.IsSuc=true;
        rollbackRightsModel.RightsID=request.RightsID;
        rollbackRightsModel.OrderRecord=request.OrderRecord;
        return new ResultVO(rollbackRightsModel);
    }
    //endregion
    //endregion

    //region styleⅡ活动定制
    @Autowired
    private InviteNewConfigRepository inviteNewConfigRepository;

    @Autowired
    private InviteNewActivityRepository inviteNewActivityRepository;

    @Autowired
    private InviteNewActivityCouponRepository inviteNewActivityCouponRepository;

    @Autowired
    private InviteNewRecordRepository inviteNewRecordRepository;

    @Autowired
    private InviteNewRewardRecordRepository inviteNewRewardRecordRepository;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private FunClient funClient;

    /**
     * 获取配置
     * @param request
     * @return
     */
    public BizResult<InviteNewConfigDto>  getInviteNewConfig(BaseMallIDRequest request){
        var config=inviteNewConfigRepository.getInviteNewConfig(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVo(config,InviteNewConfigDto.class));
    }
    /**
     *获取邀新活动列表
     * @param request
     * @return
     */
    public  BizResult<Pager<BaseInviteNewActivityDto>>  getInviteNewActivityList(BasePageRequest request){
        var where=Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("Status").is(1);
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank"));
        var data=inviteNewActivityRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                where,
                BaseInviteNewActivityDto.class,sort,null);
        return new BizResult(data);
    }

    /**
     *获取邀新活动详情
     * @param request
     * @return
     */
    public BizResult<InviteNewActivityDto> getInviteNewActivity(IdRequest request){
        var activity=inviteNewActivityRepository.getActivity(request.getId(),request.getMallID());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getStatus()!=1){
            return new BizResult<>(0, "活动已结束");
        }
        var data=ModelConverterUtil.toVo(activity,InviteNewActivityDto.class);
        var shopCoupon=inviteNewActivityCouponRepository.getCoupons(activity.getId(),activity.getMallid());
        data.setCoupons(ModelConverterUtil.toVos(shopCoupon, InviteNewActivityCouponDto.class));
        return new BizResult<>(data);
    }

    /**
     * 获取分享编号
     * @return
     */
    public BizResult<String> getInviteNewShareNo(InviteNewShareNoRequest request){
        var activity=inviteNewActivityRepository.getActivity(request.getActivityId(),request.getMallID());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getStatus()!=1){
            return new BizResult<>(0, "活动已结束");
        }
        var activityCoupon=inviteNewActivityCouponRepository.getCoupon(request.getActivityId(),request.getActivityCouponId(), request.getMallID());
        if(activityCoupon==null){
            return new BizResult<>(0,"商户券不存在");
        }
        if(activityCoupon.getRemainCount()<=0){
            return new BizResult<>(0,"券已领完");
        }
        //region
        //region 获取用户信息
        var userRes=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        var cardRes=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
        //endregion
        //endregion
        InviteNewRecord record=InviteNewRecord.CreateEntity(InviteNewRecord.class);
        record.setRecordNo(UUID.randomUUID().toString());
        record.setActivityId(request.getActivityId());
        record.setActivityCouponId(request.getActivityCouponId());
        record.setMallid(request.getMallID());
        record.setReceiverStatus(0);
        record.setCreateTime(LocalDateTime.now());
        record.setUpdateTime(LocalDateTime.now());
        record.setIsDel(false);
        //region 分享人信息
        record.setSharerId(LoginUtil.getUserId());
        record.setSharerCardNo(cardRes.getCardNo());
        record.setSharerMobile(userRes.getMobile());
        record.setSharerNickName(userRes.getNickName());
        record.setSharerAvatar(userRes.getAvatar());
        //endregion
        //region 券信息
        record.setCouponName(activityCoupon.getCouponName());
        record.setCouponSubtitle(activityCoupon.getCouponSubtitle());
        record.setPutID(activityCoupon.getPutID());
        record.setRuleID(activityCoupon.getRuleID());
        //endregion
        record=inviteNewRecordRepository.saveEntity(record);
        if(record.getId()<=0){
            return  new BizResult<>(0,"获取失败");
        }else{
            return new BizResult<>(record.getRecordNo());
        }
    }

    /**
     * 根据分享编号查询商户券记录
     * @param request
     * @return
     */
    public BizResult<RecordByShareNoDto> getRecordByShareNo(RecordByShareNoRequest request){
        if(StringUtils.isEmpty(request.getShareNo())){
            return new BizResult(0,"参数异常");
        }
        var record=inviteNewRecordRepository.getRecordByRecordNo(request.getMallID(),request.getShareNo());
        if(record==null){
            return new BizResult<>(0,"分享数据不存在");
        }
        var activity=inviteNewActivityRepository.getActivity(record.getActivityId(),request.getMallID());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getStatus()!=1){
            return new BizResult<>(0, "活动已结束");
        }
        var activityCoupon=inviteNewActivityCouponRepository.getCoupon(record.getActivityId(),record.getActivityCouponId(), request.getMallID());
        if(activityCoupon==null){
            return new BizResult<>(0,"商户券不存在");
        }
        var data=ModelConverterUtil.toVo(record,RecordByShareNoDto.class);
        //region
        data.setCouponName(activityCoupon.getCouponName());
        data.setCouponSubtitle(activityCoupon.getCouponSubtitle());
        data.setRemainCount(activityCoupon.getRemainCount());
        data.setShopId(activityCoupon.getShopId());
        data.setShopName(activityCoupon.getShopName());
        data.setShopLogo(activityCoupon.getShopLogo());
        data.setShopPhoto(activityCoupon.getShopPhoto());
        //endregion
        return new BizResult<>(data);
    }

    /**
     * 领取券
     * @param request
     * @return
     */
    public BizResult receiveCoupon(ReceiveCouponRequest request) {

        if(request.getActivityId()<=0||request.getActivityCouponId()<=0){
            throw new BizException(0, "参数异常");
        }
        if (!StringUtils.isEmpty(request.getShareNo())) {
            return receiveCouponByShareNo(request);
        }
        String redisKey = "StyleInviteNew:Receive_".concat(String.valueOf(request.getActivityCouponId())).concat("_").concat(String.valueOf(LoginUtil.getUserId()));
        if(!redisTemplate.getLock(redisKey,LoginUtil.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        try {
            var activity = inviteNewActivityRepository.getActivity(request.getActivityId(), request.getMallID());
            if (activity == null) {
                return new BizResult<>(0, "活动不存在");
            }
            if (activity.getStatus() != 1) {
                return new BizResult<>(0, "活动已结束");
            }
            var activityCoupon = inviteNewActivityCouponRepository.getCoupon(request.getActivityId(), request.getActivityCouponId(), request.getMallID());
            if (activityCoupon == null) {
                return new BizResult<>(0, "商户券不存在");
            }
            if (activityCoupon.getStatus() != 1) {
                return new BizResult<>(0, "商户券已结束");
            }
            if (activityCoupon.getRemainCount() <= 0) {
                return new BizResult<>(0, "券已领完");
            }
            if (inviteNewRecordRepository.exists(activity.getMallid(), activity.getId(), activityCoupon.getId(), LoginUtil.getUserId())) {
                return new BizResult<>(0, "您已领取过该券");
            }
            activityCoupon.setRewardCount(activityCoupon.getRewardCount() <= 0 ? 1 : activityCoupon.getRewardCount());
            InviteNewRecord record = null;
            inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(), request.getActivityCouponId(), request.getMallID(), -activityCoupon.getRewardCount());
            var newRecord = InviteNewRecord.CreateEntity(InviteNewRecord.class);
            newRecord.setRecordNo(UUID.randomUUID().toString());
            newRecord.setActivityId(request.getActivityId());
            newRecord.setActivityCouponId(request.getActivityCouponId());
            newRecord.setMallid(request.getMallID());
            newRecord.setReceiverStatus(0);
            newRecord.setCreateTime(LocalDateTime.now());
            newRecord.setUpdateTime(LocalDateTime.now());
            newRecord.setIsDel(false);
            newRecord.setHasUse(false);
            //region 券信息
            newRecord.setCouponName(activityCoupon.getCouponName());
            newRecord.setCouponSubtitle(activityCoupon.getCouponSubtitle());
            newRecord.setPutID(activityCoupon.getPutID());
            newRecord.setRuleID(activityCoupon.getRuleID());
            //endregion
            newRecord = inviteNewRecordRepository.saveEntity(newRecord);
            record = ModelConverterUtil.toVo(newRecord, InviteNewRecord.class);
            record.setId(newRecord.getId());

            //region 获取用户信息
            var userRes = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            var cardRes = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            //endregion
            //region 发券
            var userCouponList = new ArrayList<SendCouponUserInfo>();
            for (int i = 0; i < activityCoupon.getRewardCount(); i++) {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.CardNo = cardRes.getCardNo();
                userCoupon.Mobile = userRes.getMobile();
                userCoupon.PICMID = activityCoupon.getPutID();
                userCoupon.UserID = userRes.getID();
                userCoupon.UserName = userRes.getUserName();
                userCoupon.TraceID = record.getId() + "_" +
                        activityCoupon.getRuleID() + "_" + "1";
                userCoupon.BussinessID = record.getRecordNo();
                userCouponList.add(userCoupon);
            }
            SendCouponRequest sendCouponRequest = new SendCouponRequest();
            sendCouponRequest.MallID = record.getMallid();
            sendCouponRequest.ReceiveState = 1;
            sendCouponRequest.ChangeChannel = 62;
            sendCouponRequest.IsAllSuccess = true;
            sendCouponRequest.ChangePlatform = 11;
            sendCouponRequest.UserList = userCouponList;
            try {
                var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                var sendCouponThirdMsg = JSONArray.toJSON(sendCoupon).toString();
                if (sendCoupon.getCode() != 1) {
                    //发券失败
                    inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(), request.getActivityCouponId(), request.getMallID(), activityCoupon.getRewardCount());
                    return new BizResult(0, sendCoupon.getMessage());
                } else if (sendCoupon.getData() == null || sendCoupon.getData().size() <= 0) {
                    inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(), request.getActivityCouponId(), request.getMallID(), activityCoupon.getRewardCount());
                    return new BizResult(0, "发券失败");
                } else {
                    if (record.getSharerId() > 0) {
                        record = record.CreateEntity();
                    }
                    record.setvCode(sendCoupon.getData().get(0).VCode);
                }
            } catch (Exception ex) {
                inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(), request.getActivityCouponId(), request.getMallID(), activityCoupon.getRewardCount());
                return new BizResult(0, "领券异常");
            }
            //endregion
            record.setUpdateTime(LocalDateTime.now());
            //region 领取人信息
            record.setReceiverId(LoginUtil.getUserId());
            record.setReceiverCardNo(cardRes.getCardNo());
            record.setReceiverMobile(userRes.getMobile());
            record.setReceiverNickName(userRes.getNickName());
            record.setReceiveTime(LocalDateTime.now());
            record.setReceiverAvatar(userRes.getAvatar());
            //endregion
            record.setReceiverStatus(1);
            record.setReceiveTime(LocalDateTime.now());
            record = inviteNewRecordRepository.saveEntity(record);
            if (record == null || record.getId() <= 0) {
                return new BizResult(0, "领取失败");
            }
        }catch (Exception ex){
            return new BizResult(0, "领取失败");
        }finally {
            redisTemplate.remove(redisKey);
        }
        return new BizResult();
    }

    /**
     * 领取
     * @returnxc
     */
    public BizResult receiveCouponByShareNo(ReceiveCouponRequest request){
        String redisKey = "StyleInviteNew:Receive_".concat(request.getShareNo());
        if(!redisTemplate.getLock(redisKey,LoginUtil.getUserId(), 5000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        try {
            var activity=inviteNewActivityRepository.getActivity(request.getActivityId(),request.getMallID());
            if(activity==null){
                return new BizResult<>(0,"活动不存在");
            }
            if(activity.getStatus()!=1){
                return new BizResult<>(0, "活动已结束");
            }
            var activityCoupon=inviteNewActivityCouponRepository.getCoupon(request.getActivityId(),request.getActivityCouponId(), request.getMallID());
            if(activityCoupon==null){
                return new BizResult<>(0,"商户券不存在");
            }
            if(activityCoupon.getStatus()!=1){
                return new BizResult<>(0,"商户券已结束");
            }
            if(activityCoupon.getRemainCount()<=0){
                return new BizResult<>(0,"券已领完");
            }
            if(inviteNewRecordRepository.exists(activity.getMallid(),activity.getId(),activityCoupon.getId(),LoginUtil.getUserId())){
                return new BizResult<>(0,"您已领取过该券");
            }
            activityCoupon.setRewardCount(activityCoupon.getRewardCount()<=0?1:activityCoupon.getRewardCount());
            InviteNewRecord record=inviteNewRecordRepository.getRecordByRecordNo(request.getMallID(),request.getShareNo());
            if(LoginUtil.getUserId().equals(record.getSharerId())){
                return new BizResult<>(0,"不能领取自己分享的券");
            }
            if(record.getActivityId()!=activity.getId()||record.getActivityCouponId()!=activityCoupon.getId()){
                return new BizResult<>(0,"参数异常【1】");
            }
            if(record==null){
                return new BizResult<>(0,"参数异常【2】");
            }
            if(record.getReceiverStatus()==1){
                return new BizResult<>(0,"券已被领取");
            }
            inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(),request.getActivityCouponId(), request.getMallID(),-activityCoupon.getRewardCount());
            //region 获取用户信息
            var userRes=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
            var cardRes=getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(),request.getMallID()));
            //endregion
            //region 发券
            var userCouponList = new ArrayList<SendCouponUserInfo>();
            for (int i=0;i<activityCoupon.getRewardCount();i++)
            {
                SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                userCoupon.CardNo = cardRes.getCardNo();
                userCoupon.Mobile = userRes.getMobile();
                userCoupon.PICMID = activityCoupon.getPutID();
                userCoupon.UserID = userRes.getID();
                userCoupon.UserName = userRes.getUserName();
                userCoupon.TraceID = record.getId() + "_" +
                        activityCoupon.getRuleID()+"_"+"1";
                userCoupon.BussinessID = record.getRecordNo();
                userCouponList.add(userCoupon);
            }
            SendCouponRequest sendCouponRequest = new SendCouponRequest();
            sendCouponRequest.MallID = record.getMallid();
            sendCouponRequest.ReceiveState = 1;
            sendCouponRequest.ChangeChannel = 62;
            sendCouponRequest.IsAllSuccess = true;
            sendCouponRequest.ChangePlatform = 11;
            sendCouponRequest.UserList = userCouponList;
            try {
                var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                var sendCouponThirdMsg = JSONArray.toJSON(sendCoupon).toString();
                if (sendCoupon.getCode() != 1) {
                    //发券失败
                    inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(),request.getActivityCouponId(), request.getMallID(),activityCoupon.getRewardCount());
                    return new BizResult(0,sendCoupon.getMessage());
                } else if (sendCoupon.getData() == null || sendCoupon.getData().size() <= 0) {
                    inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(),request.getActivityCouponId(), request.getMallID(),activityCoupon.getRewardCount());
                    return new BizResult(0,"发券失败");
                }else{
                    if(record.getSharerId()>0){
                        record=record.CreateEntity();
                    }
                    record.setvCode(sendCoupon.getData().get(0).VCode);
                }
            } catch (Exception ex) {
                inviteNewActivityCouponRepository.UpdateRemainCount(request.getActivityId(),request.getActivityCouponId(), request.getMallID(),activityCoupon.getRewardCount());
                return new BizResult(0,"领券异常");
            }
            //endregion
            record.setUpdateTime(LocalDateTime.now());
            //region 领取人信息
            record.setReceiverId(LoginUtil.getUserId());
            record.setReceiverCardNo(cardRes.getCardNo());
            record.setReceiverMobile(userRes.getMobile());
            record.setReceiverNickName(userRes.getNickName());
            record.setReceiveTime(LocalDateTime.now());
            record.setReceiverAvatar(userRes.getAvatar());
            //endregion
            record.setReceiverStatus(1);
            record.setReceiveTime(LocalDateTime.now());
            record=inviteNewRecordRepository.saveEntity(record);
            if(record==null||record.getId()<=0){
                return new BizResult(0,"领取失败");
            }
            var recordData=inviteNewRecordRepository.getRecordById(record.getId());
            if(recordData.getSharerId()>0&&recordData.getReceiverStatus()==1){
                asyncService.asyncDo(() -> {
                    receiveReward(recordData.getSharerId(),recordData.getActivityId(),recordData.getMallid());
                });
            }
        }catch (Exception ex){
            return new BizResult(0,"领取失败");
        }finally {
            redisTemplate.remove(redisKey);
        }
        return new BizResult();
    }
    /**
     * 分享奖励
     * @return
     */
    @Async
    public BizResult receiveReward(long userId,long activityId,long mallId){
        var activity=inviteNewActivityRepository.getActivity(activityId,mallId);
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getReceiveReward()==null||
                (!activity.getReceiveReward().isHasRewardBonus()&&!activity.getReceiveReward().isHasRewardCoupon()&&!activity.getReceiveReward().isHasRewardGame())
        ){
            return new BizResult(0,"没有配置奖励");
        }
        var rewardRecord=ModelConverterUtil.toVo(activity.getReceiveReward(), InviteNewRewardRecord.class);
        rewardRecord.setActivityId(activity.getId());
        rewardRecord.setUserId(userId);
        rewardRecord.setType(1);
        rewardRecord.setMallid(mallId);
        rewardRecord.setCreateTime(LocalDateTime.now());
        rewardRecord.setUpdateTime(LocalDateTime.now());
        //region 判断上线
        if(activity.getReceiveReward().getRewardUpperLimit()!=null&&!activity.getReceiveReward().getRewardUpperLimit().equals(0L)){
            var activityRewardCount=inviteNewRewardRecordRepository.getRewardRecordCountByActivityId(mallId,activityId,
                    1,userId);
            if(Long.compare(activity.getReceiveReward().getRewardUpperLimit(),activityRewardCount)<=0){
                rewardRecord.setDel(true);
                rewardRecord.setRemarks("分享奖励已达上线");
                rewardRecord= inviteNewRewardRecordRepository.insert(rewardRecord);
                return new BizResult(0,"分享奖励已达上线");
            }
        }
        //endregion
        var records=inviteNewRecordRepository.getRecordOrderByReceiveTime(mallId,activityId,userId,activity.getReceiveReward().getCount());
        if(records.size()<activity.getReceiveReward().getCount()){
            return new BizResult(0,"邀请人数不够");
        }
        rewardRecord= inviteNewRewardRecordRepository.saveEntity(rewardRecord);
        inviteNewRecordRepository.updateReceiveRewardId(mallId,records.stream().map(x->x.getId()).collect(Collectors.toList()), rewardRecord.getId());
        sendReward(rewardRecord,activity);
        return new BizResult();
    }

    public void sendReward(InviteNewRewardRecord rewardRecord, InviteNewActivity activity){
        //region 获取用户信息
        var userRes=getCurrUser(new BaseUserIdRequest(rewardRecord.getUserId(),rewardRecord.getMallid()));
        var cardRes=getMallcard(new BaseUserIdRequest(rewardRecord.getUserId(),rewardRecord.getMallid()));
        //endregion
        if(rewardRecord.isHasRewardBonus()){
            //region 加积分
            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(rewardRecord.getRewardBonus());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setMallID(rewardRecord.getMallid());
            bonusPost.setReason("上海新天地会员-".concat(rewardRecord.getType()==1?"分享":"核销").concat("奖励"));
            bonusPost.setUserID(rewardRecord.getUserId());
            bonusPost.setRefID("DZ_InviteNewReward_"+rewardRecord.getMallid() + "_" + rewardRecord.getUserId() + "_" + rewardRecord.getId() );
            try {
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    inviteNewRewardRecordRepository.updateRewardBonus(rewardRecord.getId(),-1,"送积分失败：".concat(bonusResult.getMessage()));
                }else{
                    inviteNewRewardRecordRepository.updateRewardBonus(rewardRecord.getId(),1,"送积分成功");
                }
            } catch (Exception ex) {
                inviteNewRewardRecordRepository.updateRewardBonus(rewardRecord.getId(),-1,"送积分失败：".concat(ex.getMessage()));
            }
            //endregion
        }
        if(rewardRecord.isHasRewardCoupon()&&!CollectionUtils.isEmpty(rewardRecord.getCouponRuleList())){
            //region 券
            var userCouponList = new ArrayList<SendCouponUserInfo>();
            for (var coupon : rewardRecord.getCouponRuleList()) {
                coupon.setRewardCount(coupon.getRewardCount()<=0?1:coupon.getRewardCount());
                if(coupon.getRemainCount()<=0){
                    continue;
                }
                for(var index=0;index<coupon.getRewardCount();index++){
                    SendCouponUserInfo userCoupon = new SendCouponUserInfo();
                    userCoupon.CardNo = cardRes.getCardNo();
                    userCoupon.Mobile = cardRes.getMobile();
                    userCoupon.PICMID = coupon.getPutID();
                    userCoupon.UserID = userRes.getID();
                    userCoupon.UserName = userRes.getUserName();
                    userCoupon.TraceID = rewardRecord.getId() + "_" +
                            coupon.getRuleID()+"_"+index;
                    userCoupon.BussinessID = "INVITE_NEW_REWARD_"+rewardRecord.getId();
                    userCouponList.add(userCoupon);
                }
            }
            if(!CollectionUtils.isEmpty(userCouponList)){
                SendCouponRequest sendCouponRequest = new SendCouponRequest();
                sendCouponRequest.MallID = rewardRecord.getMallid();
                sendCouponRequest.ReceiveState = 1;
                sendCouponRequest.ChangeChannel = 62;
                sendCouponRequest.IsAllSuccess = true;
                sendCouponRequest.ChangePlatform = 11;
                sendCouponRequest.UserList = userCouponList;
                try {
                    var sendCoupon = clientCoupon.SendCoupon(sendCouponRequest);
                    var sendCouponThirdMsg = JSONArray.toJSON(sendCoupon).toString();
                    if (sendCoupon.getCode() != 1) {
                        //发券失败
                        inviteNewRewardRecordRepository.updateRewardCoupon(
                                rewardRecord.getId(),
                                -1,
                                "发券失败："
                                        .concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg) );
                    } else if (sendCoupon.getData() == null || sendCoupon.getData().size() <= 0) {
                        inviteNewRewardRecordRepository.updateRewardCoupon(
                                rewardRecord.getId(),
                                -1,
                                "发券失败："
                                        .concat(sendCoupon.getMessage()).concat(";返回值:").concat(sendCouponThirdMsg) );
                    } else {
                        inviteNewRewardRecordRepository.updateRewardCoupon(
                                rewardRecord.getId(),
                                1,
                                "发券成功,".concat("返回值:").concat(sendCouponThirdMsg) );
                    }
                } catch (Exception ex) {
                    inviteNewRewardRecordRepository.updateRewardCoupon(
                            rewardRecord.getId(),
                            -1,
                            "发券失败,".concat("返回值:").concat(ex.getMessage()) );
                }
            }
            //endregion
        }
        if(rewardRecord.isHasRewardGame()&&!CollectionUtils.isEmpty(rewardRecord.getRewardGameList())) {
            UserAddChanceParam request = new UserAddChanceParam();
            request.ChannelBusinessID = "INVITE_NEW_REWARD_" + rewardRecord.getId();
            request.ChannelBusinessName = "上海新天地会员-".concat(rewardRecord.getType() == 1 ? "分享" : "核销").concat("奖励");
            request.ChannelNo = 27;
            request.MallID = rewardRecord.getMallid();
            request.TracID = "INVITE_NEW_REWARD_" + rewardRecord.getId();
            List<SendUserChance> sendUserChances=new ArrayList<>();
            SendUserChance sendUserChance=new SendUserChance();
            sendUserChance.UserID=rewardRecord.getUserId();
            List<SendUserChanceItem> sendUserChanceItems=new ArrayList<>();
            for (RewardGame game: rewardRecord.getRewardGameList()) {
                SendUserChanceItem item=new SendUserChanceItem();
                item.Count=game.getRewardCount();
                item.LotteryID=game.getId();
                item.LotteryType=game.getTypeId();
                sendUserChanceItems.add(item);
            }
            sendUserChance.SendUserChanceItems=sendUserChanceItems;
            sendUserChances.add(sendUserChance);
            request.SendUserChances=sendUserChances;
            var lotteryRes =funClient.SendUserChance(request);
            var lotteryResMsg = JSONArray.toJSON(lotteryRes).toString();
            if (lotteryRes.getCode() == 1)
            {
                inviteNewRewardRecordRepository.updateRewardGame(
                        rewardRecord.getId(),
                        1,
                        "成功");
            }
            else {
                inviteNewRewardRecordRepository.updateRewardGame(
                        rewardRecord.getId(),
                        -1,
                        "奖励失败：".concat(lotteryRes.getMessage()).concat("返回值：").concat(lotteryResMsg));
            }
        }
    }

    /**
     * 获取分享记录
     * @return
     */
    public  BizResult<Pager<ShareRecordDto>> getShareRecord(ShareRecordRequest request){
        var where=Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(request.getActivityId())
                .and("SharerId").is(LoginUtil.getUserId()).and("ReceiverStatus").is(1);
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        var data=inviteNewRecordRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                where,
                ShareRecordDto.class,sort,null);
        return new BizResult(data);
    }

    /**
     * 获取分享和核销的数量
     * @param request
     * @return
     */
    public BizResult<RecordCountDto> getShareRecordCount(ShareRecordCountRequest request){
        var data=new RecordCountDto();
        var where=Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(request.getActivityId())
                .and("SharerId").is(LoginUtil.getUserId()).and("ReceiverStatus").is(1);
        data.setShareCount(inviteNewRecordRepository.count(where));
        where=Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(request.getActivityId())
                .and("SharerId").is(LoginUtil.getUserId()).and("ReceiverStatus").is(1).and("HasUse").is(true);
        data.setUseCount(inviteNewRecordRepository.count(where));
        return new BizResult<>(data);
    }

    /**
     * 券核销推送
     * @param request
     * @return
     */
    public BizResult useCoupon(UseCouponRequest request) {
        var record = inviteNewRecordRepository.getRecordByVCode(request.MallID, request.VCode);
        if (record == null) {
            return new BizResult(0, "为查询到领取记录");
        }
        var activity = inviteNewActivityRepository.getActivity(record.getActivityId(), record.getMallid());
        if (activity == null) {
            return new BizResult<>(0, "活动不存在");
        }
        if(activity.getStatus()!=1){
            return new BizResult<>(0, "活动已结束");
        }
        var activityCoupon = inviteNewActivityCouponRepository.getCoupon(record.getActivityId(), record.getActivityCouponId(), record.getMallid());
        if (activityCoupon == null) {
            return new BizResult<>(0, "商户券不存在");
        }
        if(activityCoupon.getStatus()!=1){
            return new BizResult<>(0,"商户券已结束");
        }
        var recordData=inviteNewRecordRepository.updateUseInfo(record.getId(), LocalDateTimeUtil.parse(request.OperatorTime, DateTimeFormatter.ISO_OFFSET_DATE_TIME));
        if(recordData.getSharerId()>0&&recordData.isHasUse()){
            asyncService.asyncDo(() -> {
                writeOffReward(recordData.getSharerId(),recordData.getActivityId(),recordData.getMallid());
            });
        }
        return new BizResult();
    }

    /**
     * 分享奖励
     * @return
     */
    @Async
    public BizResult writeOffReward(long userId,long activityId,long mallId){
        var activity=inviteNewActivityRepository.getActivity(activityId,mallId);
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getWriteOffReward()==null||(!activity.getWriteOffReward().isHasRewardBonus()&&!activity.getWriteOffReward().isHasRewardCoupon()
                &&!activity.getWriteOffReward().isHasRewardGame())){
            return new BizResult(0,"没有配置奖励");
        }
        var rewardRecord=ModelConverterUtil.toVo(activity.getWriteOffReward(), InviteNewRewardRecord.class);
        rewardRecord.setActivityId(activity.getId());
        rewardRecord.setUserId(userId);
        rewardRecord.setType(2);
        rewardRecord.setMallid(mallId);
        rewardRecord.setCreateTime(LocalDateTime.now());
        rewardRecord.setUpdateTime(LocalDateTime.now());
        //region 判断上线
        if(activity.getWriteOffReward().getRewardUpperLimit()!=null&&!activity.getWriteOffReward().getRewardUpperLimit().equals(0L)){
            var activityRewardCount=inviteNewRewardRecordRepository.getRewardRecordCountByActivityId(mallId,activityId,
                    2,userId);
            if(Long.compare(activity.getWriteOffReward().getRewardUpperLimit(),activityRewardCount)<=0){
                rewardRecord.setIsDel(true);
                rewardRecord.setRemarks("分享奖励已达上线");
                rewardRecord= inviteNewRewardRecordRepository.insert(rewardRecord);
                return new BizResult(0,"分享奖励已达上线");
            }
        }
        //endregion
        var records=inviteNewRecordRepository.getRecordOrderByUseTime(mallId,activityId,userId,activity.getWriteOffReward().getCount());
        if(records.size()<activity.getWriteOffReward().getCount()){
            return new BizResult(0,"邀请人数不够");
        }
        rewardRecord= inviteNewRewardRecordRepository.saveEntity(rewardRecord);
        inviteNewRecordRepository.updateWriteOffRewardId(mallId,records.stream().map(x->x.getId()).collect(Collectors.toList()), rewardRecord.getId());
        sendReward(rewardRecord,activity);
        return new BizResult();
    }

    //region  重发奖励

    /**
     * 重发奖励
     * @param request
     * @return
     */
    public BizResult reissueRewards(IdRequest request){
        var activity=inviteNewActivityRepository.getActivity(request.getId(),request.getMallID());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        if(activity.getReceiveReward()==null||
                (!activity.getReceiveReward().isHasRewardBonus()&&!activity.getReceiveReward().isHasRewardCoupon()&&!activity.getReceiveReward().isHasRewardGame())
        ){
            return new BizResult(0,"没有配置奖励");
        }
        var rewardRecords=inviteNewRewardRecordRepository.getRewardRecords(request.getMallID(),request.getId(),1);
        asyncService.asyncDo(()->{
            for (InviteNewRewardRecord rewardRecord:rewardRecords)
            {
                rewardRecord=rewardRecord.CreateEntity(true);
                if(rewardRecord.getIsDel()){
                    rewardRecord.setDel(false);
                    //region 判断shang
                    if(activity.getReceiveReward().getRewardUpperLimit()!=null&&!activity.getReceiveReward().getRewardUpperLimit().equals(0L)){
                        var activityRewardCount=inviteNewRewardRecordRepository.getRewardRecordCountByActivityId(rewardRecord.getMallid(),rewardRecord.getActivityId(),
                                1,rewardRecord.getUserId());
                        if(Long.compare(activity.getReceiveReward().getRewardUpperLimit(),activityRewardCount)<=0){
                            rewardRecord= inviteNewRewardRecordRepository.updateRewardRecord(rewardRecord.getId(),true,"分享奖励已达上线");
                            continue;
                        }
                    }
                    //endregion
                    var records=inviteNewRecordRepository.getRecordOrderByReceiveTime(rewardRecord.getMallid(),
                            rewardRecord.getActivityId(),rewardRecord.getUserId(),
                            activity.getReceiveReward().getCount(),rewardRecord.getCreateTime());
                    if(records.size()<activity.getReceiveReward().getCount()){
                        rewardRecord= inviteNewRewardRecordRepository.updateRewardRecord(rewardRecord.getId(),true,"邀请人数不够");
                        continue;
                    }
                    rewardRecord= inviteNewRewardRecordRepository.updateRewardRecord(rewardRecord.getId(),false,"触发重发");
                    inviteNewRecordRepository.updateReceiveRewardId(request.getMallID(),records.stream().map(x->x.getId()).collect(Collectors.toList()), rewardRecord.getId());
                    sendReward(rewardRecord,activity);
                }
            }
        });
        return new BizResult();
    }
    //endregion
    //endregion

    //region 存储用户运动数据和经纬度
    @Autowired
    private LiteAppClient liteAppClient;
    @Autowired
    private GreenWeChatDataRepository greenWeChatDataRepository;

    /**
     * 存储用户运动数据和经纬度
     * @param request
     * @return
     */
    public BizResult bindWeChatData(BindWeChatDataRequest request) {
        //region 获取微信步数
        var decryptRes = liteAppClient.DecryptWeChatData(new DecryptWeChatDataRequest() {{
            setMallId(request.getMallID());
            setAppId(request.getAppId());
            setCode(request.getCode());
            setEncryptedData(request.getEncryptedData());
            setIv(request.getIv());

        }});
        if (decryptRes.getCode() != 1) {
            return new BizResult(decryptRes.getCode(), decryptRes.getMessage());
        }
        var data = decryptRes.getData().convert(StepInfoListResponse.class);
        //endregion
        GreenWeChatData greenWeChatData = new GreenWeChatData();
        greenWeChatData.setUserId(LoginUtil.getUserId());
        greenWeChatData.setGroupId(getGroupIdByMallId(request.getMallID()));
        greenWeChatData.setLatitude(request.getLatitude());
        greenWeChatData.setLongitude(request.getLongitude());
        greenWeChatData.setUpdateTime(LocalDateTime.now());
        if (!CollectionUtils.isEmpty(data.getStepInfoList())) {
            greenWeChatData.setStep(data.getStepInfoList().get(data.getStepInfoList().size()-1).getStep());
        }
        greenWeChatData=greenWeChatDataRepository.findAndModify(greenWeChatData);
        if(greenWeChatData!=null){
            return new BizResult();
        }else {
            return new BizResult(0,"绑定微信数据失败");
        }
    }

    /**
     * 获取用户运动数据和经纬度，用户昵称等
     * @return
     */
    public BizResult<WeChatDataDto> getWeChatData(GetWeChatDataRequest request){
        //获取用户
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),0, request.getCardNo(),  request.getMobile()));
        if(cardRes.getCode()!=1){
             return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        //endregion
        var groupId=getGroupIdByMallId(request.getMallID());
        var weChatData=greenWeChatDataRepository.getWeChatData(groupId,cardRes.getData().getUID());
        var greenUser=getGreenUser(groupId,request.getMallID(),cardRes.getData().getUID(),true);
        WeChatDataDto result=new WeChatDataDto();
        result.setGreenIntegral(greenUser!=null?greenUser.getUsableIntegral():0);
        result.setIntegral(cardRes.getData().getBonus());
        if(weChatData!=null){
            result.setStep(weChatData.getStep());
            result.setLatitude(weChatData.getLatitude());
            result.setLongitude(weChatData.getLongitude());
        }
        return  new BizResult(result);
    }

    /**
     * 变更绿心
     * @param request
     * @return
     */
    public  BizResult   modifyGreenIntegral(ModifyGreenIntegralRequest request){
        //获取用户
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),0, request.getCardNo(),  request.getMobile()));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        //endregion
        //region 扣减积分
        request.setRefPrefix(StringUtils.isEmpty(request.getRefPrefix())?"third_":request.getRefPrefix());
        GreenIntegralChangeRecord greenIntegralChangeRecord=GreenIntegralChangeRecord.CreateEntity(GreenIntegralChangeRecord.class);
        greenIntegralChangeRecord.setMallid(request.getMallID());
         greenIntegralChangeRecord.setUserId(cardRes.getData().getUID());
        greenIntegralChangeRecord.setType(request.getType());
        greenIntegralChangeRecord.setIntegral(request.getIntegral());
        greenIntegralChangeRecord.setRefId(request.getRefPrefix()+request.getRefId());
        greenIntegralChangeRecord.setReason(request.getReason());
        greenIntegralChangeRecord.setCardNo(cardRes.getData().getCardNo());
        greenIntegralChangeRecord.setMobile(cardRes.getData().getMobile());
        if(request.getType()== IntegralChangeTypeEnum.Manual_adjustment.getCode()){
            if(request.getOperatorID()==null||request.getOperatorID().longValue()<=0){
                return new BizResult(0,"参数异常");
            }
            greenIntegralChangeRecord.setManualOperate(new OperateLog(request.getOperatorID().longValue(),request.getOperatorName(),LocalDateTime.now(),request.getReason()));
            greenIntegralChangeRecord.setRemarks(request.getReason());
            greenIntegralChangeRecord.setReason("手动调整");
        }
        var reduceGreenIntegralRes=modifyGreenIntegral(greenIntegralChangeRecord);
        if(!reduceGreenIntegralRes.getT1()){
            return new BizResult<>(0,reduceGreenIntegralRes.getT2());
        }
        return  new BizResult();
        //endregion
    }

    /**
     * 当前可用绿心
     * @return
     */
    public BizResult<UsableGreenIntegralDto>  getUsableGreenIntegral(GetWeChatDataRequest request){
        //获取用户
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.getMallID(),0, request.getCardNo(),  request.getMobile()));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        //endregion
        var groupId=getGroupIdByMallId(request.getMallID());
        var greenUser=getGreenUser(groupId,request.getMallID(),cardRes.getData().getUID(),true);
        UsableGreenIntegralDto result=new UsableGreenIntegralDto();
        result.setGreenIntegral(greenUser!=null?greenUser.getUsableIntegral():0);
        return  new BizResult(result);
    }
    //endregion

    //region 车场数据推送给绿喵
    @Autowired
    private ThirdApi thirdApi;
    public BizResult pushLvMiaoParking(MQPayParkFeeRequest request){
        if(request.UID==null||request.UID<=0){
            return new BizResult(1,"用户id不存在");
        }
        if(!StringUtils.isEmpty(request.Barcode)){
            return new BizResult(1,"无牌车");
        }
        var cardRes=clientUser.getMallCard(new GetMallCardRequest(request.MallID,request.UID, "",""));
        if(cardRes.getCode()!=1){
            return new BizResult(cardRes.getCode(),cardRes.getMessage());
        }
        if(StringUtils.isEmpty(request.PlateNo)){
            return new BizResult(1,"车牌号为空");
        }
        if(request.PlateNo.length()==8){
            List<String> arr = new ArrayList<>() {{
                add(cardRes.getData().getCardNo());
                add(request.gettime().format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
                add(request.OrderTradeNo);
            }};
            var thirdResult = thirdApi.AnyMallCard(new AnyRequest("LvMiaoParking", arr, request.MallID==10008?10764:request.MallID));
            if(thirdResult.getCode()!=1){
               return new BizResult(1,thirdResult.getMessage());
            }
            return new BizResult();
        }else{
            return new BizResult(1,"不是新能源车牌");
        }
    }
    //endregion

    //region 员工领券
    /**
     * 领取券记录
     */
    @Autowired
    private EmployeeReceiveCouponRecordRepository employeeReceiveCouponRecordRepository;
    /**
     * 员工
     */
    @Autowired
    private EmployeeRepository employeeRepository;

    @Autowired
    private MqSendService mqSendService;
    /**
     * 领取券
     * @return
     */
    public  BizResult receiveCouponByEmployee(EmployeeReceiveCouponRequest request) {
        var hasDeal = redisTemplate.
                getLock("XTDEmployeeReceiveCoupon:" + request.getMallID() + "_" + request.getWorkNumber(), request.getWorkNumber(), 1000 * 60 * 1L);
        if (!hasDeal) {
            return new BizResult(0, "操作频繁，请稍后再试");
        }
        try {
            //region 验证是否被领取过
            var exist = employeeReceiveCouponRecordRepository.exists(request.getMallID(), request.getWorkNumber());
            if (exist) {
                return new BizResult(2, "已被领取");
            }
            //endregion
            //region 验证员工号，跟身份证后六位对不对
            var employee = employeeRepository.getEmployee(request.getMallID(), request.getWorkNumber());
            if (employee == null) {
                return new BizResult(3, "员工不存在");
            }
            if (!employee.getIdCardLastSixDigits().equalsIgnoreCase(request.getIdCardLastSixDigits())) {
                return new BizResult(4, "身份证后六位不正确");
            }
            //endregion
            //region 用户信息
            var user = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            //endregion
            //region 初始化数据
            EmployeeReceiveCouponRecord record = new EmployeeReceiveCouponRecord();
            record.setUserId(user.getUID());
            record.setMobile(user.getMobile());
            record.setMallid(request.getMallID());
            record.setWorkNumber(employee.getWorkNumber());
            record.setIdCardLastSixDigits(employee.getIdCardLastSixDigits());
            record.setCreateTime(LocalDateTime.now());
            record.setUpdateTime(LocalDateTime.now());
            record.setDel(false);
            record.setHasSuccess(false);
            employeeReceiveCouponRecordRepository.saveEntity(record);
            if (record.getId() <= 0) {
                return new BizResult(0, "未知的异常");
            }
            //endregion
            //region 推送ims
            Map<String, String> result = new HashMap<>();
            result.put("MallID", String.valueOf(record.getMallid()));
            result.put("UserID", String.valueOf(record.getUserId()));
            result.put("Mobile", String.valueOf(record.getMobile()));
            result.put("Time", DateTimeUtil.getLocalDateTimeToStr(record.getCreateTime(), "yyyy-MM-dd HH:mm:ss"));
            try {
                mqSendService.sendMessage("customtopic", "custom.xtd.employeeCoupon." + request.getMallID(), result);
                record = employeeReceiveCouponRecordRepository.updatePush(record.getId(), true, "推送数据成功：" + JsonUtil.obj2String(result));
            } catch (Exception ex) {
                record = employeeReceiveCouponRecordRepository.updatePush(record.getId(), false, "推送数据失败：" + JsonUtil.obj2String(result) + ",报错信息：" + ex.getMessage());
            }
            //endregion
            if (!record.isHasSuccess()) {
                return new BizResult(0, "领取失败");
            }
            return new BizResult();
        } catch (Exception ex) {
              throw ex;
        } finally {
            redisTemplate.remove("XTDEmployeeReceiveCoupon:" + request.getMallID() + "_" + request.getWorkNumber());
        }

    }
    //endregion

    //region 朗廷酒店会员

    /**
     * 给会员打标签
     */
    public BizResult<Boolean> addMemberTag(BaseUserIdRequest request){

        //UID查询会员信息
        request.setUserId(LoginUtil.getUserId());
        var memberInfo = getMallcard(request, true);
        if(memberInfo==null){
            return BizResultUtil.fail("会员信息不存在");
        }
        //region 查询配置
        var extConfig = getExtConfig(request.getMallID(), "ltSwitchMallList");
        if (StringUtils.isEmpty(extConfig)) {
            return BizResultUtil.fail(-2, "该商场未开通此功能");
        }
        List<LTSwitchMallListConfigDTO> mallConfigList = JsonUtil.json2ObjectList(extConfig, LTSwitchMallListConfigDTO.class);
        if(CollectionUtils.isEmpty(mallConfigList)){
            return BizResultUtil.fail(-2, "该商场未开通此功能");
        }
        //endregion
        LTSwitchMallListConfigDTO mallConfig = mallConfigList.stream().filter(x->x.getMallId()==request.getMallID()).findFirst().orElse(null);
        if(mallConfig == null){
            return BizResultUtil.fail(-2, "该商场未开通此功能");
        }
        if(mallConfig.getTagId() != null && mallConfig.getTagId() > 0){
            var addTagResult = clientuser.addMemberTag(new AddMemberTagRequest() {{
                setMallID(request.getMallID());
                setMobile(memberInfo.getMobile());
                setRemark("朗廷卓逸会");
                setMemberTagIDList(new ArrayList<>() {
                    {
                        add(mallConfig.getTagId());
                    }
                });
            }});
            addTagResult.success();
        }

        return BizResultUtil.success(true);
    }


    /**
     * 查询朗廷会员信息
     */
    public BizResult<QueryLTMemberInfoResponse> queryLTMemberInfo(QueryLTMemberInfoRequest request){

        if(StringUtils.isEmpty(request.getLtToken())){
            return BizResultUtil.fail("参数异常");
        }
        request.setUserId(LoginUtil.getUserId());
        //UID查询会员信息
        var memberInfo = getMallcard(request, true);
        if(memberInfo==null){
            return BizResultUtil.fail("会员信息不存在");
        }
        //Token 查询朗廷会员接口
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(request.getLtToken());
            }});
            setMallID(request.getMallID());
            setMethod("QueryMemberInfoByToken");
        }});

        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }

        var infoResponse = resp.getFormatData(QueryLTMemberInfoResponse.class);

        if (infoResponse != null) {
            return BizResultUtil.success(infoResponse);
        }

        throw new BizException(0, "未查询到会员信息");

    }


    /**
     * 查询MallCoo会员是否参加过朗廷活动
     * MallCoo 会员身份调用朗廷接口查询
     */
    public BizResult<Boolean> queryMemberHasJoinActivity(QueryMemberHasJoinActivityRequest request){

        if(StringUtils.isEmpty(request.getActivityId())){
            return BizResultUtil.fail("参数异常");
        }
        //UID查询会员信息
        request.setUserId(LoginUtil.getUserId());
        var memberInfo = getMallcard(request, true);
        if(memberInfo==null){
            return BizResultUtil.fail("会员信息不存在");
        }
        //XTD 会员卡号、会员手机号 查询朗廷接口
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(request.getActivityId());
                add(memberInfo.getCardNo());
                add(memberInfo.getMobile());
            }});
            setMallID(request.getMallID());
            setMethod("QueryMemberHasJoinActivity");
        }});
        if(resp.getCode()==1 && StringUtils.isNotEmpty(resp.getData())){

            if(resp.getData().toLowerCase().equals("true")){
                return BizResultUtil.success(true);
            }
            return BizResultUtil.success(false);
        }
        return BizResultUtil.fail(resp.getMessage());
    }


    /**
     * 同步朗廷会员等级信息 到 新天地
     */
    public BizResult<Boolean> syncMemberToXTD(SyncMemberInfoRequest request){

        if(StringUtils.isEmpty(request.getLtToken()) || StringUtils.isEmpty(request.getActivityId())){
            return BizResultUtil.fail("参数异常");
        }

        //region 查询配置
        var extConfig = getExtConfig(request.getMallID(), "iTiandi_Brilliant_MemberConfig");
        if (StringUtils.isEmpty(extConfig)) {
            return BizResultUtil.fail(-2, "该商场未开通此功能");
        }
        var memberConfigDTO = JsonUtil.string2Obj(extConfig, iTiandiBrilliantMemberConfigDTO.class);
        if(memberConfigDTO == null || CollectionUtils.isEmpty(memberConfigDTO.getCardMapping())){
            return BizResultUtil.fail(-2, "该商场未开通此功能");
        }
        //endregion

        //region UID查询会员信息
        request.setUserId(LoginUtil.getUserId());
        var memberInfo = getMallcard(request, true);
        if(memberInfo == null){
            return BizResultUtil.fail(-1,"会员信息不存在");
        }
        //endregion

        //region 查询是否参与过活动
//        Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(request.getActivityId());
        Criteria whereRecord = Criteria.where("ActivityId").is(request.getActivityId());
        whereRecord.andOperator(new Criteria().orOperator(Criteria.where("UserId").is(request.getUserId())), Criteria.where("Mobile").is(memberInfo.getMobile()));
        var record = memberRecordRepository.queryOne(whereRecord);
        if(record != null){
            return BizResultUtil.fail(-1,"会员已参与活动");
        }
        //endregion

        //region 查询朗廷会员接口
        var resp = thirdApi.AnyMallCard(new AnyRequest() {{
            setArgs(new ArrayList<>() {{
                add(request.getLtToken());
            }});
            setMallID(request.getMallID());
            setMethod("QueryMemberInfoByToken");
        }});

        if (resp.getCode() != 1 || resp.getData() == null) {
            throw new BizException(0, resp.getMessage());
        }
        var infoResponse = resp.getFormatData(QueryLTMemberInfoResponse.class);
        if (infoResponse == null) {
            return BizResultUtil.fail("未查询到朗廷会员信息");
        }
        //endregion
        //比较朗廷会员手机号和XTD会员手机号
        if(StringUtils.isEmpty(infoResponse.getMemberMobile()) || StringUtils.isEmpty(memberInfo.getMobile()) || !infoResponse.getMemberMobile().equals(memberInfo.getMobile())){
            return BizResultUtil.fail( 10003,"会员手机号不匹配，请核对后参与");
        }

        var ltCardInfo = memberConfigDTO.getCardMapping().stream().filter(x -> x.getLYLevel().equals(infoResponse.getMemberLevel())).findFirst().orElse(null);
        if(ltCardInfo == null || StringUtils.isEmpty(ltCardInfo.getCardLevel())) {
            return BizResultUtil.fail("未查询到朗廷会员卡映射信息");
        }
        if(ltCardInfo.getIsSync().equals("0")){
            return BizResultUtil.fail("当前卡级不支持自动升级");
        }
        //比较朗廷会员卡级和XTD会员卡级
        if(Integer.valueOf(ltCardInfo.getCardLevel()) < memberInfo.getCardLevel()  ){
            return BizResultUtil.fail(10001, "当前卡级无需自动升级");
        }

        if(Integer.valueOf(ltCardInfo.getCardLevel()) == memberInfo.getCardLevel()  ){
            return BizResultUtil.fail(10002, "当前卡级无需自动升级");
        }

        //region 查询XTD会员卡级配置
        var cardListResult = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if(cardListResult.getCode() != 1 || CollectionUtils.isEmpty(cardListResult.getData())){
            return BizResultUtil.fail("获取商场会员卡配置异常");
        }
        var cardConfig = cardListResult.getData().stream().filter(x -> x.getCardLevel().equals(Integer.valueOf(ltCardInfo.getCardLevel()))).findFirst().orElse(null);
        if(cardConfig == null){
            return BizResultUtil.fail("未查询到指定卡级信息");
        }
        //endregion

        //region 记录表
        XTDBrilliantMemberRecord order = XTDBrilliantMemberRecord.CreateEntity(XTDBrilliantMemberRecord.class);
        var orderNo = autoIncrementedStringRepository.getNextCode(""+request.getMallID(), request.getMallID(), XTDBrilliantMemberRecord.class.getName(),
                "RecordNo", 0L, "0000000000");
        var log = new ConciseOperateLog(memberInfo.getUID(), memberInfo.getMobile(), LocalDateTime.now(), "参与活动，同步会员");
        operateLogRepository.save(request.getMallID(), orderNo, XTDBrilliantMemberRecord.class.getName(), log);

        order.setRecordNo(orderNo);
        order.setMallid(request.getMallID());
        order.setType(1);
        order.setActivityId(request.getActivityId());
        order.setUserId(memberInfo.getUID());
        order.setMobile(memberInfo.getMobile());
        order.setCardNo(memberInfo.getCardNo());
        order.setCardTypeId(Long.valueOf(memberInfo.getCardTypeID()));
        order.setCardLevel(memberInfo.getCardLevel());
        order.setCardTitle(memberInfo.getCardTitle());

        order.setCardLevelAfter(cardConfig.getCardLevel());
        order.setCardTypeIdAfter(cardConfig.getId());
        order.setCardTitleAfter(cardConfig.getTitle());
        order.setUpdateCardLevel(false);

        order.setMemberId(infoResponse.getMemberId());
        order.setMemberMobile(infoResponse.getMemberMobile());
        order.setMemberLevel(infoResponse.getMemberLevel());
        order.setMemberName(infoResponse.getMemberName());

        memberRecordRepository.saveEntity(order);
        //endregion

        //region 更新会员卡等级
        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
        updateMallCardRequest.setMallId(request.getMallID());
        updateMallCardRequest.setuId(memberInfo.getUID());
        updateMallCardRequest.setDesc("定制获取朗廷卡等级并更新新天地线上卡级信息");
        Map<String, String> map = new HashMap<>();
        map.put("MemberCardConfigID", String.valueOf(cardConfig.getId()));
        map.put("GraderecordRemark", "定制功能：同步朗廷卡等级信息");
        updateMallCardRequest.setUpdateDic(map);
        var updateCardRes = clientUser.updateMallCard(updateMallCardRequest);
        if (updateCardRes.getCode() != 1) {
            var log1 = new ConciseOperateLog(memberInfo.getUID(), memberInfo.getMobile(), LocalDateTime.now(), String.format("更新卡级失败：%s", updateCardRes.getMessage()));
            operateLogRepository.save(request.getMallID(), orderNo, XTDBrilliantMemberRecord.class.getName(), log1);

            throw new BizException(updateCardRes.getCode(), updateCardRes.getMessage());
        }
        //endregion

        var log2 = new ConciseOperateLog(memberInfo.getUID(), memberInfo.getMobile(), LocalDateTime.now(), "更新卡级成功");
        operateLogRepository.save(request.getMallID(), orderNo, XTDBrilliantMemberRecord.class.getName(), log2);

        memberRecordRepository.updateSuccess(request.getMallID(), orderNo);
        return BizResultUtil.success(true);
    }


    /**
     * Service API
     * 开发平台接口
     * 朗廷来查询朗廷会员是否参加过活动
     */
    public BizResult<Boolean> getMemberHasJoinActivity(GetMemberHasJoinActivityRequest request){
        if(StringUtils.isEmpty(request.getActivityId()) && StringUtils.isEmpty(request.getMobile())){
            return BizResultUtil.fail("参数异常");
        }

        //查询会员信息
        Long userId = 0L;
        var cardRes = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), 0, "", request.getMobile()));
//        if (cardRes.getCode() != 1 || cardRes.getData() == null) {
//            return BizResultUtil.success(false);
//        }
        if(cardRes.getCode() == 1 && cardRes.getData() != null){
            userId = cardRes.getData().getUID();
        }

//        Criteria whereRecord = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ActivityId").is(request.getActivityId());
        Criteria whereRecord = Criteria.where("ActivityId").is(request.getActivityId());
        if(userId == 0){
            whereRecord.andOperator(Criteria.where("Mobile").is(request.getMobile()));
        }else{
            whereRecord.andOperator(new Criteria().orOperator(Criteria.where("UserId").is(cardRes.getData().getUID()), Criteria.where("Mobile").is(request.getMobile())));
        }
        var record = memberRecordRepository.queryOne(whereRecord);

        if(record == null){
            return BizResultUtil.success(false);
        }
        return BizResultUtil.success(true);
    }


    //endregion

    //region 会籍

    @Autowired
    private XTDHJAuditRecordRepository xtdhjAuditRecordRepository;

    /**
     * 会籍信息查询
     * @param request
     * @return
     */
    public BizResult<MemberHjProjectDto> getMemberHjProject(GetMemberHjProjectRequest request) throws JsonProcessingException {
        //region 根据userId获取会员信息
        var cardRes = clientUser.getMallCard(new GetMallCardRequest() {
            {
                setUserID(request.getUserId());
                setMallID(request.getMallId());
            }
        });
        if (cardRes.getCode() != 1) {
            return new BizResult<>(cardRes.getCode(), cardRes.getMessage());
        }
        //endregion
        var thirdRes=thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallId());
                setMethod("GetMemberHjProject");
                setArgs(Arrays.asList(cardRes.getData().getRefID()));
            }
        });
        if(thirdRes.getCode()==1){
            ObjectMapper objectMapper = new ObjectMapper();
            return  new BizResult<>(objectMapper.readValue(thirdRes.getData(), MemberHjProjectDto.class));
        }
        return new BizResult<>(thirdRes.getCode(),thirdRes.getMessage());
    }

    /**
     * 修改会籍
     * @param request
     * @return
     */
    public BizResult updateMemberHjProject(@RequestBody UpdateMemberHjProjectRequest request) throws JsonProcessingException {
        //region 获取集团数据
        GetGroupMallRequest getGroupMallRequest = new GetGroupMallRequest();
        getGroupMallRequest.setMallId(request.getMallID());
        var groupMallListRes = mallClient.GetGroupMallList(getGroupMallRequest);
        if (groupMallListRes.getCode() != 1 || groupMallListRes.getData() == null || CollectionUtils.isEmpty(groupMallListRes.getData().getList())) {
            throw new BizException(0, "未获取到同集团下的所有商场" + groupMallListRes.getMessage());
        }
        var hjMallInfo = groupMallListRes.getData().getList().stream().filter(x -> x.getMallId() == request.getHjMallId()).findFirst().orElse(null);
        if (hjMallInfo == null) {
            throw new BizException(0, "获取商场信息失败");
        }
        //endregion
        //region 获取会籍信息
        var mallCard = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));

        MemberHjProjectDto memberHjProject = new MemberHjProjectDto();
        var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {
            {
                setMallID(request.getMallID());
                setMethod("GetMemberHjProject");
                setArgs(Arrays.asList(mallCard.getRefID()));
            }
        });
        if (thirdRes.getCode() == 1) {
            ObjectMapper objectMapper = new ObjectMapper();
            memberHjProject = objectMapper.readValue(thirdRes.getData(), MemberHjProjectDto.class);
            if (memberHjProject.getHjMallId() != null && memberHjProject.getHjMallId().equals(request.getHjMallId())) {
                return new BizResult(1, "跟原会籍一样不需要调整");
            }
        }
        //endregion
        //region 会籍每3年限修改1次
        var auditRecord = xtdhjAuditRecordRepository.getRecord(hjMallInfo.getGroupId(), LoginUtil.getUserId());
        if (auditRecord!=null&&auditRecord.getApplyTime().plusYears(3).isAfter(LocalDateTime.now())) {
            throw new BizException(0, "会籍每3年限修改1次");
        }
        //endregion
        //region 获取会员信息
        var user = getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //endregion
        HJAuditRecord record = new HJAuditRecord();
        defaultVal(record);
        record.setApplyTime(LocalDateTime.now());
        record.setUserId(mallCard.getUID());
        record.setGroupId(hjMallInfo.getGroupId());
        record.setCardCode(mallCard.getCardCode());
        record.setCardLevel(mallCard.getCardLevel());
        record.setCardTypeId(mallCard.getCardTypeID());
        record.setCardTitle(mallCard.getCardTitle());
        record.setNickName(user.getNickName());
        record.setMobile(user.getMobile());
        record.setMallid(request.getMallID());
        record.setHjMallId(hjMallInfo.getMallId());
        record.setHjMallName(hjMallInfo.getMallName());
        record.setAuditStatus(0);
        record.setOriginalHJMallId(memberHjProject.getHjMallId());
        if (record.getOriginalHJMallId() != null) {
            var originalHJMallId = groupMallListRes.getData().getList().stream().filter(x -> x.getMallId() == record.getOriginalHJMallId()).findFirst().orElse(null);
            if (originalHJMallId != null) {
                record.setOriginalHJMallName(originalHJMallId.getMallName());
            }
        }
        xtdhjAuditRecordRepository.saveEntity(record);
        return new BizResult();
    }
    @Autowired
    private XTDBindCarRepository xtdBindCarRepository;
    /**
     * 获取绑定车牌
     * @param request
     * @return
     */
    public  BizResult<List<VipBindCardDto>> getVipBindCard(GetVipBindCardRequest request){
        var getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallid(request.getMallId());
        var mallRes = mallClient.GetMallInfo(getMallInfoRequest);
        if (mallRes.getCode() != 1) {
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }
        long groupId = mallRes.getData().GroupID;
        var criteria=Criteria.where("GroupId").is(groupId).and("UserId")
                .is(request.getUserId()).and("IsBind").is(true);
        var list=xtdBindCarRepository.query(new Query(criteria));
        return new BizResult<>(ModelConverterUtil.toVos(list, VipBindCardDto.class));
    }


    /**
     * 等级变更事件
     * @param request
     * @return
     */
    public BizResult mqGradeChange(@RequestBody MQGradeChangeRequest request) {
        if(request.getCardTypeAfterID()==request.getCardTypeBeforeID()){
            return  new BizResult(1,"卡等级未变更，无需处理");
        }
        var criteria=Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
        var bindCar=xtdBindCarRepository.queryOne(criteria);
        if(bindCar==null){
             return  new BizResult(1,"无需处理");
        }
        //region 获取卡等级配置
        var extConfig = customExtConfigClient.
                GetMallExtentionConfig(new GetMallExtentionConfigRequest("XTD_BindCar_Card_Config",12152L));
        ObjectMapper mapper = new ObjectMapper();
        var cardCode="";
        try {
            var cardConfig= mapper.readValue(extConfig.getData().getConfigValue(), new TypeReference<Map<String, String>>() {
            });
            cardCode=cardConfig.get("CardCode");
        } catch (Exception e) {
            throw new BizException(0, "功能异常");
        }
        //endregion
        //region 获取卡等级Code
        var mallSettingRes=clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallId()));
        List<MemberCardConfigModel> mallSetting= new ArrayList<>();
        if(mallSettingRes.getCode()==1&& !CollectionUtils.isEmpty(mallSettingRes.getData())){
            mallSetting=mallSettingRes.getData();
        }
        var beforeCardGrade=mallSetting.stream().filter(x->x.getId()==request.getCardTypeBeforeID()).findFirst().orElse(null);
        if(beforeCardGrade!=null){
              if(!beforeCardGrade.getCode().equals(cardCode)){
                  return  new BizResult(1,"不是从黑金卡降级无需处理");
              }
        }else{
            return  new BizResult(1,"数据异常未获取到卡等级变更之前的卡配置");
        }
        var cardGrade=mallSetting.stream().filter(x->x.getId()==request.getCardTypeAfterID()).findFirst().orElse(null);
        if(cardGrade==null){
            return  new BizResult(1,"数据异常未获取到卡等级变更之后的卡配置");
        }
        //region 获取集团ID（通过商场ID）
        var getMallInfoRequest = new GetMallInfoRequest();
        getMallInfoRequest.setMallid(request.getMallId());
        var mallRes = mallClient.GetMallInfo(getMallInfoRequest);
        if (mallRes.getCode() != 1) {
            throw new BizException(mallRes.getCode(), mallRes.getMessage());
        }
        long groupId = mallRes.getData().GroupID;
        //endregion
        var updateCriteria=Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
        xtdBindCarRepository.updateBatchUnBind(groupId,request.getUserId(),request.getMallId());
        return new BizResult();
        //endregion
    }
    //endregion

    //region 内容配置

    /**
     * 根据 id 获取内容配置详情（C 端：仅启用且未删除）
     *
     * @param request 入参（MallID + id）
     * @return 内容配置详情
     */
    public BizResult<XTDContentConfigDto> getContentConfig(IdRequest request) {
        XTDContentConfig config = xtdContentConfigRepository.getConfigById(request.getId(), request.getMallID());
        if (config == null) {
            return new BizResult<>(0, "内容配置不存在");
        }
        return new BizResult<>(convertContentConfigToDto(config));
    }

    /**
     * 手动转换内容配置实体到 DTO，避免 ModelMapper 对嵌套集合(Module -> ModuleDto)的隐式映射异常
     *
     * @param config 内容配置实体
     * @return 内容配置 DTO
     */
    private XTDContentConfigDto convertContentConfigToDto(XTDContentConfig config) {
        if (config == null) {
            return null;
        }
        XTDContentConfigDto dto = new XTDContentConfigDto();
        dto.setId(config.getId());
        dto.setRank(config.getRank());
        dto.setFirstName(config.getFirstName());
        dto.setFirstImage(config.getFirstImage());
        dto.setDisplayType(config.getDisplayType());
        if (config.getModules() != null) {
            List<XTDContentConfigDto.ModuleDto> moduleDtos = config.getModules().stream()
                    .filter(Objects::nonNull)
                    .map(module -> {
                        XTDContentConfigDto.ModuleDto moduleDto = new XTDContentConfigDto.ModuleDto();
                        moduleDto.setId(module.getId());
                        moduleDto.setName(module.getName());
                        moduleDto.setImage(module.getImage());
                        return moduleDto;
                    })
                    .collect(Collectors.toList());
            dto.setModules(moduleDtos);
        }
        return dto;
    }

    //endregion

    //region 社区巴士配置
    private static final String COMMUNITY_BUS_CONFIG_CODE = "XTD_Community_Bus_Config";

    /**
     * 获取社区巴士配置（富文本），C端按商场查询
     *
     * @return 社区巴士富文本内容 JSON 字符串
     */
    public BizResult<String> getCommunityBusConfig(BaseMallIDRequest request) {
        var component = parkHomeCustomComponentRepository.getComponent(request.getMallID(), COMMUNITY_BUS_CONFIG_CODE);
        if (component == null) {
            return new BizResult<>("");
        } else {
            return new BizResult<>(component.getComponentContent());
        }
    }
    //endregion

    //region 商户定制

    @Autowired
    private com.jd.mallcoo.custom.core.repository.mongo.xtd.ShopExtraFieldRepository shopExtraFieldRepository;

    /**
     * 同步商户数据到ShopExtraField表
     * 从标准接口获取商户列表，已有的更新标准字段，没有的则新增
     * @param mallID 商场ID
     * @return 操作结果
     */
    public BizResult syncShopExtraField(long mallID) {
        // 本次同步批次号：upsert 时打标到商户记录，循环后未打标的即为上游已缺失
        long batchNo = System.currentTimeMillis();
        int pageIndex = 1;
        int pageSize = 100;
        while (true) {
            var request = new com.jd.mallcoo.custom.core.client.mall.dto.GetShopPageListRequest();
            request.MallID = mallID;
            request.PageIndex = pageIndex;
            request.PageSize = pageSize;
            var response = mallClient.GetShopPageList(request);
            if (!response.success() || response.getData() == null) {
                return new BizResult(0, "获取商户列表失败：" + response.getMessage());
            }
            var shopList = response.getData();
            if (shopList.isEmpty()) {
                break;
            }
            for (var shop : shopList) {
            var existing = shopExtraFieldRepository.getByShopId(shop.ShopID, mallID);
            if (existing != null) {
                // 已存在，更新标准字段
                Update update = new Update();
                update.set("ShopName", shop.ShopName);
                update.set("ShopCode", shop.ShopCode);
                update.set("PinYin", shop.PinYin);
                update.set("BlockID", shop.BlockID);
                update.set("BlockName", shop.BlockName);
                update.set("Address", shop.Address);
                update.set("BusinessHours", shop.BusinessHours);
                update.set("Phone", shop.Phone);
                update.set("TagList", shop.TagList);
                update.set("Desc", shop.Desc);
                update.set("CommercialTypeID", shop.CommercialTypeID);
                update.set("CommercialTypeName", shop.CommercialTypeName);
                update.set("SubCommercialTypeID", shop.SubCommercialTypeID);
                update.set("SubCommercialTypeName", shop.SubCommercialTypeName);
                update.set("HasGift", shop.HasGift);
                update.set("HasPromotion", shop.HasPromotion);
                update.set("HasActivity", shop.HasActivity);
                update.set("HasGroupon", shop.HasGroupon);
                update.set("HasDiscount", Boolean.TRUE.equals(shop.HasGift) || Boolean.TRUE.equals(shop.HasPromotion) || Boolean.TRUE.equals(shop.HasActivity) || Boolean.TRUE.equals(shop.HasGroupon));
                update.set("ShopType", shop.ShopType);
                update.set("Logo", shop.Logo);
                update.set("Photos", shop.Photos);
                update.set("Rank", shop.Rank);
                // 恢复已软删除的记录（上游商户重新上线时）
                update.set(DBConsts.IS_DEL, false);
                // 打标本轮同步存活（循环后未打标的即为上游已缺失）
                update.set("SyncBatch", batchNo);
                if (shop.ShopFloorList != null) {
                    var floors = new java.util.ArrayList<com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopFloor>();
                    for (var sf : shop.ShopFloorList) {
                        var floor = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopFloor();
                        floor.setFloorID(sf.FloorID);
                        floor.setFloorName(sf.FloorName);
                        floor.setDoorNo(sf.DoorNo);
                        floors.add(floor);
                    }
                    update.set("ShopFloorList", floors);
                }
                shopExtraFieldRepository.updateStandardFields(existing.getId(), update);
            } else {
                // 不存在，新增
                var entity = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopExtraField();
                entity.setMallid(mallID);
                entity.setShopId(shop.ShopID);
                entity.setShopName(shop.ShopName);
                entity.setShopCode(shop.ShopCode);
                entity.setPinYin(shop.PinYin);
                entity.setBlockID(shop.BlockID);
                entity.setBlockName(shop.BlockName);
                entity.setAddress(shop.Address);
                entity.setBusinessHours(shop.BusinessHours);
                entity.setPhone(shop.Phone);
                entity.setTagList(shop.TagList);
                entity.setDesc(shop.Desc);
                entity.setCommercialTypeID(shop.CommercialTypeID);
                entity.setCommercialTypeName(shop.CommercialTypeName);
                entity.setSubCommercialTypeID(shop.SubCommercialTypeID);
                entity.setSubCommercialTypeName(shop.SubCommercialTypeName);
                entity.setHasGift(shop.HasGift);
                entity.setHasPromotion(shop.HasPromotion);
                entity.setHasActivity(shop.HasActivity);
                entity.setHasGroupon(shop.HasGroupon);
                entity.setHasDiscount(
                        Boolean.TRUE.equals(shop.HasGift)
                                || Boolean.TRUE.equals(shop.HasPromotion) || Boolean.TRUE.equals(shop.HasActivity) || Boolean.TRUE.equals(shop.HasGroupon));
                entity.setShopType(shop.ShopType);
                entity.setLogo(shop.Logo);
                entity.setPhotos(shop.Photos);
                entity.setRank(shop.Rank);
                // 打标本轮同步存活（新增的也是本轮拉取到的，属于存活）
                entity.setSyncBatch(batchNo);
                if (shop.ShopFloorList != null) {
                    var floors = new java.util.ArrayList<com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopFloor>();
                    for (var sf : shop.ShopFloorList) {
                        var floor = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopFloor();
                        floor.setFloorID(sf.FloorID);
                        floor.setFloorName(sf.FloorName);
                        floor.setDoorNo(sf.DoorNo);
                        floors.add(floor);
                    }
                    entity.setShopFloorList(floors);
                }
                shopExtraFieldRepository.saveEntity(entity);
            }
        }
            if (shopList.size() < pageSize) {
                break;
            }
            pageIndex++;
        }
        // 循环结束后：未被本次批次号标记（即本轮未 upsert）的商户即为上游已冻结/删除，软删除
        shopExtraFieldRepository.softDeleteUnmarked(mallID, batchNo);
        return new BizResult();
    }

    @Autowired
    private com.jd.mallcoo.custom.core.repository.mongo.xtd.ShopCategoryRepository shopCategoryRepository;

    /**
     * 同步一级业态分类到 XTDShopCategory 表
     * 1. 写入/更新 CategoryID=0 的"全部"汇总项（商户总数）
     * 2. 遍历 GetMallCategoryList，逐个写入各业态及其商户数量
     * 3. 循环结束后软删除未打标的分类（上游已删除）
     */
    public BizResult syncShopCategory(long mallID) {
        long batchNo = System.currentTimeMillis();
        var cateRequest = new com.jd.mallcoo.custom.core.client.mall.dto.GetMallCateListRequest();
        cateRequest.MallID = mallID;
        var cateResp = mallClient.GetMallCategoryList(cateRequest);
        if (cateResp == null || cateResp.getCode() != 1) {
            return new BizResult(0, cateResp == null ? "获取业态列表失败" : cateResp.getMessage());
        }
        var categoryList = cateResp.getData();
        if (categoryList == null || categoryList.isEmpty()) {
            return new BizResult();
        }
        // 写入"全部"汇总项（CategoryID=0）
        long totalCount = shopExtraFieldRepository.count(
                Criteria.where(DBConsts.MAll_ID).is(mallID).and(DBConsts.IS_DEL).ne(true));
        var existingAll = shopCategoryRepository.getByCategoryID(mallID, 0);
        if (existingAll != null) {
            shopCategoryRepository.updateSyncFields(existingAll.getId(), "全部", totalCount, batchNo);
        } else {
            var all = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopCategory();
            all.setMallid(mallID);
            all.setCategoryID(0);
            all.setCategoryName("全部");
            all.setShopCount(totalCount);
            all.setSyncBatch(batchNo);
            shopCategoryRepository.saveEntity(all);
        }
        // 遍历各一级业态
        for (var category : categoryList) {
            long shopCount = shopExtraFieldRepository.count(
                    Criteria.where(DBConsts.MAll_ID).is(mallID)
                            .and(DBConsts.IS_DEL).ne(true)
                            .and("CommercialTypeID").is(category.Code));
            var existing = shopCategoryRepository.getByCategoryID(mallID, category.Code);
            if (existing != null) {
                shopCategoryRepository.updateSyncFields(existing.getId(), category.Name, shopCount, batchNo);
            } else {
                var entity = new com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop.ShopCategory();
                entity.setMallid(mallID);
                entity.setCategoryID(category.Code);
                entity.setCategoryName(category.Name);
                entity.setShopCount(shopCount);
                entity.setSyncBatch(batchNo);
                shopCategoryRepository.saveEntity(entity);
            }
        }
        // 软删除未打标的分类
        shopCategoryRepository.softDeleteUnmarked(mallID, batchNo);
        return new BizResult();
    }

    /**
     * 获取一级业态分类列表（含商户数量、增值服务）
     * 直接读 XTDShopCategory 表，数据由 syncShopCategory 同步写入
     */
    public BizResult<List<com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopCategoryCountDto>> getShopCategoryList(BaseMallIDRequest request) {
        long mallID = request.getMallID();
        var categoryList = shopCategoryRepository.listByMallID(mallID);
        var resultList = new ArrayList<com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopCategoryCountDto>();
        if (categoryList != null) {
            for (var category : categoryList) {
                var dto = new com.jd.mallcoo.custom.contract.dto.xtd.shop.ShopCategoryCountDto();
                dto.setCategoryID(category.getCategoryID());
                dto.setCategoryName(category.getCategoryName());
                dto.setCount(category.getShopCount() != null ? category.getShopCount() : 0L);
                dto.setValueServices(category.getValueServices());
                resultList.add(dto);
            }
        }
        return new BizResult<>(resultList);
    }

    //endregion

    //region 商户定制（C端查询）

    /**
     * 获取商户额外字段列表
     * @param request 分页查询请求
     * @return 分页结果
     */
    public BizResult<Pager<ShopExtraFieldListItemDto>> getShopExtraFieldList(ShopExtraFieldListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());

        if (StringUtils.isNotEmpty(request.getShopName())) {
            criteria = criteria.and("ShopName").regex(request.getShopName());
        }
        if (request.getBlockID() != null) {
            criteria = criteria.and("BlockID").is(request.getBlockID());
        }
        if (request.getCommercialTypeID() != null) {
            criteria = criteria.and("CommercialTypeID").is(request.getCommercialTypeID());
        }
        if (request.getSubCommercialTypeID() != null) {
            criteria = criteria.and("SubCommercialTypeID").is(request.getSubCommercialTypeID());
        }
        if (request.getTagList() != null && !request.getTagList().isEmpty()) {
            criteria = criteria.and("TagList").in(request.getTagList());
        }
        if (Boolean.TRUE.equals(request.getNewShop())) {
            criteria = criteria.and("OpeningTime").gte(LocalDateTime.now().minusMonths(6));
        }
        if (request.getFloorID() != null) {
            criteria = criteria.and("ShopFloorList").elemMatch(Criteria.where("FloorID").is(request.getFloorID()));
        }
        if (request.getShopType() != null) {
            if (Boolean.TRUE.equals(request.getShopTypeNot())) {
                criteria = criteria.and("ShopType").ne(request.getShopType());
            } else {
                criteria = criteria.and("ShopType").is(request.getShopType());
            }
        }
        // 排序：1:拼音A-Z; 2:拼音Z-A; 3:开业时间倒序; 4:限时优惠(含优惠优先)；默认按 Rank 权重降序；均以 _id 倒序兜底
        ISortFunction sortFunction;
        Integer sortType = request.getSortType();
        if (sortType != null && sortType == 1) {
            sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "PinYin"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        } else if (sortType != null && sortType == 2) {
            sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "PinYin"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        } else if (sortType != null && sortType == 3) {
            sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "OpeningTime"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        } else if (sortType != null && sortType == 4) {
            // 限时优惠：含优惠(HasDiscount=true)优先
            sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "HasDiscount"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        } else {
            // 默认按 Rank 权重降序
            sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Rank"))
                    .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        }

        var result = shopExtraFieldRepository.getPage(
                request.getPageIndex(),
                request.getPageSize(),
                criteria,
                ShopExtraFieldListItemDto.class,
                sortFunction,
                null
        );
        return new BizResult<>(result);
    }

    /**
     * 获取推荐商户列表
     * 逻辑：先按二级业态查 count 条（按 Rank 降序），不够再按一级业态补足，还不够则全量补足
     * 三次查询均排除已纳入结果的商户（去重）
     * @param request 包含 MallID、commercialTypeID、subCommercialTypeID、count
     * @return 推荐商户列表
     */
    public BizResult<List<ShopExtraFieldListItemDto>> getShopRecommendList(
            GetShopRecommendRequest request) {
        if (request.getCount() == null || request.getCount() <= 0) {
            return new BizResult<>(0, "count 不能为空且必须大于0");
        }
        int need = request.getCount();
        long mallID = request.getMallID();
        ISortFunction rankSort = q -> q.with(Sort.by(Sort.Direction.DESC, "Rank"))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.ID));

        List<ShopExtraField> result = new ArrayList<>();

        // 需要排除的商户ID（当前商户，查询结果不包含该商户）
        List<Long> baseExcludeShopIds = new ArrayList<>();
        if (request.getShopId() != null && request.getShopId() > 0) {
            baseExcludeShopIds.add(request.getShopId());
        }

        // 第一步：按二级业态查询
        if (request.getSubCommercialTypeID() != null && result.size() < need) {
            List<Long> excludeShopIds = new ArrayList<>(baseExcludeShopIds);
            Criteria c1 = Criteria.where(DBConsts.MAll_ID).is(mallID)
                    .and("SubCommercialTypeID").is(request.getSubCommercialTypeID());
            if (!excludeShopIds.isEmpty()) {
                c1 = c1.and("ShopID").nin(excludeShopIds);
            }
            Query q1 = new Query(c1);
            q1 = rankSort.result(q1);
            q1.limit(need);
            List<ShopExtraField> step1 = shopExtraFieldRepository.query(q1);
            result.addAll(step1);
        }

        // 第二步：按一级业态补足
        if (request.getCommercialTypeID() != null && result.size() < need) {
            int remain = need - result.size();
            List<Long> excludeIds = result.stream().map(ShopExtraField::getId).collect(Collectors.toList());
            List<Long> excludeShopIds = new ArrayList<>(baseExcludeShopIds);
            Criteria c2 = Criteria.where(DBConsts.MAll_ID).is(mallID)
                    .and("CommercialTypeID").is(request.getCommercialTypeID())
                    .and(DBConsts.ID).nin(excludeIds);
            if (!excludeShopIds.isEmpty()) {
                c2 = c2.and("ShopID").nin(excludeShopIds);
            }
            Query q2 = new Query(c2);
            q2 = rankSort.result(q2);
            q2.limit(remain);
            List<ShopExtraField> step2 = shopExtraFieldRepository.query(q2);
            result.addAll(step2);
        }

        List<ShopExtraFieldListItemDto> dtoList = ModelConverterUtil.toVos(result, ShopExtraFieldListItemDto.class);
        return new BizResult<>(dtoList);
    }

    /**
     * 获取商户额外字段详情
     * @param request 包含 MallID 和 ShopID
     * @return 详情
     */
    public BizResult<ShopExtraFieldDto> getShopExtraField(com.jd.mallcoo.custom.contract.request.xtd.shop.ShopExtraFieldGetRequest request) {
        if (request.getShopID() == null || request.getShopID() <= 0) {
            return new BizResult<>(0, "ShopID不能为空");
        }
        Criteria criteria = Criteria.where("ShopID").is(request.getShopID())
                .and(DBConsts.MAll_ID).is(request.getMallID());
        var entity = shopExtraFieldRepository.queryOne(criteria);
        if (entity == null) {
            return new BizResult<>(0, "记录不存在");
        }
        var dto = ModelConverterUtil.toVo(entity, ShopExtraFieldDto.class);
        return new BizResult<>(dto);
    }

    //endregion

    //region 服务管理（C端）

    /**
     * 查询主服务列表（C端）
     * 仅返回 Level=1、BizStatus=1、IsDel!=true 的记录，置顶服务始终排在第一位，其余按 SortOrder 升序
     */
    public List<XTDServiceResponse> getServiceList(BaseMallIDRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(1)
                .and("BizStatus").is(1);
        List<XTDServiceConfig> list = xtdServiceConfigRepository.query(criteria,
                q -> q.with(Sort.by(Sort.Direction.DESC, "IsTop"))
                        .with(Sort.by(Sort.Direction.ASC, "SortOrder")));
        List<XTDServiceResponse> result = new ArrayList<>();
        for (XTDServiceConfig item : list) {
            XTDServiceResponse dto = new XTDServiceResponse();
            BeanUtils.copyProperties(item, dto);
            dto.setId(item.getId());
            // 回填关联的 modules
            if (item.getModules() != null) {
                List<XTDModuleRefResponse> moduleDtos = new ArrayList<>();
                for (XTDServiceConfig.ModuleRef ref : item.getModules()) {
                    XTDModuleRefResponse m = new XTDModuleRefResponse();
                    m.setModuleId(ref.getModuleId());
                    m.setModuleName(ref.getModuleName());
                    moduleDtos.add(m);
                }
                dto.setModules(moduleDtos);
            }
            result.add(dto);
        }
        return result;
    }

    /**
     * 查询子服务列表（C端）
     * 仅返回 Level=2、BizStatus=1、IsDel!=true、ParentId 匹配的记录，按 SortOrder 升序
     */
    public List<XTDSubServiceResponse> getSubServiceList(XTDSubServiceApiRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and("Level").is(2)
                .and("BizStatus").is(1)
                .and("ParentId").is(request.getParentId());
        List<XTDServiceConfig> list = xtdServiceConfigRepository.query(criteria,
                q -> q.with(Sort.by(Sort.Direction.ASC, "SortOrder")));
        List<XTDSubServiceResponse> result = new ArrayList<>();
        for (XTDServiceConfig item : list) {
            XTDSubServiceResponse dto = new XTDSubServiceResponse();
            BeanUtils.copyProperties(item, dto);
            dto.setId(item.getId());
            result.add(dto);
        }
        return result;
    }

    //endregion

    //region 车场首页配置
    
    @Autowired
    private CustomComponentRepository parkHomeCustomComponentRepository;

    private static final String PARK_HOME_PAGE_CONFIG_CODE = "XTD_Park_Home_Page_Config";

    /**
     * 获取车场首页配置(tab菜单 + 金刚位),一次性返回
     *
     * @return {"Tabs":[...],"KingKong":[...]}
     */
    public Object getParkHomeComponent(ComponentRequest request) throws JsonProcessingException {
        ObjectMapper objectMapper = new ObjectMapper();
        ObjectNode resultNode = objectMapper.createObjectNode();
        ArrayNode tabsResult = objectMapper.createArrayNode();
        ArrayNode kingKongResult = objectMapper.createArrayNode();
        resultNode.set("Tabs", tabsResult);
        resultNode.set("KingKong", kingKongResult);

        var component = parkHomeCustomComponentRepository.getComponent(request.getMallID(), PARK_HOME_PAGE_CONFIG_CODE);
        if (component == null || StringUtils.isEmpty(component.getComponentContent())) {
            return resultNode;
        }
        JsonNode rootNode = objectMapper.readTree(component.getComponentContent());

        // tab菜单: 只返回显示的,按Sort升序,不返回Sort字段,保留IsShow
        JsonNode tabsNode = rootNode.get("Tabs");
        if (tabsNode != null && tabsNode.isArray()) {
            List<JsonNode> tabs = new ArrayList<>();
            for (JsonNode tab : tabsNode) {
                JsonNode isShowNode = tab.get("IsShow");
                if (isShowNode == null || isShowNode.asBoolean(true)) {
                    tabs.add(tab);
                }
            }
            tabs.sort(Comparator.comparingInt(t -> {
                JsonNode s = t.get("Sort");
                return s == null ? 0 : s.asInt(0);
            }));
            for (JsonNode tab : tabs) {
                ObjectNode tabNode = objectMapper.createObjectNode();
                tabNode.set("Code", tab.get("Code"));
                tabNode.set("Name", tab.get("Name"));
                tabNode.set("IsShow", tab.get("IsShow"));
                tabsResult.add(tabNode);
            }
        }

        // 金刚位: 按Sort升序,不返回Sort字段
        JsonNode kingKongNode = rootNode.get("KingKong");
        if (kingKongNode != null && kingKongNode.isArray()) {
            List<JsonNode> kingKongList = new ArrayList<>();
            for (JsonNode item : kingKongNode) {
                kingKongList.add(item);
            }
            kingKongList.sort(Comparator.comparingInt(k -> {
                JsonNode s = k.get("Sort");
                return s == null ? 0 : s.asInt(0);
            }));
            for (JsonNode item : kingKongList) {
                ObjectNode kkNode = objectMapper.createObjectNode();
                kkNode.set("Photo", item.get("Photo"));
                kkNode.set("Url", item.get("Url"));
                kingKongResult.add(kkNode);
            }
        }
        return resultNode;
    }
    //endregion
    //region 停车场配置（C端）

    @Autowired
    private com.jd.mallcoo.custom.core.repository.mongo.xtd.XTDParkExtendRepository xtdParkExtendRepository;

    @Autowired
    private com.jd.mallcoo.custom.core.client.park.ClientPark clientPark;

    /**
     * 获取停车场配置列表（C端，仅返回启用状态）
     * 通过 ParkCode 关联停车服务接口，回填总车位数和剩余车位数
     * @param request 查询请求，包含 MallID，可选 ParkName 筛选
     * @return 停车场配置列表（含总车位和剩余车位）
     */
    public java.util.List<com.jd.mallcoo.custom.contract.dto.xtd.XTDParkExtendDto> getParkExtendList(
            com.jd.mallcoo.custom.contract.request.xtd.park.GetParkExtendListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID())
                .and(DBConsts.IS_DEL).ne(true)
                .and("Status").is(1);
        if (StringUtils.isNotEmpty(request.getParkName())) {
            criteria = criteria.and("ParkName").regex(request.getParkName());
        }
        var list = xtdParkExtendRepository.query(criteria, q -> q.with(Sort.by(Sort.Direction.ASC, DBConsts.ID)));

        // 调用停车服务获取实时车位数据，以 ParkCode 为 key 建立索引
        java.util.Map<String, com.jd.mallcoo.custom.core.client.park.dto.GetParkFreeSpaceListByMallIDResponse> spaceMap = new java.util.HashMap<>();
        try {
            var spaceReq = new com.jd.mallcoo.custom.core.client.park.dto.GetParkFreeSpaceListByMallIDRequest();
            spaceReq.setMallID(request.getMallID());
            var spaceResp = clientPark.getParkFreeSpaceListByMallID(spaceReq);
            if (spaceResp != null && spaceResp.getCode() == 1 && spaceResp.getData() != null) {
                for (var space : spaceResp.getData()) {
                    if (StringUtils.isNotEmpty(space.getParkCode())) {
                        spaceMap.put(space.getParkCode(), space);
                    }
                }
            }
        } catch (Exception ignored) {
            // 车位数据获取失败不影响主流程，totalCount/remainCount 保持 null
        }

        java.util.List<com.jd.mallcoo.custom.contract.dto.xtd.XTDParkExtendDto> result = new java.util.ArrayList<>();
        for (var item : list) {
            var dto = new com.jd.mallcoo.custom.contract.dto.xtd.XTDParkExtendDto();
            BeanUtils.copyProperties(item, dto);
            dto.setId(item.getId());
            dto.setMallID(item.getMallid());
            // 通过 ParkCode 关联回填车位数据
            var space = spaceMap.get(item.getParkCode());
            if (space != null) {
                dto.setTotalCount(space.getTotalCount() != null ? space.getTotalCount().intValue() : null);
                dto.setRemainCount(space.getFreeSpaceNum() != null ? space.getFreeSpaceNum().intValue() : null);
            }
            result.add(dto);
        }
        return result;
    }

    //endregion

    //region 住宅积分转化

    @Autowired
    private IRepository<XTDExchangePointsRule> xtdExchangePointsRuleIRepository;
    @Autowired
    private IRepository<XTDExchangePointsRecord> xtdExchangePointsRecordIRepository;

    /**
     * 积分兑换规则校验
     *
     * @param mallID
     * @return
     */
    private XTDExchangePointsRule preExchangeCheck(long mallID) {
        var rule = xtdExchangePointsRuleIRepository.queryOneByMallId(mallID);
        if (rule == null) {
            throw new BizException(0, "未配置积分兑换规则");
        }
        if (rule.getEffectiveTime() != null && rule.getEffectiveTime().isAfter(LocalDateTime.now())) {
            throw new BizException(0, "兑换活动未开始");
        }
        return rule;
    }

    /**
     * 积分兑换规则查询
     *
     * @param request
     * @return
     */
    public XTDExChangeRuleResponse exChangeRule(BaseUserIdRequest request) {
        var rule = preExchangeCheck(request.getMallID());
        var response = new XTDExChangeRuleResponse();
        response.setOriginPoints(rule.getOriginPoints());
        response.setOriginType(rule.getOriginType());
        response.setDestPoints(rule.getDestPoints());
        response.setDestType(rule.getDestType());
        response.setMinExUnit(rule.getMinExUnit());
        response.setMaxPointsPre(rule.getMaxPointsPre());
        response.setMinPointsPre(rule.getMinPointsPre());
        response.setExchangeRules(rule.getExchangeRules());

        // 查询瑞安荟剩余积分
        try {
            var userId = LoginUtil.getUserId();
            var cardRes = getMallcard(new BaseUserIdRequest(userId, request.getMallID()));
            var mobile = cardRes.getMobile();
            if (!StringUtils.isEmpty(mobile)) {
                var thirdRes = thirdApi.AnyMallCard(new AnyRequest("RuiAnHuiGetMemberInfo",
                        new ArrayList<>() {{ add(mobile); }}, request.getMallID()));
                if (thirdRes.getCode() == 1 && !StringUtils.isEmpty(thirdRes.getData())) {
                    var dataJson = JSONObject.parseObject(thirdRes.getData());
                    response.setRemainPoint(dataJson.getBigDecimal("remainPoint"));
                }
            }
        } catch (Exception ex) {
            // 查询剩余积分失败不影响规则查询，仅记录日志
            logger.error("exChangeRule查询瑞安荟剩余积分异常", ex);
        }

        return response;
    }

    /**
     * 积分兑换
     *
     * @param request
     * @return
     */
    public Boolean doExChange(XTDDoExChangeRequest request) {
        if (request.getBonus() == null || request.getBonus() <= 0) {
            throw new BizException(0, "兑换积分数必须大于0");
        }
        var rule = preExchangeCheck(request.getMallID());
        if (rule.getMaxPointsPre() != null && request.getBonus() > rule.getMaxPointsPre()) {
            throw new BizException(0, "超过兑换最大值，具体可参考兑换规则");
        }
        if (rule.getMinPointsPre() != null && request.getBonus() < rule.getMinPointsPre()) {
            throw new BizException(0, "低于兑换最小值，具体可参考兑换规则");
        }
        if (rule.getMinExUnit() != null && rule.getMinExUnit() > 0 && request.getBonus() % rule.getMinExUnit() != 0) {
            throw new BizException(0, "兑换积分必须为" + rule.getMinExUnit() + "的整数倍，具体可参考兑换规则");
        }
        if (rule.getOriginPoints() == null || rule.getOriginPoints() <= 0 || request.getBonus() % rule.getOriginPoints() != 0) {
            throw new BizException(0, "兑换积分与兑换规则不匹配，具体可参考兑换规则");
        }
        var destPoints = (long) (request.getBonus() / rule.getOriginPoints()) * rule.getDestPoints();
        if (destPoints <= 0) {
            throw new BizException(0, "参数异常");
        }

        var userId = LoginUtil.getUserId();
        var key = "XTDExchangePoints:" + userId;
        //region 查询用户信息
        var userRes = getCurrUser(new BaseUserIdRequest(userId, request.getMallID()));
        var cardRes = getMallcard(new BaseUserIdRequest(userId, request.getMallID()));
        //endregion
        var record = new XTDExchangePointsRecord();
        try {
            if (!redisTemplate.getLock(key, 1, 2000L)) {
                throw new BizException(0, "重复请求，请稍后重试");
            }
            if (rule.getLimitType() != null && rule.getLimitType() == 1) {
                var today = LocalDate.now();
                var criteria = new Criteria();
                criteria.and("MallID").is(request.getMallID())
                        .and("Status").ne(-1)
                        .and("UserId").is(userId)
                        .and("CreateTime").gte(today.atStartOfDay()).lt(today.plusDays(1).atStartOfDay());
                var count = xtdExchangePointsRecordIRepository.count(criteria);
                if (count >= rule.getLimitNum()) {
                    throw new BizException(0, "本次兑换已达到上限，具体可参考兑换规则");
                }
            }
            record.setExchangeNo(autoIncrementedStringRepository.getNextCode("XTDEPR" + request.getMallID(),
                    request.getMallID(), "XTDExchangePointsRecord", "ExchangeNo", "0000000000"));
            record.setMallid(request.getMallID());
            record.setUserId(userId);
            record.setCardNo(cardRes.getCardNo());
            record.setMobile(userRes.getMobile());
           // record.setDestUserId(request.getDestUserId());
            record.setOriginPoints(request.getBonus());
            record.setDestPoints(destPoints);
            record.setStatus(0);
            record.setCreatorId(userId);
            record.setCreator(userRes.getUserName());
            record.setCreateTime(LocalDateTime.now());
            record = xtdExchangePointsRecordIRepository.saveEntity(record);
        } finally {
            redisTemplate.releaseLock(key);
        }

        //region 住宅积分转化：先减瑞安荟(住宅)积分，成功后加商城积分
        //Status：0-已创建 1-成功 -1-减瑞安荟住宅积分失败 -2-减瑞安荟住宅积分成功但加商城积分失败(需人工补偿) -3-减瑞安荟住宅积分超时(结果未知，需对账确认)
        record.setStatus(-1);
        try {
            //region 减瑞安荟住宅积分
            try {
                final var recordMobile = record.getMobile();
                final var recordExchangeNo = record.getExchangeNo();
                var thirdRes = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("RuiAnHuiPointChange");
                    setArgs(new ArrayList<String>() {{
                        add(recordMobile);
                        add("-" + request.getBonus());
                        add("瑞安荟积分转换");
                        add(recordExchangeNo);
                    }});
                    setMallID(request.getMallID());
                }});
                if (thirdRes.getCode() == -1) {
                    //第三方返回-1表示超时，扣减结果未知
                    record.setStatus(-3);
                    throw new BizException(thirdRes.getCode(), "减瑞安荟住宅积分超时，结果未知，请稍后查询兑换记录:" + thirdRes.getMessage());
                }
                if (thirdRes.getCode() != 1) {
                    record.setStatus(-1);
                    throw new BizException(thirdRes.getCode(), thirdRes.getMessage());
                }
            } catch (BizException ex) {
                throw ex;
            } catch (Exception ex) {
                //调用超时等异常，扣减结果未知
                record.setStatus(-3);
                throw new BizException(0, "减瑞安荟住宅积分超时，结果未知，请稍后查询兑换记录:" + ex.getMessage());
            }
            //endregion

            //region 加商城积分
            try {
                BonusPostRequest bonusPost = new BonusPostRequest();
                bonusPost.setBonus(destPoints);
                bonusPost.setBonusAction(2000);
                bonusPost.setBonusTime(LocalDateTime.now());
                bonusPost.setCreatorID(userId);
                bonusPost.setCreator(userRes.getUserName());
                bonusPost.setMallID(request.getMallID());
                bonusPost.setReason("住宅积分转化");
                bonusPost.setUserID(userId);
                bonusPost.setCost(0);
                bonusPost.setPwd("");
                bonusPost.setRefID(record.getExchangeNo());
                bonusPost.setBonusClearTime(LocalDateTime.now().plusYears(3).plusDays(1).toLocalDate().atStartOfDay());
                var bonusResult = clientUser.ModifyVipBonus(bonusPost);
                if (bonusResult.getCode() != 1) {
                    throw new BizException(bonusResult.getCode(), bonusResult.getMessage());
                }
            } catch (BizException ex) {
                record.setStatus(-2);
                throw ex;
            } catch (Exception ex) {
                record.setStatus(-2);
                throw new BizException(0, "加商城积分异常:" + ex.getMessage());
            }
            //endregion
            record.setStatus(1);
            return true;
        } finally {
            Map<String, Object> fields = new HashMap<>();
            fields.put("Status", record.getStatus());
            xtdExchangePointsRecordIRepository.updateFieldsById(record.getId(), fields);
        }
        //endregion
    }

    /**
     * 当前用户兑换记录分页查询
     *
     * @param request
     * @return
     */
    public Pager<XTDExchangePointsRecord> exchangeRecordList(XTDExchangeRecordPageRequest request) {
        var criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("UserId").is(LoginUtil.getUserId());
        return xtdExchangePointsRecordIRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, XTDExchangePointsRecord.class, DBConsts.CREATE_TIME, null);
    }

    //endregion
}
