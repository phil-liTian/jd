package com.jd.mallcoo.custom.mpcore.service.custom;

import cn.hutool.core.collection.CollectionUtil;
import cn.hutool.core.date.DateTime;
import cn.hutool.core.util.StrUtil;
import com.alibaba.excel.EasyExcel;
import com.google.common.base.Joiner;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.PaymentMethodEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.mp.contract.dto.tianhuan.xingdong.*;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.mp.contract.request.tianhuan.xingdong.*;
import com.jd.mallcoo.custom.mpcore.client.bi.ClientBI;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagResponseModel;
import com.jd.mallcoo.custom.mpcore.client.bi.dto.UserTagsRequest;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetRuleDetailByIDParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponEntity;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponsParam;
import com.jd.mallcoo.custom.mpcore.client.gift.GiftClient;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftInfoDetailRequest;
import com.jd.mallcoo.custom.mpcore.client.hui.HuiClient;
import com.jd.mallcoo.custom.mpcore.client.hui.dto.PromotionDetailRequest;
import com.jd.mallcoo.custom.mpcore.client.medal.MedalClient;
import com.jd.mallcoo.custom.mpcore.client.mpMallClient.MpServiceClient;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.MemberCardConfigModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.THCradBackGroundRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.THGiftRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.THGiftTypeRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.THPreferentialRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong.XingdongActivityRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong.XingdongExchangeRecordRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong.XingdongRightsCategoryRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.tianhuan.xingdong.XingdongRightsRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.EasyExcelUtils;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THCradBackGround;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THGift;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THGiftType;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.THPreferential;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.nationalCoupon.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongActivity;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRights;
import com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong.XingdongRightsCategory;
import com.jd.mallcoo.mall.contract.service.AddExportRequest;
import com.jd.mallcoo.mall.contract.service.GetExportRequest;
import com.jd.mallcoo.mall.contract.service.UpdateExportRequest;
import com.jd.mallcoo.mall.contract.service.dto.ExportDTO;
import com.jd.mallcoo.mall.contract.service.dto.ExportSimDTO;
import com.jd.mallcoo.multimedia.upload.client.enums.AuthTypeEnum;
import com.jd.mallcoo.multimedia.upload.client.model.FileRes;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import org.springframework.web.bind.annotation.RequestBody;

import java.io.File;
import java.io.InputStream;
import java.math.BigDecimal;
import java.math.RoundingMode;
import java.util.*;
import java.util.function.Consumer;
import java.util.function.Function;
import java.util.regex.Pattern;
import java.util.stream.Collectors;
import java.util.stream.Stream;

@Service
public class THService extends ServiceBase {
    @Autowired
    private THCradBackGroundRepository thCradBackGroundRepository;
    @Autowired
    private THPreferentialRepository thPreferentialRepository;
    @Autowired
    private THGiftTypeRepository thGiftTypeRepository;
    @Autowired
    private THGiftRepository thGiftRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private HuiClient huiClient;
    @Autowired
    private GiftClient giftClient;


    /**
     * 卡等级背景图
     *
     * @param request
     * @return
     */
    public List<CradBackGroundListResponse> CradBackGroundList(CradBackGroundListRequest request) {
        var where = Criteria.where("MallID").is(request.getMallID());
        var result = thCradBackGroundRepository.query(where, CradBackGroundListResponse.class);
        var cardData = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
        if (cardData.getCode() == 1) {
            for (MemberCardConfigModel item : cardData.getData()) {
                var temp = result.stream().filter(x -> item.getId() == x.getCardTypeID()).findFirst();
                if (temp.isEmpty()) {
                    result.add(new CradBackGroundListResponse() {{
                        setCardTypeID(item.getId());
                        setCardTitle(item.getTitle());
                    }});
                }else {
                    temp.get().setCardTitle(item.getTitle());
                }
            }
        }
        return result;
    }

    /**
     * 保存卡等级背景图
     *
     * @param request
     * @return
     */
    public Boolean SaveCradBackGround(SaveCradBackGroundRequest request) {
        for (SaveCradBackGroundRequest.CradBackGround item : request.getCradBackGrounds()) {
            THCradBackGround entity = THCradBackGround.CreateEntity(THCradBackGround.class);
            BeanUtils.copyProperties(item, entity);
            defaualVal(entity, request);
            thCradBackGroundRepository.saveEntity(entity);
        }
        return true;
    }

    /**
     * 优惠列表
     *
     * @param request
     * @return
     */
    public Pager<THPreferentialListResponse> THPreferentialList(THPreferentialListRequest request) {
        var where = createMallIdCriteria(request);
        if (!StrUtil.isEmpty(request.getName())) {
            contain(where, "PreferentialName", request.getName());
        }
        return thPreferentialRepository.getPage(request.getPageModel(), where, THPreferentialListResponse.class);
    }

    /**
     * 保存优惠
     *
     * @param request
     * @return
     */
    public Boolean savePreferential(SavePreferentialRequest request) {
        var detail = huiClient.promotionDetail(new PromotionDetailRequest() {{
            setMallid(request.getMallID());
            setId(request.getPreferentialId());
        }});
        if (detail.getCode() == 1 && detail.getData() != null) {
            var entity =THPreferential.CreateEntity(THPreferential.class) ;
            BeanUtils.copyProperties(request,entity);
            defaualVal(entity, request);
            entity.setPreferentialImg(detail.getData().Photo);
            entity.setPreferentialSmallImg(detail.getData().PhotoForList);
            entity.setPreferentialSubTitle(detail.getData().SubTitle);
            entity.setStatus(1);
            thPreferentialRepository.saveEntity(entity);
        } else {
            throw new BizException(0, "未找到优惠详情");
        }
        return true;
    }

    /**
     * 删除优惠
     *
     * @param request
     * @return
     */
    public Boolean delPreferential(IdRequest request) {
        return del(thPreferentialRepository, new THPreferential(), request);
    }


    /**
     * 礼品列表
     *
     * @param request
     * @return
     */
    public Pager<GiftListResponse> giftList(GiftListRequest request) {
        var where = createMallIdCriteria(request);
        if(!StrUtil.isEmpty(request.getName())){
            where= contain(where,"GiftName",request.getName());
        }
        if(!StrUtil.isEmpty(request.getTypeName())){
            where.and("TypeName").is(request.getTypeName());
        }
        return thGiftRepository.getPage(request.getPageModel(), where, GiftListResponse.class);
    }

    /**
     * 保存礼品配置
     *
     * @param request
     * @return
     */
    public Boolean saveGift(SaveGiftRequest request) {
        var giftdetail = giftClient.GetGiftInfoDetail(new GiftInfoDetailRequest() {{
            MallID = request.getMallID();
            GID = request.getGiftId();
        }});
        if (giftdetail.Code == 1 && giftdetail.Data != null) {
            var where = createMallIdCriteria(request);
            var giftcount = thGiftRepository.query(where.and("GiftId").is(request.getGiftId()));
            if(request.getId()==0){
                if (giftcount.size() != 0) {
                    throw new BizException(0, String.format("已添加了礼品：%s", request.getGiftName()));
                }
            }else {
                var count = giftcount.stream().filter(x -> x.getId() != request.getId()).count();
                if (count != 0) {
                    throw new BizException(0, String.format("已添加了礼品：%s", request.getGiftName()));
                }
            }
            var entity = THGift.CreateEntity(THGift.class);
            BeanUtils.copyProperties(request, entity);
            defaualVal(entity, request);
            entity.setGiftImg(giftdetail.Data.Photos);
            entity.setGiftPhoto(giftdetail.Data.p);
            entity.setStatus(giftdetail.Data.GiftDetailStatus);//记录状态
            if(giftdetail.Data.iht){
                entity.setGiftPhoto(giftdetail.Data.tn);
            }
            entity.setOrderRank(giftdetail.Data.OrderRank);
            entity.setTypeId(giftdetail.Data.GiftCategoryID);
            thGiftRepository.saveEntity(entity);
            var count = thGiftTypeRepository.count(Criteria.where("TypeId").is(giftdetail.Data.GiftCategoryID));
            if (count == 0) {
                var gift_type = THGiftType.CreateEntity(THGiftType.class);
                gift_type.setTypeName(request.getTypeName());
                gift_type.setTypeId(giftdetail.Data.GiftCategoryID);
                defaualVal(gift_type, request);
                thGiftTypeRepository.saveEntity(gift_type);
            }
            return true;
        } else {
            throw new BizException(0, "未找到礼品信息");
        }
    }

    /**
     * 删除礼品配置
     *
     * @param request
     * @return
     */
    public Boolean delGift(IdRequest request) {
        var entity = thGiftRepository.queryById(request.getId());
        if (entity == null) {
            throw new BizException(0, "礼品不存在");
        }
        var result = del(thGiftRepository, new THGift(), request);
        if (result) {
            var count = thGiftRepository.count(Criteria.where("TypeName").is(entity.getTypeName()));
            if (count == 0) {
                var where=createMallIdCriteria(request);
                where.and("TypeId").is(entity.getTypeId());
                var type= thGiftTypeRepository.queryOne(where);
                if(type!=null){
                    thGiftTypeRepository.delById(type.CreateEntity());
                }
            }
        }
        return result;
    }

    public List<String> giftType(BaseMallIDRequest request) {
        var list = thGiftTypeRepository.queryByMallId(request.getMallID());
        return list.stream().map(x -> x.getTypeName()).collect(Collectors.toList());
    }


    public Boolean updateStatus(BaseMallIDRequest request) {

        var whereList = Criteria.where("MallID").is(request.getMallID()).orOperator(Criteria.where("Status").isNullValue(),Criteria.where("Status").exists(false));
        var giftList = thGiftRepository.query(whereList);//可兑换的礼品 及 null
        //刷新状态
        for (THGift giftModel : giftList) {
            THGift dbGift = giftModel.CreateEntity();
            dbGift.setStatus(1);
            thGiftRepository.saveEntity(dbGift);
        }
        
        var promotionList = thPreferentialRepository.query(whereList);//可兑换的礼品 及 null
        //刷新状态
        for (THPreferential promotionModel : promotionList) {
            THPreferential dbPromotion = promotionModel.CreateEntity();
            dbPromotion.setStatus(1);
            thPreferentialRepository.saveEntity(dbPromotion);
        }

        return true;
    }

    //region  全民惠

    @Autowired
    private NationalActivityCategoryRepository nationalActivityCategoryRepository;

    @Autowired
    private NationalActivityRepository nationalActivityRepository;

    @Autowired
    private NationalActivityPutRepository nationalActivityPutRepository;

    @Autowired
    private ClientBI clientBI;

    @Autowired
    private NationalCategoryBannerRepository nationalCategoryBannerRepository;

    @Autowired
    private AsyncService asyncService;

    @Autowired
    private NationalExchangeRecordRepository nationalExchangeRecordRepository;

    @Autowired
    private  NationalImportRecordRepository nationalImportRecordRepository;

    @Autowired
    private  NationalStockRuleRepository nationalStockRuleRepository;
    /**
     * 分页获取活动数据
     * @param request
     * @return
     */
    public BizResult<Pager<CategoryDto>> getActivityCategoryPageList(ActivityCategoryPageListRequest request){

        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        var result = nationalActivityCategoryRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, CategoryDto.class, DBConsts.ID);
        return new BizResult(result);
    }

    /**
     * 更新活动
     * @return
     */
    public BizResult updateActivityCategory(UpdateActivityCategoryRequest request){
        var newCategory= ModelConverterUtil.toVo(request, NationalCategory.class);
        newCategory.setMallid(request.getMallID());
        defaualVal(newCategory);
         if(newCategory.getId()>0){
             var oldCategory= nationalActivityCategoryRepository.getCategory(newCategory.getMallid(),newCategory.getId());
             if(oldCategory==null){
                 return new BizResult(0,"活动分类不存在");
             }
             newCategory= nationalActivityCategoryRepository.updateCategory(newCategory);
         }else{
             newCategory= nationalActivityCategoryRepository.saveEntity(newCategory);
         }
         if(newCategory!=null&&newCategory.getId()>0){
             return new BizResult(1,"操作成功");
         }
         return new BizResult(0,"操作失败");
    }

    /**
     * 变更活动状态
     * @return
     */
    public BizResult updateActivityCategoryStatus(UpdateStatusRequest request){
        if(request.getId()<=0){
          return new BizResult(0,"参数异常");
        }
        if(request.getStatus()!= ActivityStatusEnum.NORMAL.getCode()&&request.getStatus()!=ActivityStatusEnum.FREEZE.getCode()){
            return new BizResult(0,"参数异常");
        }
        var oldCategory= nationalActivityCategoryRepository.getCategory(request.getMallID(),request.getId());
        if(oldCategory==null){
            return new BizResult(0,"活动分类不存在");
        }
        oldCategory.setStatus(request.getStatus());
        defaualVal(oldCategory);
        oldCategory= nationalActivityCategoryRepository.updateCategoryStatus(oldCategory);
        if(oldCategory==null){
            return new BizResult(0,"操作异常");
        }
        return new BizResult(1,"操作成功");
    }


    /**
     * 获取分类详情
     * @return
     */
    public BizResult<CategoryDto> getCategory(BaseIdRequest  request){
        var oldCategory= nationalActivityCategoryRepository.getCategory(request.getMallID(),request.getId());
        if(oldCategory==null){
            return new BizResult(0,"活动分类不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(oldCategory,CategoryDto.class));
    }

    /**
     * 券分页接口
     * @return
     */
    public  BizResult<Pager<BaseActivityDto>> getActivityPageList(ActivityPageListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getKeyWord())){
            Pattern pattern = Pattern.compile("^.*" + request.getKeyWord() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        if(request.getStatus()!=null){
            criteria=criteria.and(DBConsts.STATUS).is(request.getStatus());
        }
        if(request.getCardTypeId()!=null){
            criteria=criteria.and("CardTypeIds").in(request.getCardTypeId());
        }
        if(request.getPaymentMethod()!=null){
            if(request.getPaymentMethod()==PaymentMethodEnum.FREE.getCode()){
                criteria=criteria.and("PaymentMethod").is(PaymentMethodEnum.POINT.getCode()).and("Bonus").is(0);
            }else if(request.getPaymentMethod()==PaymentMethodEnum.POINT.getCode()){
                criteria=criteria.and("PaymentMethod").is(PaymentMethodEnum.POINT.getCode()).and("Bonus").gt(0);
            }else{
                criteria=criteria.and("PaymentMethod").is(request.getPaymentMethod());
            }
        }
        var result = nationalActivityRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, BaseActivityDto.class, "Rank");
        return new BizResult<>(result);
    }

    /**
     * 券分页接口
     * @return
     */
    public  BizResult<Pager<BaseActivityDto>> getActivitySelectPageList(ActivityPageListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and(DBConsts.STATUS).is(ActivityStatusEnum.NORMAL.getCode());
        if(!StringUtils.isEmpty(request.getKeyWord())){
            Pattern pattern = Pattern.compile("^.*" + request.getKeyWord() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        var result = nationalActivityRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, BaseActivityDto.class, "Rank");
        return new BizResult(result);
    }
    /**
     * 获取活动详情
     * @return
     */
    public BizResult<ActivityDto> getActivity(BaseIdRequest request){
        var oldActivity= nationalActivityRepository.getActivity(request.getMallID(),request.getId());
        if(oldActivity==null){
            return new BizResult(0,"活动不存在");
        }
        return new BizResult(ModelConverterUtil.toVo(oldActivity,ActivityDto.class));
    }

    /**
     * 编辑活动
     * @param request
     * @return
     */
    public BizResult<String> updateActivity(UpdateActivityRequest request){
        var newActivity= ModelConverterUtil.toVo(request, NationalActivity.class);
        newActivity.setMallid(request.getMallID());
        newActivity.setStatus(ActivityStatusEnum.NORMAL.getCode());
        newActivity.setPaymentMethod(PaymentMethodEnum.POINT.getCode());
        defaualVal(newActivity);
        if(!CollectionUtils.isEmpty(newActivity.getCardTypeIds())){
            var mallCardRes = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if(mallCardRes.getCode()!=1){
                return new BizResult<>(mallCardRes.getCode(),mallCardRes.getMessage());
            }
            NationalActivity finalNewActivity = newActivity;
            newActivity.setCardTypeNames(mallCardRes.getData()
                    .stream()
                    .filter(x -> !CollectionUtils.isEmpty(finalNewActivity.getCardTypeIds())
                            && finalNewActivity.getCardTypeIds().contains(x.getId()))
                    .map(MemberCardConfigModel::getTitle)   // 把 YourCardType 换成实际类名
                    .collect(Collectors.joining(",")));
        }
        if(newActivity.getId()>0){
            var oldActivity= nationalActivityRepository.getActivity(newActivity.getMallid(),newActivity.getId());
            if(oldActivity==null){
                return new BizResult<>(0,"活动不存在");
            }
            newActivity= nationalActivityRepository.updateActivity(newActivity);
        }else{
            newActivity.setUsableCount(newActivity.getStockCount());
            newActivity= nationalActivityRepository.saveEntity(newActivity);
        }
        if(newActivity!=null&&newActivity.getId()>0){
            if(request.getId()>0){
                NationalActivity finalNewActivity1 = newActivity;
                asyncService.asyncDo(()->{
                    nationalActivityPutRepository.updateActivityInfo(finalNewActivity1);
                });
            }
            return new BizResult<>(1,"操作成功");
        }
        return new BizResult<>(0,"操作失败");
    }


    /**
     * 变更活动状态
     * @return
     */
    public BizResult<String> updateActivityStatus(UpdateActivityStatusRequest request){
        //if(request.getId()<=0){
        //    return new BizResult(0,"参数异常");
        //}
        //if(request.getStatus()!= ActivityStatusEnum.NORMAL.getCode()&&request.getStatus()!=ActivityStatusEnum.FREEZE.getCode()){
        //    return new BizResult(0,"参数异常");
        //}
        //var oldActivity= nationalActivityRepository.getActivity(request.getMallID(),request.getId());
        //if(oldActivity==null){
        //    return new BizResult(0,"活动分类不存在");
        //}
        //oldActivity.setStatus(request.getStatus());
        //defaualVal(oldActivity);
        //oldActivity= nationalActivityRepository.updateActivityStatus(oldActivity);
        //if(oldActivity==null){
        //    return new BizResult(0,"操作异常");
        //}
        //return new BizResult(1,"操作成功");
        if ((request.getId() == null || request.getId() <= 0) && CollectionUtil.isEmpty(request.getIds())) {
            return new BizResult<>(0, "参数异常");
        }
        if (request.getStatus() != 0 && request.getStatus() != 1 && request.getStatus() != -1) {
            return new BizResult<>(0, "参数异常");
        }
        nationalActivityRepository.updateStatus(request);
        asyncService.asyncDo(()->{
            nationalActivityPutRepository.updateActivityStatusByActivityId(request);
        });
        return new BizResult<>();
    }


    /**
     * 修改库存
     * @return 返回值
     */
    public BizResult<String> updateStockCount(UpdateStockCountRequest request){
        if(request.getStockCount()==0){
            return new BizResult<>(0,"参数异常");
        }
        var oldActivity= nationalActivityRepository.getActivity(request.getMallID(),request.getId());
        if(oldActivity==null){
            return new BizResult<>(0,"活动不存在");
        }
        var activity= nationalActivityRepository.updateStockCount(request);
        if(activity==null){
            return new BizResult<>(0,"操作失败");
        }
        asyncService.asyncDo(()->{
            nationalActivityPutRepository.updateActivityInfo(activity);
        });
        return new BizResult<>();
    }

    /**
     * 修改权重
     * @return 返回值
     */
    public BizResult<String> updateRankCount(UpdateRankCountRequest request){
        var oldActivity= nationalActivityRepository.getActivity(request.getMallID(),request.getId());
        if(oldActivity==null){
            return new BizResult<>(0,"活动不存在");
        }
        var activity= nationalActivityRepository.updateRankCount(request);
        if(activity==null){
            return new BizResult<>(0,"操作失败");
        }
        asyncService.asyncDo(()->{
            nationalActivityPutRepository.updateActivityInfo(activity);
        });
        return new BizResult<>();
    }

    /**
     * 修改积分
     * @param request 入参
     * @return 返回值
     */
    public BizResult<String>  updateBonus(@RequestBody UpdateBonusRequest request){
        if(request.getBonus()==0){
            return new BizResult<>(0,"参数异常");
        }
        var oldActivity= nationalActivityRepository.getActivity(request.getMallID(),request.getId());
        if(oldActivity==null){
            return new BizResult<>(0,"活动不存在");
        }
        var activity= nationalActivityRepository.updateBonus(request);
        if(activity==null){
            return new BizResult<>(0,"操作失败");
        }
        asyncService.asyncDo(()->{
            nationalActivityPutRepository.updateActivityInfo(activity);
        });
        return new BizResult<>();
    }
    /**
     * 获取商场的BI标签
     * @return 获取商场的BI标签返回值
     */
    public BizResult<List<UserTagResponseModel.TagModel>> getMallBITag(BaseMallIDRequest request){
        var biTagRes=clientBI.GetMallTags(new UserTagsRequest(){{
            setMallID(request.getMallID());
        }});

        if(biTagRes.getCode()!=1||CollectionUtils.isEmpty(biTagRes.getTags())){
            return new BizResult<>(new ArrayList<>());
        }
        return new BizResult<>(biTagRes.getTags());
    }

    /**
     * 活动
     * @param request  活动投放入参
     * @return 活动投放返回值
     */
    public BizResult<String> activityPut(ActivityPutRequest request){
        var category= nationalActivityCategoryRepository.getCategory(request.getMallID(),request.getCategoryId());
        if(category==null){
            return new BizResult<>(0,"活动分类不存在");
        }
        var activity= nationalActivityRepository.getActivity(request.getMallID(),request.getActivityId());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
        var nationalActivityPutExist= nationalActivityPutRepository.existsByActivityIdAndCategoryId(request.getMallID(),request.getActivityId(), request.getCategoryId());
        if(nationalActivityPutExist){
            return new BizResult<>(0,"该分类下已经有该活动");
        }
        NationalActivityPut nationalActivityPut=new NationalActivityPut();
        nationalActivityPut.setActivityId(activity.getId());
        nationalActivityPut.setActivityName(activity.getName());
        nationalActivityPut.setCategoryId(category.getId());
        nationalActivityPut.setMallid(activity.getMallid());
        nationalActivityPut.setActivityStatus(activity.getStatus());
        nationalActivityPut.setActivityRank(activity.getRank());
        nationalActivityPut.setActivityHasShow(activity.isHasShow());
        defaualVal(nationalActivityPut);
        nationalActivityPutRepository.saveEntity(nationalActivityPut);
        if(nationalActivityPut.getId()<=0){
            return new BizResult<>(0,"投放活动失败");
        }
        return new BizResult<>();
    }

    /**
     * 获取投放的券
     * @return 获取投放的券返回值
     */
    public BizResult<List<ActivityPutDto>>  getNationalActivityPutList(NationalActivityPutListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and("CategoryId").is(request.getCategoryId());
        if(!StringUtils.isEmpty(request.getActivityName())){
            Pattern pattern = Pattern.compile("^.*" + request.getActivityName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("ActivityName").regex(pattern);
        }
        var putList = nationalActivityPutRepository.query(criteria);
        List<ActivityPutDto> result=new ArrayList<>();
        if(!CollectionUtils.isEmpty(putList)){
            List<Long> activityIds=putList.stream().map(NationalActivityPut::getActivityId).collect(Collectors.toList());
            List<NationalActivity> activities=nationalActivityRepository.query( Criteria.where(DBConsts.ID).in(activityIds));
            for (NationalActivityPut nationalActivityPut: putList) {
                var activity=activities.stream().filter(x->x.getId()==nationalActivityPut.getActivityId()).findFirst().orElseThrow();
                ActivityPutDto item=new ActivityPutDto();
                item.setId(nationalActivityPut.getId());
                item.setActivityId(activity.getId());
                item.setActivityName(activity.getName());
                item.setActivityThirdId(activity.getThirdId());
                item.setUsableCount(activity.getUsableCount());
                item.setStockCount(activity.getStockCount());
                item.setActivityStatus(activity.getStatus());
                item.setActivityRank(activity.getRank());
                item.setCreator(nationalActivityPut.getCreator());
                item.setCreatorId(nationalActivityPut.getCreatorId());
                item.setCreateTime(nationalActivityPut.getCreateTime());
                result.add(item);
            }
        }
        return new BizResult<>(result);
    }

    /**
     *
     * @param request 变更投放状态
     * @return  返回值
     */
    public BizResult<String>  updateActivityPutStatus(@RequestBody UpdateStatusRequest request){
        if(request.getStatus()!=ActivityStatusEnum.DELETE.getCode()){
            return new BizResult<>(0,"参数异常");
        }
        var  activityPut=nationalActivityPutRepository.queryById(request.getId());
        if(activityPut==null||!activityPut.getMallid().equals(request.getMallID())){
            return new BizResult<>(0,"券活动投放不存在");
        }
        activityPut.setStatus(request.getStatus());
        defaualVal(activityPut);
        activityPut=nationalActivityPutRepository.updateStatus(activityPut);
        if(activityPut==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }

    /**
     * 获取banner
     * @param request  获取banner入参
     * @return  获取banner返回值
     */
    public BizResult<List<BannerDto>>  getNationalCategoryBanner(NationalCategoryBannerRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and("CategoryId").is(request.getCategoryId());
        var result = nationalCategoryBannerRepository.query(criteria);
        return new BizResult<>(ModelConverterUtil.toVos(result,BannerDto.class));
    }

    /**
     * 更新轮播图
     * @return 更新轮播图返回值
     */
    public BizResult<String> updateNationalCategoryBanner(UpdateNationalCategoryBannerRequest request){
        var nationalCategoryBanner= ModelConverterUtil.toVo(request, NationalCategoryBanner.class);
        nationalCategoryBanner.setMallid(request.getMallID());
        defaualVal(nationalCategoryBanner);
        if(nationalCategoryBanner.getId()>0){
            var oldActivity= nationalCategoryBannerRepository.getBanner(nationalCategoryBanner.getMallid(),nationalCategoryBanner.getId());
            if(oldActivity==null){
                return new BizResult<>(0,"活动不存在");
            }
            nationalCategoryBanner= nationalCategoryBannerRepository.updateNationalCategoryBanner(nationalCategoryBanner);
        }else{
            nationalCategoryBanner= nationalCategoryBannerRepository.saveEntity(nationalCategoryBanner);
        }
        if(nationalCategoryBanner!=null&&nationalCategoryBanner.getId()>0){
            return new BizResult<>(1,"操作成功");
        }
        return new BizResult<>(0,"操作失败");
    }


    /**
     * 变更轮播图状态
     * @return  变更轮播图状态返回
     */
    public BizResult<String> updateCategoryBannerStatus(UpdateStatusRequest request){
        if(request.getId()<=0){
            return new BizResult<>(0,"参数异常");
        }
        if(request.getStatus()!= ActivityStatusEnum.NORMAL.getCode()
                &&request.getStatus()!=ActivityStatusEnum.FREEZE.getCode() &&request.getStatus()!=ActivityStatusEnum.DELETE.getCode()){
            return new BizResult<>(0,"参数异常");
        }
        var oldBanner= nationalCategoryBannerRepository.getBanner(request.getMallID(),request.getId());
        if(oldBanner==null){
            return new BizResult<>(0,"轮播图不存在");
        }
        oldBanner.setStatus(request.getStatus());
        defaualVal(oldBanner);
        oldBanner= nationalCategoryBannerRepository.updateBannerStatus(oldBanner);
        if(oldBanner==null){
            return new BizResult<>(0,"操作异常");
        }
        return new BizResult<>(1,"操作成功");
    }

    /**
     * 获取兑换列表
     * @param request 入参
     * @return 返回值
     */
    public BizResult<Pager<ExchangeRecordDto>>  getExchangeRecordPageList(ExchangeRecordPageListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getKeyword())){
            Pattern pattern = Pattern.compile("^.*" + request.getKeyword() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.orOperator(Criteria.where("ActivityName")
                    .is(request.getKeyword()),Criteria.where("CategoryName")
                    .is(request.getKeyword()),Criteria.where("Mobile")
                    .is(request.getKeyword()),Criteria.where("CardNo")
                    .is(request.getKeyword()));
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        if(request.getStatus()!=null){
            criteria=criteria.and(DBConsts.STATUS).is(request.getStatus());
        }
        if(request.getBonusStatus()!=null){
            criteria=criteria.and("BonusStatus").is(request.getBonusStatus());
        }
        if(request.getSendCouponStatus()!=null){
            criteria=criteria.and("SendCouponStatus").is(request.getSendCouponStatus());
        }
        if(request.getActivityId()!=null){
            criteria=criteria.and("ActivityId").is(request.getActivityId());
        }
        if(request.getCategoryId()!=null){
            criteria=criteria.and("CategoryId").is(request.getCategoryId());
        }
        if(request.getPaymentMethod()!=null){
            if(request.getPaymentMethod()==PaymentMethodEnum.FREE.getCode()){
                criteria=criteria.and("PaymentMethod").is(PaymentMethodEnum.POINT.getCode()).and("Bonus").is(0);
            }else{
                criteria=criteria.and("PaymentMethod").is(request.getPaymentMethod());
            }
        }
        var result = nationalExchangeRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, ExchangeRecordDto.class, DBConsts.CREATE_TIME);
        return new BizResult<>(result);
    }

    /**
     * 获取兑换日志
     * @param request 入参
     * @return 返回值
     */
    public BizResult<List<OperateLogDto>> getExchangeRecordLogs(BaseIdRequest request)
    {
        var record = nationalExchangeRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class)) ;
    }

    public BizResult<Pager<ImportRecordDto>> getImportRecordPageList(ImportRecordPageListRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
//        if(!StringUtils.isEmpty(request.getKeyword())){
//            Pattern pattern = Pattern.compile("^.*" + request.getKeyword() + ".*$", Pattern.CASE_INSENSITIVE);
//            criteria = criteria.orOperator(Criteria.where("ActivityName")
//                    .is(request.getKeyword()),Criteria.where("CategoryName")
//                    .is(request.getKeyword()),Criteria.where("Mobile")
//                    .is(request.getKeyword()),Criteria.where("CardNo")
//                    .is(request.getKeyword()));
//        }
//        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
//            criteria=criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart()).lt(request.getTimeEnd());
//        }else if(request.getTimeStart() != null){
//            criteria=criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart());
//        }else if(request.getTimeEnd() != null){
//            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
//        }
        if(!StringUtils.isEmpty(request.getCouponNo())){
            criteria=criteria.and("CouponNo").is(request.getCouponNo());
        }
        if(!StringUtils.isEmpty(request.getCouponId())){
            criteria=criteria.and("CouponId").is(request.getCouponId());
        }
        if(!StringUtils.isEmpty(request.getSerialNo())){
            criteria=criteria.and("SerialNo").is(request.getSerialNo());
        }
        var result = nationalImportRecordRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, ImportRecordDto.class, DBConsts.CREATE_TIME);
        return new BizResult<>(result);

    }

    @Value("${upload.service.url}")
    private String uploadServiceUrl;

    private Integer exportType=20124;

    @Autowired
    private MpServiceClient mpServiceClient;
    /**
     * 导入业主
     * @return
     */
    public BizResult importRecord(InputStream inputStream, long mallId) {
        //region
        GetExportRequest getExportRequest = new GetExportRequest();
        getExportRequest.setExportType(exportType);
        ResultVO<BizResult<ExportDTO>> export = mpServiceClient.getExport(getExportRequest);
        long downloadId = 0;
        if (export.code == 1 && export.data.bizCode == 1 && export.data.getData() != null) {
            downloadId = export.data.getData().getId();
        } else {
            AddExportRequest addExportRequest = new AddExportRequest();
            addExportRequest.setUserID(getCurrUser().getId());
            addExportRequest.setUserName(getCurrUser().getName());
            addExportRequest.setMallID(mallId);
            addExportRequest.setExportType(exportType);
            addExportRequest.setFilterExp(DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()));
            addExportRequest.setGroupID(0L);
            ResultVO<BizResult<ExportSimDTO>> bizResultResultVO = mpServiceClient.addExport(addExportRequest);
            if (bizResultResultVO.code == 0 || bizResultResultVO.data.bizCode == 0 || bizResultResultVO.data.getData() == null) {
                throw new BizException(0, bizResultResultVO.data.getMsg());
            }
            downloadId = bizResultResultVO.data.getData().getId();
            if (downloadId == 0) {
                throw new BizException(0, bizResultResultVO.data.getData().getMsg());
            }
        }
        long finalDownloadId = downloadId;
        asyncService.asyncDo(() -> {
            try {
                EasyExcelUtils.handle(inputStream, 0, 1, bathSaveRecord(mallId, finalDownloadId), checkRecord(), ImportRecordRequest.class);
            } catch (Exception ex) {
                UpdateExportRequest updateExportRequest = new UpdateExportRequest();
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("处理文件报错：" + ex.getMessage());
                mpServiceClient.updateExport(updateExportRequest);
            }
        });
        return new BizResult();
    }
    /**
     *批量执行数据
     * @param mallId
     * @return
     */
    private Consumer<List<ImportRecordRequest>> bathSaveRecord(long mallId, long finalDownloadId) {
        return list -> {
            List<ImportRecordDto> results = new ArrayList<>();
            UpdateExportRequest updateExportRequest = new UpdateExportRequest();
            try {
                //region  处理数据
                // 按 支付单号 + 交易类型 分组，并收集为 List<List<Transaction>>
                Map<String, List<ImportRecordRequest>> map = list.stream()
                        .collect(Collectors.groupingBy(t -> t.getSerialNo() + "_" + t.getTransactionType()));
                for (Map.Entry<String, List<ImportRecordRequest>> entry : map.entrySet()) {
                    String[] parts = entry.getKey().split("_", 2);
                    String serialNo = parts[0];
                    String transactionType = parts[1];
                    List<ImportRecordRequest> newRecord = entry.getValue();
                    List<NationalImportRecord> oldRecord=nationalImportRecordRepository.getRecordList(mallId,serialNo,transactionType);
                    long totalDistinctCouponNo = Stream
                            .concat(
                                    newRecord.stream().map(ImportRecordRequest::getCouponNo),
                                    oldRecord.stream().map(NationalImportRecord::getCouponNo)
                            )
                            .filter(Objects::nonNull)   // 如果允许 null 可去掉
                            .distinct()
                            .count();
                    BigDecimal totalPayAmount = calcPayAmount(newRecord,oldRecord);
                    BigDecimal totalAmount=new BigDecimal(newRecord.get(0).getAllAmount());
                    // 1. 截断 2 位
                    BigDecimal payAmountAvg = totalPayAmount.divide(BigDecimal.valueOf(totalDistinctCouponNo), 2, RoundingMode.DOWN);

                    BigDecimal amountAvg=totalAmount.divide(BigDecimal.valueOf(totalDistinctCouponNo), 2, RoundingMode.DOWN);
                    //更新数据库的数据
                    if(!CollectionUtils.isEmpty(oldRecord)){
                        nationalImportRecordRepository.updateRecordPayAmount(mallId,
                                oldRecord.stream().map(NationalImportRecord::getId).collect(Collectors.toList()),
                                payAmountAvg.toPlainString(),amountAvg.toPlainString());
                    }
                    for (int i = 0; i < newRecord.size(); i++) {
                        var item=newRecord.get(i);
                        item.setPayAmount(payAmountAvg.toPlainString());
                        item.setAllAmount(amountAvg.toPlainString());
                        if(i==list.size()-1){
                            item.setPayAmount(totalPayAmount.subtract(
                                    payAmountAvg.multiply(BigDecimal.valueOf(totalDistinctCouponNo - 1))
                            ).toPlainString());
                            item.setAllAmount(totalAmount.subtract(
                                    amountAvg.multiply(BigDecimal.valueOf(totalDistinctCouponNo - 1))
                            ).toPlainString());
                        }
                        var recordItem = ModelConverterUtil.toVo(item, ImportRecordDto.class);
                        try {
                            item.setMallId(mallId);
                            var updateRecordRes = updateRecord(item);
                            if(updateRecordRes.getBizCode()!=1){
                                if(updateRecordRes.getData()!=null){
                                    recordItem=updateRecordRes.getData();
                                }
                                recordItem.setRemarks(updateRecordRes.getMsg());
                            }else{
                                recordItem=updateRecordRes.getData();
                            }
                        } catch (Exception ex) {
                            recordItem.setRemarks("操作失败" + ex.getMessage());
                        }
                        results.add(recordItem);
                    }

                }
                //endregion
                var localFilePath = "/tmp/" + "全民惠导入执行结果" + DateTimeUtil.formatDateyyyyMMddHHmmss(DateTime.now()) + ".xlsx";
                File file = new File(localFilePath);
                if (!file.getParentFile().exists()) {
                    file.getParentFile().mkdirs();
                }
                EasyExcel.write(localFilePath, ImportRecordDto.class).sheet("sheet1").doWrite(results);
                try {
                    com.jd.mallcoo.multimedia.upload.client.UploadUtil uploadUtil = new com.jd.mallcoo.multimedia.upload.client.UploadUtil();
                    FileRes fileRes = uploadUtil.uploadFile(uploadServiceUrl, "public", localFilePath, AuthTypeEnum.SECRET);
                    if (!StringUtils.isEmpty(fileRes.getErr())) {
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(4);
                        updateExportRequest.setDesc("生成文件失败-上传失败：" + fileRes.getErr());
                    } else {
                        var downLoadUrl = fileRes.getFullPath() + "?alias=" + new File(localFilePath).getName();
                        updateExportRequest.setId(finalDownloadId);
                        updateExportRequest.setStatus(3);
                        updateExportRequest.setDesc("全民惠导入执行结果");
                        updateExportRequest.setDownloadUrl(downLoadUrl);
                    }
                } catch (Exception ex) {
                    updateExportRequest.setId(finalDownloadId);
                    updateExportRequest.setStatus(4);
                    updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
                } finally {
                    FileUtil.deleteDir(new File(localFilePath));
                }
            } catch (Exception ex) {
                updateExportRequest.setId(finalDownloadId);
                updateExportRequest.setStatus(4);
                updateExportRequest.setDesc("生成文件失败-上传失败：" + ex.getMessage());
            } finally {
                mpServiceClient.updateExport(updateExportRequest);
            }
        };
    }
    /**
     * 计算支付总金额
     * @param importList   ImportRecordRequest 列表
     * @param nationalList NationalImportRecord 列表（仅用于联合去重 key）
     * @return 支付总金额（已减优惠）
     */
    public static BigDecimal calcPayAmount(List<ImportRecordRequest> importList,
                                           List<NationalImportRecord> nationalList) {
        // 1. 总金额（任意一条的 allAmount）
        BigDecimal totalAmount = importList == null || importList.isEmpty()
                ? BigDecimal.ZERO
                : new BigDecimal(importList.get(0).getAllAmount());

        // 2. 联合去重累加：Import 优先
        Map<String, BigDecimal> couponDiscountMap = new LinkedHashMap<>();

        // 2.1 先放 National（可能被覆盖）
        if (nationalList != null) {
            for (NationalImportRecord n : nationalList) {
                couponDiscountMap.put(n.getCouponNo(), new BigDecimal(n.getDiscountAmount()));
            }
        }

        // 2.2 再放 Import（重复 key 会覆盖，实现“优先取 Import”）
        if (importList != null) {
            for (ImportRecordRequest i : importList) {
                couponDiscountMap.put(i.getCouponNo(), new BigDecimal(i.getDiscountAmount()));
            }
        }

        // 3. 优惠总金额
        BigDecimal discountTotal = couponDiscountMap.values()
                .stream()
                .reduce(BigDecimal.ZERO, BigDecimal::add);

        // 4. 支付金额
        return totalAmount.subtract(discountTotal);
    }
    /**
     * 获取数据
     * @return
     */
    private Function<List<ImportRecordRequest>, Boolean> checkRecord() {
        return list -> {
            if (com.alibaba.excel.util.CollectionUtils.isEmpty(list)) {
                return true;
            }
            // 错误信息列表
            ArrayList<String> errorMsgList = new ArrayList<>();
            for (var item : list) {
                String msg = item.validate();
                if (StringUtils.isNotEmpty(msg)) {
                    errorMsgList.add(String.format("第%d行%s", item.getRowIndex(), msg));
                }
                if(!StringUtils.isEmpty(item.getSerialNo())){
                    item.setSerialNo(item.getSerialNo().trim().replaceFirst("^`", ""));
                }
                if(!StringUtils.isEmpty(item.getTransactionType())){
                    if(item.getTransactionType().equals("退款")){
                        item.setAllAmount("-"+item.getAllAmount());
                    }
                }
            }
            if (!errorMsgList.isEmpty()) {
                throw new BizException(0, Joiner.on(",").join(errorMsgList));
            }
            return true;
        };
    }

    /**
     * 保存数据
     * @param request
     */
    public BizResult<ImportRecordDto> updateRecord(ImportRecordRequest request) {
        var record = ModelConverterUtil.toVo(request, NationalImportRecord.class);
        defaualVal(record);
        record.setMallid(request.getMallId());
        var oldRecord=nationalImportRecordRepository.getRecord(record.getMallid(), record.getCouponNo(),record.getSerialNo(),record.getTransactionType());
        if (oldRecord!=null) {//已存在
            record.setId(oldRecord.getId());
            nationalImportRecordRepository.updateRecord(record);
            return new BizResult<>(0,"重复添加-已更新",ModelConverterUtil.toVo(oldRecord, ImportRecordDto.class));
        } else {
            defaualVal(record);
            var exchangeRecord=nationalExchangeRecordRepository.getRecord(request.getMallId(), request.getCouponNo());
            if(exchangeRecord!=null){
                record.setActivityId(exchangeRecord.getActivityId());
                record.setActivityName(exchangeRecord.getActivityName());
                record.setActivityThirdId(exchangeRecord.getActivityThirdId());
            }
            record = nationalImportRecordRepository.saveEntity(record);
            if(record.getId()>0){
                return new BizResult<>(ModelConverterUtil.toVo(record, ImportRecordDto.class));
            }else{
                return new BizResult<>(0,"添加失败");
            }

        }
    }

    /**
     * 删除导入数据
     */
    public  void deleteImportRecord(BaseMallIDRequest request){
        nationalImportRecordRepository.deleteRecordByMallId(request.getMallID());
    }

    /**
     *获取规则
     * @return
     */
    public  BizResult<Pager<StockRuleDto>>  getStockRulePageList(StockRulePageRequest request){
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        List<Criteria> orCriteriaList=new ArrayList<>();
        if(!StringUtils.isEmpty(request.getKeyword())){
            Pattern pattern = Pattern.compile("^.*" + request.getKeyword() + ".*$", Pattern.CASE_INSENSITIVE);
            orCriteriaList.add(Criteria.where("RuleName")
                    .regex(pattern));
            orCriteriaList.add(Criteria.where("ActivityName")
                    .regex(pattern));
            try{
                orCriteriaList.add(Criteria.where("ActivityId")
                        .is(Long.valueOf(request.getKeyword())));
            }catch (Exception ex)   {


            }
            criteria.orOperator(orCriteriaList);
        }
        var result = nationalStockRuleRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, StockRuleDto.class, DBConsts.CREATE_TIME);
        return new BizResult<>(result);
    }

    /**
     * 更新释放库存规则
     * @param request
     * @return
     */
    public  BizResult updateStockRule(UpdateStockRuleRequest request){
        var activity= nationalActivityRepository.getActivity(request.getMallID(),request.getActivityId());
        if(activity==null){
            return new BizResult<>(0,"活动不存在");
        }
//        var nationalActivityPutExist= nationalStockRuleRepository.existsByActivityId(request.getMallID(),request.getActivityId(),request.getId());
//        if(nationalActivityPutExist){
//            return new BizResult<>(0,"该活动已配置释放库存规则");
//        }
        NationalStockRule nationalStockRule=ModelConverterUtil.toVo(request,NationalStockRule.class);
        nationalStockRule.setActivityId(activity.getId());
        nationalStockRule.setActivityName(activity.getName());
        nationalStockRule.setMallid(activity.getMallid());
        nationalStockRule.setAllRemainStockCount(nationalStockRule.getAllStockCount());
        nationalStockRule.setStatus(1);
        defaualVal(nationalStockRule);
        if(nationalStockRule.getId()<=0){
            nationalStockRule=nationalStockRuleRepository.saveEntity(nationalStockRule);
        }else{
            var oldRule=nationalStockRuleRepository.getRule(request.getMallID(),request.getId());
            if(oldRule==null){
                return new BizResult(0,"规则不存在");
            }
            nationalStockRule=nationalStockRuleRepository.updateStockRule(nationalStockRule,request.getUpdateStockCount());
        }
        if(nationalStockRule==null||nationalStockRule.getId()<=0){
            return new BizResult<>(0,"设置释放库存规则失败");
        }
        return new BizResult<>();
    }

    /**
     *
     * @param request
     * @return
     */
    public BizResult getStockRule(IdRequest request) {
        var oldActivity= nationalStockRuleRepository.getRule(request.getMallID(),request.getId());
        if(oldActivity==null){
            return new BizResult(0,"活动不存在");
        }
        return new BizResult(ModelConverterUtil.toVo(oldActivity,StockRuleDto.class));
    }

    public BizResult updateStockRuleStatus(UpdateStatusRequest request){
        if(request.getId()<=0){
            return new BizResult<>(0,"参数异常");
        }
        if(request.getStatus()!= ActivityStatusEnum.NORMAL.getCode()
                &&request.getStatus()!=ActivityStatusEnum.FREEZE.getCode() &&request.getStatus()!=ActivityStatusEnum.DELETE.getCode()){
            return new BizResult<>(0,"参数异常");
        }
        var oldRule= nationalStockRuleRepository.getRule(request.getMallID(),request.getId());
        if(oldRule==null){
            return new BizResult<>(0,"规则不存在");
        }
        oldRule.setStatus(request.getStatus());
        defaualVal(oldRule);
        oldRule= nationalStockRuleRepository.updateRuleStatus(oldRule);
        if(oldRule==null){
            return new BizResult<>(0,"操作异常");
        }
        return new BizResult<>(1,"操作成功");
    }


    /**
     * 修改权重
     * @return 返回值
     */
    public BizResult<String> updateRemainStockCount(UpdateStockCountRequest request){
        var oldRule= nationalStockRuleRepository.getRule(request.getMallID(),request.getId());
        if(oldRule==null){
            return new BizResult<>(0,"规则不存在");
        }
        var rule= nationalStockRuleRepository.updateStockCount(request);
        if(rule==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }
    //endregion

    //region 型动计划

    @Autowired
    private XingdongActivityRepository xingdongActivityRepository;

    @Autowired
    private XingdongRightsCategoryRepository xingdongRightsCategoryRepository;

    @Autowired
    private MedalClient medalClient;

    /**
     * 获取型动计划活动列表
     * @param request 入参
     * @return 活动列表
     */
    public BizResult<Pager<XingdongActivityDto>> getXingdongActivityPageList(XingdongActivityPageListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        var result = xingdongActivityRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, XingdongActivityDto.class, DBConsts.ID);
        return new BizResult<>(result);
    }

    /**
     * 获取启用的型动计划活动列表
     * @param request 入参
     * @return 启用的活动列表
     */
    public BizResult<List<BaseXingdongActivityDto>> getXingdongSelectActivityList(BaseMallIDRequest request) {
        var activityList = xingdongActivityRepository.getSelectActivityList(request.getMallID());
        return new BizResult<>(ModelConverterUtil.toVos(activityList, BaseXingdongActivityDto.class));
    }

    /**
     * 获取型动计划活动详情
     * @param request 入参
     * @return 活动详情
     */
    public BizResult<XingdongActivityDto> getXingdongActivity(BaseIdRequest request) {
        var activity = xingdongActivityRepository.getActivity(request.getMallID(), request.getId());
        if (activity == null) {
            return new BizResult<>(0, "活动不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(activity, XingdongActivityDto.class));
    }

    /**
     * 保存型动计划活动
     * @param request 活动信息
     * @return 操作结果
     */
    public BizResult<String> updateXingdongActivity(UpdateXingdongActivityRequest request) {
        var activity = ModelConverterUtil.toVo(request, XingdongActivity.class);
        activity.setMallid(request.getMallID());
        // 新增活动
        defaualVal(activity);
        if(!CollectionUtils.isEmpty(activity.getCardTypeIds())){
            var mallCardRes = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if(mallCardRes.getCode()!=1){
                return new BizResult<>(mallCardRes.getCode(),mallCardRes.getMessage());
            }
            XingdongActivity finalNewActivity = activity;
            activity.setCardTypeNames(mallCardRes.getData()
                    .stream()
                    .filter(x -> !CollectionUtils.isEmpty(finalNewActivity.getCardTypeIds())
                            && finalNewActivity.getCardTypeIds().contains(x.getId()))
                    .map(MemberCardConfigModel::getTitle)   // 把 YourCardType 换成实际类名
                    .collect(Collectors.joining(",")));
        }
        if (request.getId() > 0) {
            // 更新活动
            var oldActivity = xingdongActivityRepository.getActivity(request.getMallID(), request.getId());
            if (oldActivity == null) {
                return new BizResult<>(0, "活动不存在");
            }
            activity = xingdongActivityRepository.updateActivity(activity);
        } else {
            activity.setStatus(1); // 默认启用状态
            xingdongActivityRepository.saveEntity(activity);
        }
        
        if (activity != null && activity.getId() > 0) {
            return new BizResult<>(1, "操作成功");
        }
        return new BizResult<>(0, "操作失败");
    }

    /**
     * 更新型动计划活动状态
     * @param request 入参
     * @return 操作结果
     */
    public BizResult<String> updateXingdongActivityStatus(UpdateStatusRequest request) {
        if (request.getId() <= 0) {
            return new BizResult<>(0, "参数异常");
        }
        
        var activity = xingdongActivityRepository.getActivity(request.getMallID(), request.getId());
        if (activity == null) {
            return new BizResult<>(0, "活动不存在");
        }
        
        // 切换状态：1-启用，2-禁用
        //int newStatus = request.getStatus() == 1 ? 2 : 1;
        activity.setStatus(request.getStatus());
        defaualVal(activity);
        
        activity = xingdongActivityRepository.updateActivityStatus(activity);
        if (activity == null) {
            return new BizResult<>(0, "操作失败");
        }
        return new BizResult<>(1, "操作成功");
    }

    /**
     * 获取型动计划权益分类列表
     * @param request 入参
     * @return 分类列表
     */
    public BizResult<Pager<XingdongRightsCategoryDto>> getXingdongRightsCategoryPageList(XingdongRightsCategoryPageListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if(!StringUtils.isEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null&&request.getTimeEnd() != null) {
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        }else if(request.getTimeStart() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }else if(request.getTimeEnd() != null){
            criteria=criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        var result = xingdongRightsCategoryRepository.getPage(request.getPageIndex(),request.getPageSize(),
                criteria, XingdongRightsCategoryDto.class, DBConsts.ID);
        return new BizResult<>(result);
    }

    /**
     * 获取型动计划权益分类详情
     * @param request 入参
     * @return 分类详情
     */
    public BizResult<XingdongRightsCategoryDto> getXingdongRightsCategory(BaseIdRequest request) {
        var category = xingdongRightsCategoryRepository.getCategory(request.getMallID(), request.getId());
        if (category == null) {
            return new BizResult<>(0, "分类不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(category, XingdongRightsCategoryDto.class));
    }

    /**
     * 保存型动计划权益分类
     * @param request 分类信息
     * @return 操作结果
     */
    public BizResult<String> updateXingdongRightsCategory(UpdateXingdongRightsCategoryRequest request) {
        var category = ModelConverterUtil.toVo(request, XingdongRightsCategory.class);
        category.setMallid(request.getMallID());
        var activity = xingdongActivityRepository.getActivity(request.getMallID(), request.getActivityId());
        if(activity==null){
            return new BizResult<>(0, "活动不存在");
        }
        if(CollectionUtils.isEmpty(activity.getLevels())||activity.getLevels().size()-1<request.getLevel()){
            return new BizResult<>(0, "活动等级不存在");
        }
        // 新增分类
        defaualVal(category);
        if (request.getId() > 0) {

            category.setActivityName(activity.getName());
            category.setLevelName(activity.getLevels().get(request.getLevel()).getName());
            // 更新分类
            var oldCategory = xingdongRightsCategoryRepository.getCategory(request.getMallID(), request.getId());
            if (oldCategory == null) {
                return new BizResult<>(0, "分类不存在");
            }
            category = xingdongRightsCategoryRepository.updateCategory(category);
        } else {
            category.setActivityName(activity.getName());
            category.setLevelName(activity.getLevels().get(request.getLevel()).getName());
            category.setStatus(1); // 默认启用状态
            category=xingdongRightsCategoryRepository.saveEntity(category);
        }
        
        if (category != null && category.getId() > 0) {
            return new BizResult<>(1, "操作成功");
        }
        return new BizResult<>(0, "操作失败");
    }

    /**
     * 更新型动计划权益分类状态
     * @param request 入参
     * @return 操作结果
     */
    public BizResult<String> updateXingdongRightsCategoryStatus(UpdateStatusRequest request) {
        if (request.getId() <= 0) {
            return new BizResult<>(0, "参数异常");
        }
        
        var category = xingdongRightsCategoryRepository.getCategory(request.getMallID(), request.getId());
        if (category == null) {
            return new BizResult<>(0, "分类不存在");
        }
        
        // 切换状态：1-启用，2-禁用
        //int newStatus = request.getStatus() == 1 ? 2 : 1;
        category.setStatus(request.getStatus());
        defaualVal(category);
        
        category = xingdongRightsCategoryRepository.updateCategoryStatus(category);
        if (category == null) {
            return new BizResult<>(0, "操作失败");
        }
        return new BizResult<>(1, "操作成功");
    }

    /**
     * 修改权重
     * @param request
     * @return
     */
    public BizResult<String>  updateXingdongRightsCategoryRank(UpdateRankCountRequest request){
        var oldCategory= xingdongRightsCategoryRepository.getCategory(request.getMallID(),request.getId());
        if(oldCategory==null){
            return new BizResult<>(0,"权益分类不存在");
        }
        var activity= xingdongRightsCategoryRepository.updateRankCount(request);
        if(activity==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }
    // 型动计划权益相关方法
    
    @Autowired
    private XingdongRightsRepository xingdongRightsRepository;
    
    @Autowired
    private XingdongExchangeRecordRepository xingdongExchangeRecordRepository;

    @Autowired
    private ClientCoupon clientCoupon;
    
    /**
     * 获取型动计划权益列表
     * @param request 入参
     * @return 权益列表
     */
    public BizResult<Pager<XingdongRightsDto>> getXingdongRightsPageList(XingdongRightsPageListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID()).and(DBConsts.STATUS).in(1,2);
        if(!StringUtils.isEmpty(request.getName())){
            Pattern pattern = Pattern.compile("^.*" + request.getName() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.and("Name").regex(pattern);
        }
        if (request.getTimeStart() != null && request.getTimeEnd() != null) {
            criteria = criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart()).lt(request.getTimeEnd());
        } else if(request.getTimeStart() != null){
            criteria = criteria.and(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        } else if(request.getTimeEnd() != null){
            criteria = criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        if (request.getCategoryId() != null) {
            criteria = criteria.and("CategoryId").is(request.getCategoryId());
        }
        var result = xingdongRightsRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, XingdongRightsDto.class, DBConsts.ID);
        return new BizResult<>(result);
    }
    
    /**
     * 获取型动计划权益详情
     * @param request 入参
     * @return 权益详情
     */
    public BizResult<XingdongRightsDto> getXingdongRights(BaseIdRequest request) {
        var rights = xingdongRightsRepository.getRights(request.getMallID(), request.getId());
        if (rights == null) {
            return new BizResult<>(0, "权益不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVo(rights, XingdongRightsDto.class));
    }
    
    /**
     * 保存型动计划权益
     * @param request 权益信息
     * @return 操作结果
     */
    public BizResult<String> updateXingdongRights(UpdateXingdongRightsRequest request) {
        var rights = ModelConverterUtil.toVo(request, XingdongRights.class);
        rights.setMallid(request.getMallID());
        // 新增权益
        defaualVal(rights);
        if (request.getId() > 0) {
            // 更新权益
            var oldRights = xingdongRightsRepository.getRights(request.getMallID(), request.getId());
            if (oldRights == null) {
                return new BizResult<>(0, "权益不存在");
            }
            // 判断分类
            var category = xingdongRightsCategoryRepository.getCategory(request.getMallID(), request.getCategoryId());
            if (category == null) {
                return new BizResult<>(0, "分类不存在");
            }
            rights.setType(category.getType());
            rights.setCategoryName(category.getName());
            rights = xingdongRightsRepository.updateRights(rights);
        } else {
            // 判断分类
            var category = xingdongRightsCategoryRepository.getCategory(request.getMallID(), request.getCategoryId());
            if (category == null) {
                return new BizResult<>(0, "分类不存在");
            }
            rights.setCategoryName(category.getName());
            rights.setUsableCount(rights.getStockCount());
            rights.setType(category.getType());
            rights.setStatus(0); // 默认启用状态
            rights.setMonthlyLimit(1);
            rights = xingdongRightsRepository.saveEntity(rights);
            if (rights.getId() <= 0) {
                return new BizResult<>(0, "操作失败");
            }
            if (category.getType() == 2) {//需要调用猫酷券投放券
                //获取券
                GetRuleDetailByIDParam getRuleDetailByIDParam = new GetRuleDetailByIDParam();
                getRuleDetailByIDParam.setRuleID(rights.getCouponId());
                var couponRes = clientCoupon.getRuleDetailByID(getRuleDetailByIDParam);
                if (couponRes.getCode() != 1) {
                    return new BizResult<>(0, "券异常：" + couponRes.getMessage());
                }
                var coupon = couponRes.getData();
                List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
                //投放券
                PutInCouponEntity entity = new PutInCouponEntity();
                //投放券类型
                entity.setType(coupon.getType());
                entity.setCardVoucherRuleID(coupon.getRuleID());
                entity.setIsEPMaxGetInfinite(true);
                entity.setIsEDMaxGetInfinite(true);
                entity.setIsEPEDMaxGetInfinite(true);
                entity.setPutInChannelID(62);
                entity.setStoreCount((int) rights.getStockCount());
                entity.setThirdPartyID(String.valueOf(rights.getId()));
                entity.setThirdPartyItemID(String.format("%s_%s", String.valueOf(rights.getId()), String.valueOf(rights.getCouponId())));
                entity.setThirdPartyName(rights.getName());
                AddPutInCoupon.add(entity);
                var requestModel = new PutInCouponsParam();
                requestModel.setMallId(request.getMallID());
                requestModel.setUserId(getCurrUser().getId());
                requestModel.setUserName(getCurrUser().getName());
                requestModel.setAddPutInCoupon(AddPutInCoupon);
                //requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
                // requestModel.setDeletePutInCoupon(DeletePutInCoupon);
                var putInRes = clientCoupon.putInCouponBatch(requestModel);
                if (putInRes.getCode() == 1) {
                    if (StringUtils.isNotEmpty(putInRes.getData().getFailKey())) {
                        throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                    }
                    //新增需要 更新 投放ID
                    XingdongRights finalRights = rights;
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        if (finalRights.getCouponId() == val.getCardVoucherRuleID()) {
                            finalRights.setCouponPutId(val.getPutInID());
                            finalRights.setCouponName(couponRes.getData().getName());
                            finalRights.setCouponNo(couponRes.getData().getRuleNo());
                            finalRights.setCouponType(couponRes.getData().getType());
                        }
                    });
                    if (finalRights.getCouponPutId() > 0) {
                        rights = xingdongRightsRepository.putCoupon(finalRights);
                        if (rights != null) {
                            return new BizResult<>(1, "操作成功");
                        }
                    }
                } else {
                    return new BizResult(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
            } else {
                var nationalActivity = nationalActivityRepository.getActivity(rights.getMallid(), rights.getCouponId());
                if (nationalActivity == null) {
                    throw new BizException(0, "全民惠活动不存在");
                }
                rights.setCouponName(nationalActivity.getName());
                rights.setCouponNo(nationalActivity.getThirdId());
                rights = xingdongRightsRepository.putCoupon(rights);
                if (rights != null) {
                    return new BizResult<>(1, "操作成功");
                }
            }
        }
        if (rights != null && rights.getId() > 0) {
            return new BizResult<>(1, "操作成功");
        }
        return new BizResult<>(0, "操作失败");
    }
    
    /**
     * 更新型动计划权益状态
     * @param request 入参
     * @return 操作结果
     */
    public BizResult<String> updateXingdongRightsStatus(UpdateStatusRequest request) {
        if (request.getId() <= 0) {
            return new BizResult<>(0, "参数异常");
        }
        
        var rights = xingdongRightsRepository.getRights(request.getMallID(), request.getId());
        if (rights == null) {
            return new BizResult<>(0, "权益不存在");
        }
        
        // 切换状态：1-启用，2-禁用
        //int newStatus = request.getStatus() == 1 ? 2 : 1;
        rights.setStatus(request.getStatus());
        defaualVal(rights);
        
        rights = xingdongRightsRepository.updateRightsStatus(rights);
        if (rights == null) {
            return new BizResult<>(0, "操作失败");
        }
        return new BizResult<>(1, "操作成功");
    }


    /**
     * 修改库存
     * @return 返回值
     */
    public BizResult<String> updateXingdongRightsStockCount(UpdateStockCountRequest request){
        if(request.getStockCount()==0){
            return new BizResult<>(0,"参数异常");
        }
        var oldRights= xingdongRightsRepository.getRights(request.getMallID(),request.getId());
        if(oldRights==null){
            return new BizResult<>(0,"权益不存在");
        }
        if(oldRights.getCouponPutId()<=0){
            return new BizResult<>(0,"该权益不支持投放库存");
        }
        //region 调用券中心处理数据
        PutInCouponEntity entity = new PutInCouponEntity();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        //投放券类型
        entity.setType(oldRights.getCouponType());
        entity.setId(oldRights.getCouponPutId());
        entity.setCardVoucherRuleID(oldRights.getCouponId());
        entity.setIsEPMaxGetInfinite(true);
        entity.setIsEDMaxGetInfinite(true);
        entity.setIsEPEDMaxGetInfinite(true);
        entity.setPutInChannelID(62);
        entity.setStoreCount((int)request.getStockCount());
        entity.setThirdPartyID(String.valueOf(oldRights.getId()));
        entity.setThirdPartyItemID(String.format("%s_%s",String.valueOf(oldRights.getId()),oldRights.getCouponId()));
        entity.setThirdPartyName(oldRights.getName());
        UpdatePutInCoupon.add(entity);
        var requestModel = new PutInCouponsParam();
        requestModel.setMallId(request.getMallID());
        requestModel.setUserId(getCurrUser().getId());
        requestModel.setUserName(getCurrUser().getName());
        requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
        var putInRes = clientCoupon.putInCouponBatch(requestModel);
        if (putInRes.getCode() == 1)
        {
            if (StringUtils.isNotEmpty(putInRes.getData().getFailKey()))
            {
                throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        else
        {
            return  new BizResult(0,String.format("券投放失败：%s", putInRes.getMessage()));
        }
        //endregion
        oldRights.setStockCount(request.getStockCount());
        defaualVal(oldRights);
        var rights= xingdongRightsRepository.updateStockCount(oldRights);
        if(rights==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }
    /**
     * 修改权重
     * @param request
     * @return
     */
    public BizResult<String>  updateXingdongRightsRank(UpdateRankCountRequest request){
        var oldCategory= xingdongRightsRepository.getRights(request.getMallID(),request.getId());
        if(oldCategory==null){
            return new BizResult<>(0,"权益不存在");
        }
        var activity= xingdongRightsRepository.updateRankCount(request);
        if(activity==null){
            return new BizResult<>(0,"操作失败");
        }
        return new BizResult<>();
    }
    /**
     * 获取型动计划兑换记录分页列表
     * @param request 入参
     * @return 兑换记录分页列表
     */
    public BizResult<Pager<XingdongExchangeRecordDto>> getXingdongExchangeRecordPageList(XingdongExchangeRecordPageListRequest request) {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID)
                .is(request.getMallID());
        if (!StringUtils.isEmpty(request.getKeyword())) {
            Pattern pattern = Pattern.compile("^.*" + request.getKeyword() + ".*$", Pattern.CASE_INSENSITIVE);
            criteria = criteria.orOperator(
                Criteria.where("ActivityName").regex(pattern),
                Criteria.where("RightsName").regex(pattern),
                Criteria.where("Mobile").regex(pattern),
                Criteria.where("CardNo").regex(pattern)
            );
        }
        if (request.getTimeStart() != null && request.getTimeEnd() != null) {
            criteria = criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart()).lt(request.getTimeEnd());
        } else if (request.getTimeStart() != null) {
            criteria = criteria.and(DBConsts.CREATE_TIME).gt(request.getTimeStart());
        } else if (request.getTimeEnd() != null) {
            criteria = criteria.and(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
        }
        if (request.getStatus() != null) {
            criteria = criteria.and(DBConsts.STATUS).is(request.getStatus());
        }
        if (request.getActivityId() != null) {
            criteria = criteria.and("ActivityId").is(request.getActivityId());
        }
        if (request.getRightsId() != null) {
            criteria = criteria.and("RightsId").is(request.getRightsId());
        }
        if (request.getRightsCategoryId() != null) {
            criteria = criteria.and("RightsCategoryId").is(request.getRightsCategoryId());
        }
        
        var result = xingdongExchangeRecordRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, XingdongExchangeRecordDto.class, DBConsts.CREATE_TIME);
        return new BizResult<>(result);
    }

    /**
     * 获取型动计划兑换记录操作日志
     * @param request 入参
     * @return 操作日志列表
     */
    public BizResult<List<OperateLogDto>> getXingdongExchangeRecordLogs(BaseIdRequest request) {
        var record = xingdongExchangeRecordRepository.queryById(request.getId());
        if (record == null) {
            throw new BizException(0, "订单不存在");
        }
        return new BizResult<>(ModelConverterUtil.toVos(record.getLogs(), OperateLogDto.class));
    }

    //endregion
}
