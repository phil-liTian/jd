package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.xinghe.BindSourceEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xinghe.*;
import com.jd.mallcoo.custom.mp.contract.request.common.UpdateCustomComponentRequest;
import com.jd.mallcoo.custom.mp.contract.request.xinghe.*;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.MallInfoModel;
import com.jd.mallcoo.custom.mpcore.client.park.ParkClient;
import com.jd.mallcoo.custom.mpcore.client.park.dto.BindCarConfigResponse;
import com.jd.mallcoo.custom.mpcore.client.park.dto.GetBindCarConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.common.CustomComponentRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.xinghe.*;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.common.CustomComponent;
import com.jd.mallcoo.custom.pojo.mongo.custom.xinghe.*;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import reactor.util.function.Tuple2;
import reactor.util.function.Tuples;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-10-27
 */
@Service
public class XingheService extends ServiceBase {

    @Autowired
    private UsualProblemRepository usualProblemRepository;

    @Autowired
    private UsualProblemScoreRecordRepository usualProblemScoreRecordRepository;

    @Autowired
    private MallClient mallClient;

    //region 常见问题
    /**
     * 分页获取
     * @param request
     * @return
     */
    public BizResult<Pager<UsualProblemDto>> getUsualProblemList(UsualProblemListRequest request){
        Criteria criteria = Criteria.where("MallID")
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getQuestion())){
            Pattern pattern = Pattern.compile("^.*" + request.getQuestion() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Question").regex(pattern);
        }
        var result = usualProblemRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, UsualProblemDto.class, DBConsts.CREATE_TIME);
        return new BizResult(result);
    }

    /**
     * 更新和修改问题
     * @return
     */
    public  BizResult  updateUsualProblem(UpdateUsualProblemRequest request) {
        var usualProblem = ModelConverterUtil.toVo(request, UsualProblem.class);
        usualProblem.setMallid(request.getMallID());
        defaualVal(usualProblem);
        if (usualProblem.getId() > 0) {
            usualProblem=usualProblemRepository.update(usualProblem);
            if(usualProblem==null){
                return new BizResult(0,"编辑失败");
            }
        } else {
            usualProblem.setStatus(1);
            usualProblem=usualProblemRepository.saveEntity(usualProblem);
            if(usualProblem.getId()<=0){
                return new BizResult(0,"添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 变更常见问题的状态
     * @return
     */
    public  BizResult updateUsualProblemStatus(UpdateStatusRequest request){
        if(request.getStatus()!=1&&request.getStatus()!=2){
            return  new BizResult(0,"参数异常");
        }
        var usualProblem= usualProblemRepository.updateStatus(request.getId(),request.getStatus());
        if(usualProblem.getId()==0){
            return new BizResult(0,"操作失败：请刷新后重试");
        }
        return new BizResult();
    }

    /**
     * 获取点赞记录
     * @return
     */
    public BizResult<Pager<UsualProblemScoreRecordDto>> getUsualProblemScoreRecordList(UsualProblemScoreRecordListRequest request){
        Criteria criteria = Criteria.where("MallID")
                .is(request.getMallID()).and("ProblemId").is(request.getId()).and("CommentType").is(request.getCommentType());
        var result = usualProblemScoreRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, UsualProblemScoreRecordDto.class, DBConsts.CREATE_TIME);
        return new BizResult(result);
    }
    //endregion

    //region 首页配置
    @Autowired
    private CustomComponentRepository componentRepository;

    private String componentCode="XingHe_Home_Page_Config";
    /**
     * 更新首页配置
     * @return
     */
    public  BizResult updateHomePageConfig(UpdateCustomComponentRequest request){
        var component = ModelConverterUtil.toVo(request, CustomComponent.class);
        component.setMallid(request.getMallID());
        component.setComponentCode(componentCode);
        defaualVal(component);
        if (componentRepository.existsByCode(request.getMallID(),component.getComponentCode())) {
            component=componentRepository.updateComponent(component);
            if(component==null){
                return new BizResult(0,"操作失败");
            }
        } else {
            component=componentRepository.saveEntity(component);
            if(component.getId()<=0){
                return new BizResult(0,"操作失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新首页配置
     * @return
     */
    public BizResult<String> getHomePageConfig(BaseMallIDRequest request)
    {
        var result= componentRepository.getComponent(request.getMallID(),componentCode);
        if(result==null){
            return new BizResult<>("");
        }else{
            return new BizResult<>(result.getComponentContent());
        }
    }
    //endregion

    //region  榜单
    @Autowired
    private BillboardRepository billboardRepository;

    @Autowired
    private BillboardDetailsRepository billboardDetailsRepository;

    /**
     * 获取榜单列表
     * @return
     */
    public BizResult<Pager<ShoppingMallListDto>> getBillboardList(ShoppingMallListRequest request)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        var result = billboardRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, ShoppingMallListDto.class, "Rank");
        return new BizResult(result);
    }

    /**
     * 获取榜单
     * @return
     */
    public BizResult updateBillboard(UpdateShoppingMallListRequest request){
        Billboard shoppingMallList = ModelConverterUtil.toVo(request, Billboard.class);
        shoppingMallList.setMallid(request.getMallID());
        defaualVal(shoppingMallList);
        if (shoppingMallList.getId() > 0) {
            shoppingMallList= billboardRepository.update(shoppingMallList);
            if(shoppingMallList==null){
                return new BizResult(0,"编辑失败");
            }
        } else {
            shoppingMallList.setStatus(2);
            if(shoppingMallList.getDataType()!=0){
                if(shoppingMallList.getTimeType()==null){
                    return new BizResult(0,"参数异常");
                }
                var time=getTime(shoppingMallList.getTimeType().intValue());
                if(time==null){
                    return new BizResult(0,"参数异常");
                }
                shoppingMallList.setStartTime(time.getT1());
                shoppingMallList.setEndTime(time.getT2());
            }
            shoppingMallList= billboardRepository.saveEntity(shoppingMallList);
            if(shoppingMallList.getId()<=0){
                return new BizResult(0,"添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取时间
     * @param timeType
     * @return
     */
    public Tuple2<LocalDateTime,LocalDateTime> getTime(int timeType){
        var now=LocalDateTime.now();
        var endTime=LocalDateTime.of(now.getYear(),now.getMonth(),now.getDayOfMonth(),0,0,0);
        switch (timeType)
        {
            case 1:
                return Tuples.of(endTime.plusMonths(-3),endTime);
            case 2:
                return Tuples.of(endTime.plusMonths(-1),endTime);
            case 3:
                return Tuples.of(endTime.plusDays(-7),endTime);
            default:
                return null;
        }
    }

    /**
     * 更新榜单状态
     * @return
     */
    public BizResult updateBillboardStatus(UpdateStatusRequest request) {
        if (request.getStatus() != -1 && request.getStatus() != 1 && request.getStatus() != 2) {
            return new BizResult(0, "参数异常");
        }
        if (request.getStatus() == 1) {
            if (billboardRepository.getBillboardCount(request.getMallID()) >= 6) {
                return new BizResult(0, "最多只能存在6个正常的榜单");
            }
        }
        var result = billboardRepository.updateStatus(request);
        if (result == null) {
            return new BizResult(0, "操作异常");
        }
        return new BizResult();
    }

    /**
     * 获取手动榜单类型
     * @return
     */
    public BizResult<Pager<ShoppingMallListDetailsDto>> getBillboardDetailsPageList(ShoppingMallListDetailsPageListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and("ListId").is(request.getListId());
        if(!StringUtils.isEmpty(request.getRefName())){
            Criteria refNameCriteria= Criteria.where("RefName").regex(".*" + request.getRefName() + ".*");
            Criteria refIdCriteria=null;
            try {
                refIdCriteria=Criteria.where("RefId").is(Long.parseLong(request.getRefName()));
            }catch (Exception ex)
            {

            }finally {
                if(refIdCriteria!=null){
                    criteria=criteria.orOperator(refNameCriteria,refIdCriteria);
                }else{
                    criteria=criteria.andOperator(refNameCriteria);
                }
            }
        }
        var result = billboardDetailsRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, ShoppingMallListDetailsDto.class, "Rank");
        return new BizResult(result);
    }

    /**
     * 更新榜单详情
     * @return
     */
    public BizResult  updateBillboardDetails(UpdateShoppingMallListDetailsRequest request){
        BillboardDetails billboardDetails = ModelConverterUtil.toVo(request, BillboardDetails.class);
        billboardDetails.setMallid(request.getMallID());
        defaualVal(billboardDetails);
        if (billboardDetails.getId() > 0) {
            billboardDetails = billboardDetailsRepository.update(billboardDetails);
            if(billboardDetails ==null){
                return new BizResult(0,"编辑失败");
            }
        } else {
            billboardDetails = billboardDetailsRepository.saveEntity(billboardDetails);
            if(billboardDetails.getId()<=0){
                return new BizResult(0,"添加失败");
            }
        }
        return new BizResult();
    }

    /**
     * 更新榜单内容的状态
     * @param request
     * @return
     */
    public BizResult updateBillboardDetailsStatus(UpdateStatusRequest request){
        if (request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        var result = billboardDetailsRepository.updateStatus(request);
        if (result == null) {
            return new BizResult(0, "操作异常");
        }
        return new BizResult();
    }
    //endregion

    //region 绑定车牌
    @Autowired
    private BindCarSettingRepository bindCarSettingRepository;

    @Autowired
    private  BindCarRepository bindCarRepository;

    @Autowired
    private ParkClient parkClient;

    /**
     * 获取绑定的车牌
     * @return
     */
    public BizResult<Pager<BindCarDto>> getBindCarList(BindCarListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.IS_DEL).is(false);
        if(request.getMallID()!=null){
            criteria = criteria.and(DBConsts.MAll_ID).is(request.getMallID());
        }else if(request.getGroupId()!=null){
            criteria = criteria.and("GroupId").is(request.getGroupId());
        }else{
            return new BizResult<>(0,"参数异常");
        }
        if(StringUtils.isEmpty(request.getCardNo())
                &&StringUtils.isEmpty(request.getMobile())
                &&StringUtils.isEmpty(request.getPlateNo())
                &&request.getTimeStart()==null&&request.getTimeEnd() == null){
            return new BizResult<>(0,"车牌号，手机号，会员卡号，绑定时间，至少选择一个");
        }
        if(StringUtils.isEmpty(request.getCardNo())
                &&StringUtils.isEmpty(request.getMobile())
                &&StringUtils.isEmpty(request.getPlateNo())&&request.getTimeStart().plusMonths(3).isBefore(request.getTimeEnd())){
            return new BizResult<>(0,"绑定时间查询时间差不能大于三个月");
        }
        if(request.getTimeStart()!=null&&request.getTimeEnd()!=null){
            if(request.getTimeEnd().isAfter(request.getTimeStart().plusYears(1))){
                return new BizResult<>(0,"绑定时间的开始时间和结束时间的时间差不能超过一年");
            }
        }else if(request.getTimeStart()==null&&request.getTimeEnd()==null){

        }else{
            return new BizResult<>(0,"绑定时间异常");
        }
        if (StringUtils.isNotEmpty(request.getCardNo())) {
            criteria = criteria.and("CardNo").is(request.getCardNo());
        }
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
        }
        if (StringUtils.isNotEmpty(request.getPlateNo())) {
            criteria.and("PlateNo").is(request.getPlateNo());
        }
        if(request.getHasBind()!=null){
            criteria.and("IsBind").is(request.getHasBind());
        }
        Criteria cri=null;
        if (request.getTimeStart() != null) {
            cri=Criteria.where("BindTime").gte(request.getTimeStart());
        }
        if (request.getTimeEnd() != null) {
            if(cri==null){
                cri= Criteria.where("BindTime").lt(request.getTimeEnd());
            }else{
                cri.lt(request.getTimeEnd());
            }
        }
        if(cri!=null){
            criteria.andOperator(cri);
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, "BindTime"));
        var result = bindCarRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, BindCarDto.class, sortFunction, null);
        return new BizResult<>(result);
    }

    /**
     * 解绑车牌
     * @return
     */
    public BizResult unBindCar(UnBindCarRequest request) {
        CMSUserDTO currentUser =AuthContextUtil.getCurrentUser();
        var bindCar = bindCarRepository.queryById(request.getId());
        if (bindCar == null) {
            return new BizResult(0, "没有可解绑的车牌");
        }
        var groupPlateNo = bindCarRepository.getPlateNoByGroupId(bindCar.getGroupId(), bindCar.getUserId(), bindCar.getPlateNo());
        if(CollectionUtils.isEmpty(groupPlateNo)){
            return new BizResult();
        }
        //region 解绑车牌
        BindCar unBindPlateNo=new BindCar();
        unBindPlateNo.setUnBindTime(LocalDateTime.now());
        unBindPlateNo.setUnBindMallId(bindCar.getMallid());
        unBindPlateNo.setUnBindType(1);
        unBindPlateNo.setHasBind(false);
        unBindPlateNo.setUnBindRemarks(request.getUnBindRemarks());
        unBindPlateNo.setUnBindOperator(currentUser.getName());
        unBindPlateNo.setUnBindOperatorId(currentUser.getId());
        bindCarRepository.BatchUnBind(groupPlateNo.stream().map(x->x.getId()).collect(Collectors.toList()), unBindPlateNo);
        //endregion
        //region 循环解绑车牌
        for (var plateNo: groupPlateNo) {
            try {
                com.jd.mallcoo.custom.mpcore.client.park.dto.UnBindCarRequest unBindCarRequest=new com.jd.mallcoo.custom.mpcore.client.park.dto.UnBindCarRequest();
                unBindCarRequest.setMallId(plateNo.getMallid());
                unBindCarRequest.setCarInputType(plateNo.getCarInputType());
                unBindCarRequest.setPlateNo(plateNo.getPlateNo());
                unBindCarRequest.setUserId(bindCar.getUserId());
                var bindCarRes=parkClient.UnBindCar(unBindCarRequest);
                bindCarRepository.updateLog(plateNo.getId(),"",bindCarRes.getCode()==1?"成功":bindCarRes.getMessage());
            }catch (Exception ex){
                bindCarRepository.updateLog(plateNo.getId(),"",ex.getMessage());
            }
        }
        //endregion
        return new BizResult();
    }
    /**
     * 获取绑定车牌配置
     * @param request
     * @return
     */
    public  BizResult<BindCarSettingDto>  getBindCarSetting(BindCarSettingRequest request){
        var setting=bindCarSettingRepository.getSetting(request.getProjectId(),request.getProjectType());
        if(setting==null){
            return new BizResult<>();
        }
        return  new BizResult<>(ModelConverterUtil.toVo(setting,BindCarSettingDto.class));
    }

    /**
     * 更新
     * @return
     */
    public BizResult updateBindCarSetting(UpdateBindCarSettingRequest request) {
        var newSetting = ModelConverterUtil.toVo(request, BindCarSetting.class);
        defaualVal(newSetting);
        var setting = bindCarSettingRepository.getSetting(request.getProjectId(), request.getProjectType());
        if (setting == null) {
            bindCarSettingRepository.saveEntity(newSetting);
            if(newSetting.getId()<=0){
                return new BizResult(0,"添加配置失败");
            }
        }
        newSetting=bindCarSettingRepository.updateSetting(newSetting);
        if(newSetting==null){
            return new BizResult(0,"更新配置失败");
        }
        return new BizResult();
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
    /**
     * 绑定车牌
     * @return
     */
    public BizResult bindCar(BindCarRequest request){
        CMSUserDTO currentUser =AuthContextUtil.getCurrentUser();
        //region 获取用户信息
        var mallCardRes =clientuser.getMallCard(new GetMallCardRequest(request.getMallID(),0,"",request.getMobile()));
        if(mallCardRes.getCode()!=1){
           throw  new BizException(mallCardRes.getCode(),mallCardRes.getMessage());
        }
        long userId=mallCardRes.getData().getUID();
        //endregion
        //region 获取集团ID
        var mallINfo=getMallInfoByMallId(request.getMallID());
        long groupId = mallINfo.GroupID;
        //endregion
        //region 判断车牌是否被绑定
        var bindPlateNos=bindCarRepository.getPlateNoByPlateNo(groupId, request.getCarInputType(),request.getPlateNo());
        var unUser=bindPlateNos.stream().filter(x->userId!=x.getUserId()).findFirst().orElse(null);
        if(unUser!=null) {
           return  new BizResult(0,"该车牌被其他用户绑定");
        }
        //endregion
        //region 获取绑定车牌配置
        var groupSetting=bindCarSettingRepository.getGroupSetting(groupId);
        var mallSetting=getMallBindCarSetting(request.getMallID());
        //endregion
        //region  计算总绑定车牌数
        //region 获取集团下的该用户绑定的车牌号
        var groupPlateNo=bindCarRepository.getPlateNoByGroupId(groupId,userId);
        List<BindCar> uniqueGroupPlateNo = groupPlateNo.stream()
                .collect(Collectors.groupingBy(
                        obj -> obj.getCarInputType() + "_" + obj.getPlateNo(), // 复合键
                        Collectors.collectingAndThen(
                                Collectors.toList(), // 将每组的元素收集到List中
                                list -> list.get(0) // 选择每组的第一个元素
                        )
                )).values().stream().collect(Collectors.toList());
        if(groupSetting!=null&&groupSetting.getBindCarNumber()<=uniqueGroupPlateNo.size()&&!uniqueGroupPlateNo.stream().anyMatch(x->x.getPlateNo().equals(request.getPlateNo()))){
            return new BizResult(0,"集团车辆绑定达到上限");
        }
        //endregion
        //region 该商场绑定的车牌
        var mallPlateNo=groupPlateNo.stream().filter(x->x.mallid.equals(request.getMallID())).collect(Collectors.toList());
        if(mallSetting!=null&&mallSetting.getBindCarNumber()<=mallPlateNo.size()&&!mallPlateNo.stream().anyMatch(x->x.getPlateNo().equals(request.getPlateNo()))){
            return new BizResult(0,"车辆绑定达到上限");
        }
        if(mallPlateNo.stream().anyMatch(x->x.getCarInputType().equals(request.getCarInputType())&&x.getPlateNo().equals(request.getPlateNo()))){
            return new BizResult(0,"车辆重复绑定");
        }
        //endregion
        //endregion
        //region 初始化PlateNo数据
        BindCar newPlateNo=new BindCar();
        // 商场集团信息
        newPlateNo.setMallid(request.getMallID());
        newPlateNo.setGroupId(groupId);
        newPlateNo.setMallName(mallINfo.MallName);
        //用户信息
        newPlateNo.setUserName(mallCardRes.getData().getUserName());
        newPlateNo.setMobile(mallCardRes.getData().getMobile());
        newPlateNo.setUserId(userId);
        //车牌信息
        newPlateNo.setPlateNo(request.getPlateNo());
        newPlateNo.setBindTime(LocalDateTime.now());
        newPlateNo.setCarInputType(request.getCarInputType());
        newPlateNo.setHasBind(true);
        newPlateNo.setDel(false);
        newPlateNo.setSource(BindSourceEnum.CUSTOM_ADMIN.getCode());
        newPlateNo.setCreateTime(LocalDateTime.now());
        newPlateNo.setUpdateTime(LocalDateTime.now());
        newPlateNo.setBindOperator(currentUser.getName());
        newPlateNo.setBindOperatorId(currentUser.getId());
        //endregion
        bindCarRepository.insert(newPlateNo);
        com.jd.mallcoo.custom.mpcore.client.park.dto.BindCarRequest bindCarRequest=new com.jd.mallcoo.custom.mpcore.client.park.dto.BindCarRequest();
        bindCarRequest.setMallId(request.getMallID());
        bindCarRequest.setBindTime(newPlateNo.getBindTime());
        bindCarRequest.setCarInputType(newPlateNo.getCarInputType());
        bindCarRequest.setPlateNo(newPlateNo.getPlateNo());
        bindCarRequest.setUserId(newPlateNo.getUserId());
        var bindCarRes=parkClient.BindCarCustomV1(bindCarRequest);
        bindCarRepository.updateLog(newPlateNo.getId(),bindCarRes.getCode()==1?"成功":"失败："+bindCarRes.getMessage(),"");
        if(bindCarRes.getCode()!=1){//绑定失败，删除记录
            bindCarRepository.updateBindStatus(newPlateNo.getId(),true);
        }
        return new BizResult(bindCarRes.getCode(),bindCarRes.getMessage());
    }

    /**
     * 获取商场绑定车牌配置
     * @return
     */
    public BindCarConfigResponse.BindCarSetting getMallBindCarSetting(long mallId) {
        GetBindCarConfigRequest request = new GetBindCarConfigRequest();
        request.setMallId(mallId);
        var bindCarSettingRes = parkClient.getBindCarConfig(request);
        if (bindCarSettingRes.getCode() != 1) {
            throw new BizException(bindCarSettingRes.getCode(), bindCarSettingRes.getMessage());
        }
        if (bindCarSettingRes.getData() == null || bindCarSettingRes.getData().getBindCarSetting() == null) {
            return null;
        }
        return bindCarSettingRes.getData().getBindCarSetting();
    }
    //endregion

    //region 黑卡升级
    @Autowired
    private  PreUpgradeBlackCardRecordRepository preUpgradeBlackCardRecordRepository;

    /**
     * 获取可同步的黑卡用户
     * @param request
     * @return
     */
     public BizResult<Pager<PreUpgradeBlackCardRecordDto>> getPreUpgradeBlackCardRecordList(PreUpgradeBlackCardRecordRequest request){
         Criteria criteria = Criteria.where("LastConsumeMallId")
                 .is(request.getMallID());
         if(!StringUtils.isEmpty(request.getKeyword())){
             criteria = criteria.orOperator(Criteria.where("Mobile").is(request.getKeyword()),
                     Criteria.where("CardNo").is(request.getKeyword()),
                     Criteria.where("NickName").is(request.getKeyword()));
         }
         if(request.getType()==1){
             criteria=criteria.and("Status").in(0,1);
         }else if(request.getType()==2){
             criteria=criteria.and("Status").in(2,3);
         }
         var result = preUpgradeBlackCardRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                 criteria, PreUpgradeBlackCardRecordDto.class, DBConsts.CREATE_TIME);
         return new BizResult(result);
     }

    /**
     * 更新状态
     * @return
     */
     public BizResult updatePreUpgradeBlackCardRecordStatus(UpdatePreUpgradeBlackCardRecordStatusRequest request) {
         if (request.getStatus() != 1 && request.getStatus() != 2 && request.getStatus() != 3) {
             return new BizResult(0, "参数异常");
         }
         var record = preUpgradeBlackCardRecordRepository.queryById(request.getId());
         if (record == null || record.getLastConsumeMallId() != request.getMallID()) {
             return new BizResult(0, "数据不存在");
         }
         if (record.getStatus() != 0&&request.getStatus() == 1) {
             return new BizResult(0, "不支持此操作，请刷新重试");
         }
         if((request.getStatus()==2||request.getStatus()==3)&&(record.getStatus()!=0&&record.getStatus()!=1)){
             return new BizResult(0, "不支持此操作，请刷新重试");
         }
         var remarks="";
         if(request.getStatus()==1){
             remarks+="暂不处理："+request.getRemarks();
         }
         if(request.getStatus()==3){
             remarks+="不予处理";
             var cardRes = clientuser.getMallCard(new GetMallCardRequest(record.getLastConsumeMallId(), 0, record.getCardNo(), ""));
             if (cardRes.getCode() != 1) {
                 throw new BizException(cardRes.getCode(), cardRes.getMessage());
             }
             record.setCardTypeIdAfter( cardRes.getData().getCardTypeID() != null ? Long.valueOf(cardRes.getData().getCardTypeID()) : null);
             record.setCardTypeNameAfter(cardRes.getData().getCardTitle());
         }
         if(request.getStatus()==2){//升级
             var cardConfig = getExtConfig(record.getLastConsumeMallId(), "Xinghe_BlackCardUpgrade_Config");
             if(cardConfig==null){
                 return new BizResult(0, "未查询到可调整的卡");
             }
             var mallCardSetting = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(record.getLastConsumeMallId()));
             if (mallCardSetting.getCode() != 1) {
                 throw new BizException(mallCardSetting.getCode(), mallCardSetting.getMessage());
             }
             var cardRes = clientuser.getMallCard(new GetMallCardRequest(record.getLastConsumeMallId(), 0, record.getCardNo(), ""));
             if (cardRes.getCode() != 1) {
                 throw new BizException(cardRes.getCode(), cardRes.getMessage());
             }

             var tagCardLevel = mallCardSetting.getData().stream().filter(x -> x.getCode().equals(cardConfig)).findAny();
             if(tagCardLevel.isEmpty()){
                 throw new BizException(0,"未获取到目标卡等级");
             }

             if(tagCardLevel.get().getCardLevel()<=cardRes.getData().getCardLevel()){
                 throw new BizException(0, "目标卡登记低于当前卡等级");
             }
             //region 获取卡等级
             UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
             updateMallCardRequest.setMallId(record.getLastConsumeMallId());
             updateMallCardRequest.setuId(record.getUserId());
             Map<String, String> map = new HashMap<>();
             map.put("MemberCardConfigID", String.valueOf(tagCardLevel.get().getId()));
             map.put("GraderecordRemark", "定制功能：黑钻卡升级");
             updateMallCardRequest.setUpdateDic(map);
             var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
             if (updateCardRes.getCode() != 1) {
                 throw new BizException(updateCardRes.getCode(),updateCardRes.getMessage());
             }
             remarks="已升级";
             record.setCardTypeIdAfter(tagCardLevel.get().getId());
             record.setCardTypeNameAfter(tagCardLevel.get().getTitle());
         }
         preUpgradeBlackCardRecordRepository.updateStatus(request.getId(),
                 request.getStatus(),request.getRemarks(),
                 new ConciseOperateLog(getCurrUser().getId(),
                         getCurrUser().getName(),LocalDateTime.now(),
                         remarks),record.getCardTypeNameAfter(),record.getCardTypeIdAfter());
         return new BizResult();
     }

    /**
     * 更新数据
     * @param request
     * @return
     */
    public BizResult batchUpdateStatus(UpdateStatusRequest request) {
         preUpgradeBlackCardRecordRepository.deleteStatus(request.getId());
         return new BizResult();
    }
    //endregion
}
