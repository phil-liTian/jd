package com.jd.mallcoo.custom.mpcore.service;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SearchUserRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;
import com.jd.mallcoo.custom.mpcore.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.GetCouponRuleListParam;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponEntity;
import com.jd.mallcoo.custom.mpcore.client.coupon.dto.PutInCouponsParam;
import com.jd.mallcoo.custom.mpcore.client.custom.CustomExtConfigClient;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.*;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.base.IBaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.function.Function;
import java.util.stream.Collectors;
/**
 * @author yeshuaihui
 * @date 2021-12-02
 */
@Service
public class ServiceBase {
    public ServiceBase() {
        logger = LoggerFactory.getLogger(this.getClass());
    }
    protected final Logger logger;

    @Autowired
    protected ClientUser clientuser;

    @Autowired
    private ClientCoupon clientCoupon;

    @Autowired
    private ClientUser clientUser;
    @Autowired
    protected CustomExtConfigClient customExtConfigClient;

    @Autowired
    protected AutoIncrementedRepository autoIncrementedRepository;

    protected <T extends BaseEntity> void defaualVal(T entity) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
            entity.setIsDel(false);
        }else{
            entity.delChange(DBConsts.CREATE_TIME, DBConsts.CREATOR_ID, DBConsts.CREATOR);
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdator(getCurrUser().getName());
        entity.setUpdatorId(getCurrUser().getId());
    }
    protected <T extends BaseMallIdEntity> void defaualVal(T entity, BaseMallIDRequest request) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
            entity.setIsDel(false);
        }else{
            entity.delChange(DBConsts.CREATE_TIME, DBConsts.CREATOR_ID, DBConsts.CREATOR);
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdator(getCurrUser().getName());
        entity.setUpdatorId(getCurrUser().getId());
        if(request!=null){
            entity.setMallid(request.getMallID());
        }
    }


    protected <T extends IBaseMallIdEntity> void defaualVal(T entity) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
            entity.setIsDel(false);
        }else{
            entity.delChange(DBConsts.CREATE_TIME, DBConsts.CREATOR_ID, DBConsts.CREATOR);
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdator(getCurrUser().getName());
        entity.setUpdatorId(getCurrUser().getId());
    }
    protected <T extends IBaseMallIdEntity> void defaualVal(T entity, BaseMallIDRequest request) {
        if (entity.getId() == 0) {
            entity.setCreateTime(LocalDateTime.now());
            entity.setCreator(getCurrUser().getName());
            entity.setCreatorId(getCurrUser().getId());
            entity.setIsDel(false);
        }else{
            entity.delChange(DBConsts.CREATE_TIME, DBConsts.CREATOR_ID, DBConsts.CREATOR);
        }
        entity.setUpdateTime(LocalDateTime.now());
        entity.setUpdator(getCurrUser().getName());
        entity.setUpdatorId(getCurrUser().getId());
        if(request!=null){
            entity.setMallid(request.getMallID());
        }
    }

    protected <T> BizResult<T> CreateBizResult(T t) {
        return new BizResult<>(t);
    }


    protected CMSUserDTO getCurrUser(){
        return AuthContextUtil.getCurrentUser();
    }

    public Object MemberCardConfig(BaseMallIDRequest request){
       var config= clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
       return config.getData();
    }

    protected Criteria contain(Criteria criteria,String key,String val) {
        if(!StrUtil.isBlank(val)){
            return criteria.and(key).regex(String.format(".*%s.*", val));
        }
        return criteria;
    }

    protected Criteria createMallIdCriteria(BaseMallIDRequest request){
        return  Criteria.where("MallID").is(request.getMallID());

    }
    protected Criteria timeconflict(Criteria where,String begin,String end,LocalDateTime tbegin,LocalDateTime tend) {
        where = where.orOperator(
                Criteria.where(begin).lte(tbegin).and(end).gte(tbegin),
                Criteria.where(begin).lte(tend).and(end).gte(tend),
                Criteria.where(begin).gte(tbegin).lte(tend),
                Criteria.where(end).gte(tbegin).lte(tend)
        );
//        where = where.orOperator(
//                Criteria.where(begin).lte(tbegin).and(end).gte(tend),
//                Criteria.where(begin).lte(tbegin).and(end).gte(tbegin),
//                Criteria.where(begin).gte(tbegin).and(end).lte(tend),
//                Criteria.where(begin).lte(tend).and(end).gte(tend)
//        );
        return where;
    }



    protected <T extends BaseEntity>  Boolean del(IRepository<T> baseRepository, T t, IdRequest request) {
        t = t.CreateEntity();
        t.setId(request.getId());
        t.setIsDel(true);
        defaualVal(t);
        baseRepository.saveEntity(t);
        return true;
    }
    protected <T extends BaseEntity>  Boolean del(IRepository<T> baseRepository, Class<? extends  BaseEntity> classz, IdRequest request) {
        var t=T.CreateEntity(classz);
        t.setId(request.getId());
        t.setIsDel(true);
        defaualVal(t);
        baseRepository.saveEntity((T) t);
        return true;
    }




    /**
     *
     <summary>
     /// 券库存等调整
     /// </summary>
     /// <param name="oldPutInCoupon">已经申请的券</param>
     /// <param name="newPutInCoupon">新修改的券</param>
     /// <param name="mallid">商场id</param>
     /// <param name="ThirdPartyID">第三方id</param>
     /// <param name="ThirdPartyName">第三方名称</param>
     /// <param name="PutInChannelID">投放渠道id</param>
     /// <returns></returns>
     ///定制积分换礼活动、CustomGiftActivity,渠道名称、投放渠道id=46
     */
    protected List<CouponInformationModel> ChangeCouponInfo(List<CouponInformationModel> oldPutInCoupon, List<CouponInformationModel> newPutInCoupon, long mallid, String ThirdPartyID, String ThirdPartyName, long PutInChannelID)
    {
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        if (newPutInCoupon.size() > 0)
        {
            newPutInCoupon.forEach(coupon ->{
                if(coupon.getPutID() == 0){
                    PutInCouponEntity entity = new PutInCouponEntity();
                    entity.setCardVoucherRuleID(coupon.getRuleID());
                    entity.setIsEPMaxGetInfinite(true);
                    entity.setIsEDMaxGetInfinite(true);
                    entity.setIsEPEDMaxGetInfinite(true);
                    entity.setPutInChannelID(PutInChannelID);
                    entity.setStoreCount(coupon.getPutInCount());
                    entity.setThirdPartyID(ThirdPartyID);
                    entity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    entity.setThirdPartyName(ThirdPartyName);
                    entity.setType(coupon.getType());//投放券类型
                    AddPutInCoupon.add(entity);
                }else{
                    var oldCoupon = oldPutInCoupon.stream().filter(item -> item.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if(oldCoupon != null){
                        var UpdatePutInCount = coupon.getUpdatePutInCount() != null ? coupon.getUpdatePutInCount().intValue() : 0;
                        PutInCouponEntity updateEntity = new PutInCouponEntity();
                        updateEntity.setId(coupon.getPutID());
                        updateEntity.setCardVoucherRuleID(coupon.getRuleID());
                        updateEntity.setIsEPMaxGetInfinite(true);
                        updateEntity.setIsEDMaxGetInfinite(true);
                        updateEntity.setIsEPEDMaxGetInfinite(true);
                        updateEntity.setPutInChannelID(PutInChannelID);
                        updateEntity.setStoreCount(UpdatePutInCount);
                        updateEntity.setThirdPartyID(ThirdPartyID);
                        updateEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                        updateEntity.setThirdPartyName(ThirdPartyName);
                        updateEntity.setType(coupon.getType());//投放券类型
                        UpdatePutInCoupon.add(updateEntity);
                    }

                }
            });
        }

        if (oldPutInCoupon.size() > 0)
        {
            oldPutInCoupon.forEach(coupon ->{
                if(newPutInCoupon.stream().filter(x -> x.getPutID() == coupon.getPutID()).count() == 0){
                    PutInCouponEntity deleteEntity = new PutInCouponEntity();
                    deleteEntity.setId(coupon.getPutID());
                    deleteEntity.setPutInChannelID(PutInChannelID);
                    deleteEntity.setThirdPartyID(ThirdPartyID);
                    deleteEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    deleteEntity.setThirdPartyName(ThirdPartyName);
                    deleteEntity.setType(coupon.getType());//投放券类型
                    DeletePutInCoupon.add(deleteEntity);
                }
            });
        }

        var requestModel = new PutInCouponsParam();
        requestModel.setMallId(mallid);
        requestModel.setUserId(getCurrUser().getId());
        requestModel.setUserName(getCurrUser().getName());
        requestModel.setAddPutInCoupon(AddPutInCoupon);
        requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
        requestModel.setDeletePutInCoupon(DeletePutInCoupon);

        boolean needpost = false;
        if (AddPutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (UpdatePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (DeletePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (needpost)
        {
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1)
            {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey()))
                {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
                if (AddPutInCoupon.size() > 0)
                { //新增需要 更新 投放ID
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        var putInCoupon = newPutInCoupon.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                        if(putInCoupon != null){
                            putInCoupon.setPutID(val.getPutInID());
                        }
                    });
                }
            }
            else
            {
                throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        return newPutInCoupon;
    }

    /**
     *
     <summary>
     /// 券库存等调整
     /// </summary>
     /// <param name="oldPutInCoupon">已经申请的券</param>
     /// <param name="newPutInCoupon">新修改的券</param>
     /// <param name="mallid">商场id</param>
     /// <param name="ThirdPartyID">第三方id</param>
     /// <param name="ThirdPartyName">第三方名称</param>
     /// <param name="PutInChannelID">投放渠道id</param>
     /// <returns></returns>
     ///定制积分换礼活动、CustomGiftActivity,渠道名称、投放渠道id=46
     */
    protected List<CouponInfoModel> ChangeCouponInfoV2(List<CouponInfoModel> oldPutInCoupon, List<CouponInfoModel> newPutInCoupon, long mallid, String ThirdPartyID, String ThirdPartyName, long PutInChannelID)
    {
        List<PutInCouponEntity> AddPutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> UpdatePutInCoupon = new ArrayList<>();
        List<PutInCouponEntity> DeletePutInCoupon = new ArrayList<>();
        if (newPutInCoupon.size() > 0)
        {
            newPutInCoupon.forEach(coupon ->{
                if(coupon.getPutID() == 0){
                    PutInCouponEntity entity = new PutInCouponEntity();
                    entity.setCardVoucherRuleID(coupon.getRuleID());
                    entity.setIsEPMaxGetInfinite(true);
                    entity.setIsEDMaxGetInfinite(true);
                    entity.setIsEPEDMaxGetInfinite(true);
                    entity.setPutInChannelID(PutInChannelID);
                    entity.setStoreCount(coupon.getPutInCount());
                    entity.setThirdPartyID(ThirdPartyID);
                    entity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    entity.setThirdPartyName(ThirdPartyName);
                    entity.setType(coupon.getType());//投放券类型
                    AddPutInCoupon.add(entity);
                }else{
                    var oldCoupon = oldPutInCoupon.stream().filter(item -> item.getPutID() == coupon.getPutID()).findFirst().orElse(null);
                    if(oldCoupon != null){
                        var UpdatePutInCount = coupon.getUpdatePutInCount() != null ? coupon.getUpdatePutInCount().intValue() : 0;
                        if(UpdatePutInCount != 0)
                        {
                            PutInCouponEntity updateEntity = new PutInCouponEntity();
                            updateEntity.setId(coupon.getPutID());
                            updateEntity.setCardVoucherRuleID(coupon.getRuleID());
                            updateEntity.setIsEPMaxGetInfinite(true);
                            updateEntity.setIsEDMaxGetInfinite(true);
                            updateEntity.setIsEPEDMaxGetInfinite(true);
                            updateEntity.setPutInChannelID(PutInChannelID);
                            updateEntity.setStoreCount(UpdatePutInCount);
                            updateEntity.setThirdPartyID(ThirdPartyID);
                            updateEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                            updateEntity.setThirdPartyName(ThirdPartyName);
                            updateEntity.setType(coupon.getType());//投放券类型
                            UpdatePutInCoupon.add(updateEntity);
                        }
                    }
                }
            });
        }

        if (oldPutInCoupon.size() > 0)
        {
            oldPutInCoupon.forEach(coupon ->{
                if(newPutInCoupon.stream().filter(x -> x.getPutID() == coupon.getPutID()).count() == 0){
                    PutInCouponEntity deleteEntity = new PutInCouponEntity();
                    deleteEntity.setId(coupon.getPutID());
                    deleteEntity.setPutInChannelID(PutInChannelID);
                    deleteEntity.setThirdPartyID(ThirdPartyID);
                    deleteEntity.setThirdPartyItemID(String.format("%s_%s",ThirdPartyID,coupon.getRuleID()));
                    deleteEntity.setThirdPartyName(ThirdPartyName);
                    deleteEntity.setType(coupon.getType());//投放券类型
                    DeletePutInCoupon.add(deleteEntity);
                }
            });
        }

        var requestModel = new PutInCouponsParam();
        requestModel.setMallId(mallid);
        requestModel.setUserId(getCurrUser().getId());
        requestModel.setUserName(getCurrUser().getName());
        requestModel.setAddPutInCoupon(AddPutInCoupon);
        requestModel.setUpdatePutInCoupon(UpdatePutInCoupon);
        requestModel.setDeletePutInCoupon(DeletePutInCoupon);

        boolean needpost = false;
        if (AddPutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (UpdatePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (DeletePutInCoupon.size() > 0)
        {
            needpost = true;
        }
        if (needpost)
        {
            var putInRes = clientCoupon.putInCouponBatch(requestModel);
            if (putInRes.getCode() == 1)
            {
                if (StringUtils.isNotEmpty(putInRes.getData().getFailKey()))
                {
                    throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
                }
                if (AddPutInCoupon.size() > 0)
                { //新增需要 更新 投放ID
                    putInRes.getData().getItemResult().forEach((key, val) -> {
                        var putInCoupon = newPutInCoupon.stream().filter(item -> item.getRuleID() == val.getCardVoucherRuleID()).findFirst().orElse(null);
                        if(putInCoupon != null){
                            putInCoupon.setPutID(val.getPutInID());
                        }
                    });
                }
            }
            else
            {
                throw new BizException(0, String.format("券投放失败：%s", putInRes.getMessage()));
            }
        }
        return newPutInCoupon;
    }

    protected List<CouponInfoModel> RefreshCouponInfo(List<CouponInfoModel> couponInfoList)
    {
        if(couponInfoList != null && !couponInfoList.isEmpty()){
            try{
                List<GetCouponRuleListParam.GetCouponRuleList_In> list_new = couponInfoList.stream().map(new Function<CouponInfoModel, GetCouponRuleListParam.GetCouponRuleList_In>() {
                    @Override
                    public GetCouponRuleListParam.GetCouponRuleList_In apply(CouponInfoModel userEntity) {
                        GetCouponRuleListParam.GetCouponRuleList_In map = new GetCouponRuleListParam.GetCouponRuleList_In();
                        map.CVRID = userEntity.getRuleID();
                        map.PutInID = userEntity.getPutID();
                        return map;
                    }
                }).collect(Collectors.toList());








                var ruleInList = new GetCouponRuleListParam();
                ruleInList.GetCouponRuleInList = list_new;
                var rulesRes = clientCoupon.GetCouponRuleList(ruleInList);
                if (rulesRes.getCode() == 1)
                {
                    for (var ruleCoupon: rulesRes.getData().GetCouponRuleOutList) {
                        var inviteCoupon = couponInfoList.stream().filter(item -> item.getRuleID() == ruleCoupon.ID).findFirst().orElse(null);
                        if (inviteCoupon != null)
                        {
                            inviteCoupon.setStoreCount(ruleCoupon.StoreCount);
                            inviteCoupon.setStoreOverCount(ruleCoupon.StoreOverGount);
                            inviteCoupon.setPutInCount(ruleCoupon.PutInStoreCount);
                            inviteCoupon.setRemainCount(ruleCoupon.PutInStoreOverGount);
                        }
                    }
                }

            }catch (Exception ex){

            }
        }
        return couponInfoList;
    }

    public UserCModel searchUser(SearchUserRequest request){
        var userData = clientuser.getUser(new GetUserRequest(request.getMallID(), request.getMobile(), request.getUserId()));
        if(userData.getCode()!=1){
            throw new BizException(userData.getCode(), userData.getMessage());
        }
        return userData.getData();
    }

    protected GetMallCardResponse getMallcardByCardNo(long mid, String cardNo, boolean... throwErr) {

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(mid, 0, cardNo, null));
        if (mallCardData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
            }
            return null;
        }
        return mallCardData.getData();
    }


    protected GetMallCardResponse getMallCardByMobile(long mid,String mobile, boolean... throwErr) {

        var mallCardData = clientuser.getMallCard(new GetMallCardRequest(mid, 0, null, mobile));
        if (mallCardData.getCode() != 1) {
            boolean throwE = true;
            if(throwErr!=null&&throwErr.length>0){
                throwE=throwErr[0];
            }
            if (throwE) {
                throw new BizException(mallCardData.getCode(), mallCardData.getMessage());
            }
            return null;
        }
        return mallCardData.getData();
    }

    //region
    private String dynamicImagePath;

    public String getDynamicImagePath() {
        return this.dynamicImagePath;
    }

    @Value("${dynamicImagePath:}")
    public void setDynamicImagePath(String dynamicImagePath) {
        this.dynamicImagePath = dynamicImagePath;
    }

    /**
     * 格式化图片Url
     * @param value 图片地址
     */
    public String formatImgUrl(String value) {
        if(StringUtils.isEmpty(value)){
            return value;
        }
        if(value.indexOf("http") == 0 || value.indexOf("https") == 0){
            return value;
        }
        var $DynamicImagePath = getDynamicImagePath();
        var _imgUrl = "";
        var arr = (value+"").toString().split("/");
        var folders = StringUtils.split(arr[arr.length - 1],'.');
        var _folder = folders[folders.length - 1];
        folders= Arrays.copyOf(folders, folders.length - 1);
        arr[arr.length - 1] = StringUtils.join(folders,"");

        for (var i = arr.length - 1; i >= 0; i--) {
            if (i >= arr.length - 4) {
                _imgUrl = arr[i] + _imgUrl;
            } else {
                _imgUrl = arr[i] + "/" + _imgUrl;
            }
        }
        _imgUrl=String.format("%s%s.%s", $DynamicImagePath ,_imgUrl, _folder);
        return _imgUrl;
    }
    //endregion
    protected  String getExtConfig(Long MallID, String ConfigKey) {
        var configData = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(ConfigKey,MallID));
        if (configData.getCode() == 1 && configData.getData()!=null) {
            return configData.getData().getConfigValue();
        }
        return null;
    }


    //region 隐私字段
    protected boolean isDataPermissionSensitiveFieldForMobile(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains("Mobile");
                }
            }
        }
        return false;
    }
    protected boolean isDataPermissionSensitiveFieldForName(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains("Name");
                }
            }
        }
        return false;
    }
    protected boolean isDataPermissionSensitiveFieldForStr(String fieldName){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.getSensitiveFieldNameList().contains(fieldName);
                }
            }
        }
        return false;
    }
    /**
     * SensitiveFieldNameList
     *     [Name, Mobile, IdCardNumber, HomeAddress, CarNumber, Email, NickName, CouponCode, MembershipNumber, UserID]
     */
    protected boolean isDataPermissionSensitiveFieldQuery(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.isSensitiveFieldQuery();
                }
            }
        }
        return false;
    }

    protected boolean isDataPermissionSensitiveFieldExport(){
        var cmsUser = AuthContextUtil.getCurrentUser();
        if (cmsUser.getId() > 0 && cmsUser.getDataPermission() != null) {
            var dataPermission = cmsUser.getDataPermission();
            if (dataPermission.isSensitiveFieldControl()) {
                if (!CollectionUtils.isEmpty(dataPermission.getSensitiveFieldNameList())) {
                    return dataPermission.isSensitiveFieldExport();
                }
            }
        }
        return false;
    }

    public static String replaceWithSpecialChars(String value) {
        return replaceWithSpecialChars(value, 3, 3, '*', true);
    }

    public static String replaceWithSpecialChars(String value, int showLen) {
        return replaceWithSpecialChars(value, showLen, showLen, '*', true);
    }

    public static String replaceWithSpecialChars(String value, int startLen, int endLen, char specialChar, boolean isReplace) {
        try {
            if (value == null || value.trim().isEmpty() || !isReplace) {
                return value;
            }
            int length = value.length() - startLen - endLen;
            if (length <= 0) {
                return value;
            }
            String replaceStr = value.substring(startLen, startLen + length);
            String specialStr = new String(new char[replaceStr.length()]).replace('\0', specialChar);
            value = value.substring(0, startLen) + specialStr + value.substring(startLen + length, startLen + length + endLen);
        } catch (Exception e) {
            throw new RuntimeException(e);
        }
        return value;
    }
    //endregion
}
