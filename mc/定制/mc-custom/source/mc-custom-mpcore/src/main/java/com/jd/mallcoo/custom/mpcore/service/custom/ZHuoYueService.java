package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.collection.CollectionUtil;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.user.CredentialsTypeEnum;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.zhuoyue.SearchFoundDto;
import com.jd.mallcoo.custom.mp.contract.request.henglong.zhuoyue.UserAndMallCardModel;
import com.jd.mallcoo.custom.mp.contract.request.zhuoyue.*;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.bi.ClientBI;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.GetGroupMallRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.MallInfoSimpleModel;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.MallInfoSimpleModelList;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.mpcore.client.park.ParkClient;
import com.jd.mallcoo.custom.mpcore.client.park.dto.PlateNoByUIDModel;
import com.jd.mallcoo.custom.mpcore.client.park.dto.PlateNoByUIDRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhuoyue.MemberExtRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.zhuoyue.SearchFoundRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue.MemberExt;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhuoyue.SearchFound;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.Callable;
import java.util.concurrent.Future;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2023-03-29
 */
@Service
public class ZHuoYueService extends ServiceBase {
    @Autowired
    private ClientUser clientUser;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private ClientBI clientBI;

    @Autowired
    private MemberExtRepository memberExtRepository;

    @Autowired
    private ParkClient parkClient;

    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;

    /**
     * 获取用户和会员信息
     * @param request
     * @return
     */
    public BizResult getUserAndMallCard(SelectUserAndMallCardRequest request) {
        var result = new UserAndMallCardModel();
//        ThreadPoolExecutor threadPoolExecutor = new ThreadPoolExecutor(3, 3, 10L, TimeUnit.SECONDS, new LinkedBlockingDeque<>());
        //region 获取集团商场下的所有商场
        Future<ResponseModel<MallInfoSimpleModelList>> groupMallFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public ResponseModel<MallInfoSimpleModelList> call() throws Exception {
                return mallClient.GetGroupMallList(new GetGroupMallRequest(request.getMallID()));
            }
        });
        List<Long> malls = new ArrayList<>();
        List<MallInfoSimpleModel> simpleMalls=new ArrayList<>();
        //endregion
        //region 根据手机号，获取会员卡号获取用户id
        Future<BaseMcAPIResponse<UserBatchDicCModel>> userBatchFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseMcAPIResponse<UserBatchDicCModel> call() throws Exception {
                GetUserBatchRequest getUserBatchRequest=new GetUserBatchRequest();
                getUserBatchRequest.GetList=new ArrayList<>();
                GetUserBatchRequest.GetUserBatchModel requestItem=new GetUserBatchRequest.GetUserBatchModel();
                requestItem.MallID=request.getMallID();
                requestItem.ParaType=request.getType()+1;
                requestItem.ParaValue=request.getKeyWord();
                requestItem.RefID=request.getKeyWord();
                getUserBatchRequest.GetList.add(requestItem);
                return clientUser.GetUserBatch(getUserBatchRequest);
            }
        });
        //endregion
        try {
            //region 获取集团
            var groupMallRes = groupMallFuture.get();
            if (groupMallRes.getCode() != 1) {
                return new BizResult(groupMallRes.getCode(),groupMallRes.getMessage());
            }else if( groupMallRes.getData() == null || CollectionUtils.isEmpty(groupMallRes.getData().List)){
                return new BizResult(0,"未查询到集团信息");
            }
            malls.addAll(groupMallRes.getData().List.stream().map(x -> x.MallID).distinct().collect(Collectors.toList()));
            simpleMalls.addAll(groupMallRes.getData().List);
            //endregion
            //region 根据手机号，获取会员卡号获取用户id
            var userBatchRes=userBatchFuture.get();
            if (userBatchRes.getCode() != 1) {
                return new BizResult(userBatchRes.getCode(), userBatchRes.getMessage());
            }
            else if(userBatchRes.getData()==null||userBatchRes.getData().UserBatchDic==null||userBatchRes.getData().UserBatchDic.isEmpty())
            {
                return new BizResult(userBatchRes.getCode(), "未查询到用户id");
            }
            var userItem=userBatchRes.getData().UserBatchDic.get(request.getKeyWord());
            if(userItem==null){
                return new BizResult(0, "未查询到用户");
            }
            result.setUserId(userItem.UserID);
            //endregion
        } catch (Exception ex) {
            return new BizResult(0, "查询异常：" + ex.getMessage());
        }
        //region  获取用户信息
        Future<BaseMcAPIResponse<UserCModel>> userFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseMcAPIResponse<UserCModel> call() throws Exception {
                return clientUser.getUser(new GetUserRequest(request.getMallID(), "", result.getUserId()));
            }
        });
        //endregion
        //region 获取会员卡信息
        Future<BaseMcAPIResponse<GetMallCardResponse>> mallCardFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseMcAPIResponse<GetMallCardResponse> call() throws Exception {
                return clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), result.getUserId(),"", ""));
            }
        });
        //endregion
        //region 获取最后一次卡等级升级时间
        Future<BaseMcAPIResponse<GradeRecordCModel>> lastGradeFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseMcAPIResponse<GradeRecordCModel> call() throws Exception {
                return clientUser.GetLastGradeRecord(new GetGradeRecordRequest(request.getMallID(), result.getUserId()));
            }
        });
        //endregion
        //region 获取消费积分
        Future<BaseMcAPIResponse<ConsumeBonusModel>> consumeFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public BaseMcAPIResponse<ConsumeBonusModel> call() throws Exception {
                var consumeRequest = new GetGroupConsumeBonusModelRequest();
                consumeRequest.MallIDList = malls;
                consumeRequest.UserID = result.getUserId();
                consumeRequest.PageSize = 1;
                return clientUser.GetGroupConsumeBonusList(consumeRequest);
            }
        });
        //endregion
        //region 获取车牌号
        Future<McBaseResponse<List<PlateNoByUIDModel>>> plateNoFuture = threadPoolExecutor.submit(new Callable() {
            @Override
            public McBaseResponse<List<PlateNoByUIDModel>> call() throws Exception {
                var PlateNoByUIDRequest = new PlateNoByUIDRequest();
                PlateNoByUIDRequest.setMallID(request.getMallID());
                PlateNoByUIDRequest.setUid(result.getUserId());
                return parkClient.GetPlateNoByUID(PlateNoByUIDRequest);
            }
        });
        //endregion
        try {
            //region 获取会员
            var mallCardRes = mallCardFuture.get();
            if (mallCardRes.getCode() != 1) {
                result.setCardStatus(false);
                result.setCardMessage(mallCardRes.getMessage());
            }
           else if (mallCardRes.getData() == null) {
                result.setCardStatus(false);
                result.setCardMessage("未获取到会员");
            } else {
                result.setUserId(mallCardRes.getData().getUID());
                result.setCardStatus(true);
                result.setCardTypeID(mallCardRes.getData().getCardTypeID());
                result.setCardNo(mallCardRes.getData().getCardNo());
                result.setApplyTime(mallCardRes.getData().getApplyTime());
                if (mallCardRes.getData().getSourceMallID() != null) {
                    var mall = simpleMalls.stream().filter(x -> mallCardRes.getData().getSourceMallID().equals(x.MallID)).findFirst().orElse(null);
                    if (mall != null) {
                        result.setSourceMallName(mall.MallName);
                    }
                }
                result.setCardTitle(mallCardRes.getData().getCardTitle());
                result.setBonus(mallCardRes.getData().getBonus());
            }

            //endregion
            //region 获取用户
            var userRes = userFuture.get();
            if (userRes.getCode() != 1) {
                return new BizResult(userRes.getCode(), userRes.getMessage());
            }
            if (userRes.getData() == null) {
                return new BizResult(0, "为查询到用户");
            }
            result.setUserId(userRes.getData().getId());
            result.setUserName(userRes.getData().getUserName());
            result.setNickName(userRes.getData().getNickName());
            result.setGender(userRes.getData().getGenderNew() == 1 ? "男" : userRes.getData().getGenderNew() == 2 ? "女" : "未知");
            result.setAge(userRes.getData().getAgeNew());
            result.setMobile(userRes.getData().getMobile());
            result.setBirthday(userRes.getData().getBirthday());
            result.setCredentialsType(CommonEnum.getEnum(userRes.getData().getCredentialsType(), CredentialsTypeEnum.class).getDesc());
            result.setCredentials(userRes.getData().getCredentials());
            result.setEmail(userRes.getData().getEmail());
            result.setAddress(userRes.getData().getAddress());
            //endregion
            //region 获取最后一次卡等级升级时间
            var lastGradeRes = lastGradeFuture.get();
            if (lastGradeRes.getCode() == 1 && lastGradeRes.getData() != null) {
                result.setLastGradeTime(lastGradeRes.getData().CreateTime);
            }
            //endregion
            //region 最后一次消费时间和最后一次消费金额
            var consumeRes = consumeFuture.get();
            if (consumeRes.getCode() == 1 && consumeRes.getData() != null&&!CollectionUtils.isEmpty(consumeRes.getData().ConsBonusDetailList)) {
                var consume=consumeRes.getData().ConsBonusDetailList.get(0);
                result.setLastConsumeTime(consume.TradeTime);
                var mall = simpleMalls.stream().filter(x -> consume.MallID==x.MallID).findFirst().orElse(null);
                if (mall != null) {
                    result.setLastConsumeMallName(mall.MallName);
                }
            }
            //endregion
            //region 查询定制备注
            try {
                 var ext=memberExtRepository.getMemberExtByUserId(result.getUserId());
                 if(ext!=null){
                     result.setMemberRemarks(ext.getRemarks());
                 }
            }catch (Exception ex)
            {

            }
            //endregion
            //region  获取车牌号
            var plateNoRes=plateNoFuture.get();
            if (plateNoRes.getCode() == 1 && plateNoRes.getData() != null&&!CollectionUtils.isEmpty(plateNoRes.getData())) {
                result.setCarNo(StringUtils.join(plateNoRes.getData().stream().map(x->x.getPlateNo()).collect(Collectors.toList()), ","));
            }
            //endregion
        } catch (Exception ex) {

        }
        return new BizResult(result);
    }

    /**
     * 获取清零积分
     * @param request
     * @return
     */
    public BizResult<UserExpiredBounsModel> getUserExpiredBouns(BaseIdRequest request){
        UserExpiredBounsRequest userExpiredBounsRequest=new UserExpiredBounsRequest();
        userExpiredBounsRequest.setUserId(request.getId());
        userExpiredBounsRequest.setMallId(request.getMallID());
         var res=clientUser.GetUserExpiredBouns(userExpiredBounsRequest);
        if(res.getCode()!=1){
            return  new BizResult<>(res.getCode(),res.getMessage());
        }
        UserExpiredBounsModel result=new UserExpiredBounsModel();
        result.setClearTime(res.getData().getClearTime());
        result.setRealClearTime(res.getData().getRealClearTime());
        result.setBonus(res.getData().getBonus());
        return  new BizResult<>(result);
    }

    /**
     * 升降级规则
     * @param request
     * @return
     */
    public BizResult getMallCardUpCondition(BaseIdRequest request){
        GradeMarginConditionModelRequest GradeMarginConditionModelRequest=new GradeMarginConditionModelRequest();
        GradeMarginConditionModelRequest.setUserId(request.getId());
        GradeMarginConditionModelRequest.setMallId(request.getMallID());
        var res=clientUser.GetMallCardUpCondition(GradeMarginConditionModelRequest);
        if(res.getCode()!=1){
            return  new BizResult<>(res.getCode(),res.getMessage());
        }
        return  new BizResult(res.getData());
    }

    /**
     * 预降级记录
     * @param request
     * @return
     */
    public BizResult getMallCardPreDeCondition(BaseIdRequest request){
        GetMallCardPreDeConditionRequest GetMallCardPreDeConditionRequest=new GetMallCardPreDeConditionRequest();
        GetMallCardPreDeConditionRequest.setUserId(request.getId());
        GetMallCardPreDeConditionRequest.setMallId(request.getMallID());
        var res=clientUser.GetMallCardPreDeCondition(GetMallCardPreDeConditionRequest);
        if(res.getCode()!=1){
            return  new BizResult<>(res.getCode(),res.getMessage());
        }
        return  new BizResult(res.getData());
    }

    /**
     * 获取用户标签
     * @param userId
     * @param mallId
     * @param isGroup
     * @return
     */
    public BizResult getUserTags(long userId,long mallId,boolean isGroup){
        UserTagsRequest UserTagsRequest=new UserTagsRequest();
        UserTagsRequest.setUid(userId);
        UserTagsRequest.setMallID(mallId);
        UserTagsRequest.setGroup(isGroup);
        var res=clientBI.GetUserTags(UserTagsRequest);
        if(res.getStatus()!=1){
            return  new BizResult<>(res.getStatus(),res.getMsg());
        }
        return  new BizResult(res.getTags());
    }
    /**
     * 更新会员附属信息
     * @return
     */
    public BizResult updateMemberExt(UpdateMemberExtRequest request){
        var ext=memberExtRepository.getMemberExtByUserId(request.getId());
        if(ext==null){
            ext= MemberExt.CreateEntity(MemberExt.class);
            ext.setRemarks(request.getRemarks());
            ext.setMallId(request.getMallID());
            ext.setUserId(request.getId());
            ext.setIsDel(false);
            defaualVal(ext);
             ext=memberExtRepository.saveEntity(ext);
             if(ext.getId()>0){
                 return  new BizResult();
             }
        }else
        {
            defaualVal(ext);
            ext.setRemarks(request.getRemarks());
            ext.setMallId(request.getMallID());
            ext=memberExtRepository.updateExt(ext);
            if(ext!=null){
                return  new BizResult();
            }
        }
        return  new BizResult(0,"保存失败");

    }

    @Autowired
    private SearchFoundRepository searchFoundRepository;
    //region 搜索发现

    /**
     * 更新搜索发现
     * @param request
     * @return
     */
    public BizResult updateSearchFound(UpdateSearchFoundRequest request) {
        var model = ModelConverterUtil.toVo(request, SearchFound.class);
        model.setMallid(request.getMallID());
        model.setStatus(0);
        defaualVal(model);
        if(model.getId()<=0){
            model=searchFoundRepository.saveEntity(model);
            if (model.getId() <= 0) {
                return new BizResult(0, "添加失败");
            }
        }else{
            model.setId(request.getId());
            model = searchFoundRepository.updateSearchFound(model);
            if (model == null || model.getId() <= 0) {
                return new BizResult(0, "编辑失败");
            }
        }
        return new BizResult();
    }

    /**
     * 获取搜索发现列表
     * @param request
     * @return
     */
    public BizResult getSearchFoundList(SearchFoundListRequest request){
        var where = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (request.getStatus() != null) {
            where = where.and("Status").is(request.getStatus());
        }
        if(!StringUtils.isEmpty(request.getContent())){
            Pattern pattern = Pattern.compile("^.*" + request.getContent() + ".*$", Pattern.CASE_INSENSITIVE);
            where=where.and("Content").regex(pattern);
        }
        if(!StringUtils.isEmpty(request.getRemarks())){
            Pattern pattern = Pattern.compile("^.*" + request.getRemarks() + ".*$", Pattern.CASE_INSENSITIVE);
            where=where.and("Remarks").regex(pattern);
        }
        var list = searchFoundRepository.getPage(request.getPageIndex(),
                request.getPageSize(), where, SearchFoundDto.class, DBConsts.ID, null);
        return new BizResult<>(list);
    }

    /**
     * 查询搜索发现详情
     * @param request
     * @return
     */
    public BizResult getSearchFound(BaseIdRequest request)
    {
        var model= searchFoundRepository.queryById(request.getId());
        if(model==null||model.getIsDel()){
            return new BizResult(0, "数据不存在");
        }
        return new BizResult(ModelConverterUtil.toVo(model,SearchFoundDto.class));
    }

    public BizResult updateSearchFoundStatus(UpdateSearchFoundStatusRequest request) {
        if ((request.getId() == null || request.getId() <= 0) && CollectionUtil.isEmpty(request.getIds())) {
            return new BizResult(0, "参数异常");
        }
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult(0, "参数异常");
        }
        searchFoundRepository.updateSearchFoundStatus(request);
        return new BizResult( );
    }
    //endregion
}
