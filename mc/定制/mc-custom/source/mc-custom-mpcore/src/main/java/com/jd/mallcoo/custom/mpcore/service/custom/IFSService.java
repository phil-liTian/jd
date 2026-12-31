package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.ifs.*;
import com.jd.mallcoo.custom.mpcore.client.cmx.ClientCmx;
import com.jd.mallcoo.custom.mpcore.client.cmx.dto.GetAccountManagerByUserIdRequest;
import com.jd.mallcoo.custom.mpcore.client.cmx.dto.GetAccountManagerRequest;
import com.jd.mallcoo.custom.mpcore.client.gift.GiftClient;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftDetailRequest;
import com.jd.mallcoo.custom.mpcore.client.hui.HuiClient;
import com.jd.mallcoo.custom.mpcore.client.hui.dto.PromotionDetailRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ifs.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.IFSBabyInfo;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.IFSManZengRule;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.MedalDiscount;
import com.jd.mallcoo.custom.pojo.mongo.custom.ifs.MedalDiscountRule;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

@Service
public class IFSService extends ServiceBase {
    @Autowired
    private IFSManZengRuleRepository ifsManZengRuleRepository;

    @Autowired
    private IRepository<IFSBabyInfo> ifsBabyInfoIRepository;

    public Pager<ManzengRuleListResponse> getManzengRuleList(ManzengRuleListRequest request) {
        var where = createMallIdCriteria(request);

        contain(where, "ConfigName", request.getConfigName());
        if (request.getIbrId() != null) {
            where.and("IbrId").is(request.getIbrId());
        }
        return ifsManZengRuleRepository.getPage(request.getPageModel(), where, ManzengRuleListResponse.class);
    }

    public Boolean saveManzengRule(SaveManzengRuleRequest request) {
        IFSManZengRule entity = IFSManZengRule.CreateEntity(IFSManZengRule.class);
        BeanUtils.copyProperties(request, entity);
        defaualVal(entity, request);
        ifsManZengRuleRepository.saveEntity(entity);
        return true;
    }

    public Boolean delManzengRule(IdRequest request) {
        return del(ifsManZengRuleRepository, IFSManZengRule.class, request);
    }

    public Pager<BabyListResponse> babyList(BabyListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getMobile())) {
            where.and("Mobile").is(request.getMobile());
        }
        return ifsBabyInfoIRepository.getPage(request.getPageModel(), where, BabyListResponse.class);
    }


    //region 勋章权益
    @Autowired
    private MedalDiscountRuleRepository medalDiscountRuleRepository;

    @Autowired
    private MedalDiscountOrderRepository medalDiscountOrderRepository;

    @Autowired
    private HuiClient huiClient;

    @Autowired
    private GiftClient giftClient;

    @Autowired
    private IFSConsumeRecordRepository ifsConsumeRecordRepository;
    @Autowired
    private IFSConsumeRefundRecordRepository ifsConsumeRefundRecordRepository;

    /**
     * 分页获取规则
     * @param request
     * @return
     */
    public BizResult<Pager<MedalDiscountRuleDto>> getMedalDiscountRuleList(MedalDiscountRulePageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<Criteria> criteriaList=new ArrayList<>();
        if (!StringUtils.isEmpty(request.getRuleName())) {
            Pattern pattern = Pattern.compile("^.*" + request.getRuleName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteriaList.add(Criteria.where("RuleName").regex(pattern));
        }
        if (request.getStatus() != null) {
            criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        }
        if (request.getModule() != null) {
            criteriaList.add(Criteria.where("Module").is(request.getModule()));
        }
        if(!StringUtils.isEmpty(request.getBusinessTitle())){
            Pattern pattern = Pattern.compile("^.*" + request.getBusinessTitle() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                criteriaList.add(
                        new Criteria().orOperator(Criteria.where("BusinessId").is(Long.parseLong(request.getBusinessTitle())),Criteria.where("BusinessTitle").regex(pattern)
                ));
            }catch (Exception ex){
                criteriaList.add(Criteria.where("BusinessTitle").regex(pattern));
            }
        }
        if(!StringUtils.isEmpty(request.getMedalName())){
            Pattern pattern = Pattern.compile("^.*" + request.getMedalName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                criteriaList.add(Criteria.where("MedalDiscounts").elemMatch(
                        new Criteria().orOperator(Criteria.where("MedalId").is(Long.parseLong(
                                request.getMedalName())),Criteria.where("MedalName").regex(pattern))
                ));
            }catch (Exception ex){
                criteriaList.add(Criteria.where("MedalDiscounts").elemMatch(Criteria.where("MedalName").regex(pattern)));
            }
        }
        if(request.getStartTime()!=null&&request.getEndTime()!=null){
            var startTimeCriteria=Criteria.where("StartTime").gte(request.getStartTime()).lte(request.getEndTime());
            var endTimeCriteria=Criteria.where("EndTime").gte(request.getStartTime()).lte(request.getEndTime());
            criteriaList.add(new Criteria().orOperator(startTimeCriteria,endTimeCriteria,
                    Criteria.where("StartTime").lte(request.getStartTime()).and("EndTime").gte(request.getEndTime())));
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        return new BizResult<>(medalDiscountRuleRepository.getPage(request.getPageIndex(),request.getPageSize(), criteria, MedalDiscountRuleDto.class));
    }

    /**
     * 更新规则
     * @param request
     * @return
     */
    public BizResult  updateMedalDiscountRule(UpdateMedalDiscountRuleRequest request)
    {
        for (var item: request.getMedalDiscounts()) {
            if(StringUtils.isEmpty(item.getId())) {
                boolean isPresent=true;
                do {
                    Random random = new Random();
                    int randomNumber = random.nextInt(9000) + 1000;
                    String id = String.format("%04d", randomNumber);
                    isPresent= request.getMedalDiscounts().stream().filter(x -> !StringUtils.isEmpty(x.getId())&&x.getId().equals(id)).findAny().isPresent();
                    if(!isPresent){
                        item.setId(id);
                    }
                } while (isPresent);
            }
        }
        MedalDiscountRule rule=null;
        if(request.getId()>0){
            rule=medalDiscountRuleRepository.queryById(request.getId());
            if(rule==null||!rule.getMallid().equals(request.getMallID())){
                return new BizResult(0,"未找到规则，操作失败");
            }
            rule=rule.CreateEntity();
            rule.setRuleName(request.getRuleName());
            rule.setStartTime(request.getStartTime());
            rule.setEndTime(request.getEndTime());
            rule.setModule(request.getModule());
            rule.setBusinessId(request.getBusinessId());
            rule.setBusinessTitle(request.getBusinessTitle());
            rule.setHasDiscountOverlay(request.isHasDiscountOverlay());
            rule.setMedalDiscounts(ModelConverterUtil.toVos(request.getMedalDiscounts(), MedalDiscount.class));
            defaualVal(rule);
            rule=medalDiscountRuleRepository.saveEntity(rule);
            if(rule.getId()==0){
                return  new BizResult(0,"编辑规则失败");
            }
        }else{
            rule=ModelConverterUtil.toVo(request,MedalDiscountRule.class);
            rule.setMallid(request.getMallID());
            defaualVal(rule);
            rule=medalDiscountRuleRepository.saveEntity(rule);
            if(rule.getId()<=0){
                return  new BizResult(0,"新增规则失败");
            }
        }
        return  new BizResult();
    }

    /**
     * 获取详情
     * @return
     */
    public BizResult<MedalDiscountRuleDto> getMedalDiscountRule(BaseIdRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(request.getId());
        var rule = medalDiscountRuleRepository.queryOne(criteria);
        var result = ModelConverterUtil.toVo(rule, MedalDiscountRuleDto.class);
        result.setBusinessTitle(getBusinessTitle(rule.getMallid(), rule.getBusinessId(), rule.getBusinessTitle(), rule.getModule()));
        return new BizResult(result);
    }

    /**
     * 获取业务标题
     * 3:活动
     * 4：积分换礼
     * 其他表示勋章
     * @return
     */
    public String getBusinessTitle(long mallId,long businessId,String businessTitle,Integer type){
        try {
            switch (type){
                case 3:
                    var activityRes = huiClient.promotionDetail(new PromotionDetailRequest() {{
                        setMallid(mallId);
                        setId(businessId);
                    }});
                    if (activityRes.getCode() == 1 && activityRes.getData() != null) {
                        businessTitle=activityRes.getData().Name;
                    }
                    break;
                case 4:
                    var giftRes=giftClient.GetGiftDetail(new GiftDetailRequest(businessId,mallId));
                    if(giftRes.code==1&&giftRes.data!=null){
                        businessTitle=giftRes.data.getName();
                    }
                    break;
                default:
                    break;
            }
        }catch (Exception ex)
        {

        }finally {
            return businessTitle;
        }
    }
    /**
     * 变更规则状态
     * @return
     */
    public BizResult updateMedalDiscountRuleStatus(UpdateStatusRequest request){
        var rule=medalDiscountRuleRepository.queryById(request.getId());
        if(rule==null){
            return  new BizResult(0,"权益规则不存在");
        }
        if(request.getStatus()==1){
             if(medalDiscountRuleRepository.existsByBusinessId(rule)){
                 return  new BizResult(0,"该"+(rule.getModule()==3?"活动":"礼品")+"存在启用的权益规则");
             }
        }
        rule.setStatus(request.getStatus());
        rule.setUpdateTime(LocalDateTime.now());
        rule.setUpdator(getCurrUser().getName());
        rule.setUpdatorId(getCurrUser().getId());
        rule=medalDiscountRuleRepository.updateStatus(rule);
        if(rule==null){
            return  new BizResult(0,"操作失败");
        }
        return  new BizResult();
    }

    /**
     * 分页获取规则
     * @param request
     * @return
     */
    public BizResult<Pager<MedalDiscountOrderDto>> getMedalDiscountOrderList(MedalDiscountOrderPageRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<Criteria> criteriaList=new ArrayList<>();
        if (!StringUtils.isEmpty(request.getRuleName())) {
            try {
                criteriaList.add(new Criteria().orOperator(Criteria.where("RuleId").is(Long.parseLong(request.getRuleName())),Criteria.where("RuleName").is(request.getRuleName())));
            }catch (Exception ex){
                criteriaList.add(Criteria.where("RuleName").is(request.getRuleName()));
            }
        }
        if (request.getStatus() != null) {
            criteriaList.add(Criteria.where("Status").is(request.getStatus()));
        }
        if (request.getModule() != null) {
            criteriaList.add(Criteria.where("Module").is(request.getModule()));
        }
        if (!StringUtils.isEmpty(request.getBusinessOrderNo())) {
            criteriaList.add(Criteria.where("BusinessOrderNo").is(request.getBusinessOrderNo()));
        }
        if(!StringUtils.isEmpty(request.getMedalName())){
            Pattern pattern = Pattern.compile("^.*" + request.getMedalName() + ".*$", Pattern.CASE_INSENSITIVE);
            try {
                criteriaList.add(Criteria.where("MedalDiscounts").elemMatch(
                        new Criteria().orOperator(Criteria.where("MedalId").is(Long.parseLong(
                                request.getMedalName())),Criteria.where("MedalName").regex(pattern))
                ));
            }catch (Exception ex){
                criteriaList.add(Criteria.where("MedalDiscounts").elemMatch(Criteria.where("MedalName").regex(pattern)));
            }
        }
        if(request.getStartTime()!=null&&request.getEndTime()!=null){
            criteriaList.add(Criteria.where(DBConsts.CREATE_TIME).lte(request.getStartTime()).gt(request.getEndTime()));
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        return new BizResult<>(medalDiscountOrderRepository.getPage(request.getPageIndex(),request.getPageSize(), criteria, MedalDiscountOrderDto.class));
    }
    //endregion

    //region 用户信息编辑

    @Autowired
    private ClientCmx clientCmx;


    @Autowired
    private MallClient mallClient;
    /**
     * 获取用户信息
     * @param request
     * @return
     */
    public ResultVO getUser(UserRequest request, boolean isAdmin) {
        if (!isAdmin) {//没有管理员的权限，需要判断客服经理
            boolean isAccountManager = false;
            //判断当前登录账号是不是客服经理
            var getAccountManagerRequest = new GetAccountManagerRequest();
            getAccountManagerRequest.setMallID(request.getMallID());
            var customerRes = clientCmx.GetAccountManager(getAccountManagerRequest);
            if (customerRes.getCode() == 1 && customerRes.getData() != null) {
                isAccountManager = customerRes.getData().stream().anyMatch(item -> item.getManagerName().equals(getCurrUser().getName()));
            }
            boolean isCustomer = false;
            //判断查询用户是是不是重要客户
            var cmxRes = clientCmx.GetUserManager(new GetAccountManagerByUserIdRequest(request.getMallID(), request.getUserId()));
            if (cmxRes.getCode() == 1 && cmxRes.getData() != null) {//是重要客户
                isCustomer = true;
            }
            if (isAccountManager != isCustomer) {
                return new ResultVO(1009, "没有权限！");
            }
        }
        GetUserRequest getUserRequest = new GetUserRequest(request.getMallID(), "", request.getUserId());
        var userRes = clientuser.getUser(getUserRequest);
        if (userRes.getCode() != 1) {
            return new ResultVO(new BizResult<>(userRes.getCode(), userRes.getMessage()));
        }
        var user = userRes.getData();
        var result=ModelConverterUtil.toVo(user,UserDto.class,(source,target)->{
             var sourceDto=(UserCModel)source;
             var targetDto=(UserDto)target;
             targetDto.setGender(sourceDto.getGenderNew());
             targetDto.setUserId(sourceDto.getId());
        });
        //region 获取标签
        result.setOriginalMemberTagIDList(new ArrayList<>());
        result.setMemberTagIDList(new ArrayList<>());
        var userTags = clientuser.GetMemberTagByUserID(new GetMemberTagByUserIDRequest() {{
            setUserId(request.getUserId());
            setMallid(request.getMallID());
        }});
        if (userTags.getCode() == 1&&userTags.getData()!=null&&!CollectionUtils.isEmpty(userTags.getData().getMemberTagList())) {
            result.setOriginalMemberTagIDList(userTags.getData().getMemberTagList().stream().map(x->x.getId()).collect(Collectors.toList()));
            result.setMemberTagIDList(result.getOriginalMemberTagIDList());
        }
        //endregion
        //var result = new UserDto();
        //result.setUserId(user.getId());
        //result.setMallID(request.getMallID());
        //result.setUserName(user.getUserName());
        //result.setNickName(user.getNickName());
        //result.setMobile(user.getMobile());
        //result.setOpenId(user.getOpenID());
        //result.setAvatar(user.getAvatar());
        //result.setGender(user.getGenderNew());
        //result.setAge(user.getAgeNew());
        //result.setBirthday(user.getBirthday());
        //result.setIdNum(user.getIdNum());
        //result.setEmail(user.getEmail());
        //result.setEducation(user.getEducation());
        //result.setMarital(user.getMarital());
        //result.setHasChildren(user.getHasChildren());
        //result.setChildrenCount(user.getChildrenCountNew());
        //result.setProvincialAreas(user.getProvincialAreas());
        //result.setAddress(user.getAddress());
        //result.setBusiness(user.getBusiness());
        //result.setIncome(user.getIncome());
        //result.setConveyance(user.getConveyance());
        //result.setWechat(user.getWechat());
        //result.setReference(user.getReference());
        //result.setInviteCode(user.getInviteCode());
        //result.setHobbyList(user.getHobbyList());
        //result.setThirdCardNo(user.getThirdCardNo());
        //result.setHasPostal(user.isPostalNew());
        //result.setFocusInfoList(user.getFocusInfoList());
        //result.setAcceptInfoTypeList(user.getAcceptInfoTypeList());
        //result.setShoppingInterestList(user.getShoppingInterestList());
        //result.setActiveInterestList(user.getActiveInterestList());
        //result.setCarNO(user.getCarNo());
        //result.setCredentialsType(user.getCredentialsType());
        //result.setChildrenBirthday1(user.getChildrenBirthday1());
        //result.setChildrenBirthday2(user.getChildrenBirthday2());
        //result.setChildrenBirthday3(user.getChildrenBirthday3());
        return new ResultVO(new BizResult<>(result));
    }

    /**
     * 更新会员信息
     * @return
     */
    public ResultVO updateUser(UpdateUserRequest request, boolean isAdmin) throws IllegalAccessException {
        if(!isAdmin){//没有管理员的权限，需要判断客服经理
            boolean isAccountManager=false;
            //判断当前登录账号是不是客服经理
            var getAccountManagerRequest=new GetAccountManagerRequest();
            getAccountManagerRequest.setMallID(request.getMallID());
            var customerRes= clientCmx.GetAccountManager(getAccountManagerRequest);
            if(customerRes.getCode()==1&&customerRes.getData()!=null){
                isAccountManager=customerRes.getData().stream().anyMatch(item->item.getManagerName().equals(getCurrUser().getName()));
            }
            boolean isCustomer=false;
            //判断查询用户是是不是重要客户
            var cmxRes=clientCmx.GetUserManager(new GetAccountManagerByUserIdRequest(request.getMallID(), request.getUserId()));
            if(cmxRes.getCode()==1&&cmxRes.getData()!=null){//是重要客户
                isCustomer=true;
            }
            if(isAccountManager!=isCustomer){
                return new ResultVO(1009,"没有权限！");
            }
        }
        GetUserRequest getUserRequest = new GetUserRequest(request.getMallID(), "", request.getUserId());
        var userRes = clientuser.getUser(getUserRequest);
        if (userRes.getCode() != 1) {
            return new ResultVO(new BizResult<>(userRes.getCode(), userRes.getMessage()));
        }
        Map<String, Object> map = new HashMap<>();
        Class<?> clazz = UserDto.class;
        Field[] fields = clazz.getDeclaredFields();

        for (Field field : fields) {
            if(field.getName().equals("userId")||field.getName().equals("nickName")||field.getName().equals("mobile")||field.getName().equals("openId")||
                    field.getName().equals("avatar")||field.getName().equals("memberTagIDList")||field.getName().equals("originalMemberTagIDList")){
               continue;
            }
            field.setAccessible(true); // 确保可以访问私有字段
            JsonProperty jsonProperty = field.getAnnotation(JsonProperty.class);
            String key = jsonProperty != null ? jsonProperty.value() : field.getName(); // 如果有@JsonProperty注解，使用其值作为键
            try {
                Object value = field.get(request);
                // 判断字段类型是否为 List<Integer>
                if (value instanceof List<?>) {
                    List<?> listValue = (List<?>) value;
                    if (!listValue.isEmpty() && listValue.get(0) instanceof Integer) {
                        // 将 List<Integer> 转换为逗号分隔的字符串
                        value = listValue.stream()
                                .map(Object::toString)
                                .collect(Collectors.joining(","));
                    }
                }
                // 判断字段类型是否为 LocalDateTime
                if (value instanceof LocalDateTime) {
                    LocalDateTime dateTime = (LocalDateTime) value;
                    DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd");
                    value = dateTime.format(formatter); // 格式化为 "yyyy-MM-dd" 的字符串
                }
                map.put(key, value);
            } catch (IllegalAccessException e) {
                e.printStackTrace();
            }
        }
        PostUserRequest postUserRequest = new PostUserRequest();
        postUserRequest.setUserInfo(JsonUtil.obj2String(map));
        UserPostCModel userPostCModel = new UserPostCModel();
        userPostCModel.setMallID(request.getMallID());
        userPostCModel.setID(request.getUserId());
        userPostCModel.setUpdator(getCurrUser().getName());
        userPostCModel.setUpdatorID(getCurrUser().getId());
        postUserRequest.setUserPostCModel(userPostCModel);
        postUserRequest.setModifySource(1);
        var postUserRes=clientuser.postUser(postUserRequest);
        if(postUserRes.getCode()!=1){
            return new ResultVO(new BizResult<>(postUserRes.getCode(),postUserRes.getMessage()));
        }
        //region 处理标签
        if(!CollectionUtils.isEmpty(request.getOriginalMemberTagIDList())||!CollectionUtils.isEmpty(request.getMemberTagIDList())){
            if(CollectionUtils.isEmpty(request.getOriginalMemberTagIDList())){
                request.setOriginalMemberTagIDList(new ArrayList<>());
            }
            if(CollectionUtils.isEmpty(request.getMemberTagIDList())){
                request.setMemberTagIDList(new ArrayList<>());
            }
            // 获取list1中不存在于list2的元素
            List<Long> deleteList = request.getOriginalMemberTagIDList().stream()
                    .filter(item -> !request.getMemberTagIDList().contains(item))
                    .collect(Collectors.toList());  //删除
            // 获取list2中不存在于list1的元素
            List<Long> addList = request.getMemberTagIDList().stream()
                    .filter(item -> !request.getOriginalMemberTagIDList().contains(item))
                    .collect(Collectors.toList());//新增
            if(!CollectionUtils.isEmpty(deleteList)){
                clientuser.DeleteMemberTag(new DeleteMemberTagRequest() {{
                    setMallID(request.getMallID());
                    setMobile(userRes.getData().getMobile());
                    setMemberTagIDList(deleteList);
                    setRemark("定制编辑用户资料");
                }});
            }
            if(!CollectionUtils.isEmpty(addList)){
                clientuser.addMemberTag(new DeleteMemberTagRequest() {{
                    setMallID(request.getMallID());
                    setMobile(userRes.getData().getMobile());
                    setMemberTagIDList(addList);
                    setRemark("定制编辑用户资料");
                }});
            }
        }
        //endregion
        return new ResultVO(new BizResult<>());
    }
    //endregion


    //region 消费相关记录

    //region 消费
    public BizResult<Pager<ConsumeBonusDto>> getConsumeBonus(GetConsumeBonusRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
        List<Criteria> criteriaList=new ArrayList<>();
        if(request.getUserId() != null && request.getUserId().compareTo(Long.valueOf(0))>0){
            criteriaList.add(Criteria.where("UserID").is(request.getUserId()));
        }
        if (!StringUtils.isEmpty(request.getCardNo())) {
            criteriaList.add(Criteria.where("CardNo").is(request.getCardNo()));
        }
        if (!StringUtils.isEmpty(request.getMobile())) {
            criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if (request.getCardTypeId() != null) {
            criteriaList.add(Criteria.where("CardTypeID").is(request.getCardTypeId()));
        }
        if (request.getConsBonusOrigin() != null) {
            criteriaList.add(Criteria.where("ConsBonusOrigin").is(request.getConsBonusOrigin()));
        }
        if (!StringUtils.isEmpty(request.getCmsUserName())) {
            criteriaList.add(Criteria.where("CmsUserName").is(request.getCmsUserName()));
        }
        if(request.getTradeStartTime()!=null&&request.getTradeEndTime()!=null){
            criteriaList.add(Criteria.where("TradeTime").gte(request.getTradeStartTime()).lte(request.getTradeEndTime()));
        }
        if(request.getEnterStartTime()!=null&&request.getEnterEndTime()!=null){
            criteriaList.add(Criteria.where("EnterTime").gte(request.getEnterStartTime()).lte(request.getEnterEndTime()));
        }
        if (!StringUtils.isEmpty(request.getUserName())) {
            criteriaList.add(Criteria.where("UserName").is(request.getUserName()));
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "ID"));
        if(request.getSort()!=null && request.getSort().compareTo(Integer.valueOf(0))>0){
            if(request.getSort().equals(Integer.valueOf(1))){
                sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "Amount")).with(Sort.by(Sort.Direction.DESC, "ID"));
            } else {
                sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "Amount")).with(Sort.by(Sort.Direction.DESC, "ID"));
            }
        }
        return new BizResult<>(ifsConsumeRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, ConsumeBonusDto.class,sortFunction,null));
    }
    //endregion

    //region 退积分记录
    public BizResult<Pager<RefundConsumeBonusDto>> getRefundConsumeBonus(GetRefundConsumeBonusRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallId());
        List<Criteria> criteriaList=new ArrayList<>();
        if(request.getUserId() != null && request.getUserId().compareTo(Long.valueOf(0))>0){
            criteriaList.add(Criteria.where("UserID").is(request.getUserId()));
        }
        if (!StringUtils.isEmpty(request.getCardNo())) {
            criteriaList.add(Criteria.where("CardNo").is(request.getCardNo()));
        }
        if (!StringUtils.isEmpty(request.getMobile())) {
            criteriaList.add(Criteria.where("Mobile").is(request.getMobile()));
        }
        if (request.getCardTypeId() != null) {
            criteriaList.add(Criteria.where("CardTypeID").is(request.getCardTypeId()));
        }
        if (request.getChannel() != null) {
            criteriaList.add(Criteria.where("Channel").is(request.getChannel()));
        }
        if (!StringUtils.isEmpty(request.getCmsUserName())) {
            criteriaList.add(Criteria.where("CmsUserName").is(request.getCmsUserName()));
        }
        if(request.getTradeStartTime()!=null&&request.getTradeEndTime()!=null){
            criteriaList.add(Criteria.where("TradeTime").gte(request.getTradeStartTime()).lte(request.getTradeEndTime()));
        }
        if (request.getConsumeMinAmount() != null&&
                request.getConsumeMaxAmount() != null && request.getConsumeMaxAmount().compareTo(Double.valueOf(0))>0) {
            criteriaList.add(Criteria.where("ConsumeAmount").gte(request.getConsumeMinAmount()).lte(request.getConsumeMaxAmount()));
        }else if(request.getConsumeMinAmount() != null&& request.getConsumeMinAmount().compareTo(Double.valueOf(0))>0){
            criteriaList.add(Criteria.where("ConsumeAmount").gte(request.getConsumeMinAmount()));
        }else if(request.getConsumeMaxAmount() != null && request.getConsumeMaxAmount().compareTo(Double.valueOf(0))>0){
            criteriaList.add(Criteria.where("ConsumeAmount").lte(request.getConsumeMaxAmount()));
        }
        if(request.getRefundStartTime()!=null&&request.getRefundEndTime()!=null){
            criteriaList.add(Criteria.where("RefundTime").gte(request.getRefundStartTime()).lte(request.getRefundEndTime()));
        }
        if (request.getReturnMinAmount() != null&&
                request.getReturnMaxAmount() != null && request.getReturnMaxAmount().compareTo(Double.valueOf(0))>0) {
            criteriaList.add(Criteria.where("ReturnAmount").gte(request.getReturnMinAmount()).lte(request.getReturnMaxAmount()));
        }else if(request.getReturnMinAmount() != null&& request.getReturnMinAmount().compareTo(Double.valueOf(0))>0){
            criteriaList.add(Criteria.where("ReturnAmount").gte(request.getReturnMinAmount()));
        }else if(request.getReturnMaxAmount() != null && request.getReturnMaxAmount().compareTo(Double.valueOf(0))>0){
            criteriaList.add(Criteria.where("ReturnAmount").lte(request.getReturnMaxAmount()));
        }
        if (!StringUtils.isEmpty(request.getUserName())) {
            criteriaList.add(Criteria.where("UserName").is(request.getUserName()));
        }
        if(!CollectionUtils.isEmpty(criteriaList))
        {
            criteria=criteria.andOperator(criteriaList);
        }
       // return new BizResult<>(ifsConsumeRefundRecordRepository.getPage(request.getPageIndex(),request.getPageSize(), criteria, RefundConsumeBonusDto.class));
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "ID"));
        if(request.getSort()!=null && request.getSort().compareTo(Integer.valueOf(0))>0){
            if(request.getSort().equals(Integer.valueOf(1))){
                sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "ConsumeAmount")).with(Sort.by(Sort.Direction.DESC, "ID"));
            } else {
                sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, "ConsumeAmount")).with(Sort.by(Sort.Direction.DESC, "ID"));
            }
        }
        return new BizResult<>(ifsConsumeRefundRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, RefundConsumeBonusDto.class,sortFunction,null));

    }
    //endregion


    //endregion

}
