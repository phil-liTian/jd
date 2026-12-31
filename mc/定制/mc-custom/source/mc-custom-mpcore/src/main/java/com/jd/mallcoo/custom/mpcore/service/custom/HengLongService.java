package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseIdRequest;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.request.henglong.*;
import com.jd.mallcoo.custom.mp.contract.response.henglong.*;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.AddMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.mpcore.client.mall.Mall2Client;
import com.jd.mallcoo.custom.mpcore.client.mall.MallClient;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.*;
import com.jd.mallcoo.custom.mpcore.client.open.OpenServiceClient;
import com.jd.mallcoo.custom.mpcore.client.open.dto.CouponPutInParam;
import com.jd.mallcoo.custom.mpcore.client.open.dto.PutInInfo;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.AnyRequest;
import com.jd.mallcoo.custom.mpcore.client.thirdApi.ThirdApi;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.henglong.BonusConfigRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.henglong.RewardInfoRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.henglong.ShopInfoRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.henglong.ShopThemeImageTagRepository;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.*;
import com.jd.mallcoo.custom.pojo.mongo.custom.henglong.SearchBonusBand;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.stream.Collectors;
import java.util.Map;

@Service
public class HengLongService extends ServiceBase {

    @Autowired
    private BonusConfigRepository bonusConfigRepository;
    @Autowired
    private ShopInfoRepository shopInfoRepository;
    @Autowired
    private ShopThemeImageTagRepository shopThemeImageTagRepository;
    @Autowired
    private RewardInfoRepository rewardInfoRepository;
    @Autowired
    private MallClient mallClient;
    @Autowired
    private Mall2Client mall2Client;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private OpenServiceClient openServiceClient;
    @Autowired
    private AsyncService asyncService;


    //region 积分
    public BizResult<Boolean> saveBonusConfig(SaveBonusConfigRequest request) {
        //实体构建
        BonusConfig entity = BonusConfig.CreateEntity(BonusConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        //判断是否是修改
        BonusConfigRequest req = new BonusConfigRequest();
        req.setMallID(request.getMallID());
        BonusConfig globalConfig = bonusConfigRepository.getBonusConfigByMallID(req);
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        BonusConfig globalConfigSaveOrUpdate = bonusConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfig != null && globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }

    public BizResult<Boolean> saveBonusBandConfig(SaveBonusBandConfigRequest request) {
        //实体构建
        BonusConfig entity = BonusConfig.CreateEntity(BonusConfig.class);
        BeanUtils.copyProperties(request, entity);
        entity.setSearchBandList(new ArrayList<>());
        for (var img : request.getSearchBandList()) {
            com.jd.mallcoo.custom.pojo.mongo.custom.henglong.SearchBonusBand imgcopy = new SearchBonusBand();
            BeanUtils.copyProperties(img, imgcopy);
            entity.getSearchBandList().add(imgcopy);
        }
        entity.setMallid(request.getMallID());
        defaualVal(entity);
        //判断是否是修改
        BonusConfigRequest req = new BonusConfigRequest();
        req.setMallID(request.getMallID());
        BonusConfig globalConfig = bonusConfigRepository.getBonusConfigByMallID(req);
        if (globalConfig != null) {
            entity.setId(globalConfig.getId());
        }
        //修改或新增
        BonusConfig globalConfigSaveOrUpdate = bonusConfigRepository.saveEntity(entity);
        //修改操作
        if (globalConfig != null && globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return new BizResult<>(true);
    }


    public BizResult<BonusConfigRes> getBonusConfig(BonusConfigRequest request) {
        BonusConfig  globalConfig = bonusConfigRepository.getBonusConfigByMallID(request);
        if (globalConfig == null) {
            return new BizResult<>();
        }
        BonusConfigRes qryConfigRes = ModelConverterUtil.toVo(globalConfig, BonusConfigRes.class);
        return new BizResult<>(qryConfigRes);
    }
    //endregion jifen

    //region 商户
    public GetBlockFloorListRes getBlockFloorList(BaseMallIDRequest request){

        var mallRequest = new GetMallInfoRequest();
        mallRequest.setMallid(request.getMallID());
        var mallInfo = mallClient.GetMallInfo(mallRequest);

        var result = new GetBlockFloorListRes();
        result.BlockList = new ArrayList<>();
        result.FloorList = new ArrayList<>();
        if(mallInfo.getCode() == 1 && mallInfo.getData() != null){
            if(!CollectionUtils.isEmpty(mallInfo.getData().BlockList)){
                for (var block : mallInfo.getData().BlockList) {
                    GetBlockFloorListRes.Block nBlock = new GetBlockFloorListRes.Block();
                    nBlock.ID = block.ID;
                    nBlock.Name = block.Name;
                    nBlock.Description = block.Description;
                    if(block.CenterLoc != null){
                        nBlock.CenterLoc = new GetBlockFloorListRes.InnerLoc(block.CenterLoc.X, block.CenterLoc.Y);
                    }
                    nBlock.FloorList = new ArrayList<>();
                    if(!CollectionUtils.isEmpty(block.FloorList)){
                        for (var floor : block.FloorList) {
                            GetBlockFloorListRes.Floor nFloor = new GetBlockFloorListRes.Floor();
                            nFloor.ID = floor.ID;
                            nFloor.Name = floor.Name;
                            nFloor.Tag = floor.Tag;
                            nFloor.IsHavePark = floor.IsHavePark;
                            nFloor.IsHaveShop = floor.IsHaveShop;
                            nFloor.IsEntrance = floor.IsEntrance;
                            nBlock.FloorList.add(nFloor);
                        }
                    }
                    result.BlockList.add(nBlock);
                }
            }
            if(!CollectionUtils.isEmpty(mallInfo.getData().FloorList)){
                for (var floor : mallInfo.getData().FloorList) {
                    GetBlockFloorListRes.Floor nFloor = new GetBlockFloorListRes.Floor();
                    nFloor.ID = floor.ID;
                    nFloor.Name = floor.Name;
                    nFloor.Tag = floor.Tag;
                    nFloor.IsHavePark = floor.IsHavePark;
                    nFloor.IsHaveShop = floor.IsHaveShop;
                    nFloor.IsEntrance = floor.IsEntrance;
                    result.FloorList.add(nFloor);
                }
            }
        }
        return result;
    }

    public Pager<GetShopListRes> getShopList(GetShopListRequest request){

        Pager<GetShopListRes> pageInfo = shopInfoRepository.qryShopPage(request);

        //同步 分类名称
//        if(pageInfo != null && !CollectionUtils.isEmpty(pageInfo.getData())){
//            var mallCategoryRequest=new GetMallCateListRequest();
//            mallCategoryRequest.MallID=request.getMallID();
//            var mallCategoryRes= mallClient.GetMallCategoryList(mallCategoryRequest);
//
//            var mallCategoryV2Request=new GetMallCategoryListV2();
//            mallCategoryV2Request.MallID = request.getMallID();
//            mallCategoryV2Request.Level = 2;
//            var mallCategoryV2Res= mallClient.GetMallCategoryListV2(mallCategoryV2Request);
//
//            for (GetShopListRes shopInfo : pageInfo.getData()) {
//                if(mallCategoryRes.getCode() ==1 && !CollectionUtils.isEmpty(mallCategoryRes.getData())){
//                    var mallCategory = mallCategoryRes.getData().stream().filter( x -> x.Code ==  shopInfo.getCommercialTypeID()).findFirst().orElse(null);
//                    if(mallCategory != null){
//                        shopInfo.setCommercialTypeName(mallCategory.Name);
//                    }
//                }
//
//                if(mallCategoryV2Res.getCode() == 1 && !CollectionUtils.isEmpty(mallCategoryV2Res.getData())){
//                    var mallCategoryV2 = mallCategoryV2Res.getData().stream().filter( x -> x.ID ==  shopInfo.getSubCommercialTypeID()).findFirst().orElse(null);
//                    if(mallCategoryV2 != null){
//                        shopInfo.setSubCommercialTypeName(mallCategoryV2.Name);
//                    }
//                }
//            }
//        }

        return pageInfo;

    }

    public GetShopDetailRes getShopDetail(BaseIdRequest request){

        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        HLShopInfo res = shopInfoRepository.queryOne(criteria);

        return ModelConverterUtil.toVo(res, GetShopDetailRes.class);
    }

    public Boolean updateCategoryName(BaseMallIDRequest request){
        var mallCategoryRequest = new GetMallCateListRequest();
        mallCategoryRequest.MallID = request.getMallID();
        var mallCategoryRes= mallClient.GetMallCategoryList(mallCategoryRequest);

        if(mallCategoryRes.getCode() == 1 && !CollectionUtils.isEmpty(mallCategoryRes.getData())){
            for (MallCategoryModel cModel : mallCategoryRes.getData()) {
                Criteria categoryWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("CommercialTypeID").is(cModel.Code);
                List<HLShopInfo> shopInfoList = shopInfoRepository.query(categoryWhere);
                if(!CollectionUtils.isEmpty(shopInfoList)){
                    var shopIDList = shopInfoList.stream().map(x -> x.getId()).collect(Collectors.toList());
                    shopInfoRepository.updateCategoryName(request.getMallID(), shopIDList, cModel.Name, null);
                }
            }
        }

        var mallCategoryV2Request=new GetMallCategoryListV2();
        mallCategoryV2Request.MallID = request.getMallID();
        mallCategoryV2Request.Level = 2;
        var mallCategoryV2Res= mallClient.GetMallCategoryListV2(mallCategoryV2Request);

        if(mallCategoryV2Res.getCode() == 1 && !CollectionUtils.isEmpty(mallCategoryV2Res.getData())){
            for (MallCategoryV2Model subModel : mallCategoryV2Res.getData()) {
                Criteria subCategoryWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("SubCommercialTypeID").is(subModel.ID);
                List<HLShopInfo> shopInfoList = shopInfoRepository.query(subCategoryWhere);
                if(!CollectionUtils.isEmpty(shopInfoList)){
                    var shopIDList = shopInfoList.stream().map(x -> x.getId()).collect(Collectors.toList());
                    shopInfoRepository.updateCategoryName(request.getMallID(), shopIDList, null, subModel.Name);
                }
            }
        }

        return true;
    }


    public Boolean changeStatus(UpdateStatusRequest request){

        if(request.getType() == null){
            HLShopInfo entity = HLShopInfo.CreateEntity(HLShopInfo.class);
            entity.setId(request.getId());
            HLShopInfo queryById = shopInfoRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此信息不存在！");
            }

            var updateShopRequest = new UpdateShopRequest();
            updateShopRequest.setMallId(request.getMallID());

            CreateTenantDTO createRequest = ModelConverterUtil.toVo(queryById, CreateTenantDTO.class);

            if(request.getHiddenStatus() != null){

                if (request.getHiddenStatus() == 0) {
                    //上架
                    entity.setHiddenStatus(0);
                    updateShopRequest.setShelOff(false);
                } else if (request.getHiddenStatus() == 1) {
                    //下架
                    entity.setHiddenStatus(1);
                    updateShopRequest.setShelOff(true);
                }
                if(request.getHiddenStatus() == 0 && queryById.getSyncStatus() != null && queryById.getSyncStatus() != 1){
                    throw new BizException(0, "此信息数据同步状态异常，不能修改状态！");
                }
                defaualVal(entity);

                if(shopInfoRepository.updateById(entity)){
                    updateShopRequest.setShopId(queryById.getShopID());
                    updateShopRequest.setUpdatorId(getCurrUser().getId());
                    updateShopRequest.setUpdator(getCurrUser().getName());
                    var updateResult = mall2Client.UpdateShopInfo(updateShopRequest);

                    if(updateResult.getCode() == 1 && updateResult.getData() != null){
                        return true;
                    }else{
                        entity.setHiddenStatus(queryById.getHiddenStatus());
                        shopInfoRepository.updateById(entity);
                    }
                }
                throw new BizException(0, "操作失败！");
            }

            if (request.getStatus() != null) {
                if (request.getStatus() == 1) {
                    //上架
                    entity.setStatus(1);
                    updateShopRequest.setStatus(1);
                    createRequest.setStatusCode(1);

                } else if (request.getStatus() == 2) {
                    //下架
                    entity.setStatus(2);
                    updateShopRequest.setStatus(0);
                    createRequest.setStatusCode(2);

                } else if (request.getStatus() == -1) {
                    //删除
                    entity.setIsDel(true);
                    updateShopRequest.setStatus(-1);
                    createRequest.setStatusCode(2);
                }

                if(request.getStatus() == 1 && ((queryById.getSyncStatus() !=null && queryById.getSyncStatus() != 1) ||
                        (queryById.getCrmSyncStatus() != null && queryById.getCrmSyncStatus() != 1))){
                    throw new BizException(0, "此信息数据同步状态异常，不能修改状态！");
                }
                defaualVal(entity);

                if (shopInfoRepository.updateById(entity)) {
                    //更新 MP
                    if(queryById.getSyncStatus() !=null && queryById.getSyncStatus() == 1){
                        updateShopRequest.setShopId(queryById.getShopID());
                        updateShopRequest.setUpdatorId(getCurrUser().getId());
                        updateShopRequest.setUpdator(getCurrUser().getName());
                        var updateResult = mall2Client.UpdateShopInfo(updateShopRequest);
                        if(updateResult.getCode() != 1 || updateResult.getData() == null){
                            //mp 更新商户失败
                            shopInfoRepository.updateShopInfo(request.getMallID(), queryById.getId(), 3);
                            return true;
                        }
                        shopInfoRepository.updateShopInfo(request.getMallID(), queryById.getId(), 1);
                    }

                    //更新 CRM
                    if(queryById.getSyncStatus() != null && queryById.getCrmSyncStatus() != null && queryById.getSyncStatus() == 1 && queryById.getCrmSyncStatus() == 1){
                        createRequest.setAccountNumber(queryById.getShopCode());
                        createRequest.setMallcooCode(String.valueOf(queryById.getShopID()));
                        createRequest.setTenantName(queryById.getShopName());
                        createRequest.setTenantNameP(queryById.getShopPinYin());
                        createRequest.setFloor(queryById.getFloorName());
                        createRequest.setHouseNumber(queryById.getDoorNo());
                        if(!CollectionUtils.isEmpty(queryById.getTelPhoneList())){
                            createRequest.setAddressPhone(queryById.getTelPhoneList().get(0));
                        }
                        var createTenant = thirdApi.AnyMallCard(new AnyRequest("CreateTenant", new ArrayList<>() {
                            {
                                add(JsonUtil.obj2String(createRequest));
                            }
                        }, request.getMallID()));
                        if (createTenant.getCode() == 1) {
                            //更新成功
                            shopInfoRepository.updateCRMShopInfo(request.getMallID(), queryById.getId(), 1, null);
                            return true;
                        }
                        shopInfoRepository.updateCRMShopInfo(request.getMallID(), queryById.getId(), 2, null);
                    }

                    return true;
                }
                throw new BizException(0, "操作失败！");
            }
            throw new BizException(0, "此操作不存在！");
        }

        HLShopThemeImageTag entity = HLShopThemeImageTag.CreateEntity(HLShopThemeImageTag.class);
        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架
                entity.setStatus(1);
            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatus(2);
            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
            }
            entity.setId(request.getId());
            HLShopThemeImageTag queryById = shopThemeImageTagRepository.queryById(entity);
            if (queryById == null) {
                throw new BizException(0, "此信息不存在！");
            }
            if(queryById.getType() != null && queryById.getType() == 4 && request.getStatus() == 1){
                //校验是否有已上线的分类
                HLShopThemeImageTag dbTag = shopThemeImageTagRepository.qryShopThemeTagByCategoryID(queryById.getMallid(), queryById.getSubCommercialTypeID());
                if(dbTag != null){
                    throw new BizException(0, "当前业态分类已有在启用状态！");
                }
            }
            if(queryById.getStatus() != null && queryById.getStatus() == 1 && request.getStatus() == -1){
                throw new BizException(0, "启用状态不能进行删除操作！");
            }
            defaualVal(entity);
            if (shopThemeImageTagRepository.updateById(entity)) {
                return true;
            }
            throw new BizException(0, "操作失败！");
        }
        throw new BizException(0, "此操作不存在！");

    }

    /* 更新权重值 */
    public Boolean updateRank(UpdateStatusRequest request) {

        HLShopThemeImageTag entity = HLShopThemeImageTag.CreateEntity(HLShopThemeImageTag.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());
        entity.setRank(request.getRank());
        defaualVal(entity);
        return shopThemeImageTagRepository.updateById(entity);

    }


    public List<GetShopThemeTagRes> getShopThemeTagList(GetShopThemeTagListRequest request){
        List<GetShopThemeTagRes> pageInfo = shopThemeImageTagRepository.qryShopThemeTagList(request);
        return pageInfo;

    }


    public Pager<GetShopThemeTagRes> getShopThemeTagPage(GetShopThemeTagRequest request){

        Pager<GetShopThemeTagRes> pageInfo = shopThemeImageTagRepository.qryShopThemeTagPage(request);
        return pageInfo;

    }

    public Boolean saveShopThemeTag(SaveShopThemeTagRequest request){

        //实体构建
        HLShopThemeImageTag entity = HLShopThemeImageTag.CreateEntity(HLShopThemeImageTag.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //启用状态 不能重复
        if(entity.getStatus() != null && entity.getStatus() == 1 && entity.getType() == 4){
            //校验是否有已上线的分类
            HLShopThemeImageTag dbTag = shopThemeImageTagRepository.qryShopThemeTagByCategoryID(request.getMallID(), request.getSubCommercialTypeID());
            if(dbTag != null){
                throw new BizException(0, "当前业态分类已有在启用状态！");
            }
        }

        //修改或新增
        HLShopThemeImageTag globalConfigSaveOrUpdate = shopThemeImageTagRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        return true;

    }

    public GetShopThemeTagRes SaveShopThemeTagConfig(SaveShopThemeTagRequest request){

        //实体构建
        HLShopThemeImageTag entity = HLShopThemeImageTag.CreateEntity(HLShopThemeImageTag.class);
        BeanUtils.copyProperties(request, entity);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //修改或新增
        HLShopThemeImageTag globalConfigSaveOrUpdate = shopThemeImageTagRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }

        Criteria dbWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and(DBConsts.ID).is(globalConfigSaveOrUpdate.getId());
        HLShopThemeImageTag dbConfig = shopThemeImageTagRepository.queryOne(dbWhere, true);

        if(request.getId() != null && request.getId() > 0){
            //更新商户表 主题名称
            Criteria shopWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ShopThemeID").is(globalConfigSaveOrUpdate.getId());
            List<HLShopInfo> shopInfoList = shopInfoRepository.query(shopWhere);
            for (HLShopInfo shopInfo : shopInfoList) {
                HLShopInfo dbShop = shopInfo.CreateEntity();
                dbShop.setShopThemeName(dbConfig.getName());
                shopInfoRepository.saveEntity(dbShop);
            }
        }

        return ModelConverterUtil.toVo(dbConfig, GetShopThemeTagRes.class);

    }

    public Boolean updateShopInfo(UpdateShopInfoRequest request){
        //必填字段校验
        if (StringUtils.isEmpty(request.getShopName())) {
            throw new BizException(0, "商户名称不能为空");
        }
        if (StringUtils.isEmpty(request.getSecondaryName())) {
            throw new BizException(0, "商户别名不能为空");
        }
        if (request.getFloorID() == null || StringUtils.isEmpty(request.getDoorNo())) {
            throw new BizException(0, "楼层及铺位号不能为空");
        }
        if (StringUtils.isEmpty(request.getDesc())) {
            throw new BizException(0, "商户简介不能为空");
        }
        if (request.getCommercialTypeID() <= 0) {
            throw new BizException(0, "一级业态不能为空");
        }
        if (request.getSubCommercialTypeID() <= 0) {
            throw new BizException(0, "二级业态不能为空");
        }
        if (StringUtils.isEmpty(request.getBusinessHours())) {
            throw new BizException(0, "营业时间不能为空");
        }
        if (StringUtils.isEmpty(request.getLogo())) {
            throw new BizException(0, "Logo不能为空");
        }
        if (CollectionUtils.isEmpty(request.getBannerList())) {
            throw new BizException(0, "门头照不能为空");
        }
        if (CollectionUtils.isEmpty(request.getTelPhoneList())) {
            throw new BizException(0, "联系电话不能为空");
        }
        if (StringUtils.isEmpty(request.getCardOffer())) {
            throw new BizException(0, "卡优惠不能为空");
        }
        //实体构建
        HLShopInfo entity = ModelConverterUtil.toVo(request, HLShopInfo.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //首字母
        if (StringUtils.isNotEmpty(request.getShopPinYin())) {
            char initial = Character.toUpperCase(request.getShopPinYin().charAt(0));
            entity.setInitial(String.valueOf(initial));
        }else {
            entity.setInitial("");
        }
        //已入表，有ID，有ShopInfoNo, 走更新
        if (request.getId() <= 0) {
            var itemNo = autoIncrementedStringRepository.getNextCode("HL"+request.getMallID(), request.getMallID(), HLShopInfo.class.getName(),
                    "ShopInfoNo", "00000");
            entity.setShopInfoNo(itemNo);
        }

        //修改或新增
        HLShopInfo globalConfigSaveOrUpdate = shopInfoRepository.saveEntity(entity);
        //修改操作
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        String shopCodeString = "";
        if(StringUtils.isNotEmpty(request.getShopCode())){
            // 使用 trim() 方法去除开头和结尾的空格
            shopCodeString = request.getShopCode().trim();
        }
        var addShopRequest = new AddShopRequest();
        addShopRequest.setMallId(request.getMallID());
        addShopRequest.setName(request.getShopName());
        addShopRequest.setShopCode(shopCodeString);
        addShopRequest.setSecondaryName(request.getSecondaryName());
        addShopRequest.setPromotionInfo(request.getCardOffer());
//            addShopRequest.setArea(request.a);
//            addShopRequest.setSearchNum;
        addShopRequest.setPinYin(request.getShopPinYin());
        addShopRequest.setCommercialTypeId(request.getCommercialTypeID());
        addShopRequest.setCommercialTypeID(request.getCommercialTypeID());
        addShopRequest.setCommercialTypeName(request.getCommercialTypeName());
        addShopRequest.setSubCommercialTypeId(request.getSubCommercialTypeID());
        addShopRequest.setSubCommercialTypeID(request.getSubCommercialTypeID());
        addShopRequest.setSubCommercialTypeName(request.getSubCommercialTypeName());
//            private Integer shopType;
//            private Integer shopMode;
        addShopRequest.setDesc(request.getDesc());
//            addShopRequest.setAddress();
        addShopRequest.setLogo(request.getLogo());
        if(!CollectionUtils.isEmpty(request.getBannerList())){
            //同步 更新 头图
            addShopRequest.setPhoto(request.getBannerList().stream().findFirst().orElse(null));
        }
        addShopRequest.setBusinessHours(request.getBusinessHours());
//        addShopRequest.setBlockId(request.getBlockID());//去掉街区
//        addShopRequest.setBlockName(request.getBlockName());
//            addShopRequest.setMainId();
        addShopRequest.setStatus((request.getStatus() != null && request.getStatus() == 2) ? 0 : 1);
        addShopRequest.setUpdatorId(getCurrUser().getId());
        addShopRequest.setUpdator(getCurrUser().getName());

        List<AddShopRequest.ShopFloor> shopFloorList = new ArrayList<>();
        if(request.getFloorID() != null && StringUtils.isNotEmpty(request.getFloorName())){
            AddShopRequest.ShopFloor shopFloor = new AddShopRequest.ShopFloor();
            shopFloor.setFloorId(request.getFloorID());
            shopFloor.setFlorName(request.getFloorName());
            shopFloor.setFloorName(request.getFloorName());
            shopFloor.setDoorNo(request.getDoorNo());
            shopFloorList.add(shopFloor);
            addShopRequest.setShopFloorList(shopFloorList);
        }

        List<AddShopRequest.TelPhone> telPhoneList = new ArrayList<>();
        if(!CollectionUtils.isEmpty(request.getTelPhoneList())){
            for (String tel : request.getTelPhoneList()) {
                AddShopRequest.TelPhone telPhone = new AddShopRequest.TelPhone();
                telPhone.setPhone(tel);
                telPhoneList.add(telPhone);
            }
            addShopRequest.setTelphoneList(telPhoneList);
            addShopRequest.setTelPhoneList(telPhoneList);
        }

        //无ShopID，mall2 创建商户
        if(request.getShopID() == null || request.getShopID() <= 0){

            var addResult = mall2Client.AddShop(addShopRequest);
            if(addResult.getCode() == 1 && addResult.getData() != null && addResult.getData().bizCode == 1){
                //更新 shopId. 创建MP 成功
                shopInfoRepository.updateShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), addResult.getData().data.getId());
                request.setShopID(addResult.getData().data.getId());

            }else{
                //mp 创建商户失败
                shopInfoRepository.updateShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 2);
                throw new BizException(0, addResult.getData().msg);
            }
        }else{  //有 ShopID，mall2 更新商户
            var updateShopRequest = ModelConverterUtil.toVo(addShopRequest, UpdateShopRequest.class);
            updateShopRequest.setShopId(request.getShopID());
            var updateResult = mall2Client.UpdateShopInfo(updateShopRequest);

            if(updateResult.getCode() != 1 || updateResult.getData() == null || updateResult.getData().bizCode != 1){
                //mp 更新商户失败
                shopInfoRepository.updateShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 3);
                throw new BizException(0, updateResult.getData().msg);
            }
            //更新成功
            shopInfoRepository.updateShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 1);
        }

//        1=正常：MP商户列表、CRM系统数据创建/更新同步均成功
//        2=MP创建失败：MP商户列表创建/更新同步失败（MP失败则不继续向CRM创建）
//        2=CRM创建失败：CRM系统创建 crmSync
//        3=更新失败：MP或CRM任一更新失败
//        说明：记录状态以创建失败为主状态（即当MP创建成功，CRM创建失败后重新保存时，如MP更新成功但CRM创建失败，则记录为CRM创建失败）；仅当MP及CRM均创建成功，但有保存出现更新失败时才记录“更新失败”
//        //默认 CRM 创建失败
//        shopInfoRepository.updateShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 3); // test code

        CreateTenantDTO createRequest = ModelConverterUtil.toVo(request, CreateTenantDTO.class);
        createRequest.setAccountNumber(shopCodeString);
        createRequest.setMallcooCode(String.valueOf(request.getShopID()));
        createRequest.setTenantName(request.getShopName());
        createRequest.setTenantNameP(request.getShopPinYin());
        createRequest.setStatusCode((request.getStatus() != null && request.getStatus() == 2) ? 2 : 1);//
        createRequest.setFloor(request.getFloorName());
        createRequest.setHouseNumber(request.getDoorNo());
        if(!CollectionUtils.isEmpty(request.getTelPhoneList())){
            createRequest.setAddressPhone(request.getTelPhoneList().get(0));
        }

        // 3rd CRM 更新商户
        var updateTenant = thirdApi.AnyMallCard(new AnyRequest("CreateTenant", new ArrayList<>() {
            {
                add(JsonUtil.obj2String(createRequest));
            }
        }, request.getMallID()));

        if (updateTenant.getCode() == 1) {
            //更新成功
            shopInfoRepository.updateCRMShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 1, createRequest.getStatusCode());
            return true;
        }

        //默认 CRM 更新失败
        shopInfoRepository.updateCRMShopInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 2, null);
        throw new BizException(0, updateTenant.getMessage());

//        //无 ShopCode， 3rd CRM 创建商户
//        if(StringUtils.isNotEmpty(request.getShopCode())){
//        }else{
//        }

    }

    public Boolean deleteShopData(BaseMallIDRequest request) {

        return shopInfoRepository.batchDeleteShopInfo(request.getMallID(), getCurrUser().getId(), getCurrUser().getName());

    }


    public Boolean syncShopData(BaseMallIDRequest request){
        //查询商场商户数据
        var shopRequest = new GetShopInfoRequest();
        shopRequest.MallID = request.getMallID();
        shopRequest.ShelfOff = 2;
        var shopRes = mallClient.GetShopList(shopRequest);

        if (shopRes.getCode() == 1 && shopRes.getData() != null) {

            var shopIDs = shopRes.getData().stream().map(x -> x.ShopID).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(shopIDs)){
                //校验 是否有已入表
                Criteria shopCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ShopID").in(shopIDs);
                var dbShopList = shopInfoRepository.query(shopCriteria);

                List<ShopInfoModel> shopList = new ArrayList<>();
                if(!CollectionUtils.isEmpty(dbShopList)){
                    var dbShopIDs = dbShopList.stream().map(s -> s.getShopID()).collect(Collectors.toList());
                    shopList = shopRes.getData().stream()
                            .filter(element -> !dbShopIDs.contains(element.ShopID))
                            .collect(Collectors.toList());
                }else{
                    shopList = shopRes.getData();
                }
                if(!CollectionUtils.isEmpty(shopList)){
                    var newShopList = shopList.stream().map(item ->{
                        HLShopInfo shopInfo = HLShopInfo.CreateEntity(HLShopInfo.class);
                        shopInfo.setId(0);
                        shopInfo.setMallid(item.MallID);
                        var itemNo = autoIncrementedStringRepository.getNextCode("HL"+request.getMallID(), request.getMallID(), HLShopInfo.class.getName(),
                                "ShopInfoNo", "00000");
                        shopInfo.setShopInfoNo(itemNo);
                        shopInfo.setShopID(item.ShopID);
                        shopInfo.setShopName(item.ShopName);
                        shopInfo.setShopPinYin(item.PinYin);
                        //首字母
                        if (StringUtils.isNotEmpty(item.PinYin)) {
                            char initial = Character.toUpperCase(item.PinYin.charAt(0));
                            shopInfo.setInitial(String.valueOf(initial));
                        }else {
                            shopInfo.setInitial("");
                        }
                        shopInfo.setShopCode(item.ShopCode);
                        shopInfo.setBlockID(item.BlockID);
                        shopInfo.setBlockName(item.BlockName);
                        shopInfo.setFloorID(item.FloorID);
                        shopInfo.setFloorName(item.FloorName);
                        shopInfo.setDoorNo(item.DoorNo);
                        if(item.ShelfOff != null && item.ShelfOff){
                            shopInfo.setHiddenStatus(1);
                        }
                        if(!CollectionUtils.isEmpty(item.ShopFloorList)){
                            ShopInfoModel.ShopFloor shopFloorModel = item.ShopFloorList.stream().filter(x -> x.DelLoc != true).findFirst().orElse(null);//过滤 DelLoc true
                            if(shopFloorModel != null){
                                shopInfo.setFloorID(shopFloorModel.FloorID);
                                shopInfo.setFloorName(shopFloorModel.FloorName);
                                shopInfo.setDoorNo(shopFloorModel.DoorNo);
                            }
                        }
                        shopInfo.setBusinessHours(item.BusinessHours);
                        if(!CollectionUtils.isEmpty(item.TelphoneList)){
                            List<String> tels = item.TelphoneList.stream().map(x -> x.Phone).collect(Collectors.toList());
                            shopInfo.setTelPhoneList(tels);
                        }
                        if(StringUtils.isNotEmpty(item.Photo)){
                            List<String> photos = new ArrayList<>(){{
                                add(item.Photo);
                            }};
                            shopInfo.setBannerList(photos);
                        }
                        shopInfo.setCommercialTypeID(item.CommercialTypeID);
                        shopInfo.setCommercialTypeName(item.CommercialTypeName);
                        shopInfo.setSubCommercialTypeID(item.SubCommercialTypeID);
                        shopInfo.setSubCommercialTypeName(item.SubCommercialTypeName);
                        shopInfo.setLogo(item.Logo);
                        shopInfo.setDesc(item.Desc);
                        shopInfo.setSyncStatus(1);
                        shopInfo.setCrmSyncStatus(1);//默认 crm 成功 原：0
                        shopInfo.setStatus(1);//默认 成功1； 原：0 //((item.Status == null || item.Status != 1 )? 2 : 1);
                        defaualVal(shopInfo);
                        return shopInfo;
                    }).collect(Collectors.toList());

                    shopInfoRepository.insertAll(newShopList);
                }

            }
        }
        return true;
    }



    public Boolean updateShopData(BaseMallIDRequest request){
        //查询商场商户数据
        var shopRequest = new GetShopInfoRequest();
        shopRequest.MallID = request.getMallID();
        shopRequest.ShelfOff = 2;
        var shopRes = mallClient.GetShopList(shopRequest);
        if (shopRes.getCode() == 1 && shopRes.getData() != null) {

            var shopIDs = shopRes.getData().stream().map(x -> x.ShopID).collect(Collectors.toList());
            if(!CollectionUtils.isEmpty(shopIDs)){
                //校验 是否有已入表
                Criteria shopCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("ShopID").in(shopIDs);
                var dbShopList = shopInfoRepository.query(shopCriteria);

                List<ShopInfoModel> shopList = new ArrayList<>();
                if(!CollectionUtils.isEmpty(dbShopList)){
                    var dbShopIDs = dbShopList.stream().map(s -> s.getShopID()).collect(Collectors.toList());
                    shopList = shopRes.getData().stream()
                            .filter(element -> !dbShopIDs.contains(element.ShopID))
                            .collect(Collectors.toList());
                }else{
                    shopList = shopRes.getData();
                }
                if(!CollectionUtils.isEmpty(shopList)){
                    var newShopList = shopList.stream().map(item ->{
                        HLShopInfo shopInfo = HLShopInfo.CreateEntity(HLShopInfo.class);
                        shopInfo.setId(0);
                        shopInfo.setMallid(item.MallID);
                        var itemNo = autoIncrementedStringRepository.getNextCode("HL"+request.getMallID(), request.getMallID(), HLShopInfo.class.getName(),
                                "ShopInfoNo", "00000");
                        shopInfo.setShopInfoNo(itemNo);
                        shopInfo.setShopID(item.ShopID);
                        shopInfo.setShopName(item.ShopName);
                        shopInfo.setShopPinYin(item.PinYin);
                        //首字母
                        if (StringUtils.isNotEmpty(item.PinYin)) {
                            char initial = Character.toUpperCase(item.PinYin.charAt(0));
                            shopInfo.setInitial(String.valueOf(initial));
                        }else {
                            shopInfo.setInitial("");
                        }
                        shopInfo.setShopCode(item.ShopCode);
                        shopInfo.setBlockID(item.BlockID);
                        shopInfo.setBlockName(item.BlockName);
                        shopInfo.setFloorID(item.FloorID);
                        shopInfo.setFloorName(item.FloorName);
                        shopInfo.setDoorNo(item.DoorNo);
                        if(item.ShelfOff != null && item.ShelfOff){
                            shopInfo.setHiddenStatus(1);
                        }
                        if(!CollectionUtils.isEmpty(item.ShopFloorList)){
                            ShopInfoModel.ShopFloor shopFloorModel = item.ShopFloorList.stream().filter(x -> x.DelLoc != true).findFirst().orElse(null);//过滤 DelLoc true
                            if(shopFloorModel != null){
                                shopInfo.setFloorID(shopFloorModel.FloorID);
                                shopInfo.setFloorName(shopFloorModel.FloorName);
                                shopInfo.setDoorNo(shopFloorModel.DoorNo);
                            }
                        }
                        shopInfo.setBusinessHours(item.BusinessHours);
                        if(!CollectionUtils.isEmpty(item.TelphoneList)){
                            List<String> tels = item.TelphoneList.stream().map(x -> x.Phone).collect(Collectors.toList());
                            shopInfo.setTelPhoneList(tels);
                        }
                        if(StringUtils.isNotEmpty(item.Photo)){
                            List<String> photos = new ArrayList<>(){{
                                add(item.Photo);
                            }};
                            shopInfo.setBannerList(photos);
                        }
                        shopInfo.setCommercialTypeID(item.CommercialTypeID);
                        shopInfo.setCommercialTypeName(item.CommercialTypeName);
                        shopInfo.setSubCommercialTypeID(item.SubCommercialTypeID);
                        shopInfo.setSubCommercialTypeName(item.SubCommercialTypeName);
                        shopInfo.setLogo(item.Logo);
                        shopInfo.setDesc(item.Desc);
                        shopInfo.setSyncStatus(1);
                        shopInfo.setCrmSyncStatus(1);//默认 crm 成功 原：0
                        shopInfo.setStatus(1);//默认 成功1； 原：0 //((item.Status == null || item.Status != 1 )? 2 : 1);
                        defaualVal(shopInfo);
                        return shopInfo;
                    }).collect(Collectors.toList());

                    shopInfoRepository.insertAll(newShopList);
                }
                if(!CollectionUtils.isEmpty(dbShopList)){
                    //异步同步CRM
                    asyncService.asyncDo(() -> {

                        for (HLShopInfo syncShop : dbShopList) {

                            //临时添加 更新数据库中 门牌号
                            var mpShopInfo = shopRes.getData().stream()
                                    .filter(x -> x.ShopID == syncShop.getShopID().longValue())
                                    .findFirst()
                                    .orElse(null);
                            if(mpShopInfo != null){
                                var mpShopDoorNo = mpShopInfo.DoorNo != null ? mpShopInfo.DoorNo : "";
                                if(!CollectionUtils.isEmpty(mpShopInfo.ShopFloorList)){
                                    ShopInfoModel.ShopFloor shopFloorModel = mpShopInfo.ShopFloorList.stream().filter(x -> x.DelLoc != true).findFirst().orElse(null);
                                    if(shopFloorModel != null){
                                        mpShopDoorNo = shopFloorModel.DoorNo;
                                    }
                                }
                                var mpShopPinYin = StringUtils.isNotEmpty(mpShopInfo.PinYin) ? mpShopInfo.PinYin : "";
                                var mpShopDesc =  StringUtils.isNotEmpty(mpShopInfo.Desc) ? mpShopInfo.Desc : "";

                                List<String> mpShopPhoneList = new ArrayList<>();
                                if(!CollectionUtils.isEmpty(mpShopInfo.TelphoneList)){
                                    mpShopPhoneList = mpShopInfo.TelphoneList.stream().map(x -> x.Phone).collect(Collectors.toList());
                                }

                                List<String> photoList = new ArrayList<>();
                                if(StringUtils.isNotEmpty(mpShopInfo.Photo)){
                                    photoList.add(mpShopInfo.Photo);
                                }
                                if(StringUtils.isNotEmpty(mpShopDoorNo) || StringUtils.isNotEmpty(mpShopPinYin) || StringUtils.isNotEmpty(mpShopDesc)
                                        || !CollectionUtils.isEmpty(mpShopPhoneList) || !CollectionUtils.isEmpty(photoList)){
                                    shopInfoRepository.updateShopInfoDoorNo(syncShop.getMallid(), syncShop.getId(), mpShopDoorNo, mpShopPinYin, mpShopDesc, mpShopPhoneList, photoList);
                                }
                                //新增，同步商户默认同步成功
                                shopInfoRepository.updateCRMShopInfo(syncShop.getMallid(), syncShop.getId(), 1, 1);

                            }

                            //商户编号不能为空
//                            if(StringUtils.isNotEmpty(syncShop.getShopCode())){
//                                CreateTenantDTO createRequest = ModelConverterUtil.toVo(syncShop, CreateTenantDTO.class);
//                                createRequest.setAccountNumber(syncShop.getShopCode());
//                                createRequest.setMallcooCode(String.valueOf(syncShop.getShopID()));
//                                createRequest.setTenantName(syncShop.getShopName());
//                                createRequest.setTenantNameP(mpShopPinYin);//(syncShop.getShopPinYin());
//                                createRequest.setStatusCode((syncShop.getStatus() != null && syncShop.getStatus() == 2) ? 2 : 1);//
//                                createRequest.setFloor(syncShop.getFloorName());
//                                createRequest.setHouseNumber(mpShopDoorNo);//(syncShop.getDoorNo());
//                                if(!CollectionUtils.isEmpty(syncShop.getTelPhoneList())){
//                                    createRequest.setAddressPhone(syncShop.getTelPhoneList().get(0));
//                                }
//                                createRequest.setCustomerType(100000001);
//
//                                // 3rd CRM 更新商户
//                                var updateTenant = thirdApi.AnyMallCard(new AnyRequest("CreateTenant", new ArrayList<>() {
//                                    {
//                                        add(JsonUtil.obj2String(createRequest));
//                                    }
//                                }, request.getMallID()));
//
//                                if (updateTenant.getCode() == 1) {
//                                    //更新成功
//                                    shopInfoRepository.updateCRMShopInfo(request.getMallID(), syncShop.getId(), 1, createRequest.getStatusCode());
//                                }else{
//                                    //默认 CRM 更新失败
//                                    shopInfoRepository.updateCRMShopInfo(request.getMallID(), syncShop.getId(), 2, null);
//                                }
//                            }
                        }

                    });

                }
            }
        }
        return true;
    }

    public Boolean updateShopDataInitial(BaseMallIDRequest request){
        //查询商场新后台商户数据
        Criteria shopCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var dbShopList = shopInfoRepository.query(shopCriteria);

        if(!CollectionUtils.isEmpty(dbShopList)){
            //异步同步CRM
            asyncService.asyncDo(() -> {

                for (HLShopInfo syncShop : dbShopList) {
                    if(StringUtils.isNotEmpty(syncShop.getShopPinYin())){
                        shopInfoRepository.updateShopInfoDoorNo(syncShop.getMallid(), syncShop.getId(), null, syncShop.getShopPinYin(), null, null, null);
                    }
                }

            });

        }

        return true;
    }


    public Boolean updateStandardShopData(BaseMallIDRequest request){
        //查询 新后台 商场商户数据
        Criteria whereCriteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        List<HLShopInfo> shopInfoListRes = shopInfoRepository.query(whereCriteria);

        //异步同步
        asyncService.asyncDo(() -> {
            if(!CollectionUtils.isEmpty(shopInfoListRes)){
                for (var shopInfo : shopInfoListRes) {

                    var addShopRequest = new AddShopRequest();
                    addShopRequest.setMallId(request.getMallID());
                    addShopRequest.setName(shopInfo.getShopName());
                    addShopRequest.setShopCode(shopInfo.getShopCode());
                    addShopRequest.setPinYin(shopInfo.getShopPinYin());
                    addShopRequest.setCommercialTypeId(shopInfo.getCommercialTypeID());
                    addShopRequest.setCommercialTypeID(shopInfo.getCommercialTypeID());
                    addShopRequest.setCommercialTypeName(shopInfo.getCommercialTypeName());
                    addShopRequest.setSubCommercialTypeId(shopInfo.getSubCommercialTypeID());
                    addShopRequest.setSubCommercialTypeID(shopInfo.getSubCommercialTypeID());
                    addShopRequest.setSubCommercialTypeName(shopInfo.getSubCommercialTypeName());
                    addShopRequest.setDesc(shopInfo.getDesc());
                    addShopRequest.setLogo(shopInfo.getLogo());
                    if(!CollectionUtils.isEmpty(shopInfo.getBannerList())){
                        //同步 更新 头图
                        addShopRequest.setPhoto(shopInfo.getBannerList().stream().findFirst().orElse(null));
                    }
                    addShopRequest.setBusinessHours(shopInfo.getBusinessHours());
                    addShopRequest.setStatus((shopInfo.getStatus() != null && shopInfo.getStatus() == 2) ? 0 : 1);
                    addShopRequest.setUpdatorId(getCurrUser().getId());
                    addShopRequest.setUpdator(getCurrUser().getName());

                    List<AddShopRequest.ShopFloor> shopFloorList = new ArrayList<>();
                    if(shopInfo.getFloorID() != null && StringUtils.isNotEmpty(shopInfo.getFloorName())){
                        AddShopRequest.ShopFloor shopFloor = new AddShopRequest.ShopFloor();
                        shopFloor.setFloorId(shopInfo.getFloorID());
                        shopFloor.setFlorName(shopInfo.getFloorName());
                        shopFloor.setFloorName(shopInfo.getFloorName());
                        shopFloor.setDoorNo(shopInfo.getDoorNo());
                        shopFloorList.add(shopFloor);
                        addShopRequest.setShopFloorList(shopFloorList);
                    }

                    List<AddShopRequest.TelPhone> telPhoneList = new ArrayList<>();
                    if(!CollectionUtils.isEmpty(shopInfo.getTelPhoneList())){
                        for (String tel : shopInfo.getTelPhoneList()) {
                            AddShopRequest.TelPhone telPhone = new AddShopRequest.TelPhone();
                            telPhone.setPhone(tel);
                            telPhoneList.add(telPhone);
                        }
                        addShopRequest.setTelphoneList(telPhoneList);
                        addShopRequest.setTelPhoneList(telPhoneList);
                    }

                    //无ShopID，mall2 创建商户
                    if(shopInfo.getShopID() != null && shopInfo.getShopID() > 0){
                        var updateShopRequest = ModelConverterUtil.toVo(addShopRequest, UpdateShopRequest.class);
                        updateShopRequest.setShopId(shopInfo.getShopID());
                        var updateResult = mall2Client.UpdateShopInfo(updateShopRequest);
                    }
                }
            }
        });


        return true;
    }

    //endregion ShangHu

    //region 奖赏

    /**
     * 查询商场奖赏分类
     * @param request
     * @return
     */
    public List<GetRewardDetailTypeRes.RewardDetailType> getRewardDetailType(BaseMallIDRequest request){
        // 3rd CRM 查询奖赏分类
        Map<String, Object> typeRequest = new HashMap<>();
        typeRequest.put("PhoneCountryCode", "86");
        typeRequest.put("MobileNumber", "");
        typeRequest.put("PageIndex", 1);
        typeRequest.put("PageSize", 100);
        var rewardDetailType = thirdApi.AnyMallCard(new AnyRequest("GetRewardDetailType", new ArrayList<>() {
            {
                add(JsonUtil.obj2String(typeRequest));
            }
        }, request.getMallID()));

        if(rewardDetailType.getCode() == 1 && rewardDetailType.getData() != null){
            var typeRes = rewardDetailType.getFormatData(GetRewardDetailTypeRes.class);
            if(typeRes != null && !CollectionUtils.isEmpty(typeRes.getRewardDetailTypeList())){
               return typeRes.getRewardDetailTypeList();
            }
        }
        throw new BizException(0, "未查询到奖赏分类！");
    }

    public GetHLHomeMallRes getHomeMallTiers(BaseMallIDRequest request){

        var homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", request.getMallID()));
        if (homeMallConfig.getCode() != 1 || homeMallConfig.getData() == null) {

            homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                    new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", 10000L));
        }
        if (homeMallConfig.getCode() == 1 && homeMallConfig.getData() != null && StringUtils.isNotEmpty(homeMallConfig.getData().getConfigValue())) {
            var result = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(homeMallConfig.getData().getConfigValue(), GetHLHomeMallRes.class);
            result.setTicketPictureCert("");
            return result;
        }

        throw new BizException(0, "未查询到商场及卡级配置！");
    }

    public List<GetHomeMallTiersRes> getHomeMallTierList(BaseMallIDRequest request){

        //region 加缓存
        var redisKey = String.format("Custom_HL_CommonConfig_%d", 10000);
        if(redisTemplate.exists(redisKey)){
            return com.jd.mallcoo.framework.utils.JsonUtil.json2List((String) redisTemplate.get(redisKey), GetHomeMallTiersRes.class);
        }
        //endregion

        List<GetHomeMallTiersRes> resList = new ArrayList<>();
        var homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", request.getMallID()));
        if(homeMallConfig.getCode() != 1 || homeMallConfig.getData() == null){
            homeMallConfig = customExtConfigClient.GetMallExtentionConfig(
                    new GetMallExtentionConfigRequest("Custom_HL_CommonConfig", 10000L));
        }

        if (homeMallConfig.getCode() == 1 && homeMallConfig.getData() != null && StringUtils.isNotEmpty(homeMallConfig.getData().getConfigValue())) {
            var result = com.jd.mallcoo.framework.utils.JsonUtil.parseObject(homeMallConfig.getData().getConfigValue(), GetHLHomeMallRes.class);
            result.getHengLongGroup();
            for (var hlGroup : result.getHengLongGroup()) {
                if(hlGroup.getMallID() > 0){
                    Map<String, Object> typeRequest = new HashMap<>();
                    typeRequest.put("OrderField", "TierCode");
                    typeRequest.put("OrderType", "ASC");
                    var tierRes = thirdApi.AnyMallCard(new AnyRequest("GetTiers", new ArrayList<>() {
                        {
                            add(JsonUtil.obj2String(typeRequest));
                        }
                    }, hlGroup.getMallID()));
                    GetHomeMallTiersRes homeMallTiersRes = new GetHomeMallTiersRes();
                    homeMallTiersRes.setChildrenList(new ArrayList<>());
                    homeMallTiersRes.setLabel(hlGroup.getMallName());
                    homeMallTiersRes.setValue(String.valueOf(hlGroup.getMallCode()));

                    if(tierRes.getCode() == 1 && tierRes.getData() != null){
                        var tiers = tierRes.getFormatData(GetTiersRes.class);
                        //给订单卡信息，补充 储值卡卡号
                        if(tiers != null && !tiers.TierList.isEmpty()){
                            tiers.TierList.forEach(tier ->{
                                GetHomeMallTiersRes.Children childrenEntity = new GetHomeMallTiersRes.Children();
                                childrenEntity.setValue(tier.TierCode);
                                childrenEntity.setLabel(tier.TierName);
                                homeMallTiersRes.getChildrenList().add(childrenEntity);
                            });
                        }
                    }
                    resList.add(homeMallTiersRes);

                }
            }
            String resStr = com.jd.mallcoo.framework.utils.JsonUtil.serialize(resList);
            redisTemplate.set(redisKey, resStr ,60 * 60L);//12分
            return resList;
        }
        throw new BizException(0, "未查询到商场及卡级配置！");
    }


    public String getAppIDConfig(BaseMallIDRequest request){

        var appIDConfig = customExtConfigClient.GetMallExtentionConfig(
                new GetMallExtentionConfigRequest("HL_APPID_Config", request.getMallID()));
        if (appIDConfig.getCode() == 1 && appIDConfig.getData() != null && StringUtils.isNotEmpty(appIDConfig.getData().getConfigValue())) {
            return appIDConfig.getData().getConfigValue();
        }
        return null;
    }

    public Boolean updateAppIDConfig(UpdateAppIDRequest request){
        var curruser = getCurrUser();
        var changeConfigRes = customExtConfigClient.AddMallExtentionConfig(new AddMallExtentionConfigRequest() {{
            setMallID(request.getMallID());
            setConfigKey("HL_APPID_Config");
            setConfigValue(request.getAppID());
            setOpetorID(curruser.getId());
            setOpertor(curruser.getName());
            setDescription("恒隆开发中APPID");
        }});
        if (changeConfigRes.getCode() == 1) {
            return true;
        } else {
            throw new BizException(changeConfigRes.getCode(), changeConfigRes.getMessage());
        }
    }

    /**
     * 查询商场奖赏列表
     * @param request
     * @return
     */
    public Pager<GetRewardListRes> getRewardList(GetRewardListRequest request){

        Pager<GetRewardListRes> pageInfo = rewardInfoRepository.qryRewardPage(request);
        return pageInfo;

    }

    /**
     * 查询奖赏详情
     * @param request
     * @return
     */
    public GetRewardDetailRes getRewardDetail(BaseIdRequest request){

        Criteria criteria = Criteria.where(DBConsts.ID).is(request.getId()).and("MallID")
                .is(request.getMallID());
        HLRewardInfo rewardInfo = rewardInfoRepository.queryOne(criteria);

        //region 查询券中心剩余库存
        if(rewardInfo.getCouponInfo() != null) {
            List<CouponInfoModel> couponInfoList = new ArrayList<>(){{
                add(rewardInfo.getCouponInfo());
            }};
            var couponList = RefreshCouponInfo(couponInfoList);
            var couponInfo = couponList.stream().findFirst().orElse(null);
            if(couponInfo != null){
                var rewardCoupon = rewardInfo.getCouponInfo();
                rewardCoupon.setStoreOverCount(couponInfo.getStoreOverCount());
                rewardCoupon.setStoreCount(couponInfo.getStoreCount());
                rewardInfo.setCouponInfo(rewardCoupon);
            }
        }
        //endregion

        return ModelConverterUtil.toVo(rewardInfo, GetRewardDetailRes.class);
    }

    /**
     * 变更奖赏状态
     * @param request
     * @return
     */
    public Boolean changeRewardStatus(UpdateRewardStatusRequest request){

        HLRewardInfo entity = HLRewardInfo.CreateEntity(HLRewardInfo.class);

        if (request.getStatus() != null) {
            if (request.getStatus() == 1) {
                //上架/启用
                entity.setStatusCode(100000001);

            } else if (request.getStatus() == 2) {
                //下架
                entity.setStatusCode(100000002);//停用

            } else if (request.getStatus() == -1) {
                //删除
                entity.setIsDel(true);
                entity.setStatusCode(100000002);
            }
            entity.setId(request.getId());
            HLRewardInfo queryRewardInfo = rewardInfoRepository.queryById(entity);
            if (queryRewardInfo == null) {
                throw new BizException(0, "此信息不存在！");
            }
            //先 更新 CRM 状态
            //同步失败，且状态值，草稿状态，
            if(queryRewardInfo.getCrmSyncStatus() == 2 && queryRewardInfo.getStatusCode() == 100000000 && request.getStatus() == -1){
                //创建crm奖赏异常，删除不进行 后续CRM操作
                defaualVal(entity);
                if (rewardInfoRepository.updateById(entity)){
                    return true;
                }
                throw new BizException(0, "修改状态，操作失败！");
            }

            CreateRewardDTO updateRequest = updateRewardInfoDTO(queryRewardInfo, null);
            updateRequest.setStatusCode(entity.getStatusCode());
            updateRequest.setRestReward(0);
            if(queryRewardInfo.getDiscountAvailableStore() == 100000000){
                updateRequest.setDesignatedMallList(null);
            }else {
                if(queryRewardInfo.getDiscountAvailableStore() != 100000003){
                    updateRequest.setDesignatedMallList(null);
                }
                updateRequest.setHomeMallQualifiedGradeList(null);
                updateRequest.setSpanMallQualifiedGradeList(entity.getHomeMallQualifiedGradeList());
            }

            var updateRes = thirdApi.AnyMallCard(new AnyRequest("CreateReward", new ArrayList<>() {
                {
                    add(JsonUtil.obj2String(updateRequest));
                }
            }, request.getMallID()));
            if (updateRes.getCode() == 1) {
                //更新CRM成功
                rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), queryRewardInfo.getId(), 1, entity.getStatusCode());

                defaualVal(entity);
                if (rewardInfoRepository.updateById(entity)){
                    return true;
                }

                throw new BizException(0, "修改状态，操作失败！");
            }

            throw new BizException(0, "更新状态，操作失败！");
        }
        throw new BizException(0, "此操作不存在！");

    }


    /**
     * 变更 奖赏数量
     * @param request
     * @return
     */
    public Boolean updateRewardInventory(UpdateRewardStatusRequest request) {

        HLRewardInfo entity = HLRewardInfo.CreateEntity(HLRewardInfo.class);
        entity.setMallid(request.getMallID());
        entity.setId(request.getId());

        HLRewardInfo dbEntity = rewardInfoRepository.queryById(entity);
        if(dbEntity == null){
            throw new BizException(0, "此信息不存在！");
        }
        if(dbEntity.getRewardType() == 100000010){
            if(dbEntity.getCouponInfo() != null && dbEntity.getCouponInfo().getPutID() > 0){
                if(request.getNumberChange() != null && request.getNumberChange() != 0){
                    //投放数量 有变更
                    var appIDConfig = customExtConfigClient.GetMallExtentionConfig(
                            new GetMallExtentionConfigRequest("HL_APPID_Config", request.getMallID()));
                    if (appIDConfig.getCode() != 1 || appIDConfig.getData() == null || StringUtils.isEmpty(appIDConfig.getData().getConfigValue())) {
                        throw new BizException(0, "操作失败，请先配置开发者APPID稍后重试！");
                    }
                    CouponPutInParam putInParam = new CouponPutInParam();
                    putInParam.APPID = appIDConfig.getData().getConfigValue();
                    putInParam.MallID = request.getMallID();
                    putInParam.OperatingID = getCurrUser().getId();
                    putInParam.OperatingName = getCurrUser().getName();
                    putInParam.PutInfoList = new ArrayList<>();
                    var couponInfo = dbEntity.getCouponInfo();
                    PutInInfo putInEntity = new PutInInfo();
                    putInEntity.PICMID = couponInfo.getPutID();
                    putInEntity.CVRID = couponInfo.getRuleID();
                    putInEntity.CouponType = couponInfo.getType();
                    putInEntity.CouponName = couponInfo.getCouponName();
                    putInEntity.CouponRuleNo = couponInfo.getRuleNo();
                    putInEntity.PutInStoreCount = 0;//couponInfo.getPutInCount();
                    putInEntity.EPMaxGet = 0;
                    putInEntity.IsEPMaxGetInfinite = true;
                    putInEntity.EDMaxGet = 0;
                    putInEntity.IsEDMaxGetInfinite = true;
                    putInEntity.OperationCount = request.getNumberChange();
                    putInParam.PutInfoList.add(putInEntity);
                    var putInResult = openServiceClient.customCouponPutIn(putInParam);
                    if(putInResult.getCode() != 1){
                        //投放失败
                        throw new BizException(0, "券数量，投放失败！");
                    }
                }
            }
        }
        if(rewardInfoRepository.updateRewardInfo(dbEntity.getMallid(), dbEntity.getId(), request.getNumberChange())){
            //更新成功 -> 更新CRM
            CreateRewardDTO updateRequest = updateRewardInfoDTO(dbEntity, null);
            updateRequest.setNumberChange(request.getNumberChange());
            updateRequest.setRestReward(0);
            // 3rd CRM 更新商户
            var updateTenant = thirdApi.AnyMallCard(new AnyRequest("CreateReward", new ArrayList<>() {
                {
                    add(JsonUtil.obj2String(updateRequest));
                }
            }, request.getMallID()));

            if (updateTenant.getCode() == 1) {
                //更新成功
                rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), dbEntity.getId(), 1, null);
                return true;
            }

            //CRM 创建更新 失败
            rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), dbEntity.getId(), 2, null);
            throw new BizException(0, updateTenant.getMessage());
        }

        throw new BizException(0, "调整奖赏数量异常");
    }


    /**
     * 创建/更新 奖赏
     * @param request
     * @return
     */
    public BizResult<Boolean> updateRewardInfo(UpdateRewardInfoRequest request) {
        //未入表，进表 //实体构建
        HLRewardInfo entity = ModelConverterUtil.toVo(request, HLRewardInfo.class);
        entity = entity.CreateEntity(true);
        entity.setId(request.getId());
        entity.setMallid(request.getMallID());
        defaualVal(entity);

        //已入表，有ID，MallcooRewardCode, 走更新
        if (request.getId() <= 0) {
            var itemCode = autoIncrementedStringRepository.getNextCode("HLR"+request.getMallID(), request.getMallID(), HLRewardInfo.class.getName(),
                    "MallcooRewardCode", "00000");
            entity.setMallcooRewardCode(itemCode);
            entity.setStatusCode(100000001);//默认创建 即 启用
            if(entity.getInventoryQuantity() == null){
                entity.setInventoryQuantity(0);
            }
        }else{
            if(request.getStatusCode() == 100000000){
                entity.setStatusCode(100000001);//异常状态，编辑保存，默认启用；
            }
            entity.delChange("InventoryQuantity");
            //查询奖赏，获取历史奖赏数量
//            HLRewardInfo dbInfo = rewardInfoRepository.queryById(entity.getId());
//            if(dbInfo == null){
//                throw new BizException(0, "操作失败，请稍后重试！");
//            }
//            if(request.getInventoryQuantity() != null && request.getInventoryQuantity() != dbInfo.getInventoryQuantity()){
//                //更新奖赏数量
//                request.setNumberChange(request.getInventoryQuantity() - dbInfo.getInventoryQuantity());
//                var updateNumbe = rewardInfoRepository.updateRewardInfo(request.getMallID(), dbInfo.getId(), request.getNumberChange());
//                if(!updateNumbe){
//                   throw new BizException(0, "库存更新失败，请稍后重试！");
//                }
//            }
        }

        //region 处理，奖赏类型，不同，字段赋空；
        if(request.getRewardType() != 100000001 && request.getRewardType() != 100000002){
            //现金券 或 服务
            entity.setUseStartTime(null);
            entity.setUseEndTime(null);
            if(request.getRewardType() != 100000001){
                entity.setValue(null);
            }
        }
        if(request.getRewardType() != 100000009){
            entity.setParkingFeeType(null);
            entity.setParkingHours(null);
            entity.setParkingAmount(null);
        }
        if(request.getRewardSource() == 100000002){
            entity.setSourceTenant(String.valueOf(request.getShopInfo().getId()));
            entity.setPartnerName(null);
        }else if(request.getRewardSource() == 100000000){
            entity.setSourceTenant(null);
            entity.setShopInfo(null);
        }else{
            entity.setPartnerName(null);
            entity.setSourceTenant(null);
            entity.setShopInfo(null);
        }
        if(request.getRewardType() != 100000010){
            //mallcoo券
            entity.setCouponInfo(null);
        }else{
            if(entity.getCouponInfo() == null){
                throw new BizException(0, "操作失败，请添加券！");
            }
        }
        if( request.getRewardType() != 100000014){
            //mallcoo抽奖
            entity.setGameInfo(null);
        }else{
            if(entity.getGameInfo() == null){
                throw new BizException(0, "操作失败，请添加抽奖！");
            }
        }
        //endregion

        if(!CollectionUtils.isEmpty(entity.getRewardImages())){
            for (HLRewardInfo.RewardImage imgPath : entity.getRewardImages()) {
                if(StringUtils.isNotEmpty(imgPath.getImageUrl())){
                    String fileName = imgPath.getImageUrl().substring(imgPath.getImageUrl().lastIndexOf("/") + 1);
                    imgPath.setImageName(fileName);
                    imgPath.setImageUrl(formatImgUrl(imgPath.getImageUrl()));
                }
            }
        }

        //修改或新增
        HLRewardInfo globalConfigSaveOrUpdate = rewardInfoRepository.saveEntity(entity);
        if (globalConfigSaveOrUpdate == null) {
            throw new BizException(0, "操作失败，请稍后重试！");
        }
        HLRewardInfo finalEntity = entity;

        //表数据 已创建 或已更新；
        try {
//            Criteria dbWhere = Criteria.where(DBConsts.MAll_ID).is(globalConfigSaveOrUpdate.getMallid()).and(DBConsts.ID).is(globalConfigSaveOrUpdate.getId());
//            HLRewardInfo dbRewardInfo = rewardInfoRepository.queryOne(dbWhere, true);

            //当奖赏类型为“Mallcoo券"或”Mallcoo抽奖“时，需先进行开放平台的券投放库存增减成功后再调用CRM的更新接口执行更新
            if(finalEntity.getRewardType() == 100000010){
                if(request.getCouponInfo() != null){
                    //已选券
                    var appIDConfig = customExtConfigClient.GetMallExtentionConfig(
                            new GetMallExtentionConfigRequest("HL_APPID_Config", request.getMallID()));
                    if (appIDConfig.getCode() != 1 || appIDConfig.getData() == null || StringUtils.isEmpty(appIDConfig.getData().getConfigValue())) {
//                    throw new BizException(0, "操作失败，请先配置开发者APPID稍后重试！");
                        return new BizResult<>(1, "操作失败，请先配置开发者APPID稍后重试！", false);
                    }
                    CouponPutInParam putInParam = new CouponPutInParam();
                    putInParam.APPID = appIDConfig.getData().getConfigValue();
                    putInParam.MallID = request.getMallID();
                    putInParam.OperatingID = getCurrUser().getId();
                    putInParam.OperatingName = getCurrUser().getName();
                    putInParam.PutInfoList = new ArrayList<>();
                    var couponInfo = finalEntity.getCouponInfo();
                    PutInInfo putInEntity = new PutInInfo();
                    putInEntity.CVRID = couponInfo.getRuleID();
                    putInEntity.CouponType = couponInfo.getType();
                    putInEntity.CouponName = couponInfo.getCouponName();
                    putInEntity.CouponRuleNo = couponInfo.getRuleNo();
                    putInEntity.PutInStoreCount = finalEntity.getInventoryQuantity();//奖赏数量
                    putInEntity.EPMaxGet = 0;
                    putInEntity.IsEPMaxGetInfinite = true;
                    putInEntity.EDMaxGet = 0;
                    putInEntity.IsEDMaxGetInfinite = true;

                    if(request.getCouponInfo().getPutID() <= 0){
                        //查询表，确定当前券是否已投放 // 不能只查一条数据，有可能putid为空
                        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID()).and("CouponInfo.RuleID").is(request.getCouponInfo().getRuleID());
                        List<HLRewardInfo> rewardInfoList = rewardInfoRepository.query(criteria);
                        if(!CollectionUtils.isEmpty(rewardInfoList)){
                            HLRewardInfo rewardInfo = rewardInfoList.stream().filter(hlRewardInfo -> hlRewardInfo.getCouponInfo() != null && hlRewardInfo.getCouponInfo().getPutID() > 0).findFirst().orElse(null);
                            if(rewardInfo != null){
                                //已投放，则新增投放
                                putInEntity.PICMID = rewardInfo.getCouponInfo().getPutID();
                                putInEntity.OperationCount = finalEntity.getInventoryQuantity();
                            }
                        }
                        //未投放，则原逻辑；
                        putInParam.PutInfoList.add(putInEntity);
                        var putInResult = openServiceClient.customCouponPutIn(putInParam);
                        if(putInResult.getCode() == 1){
                            //投放成功 修改 券 投放ID
                            if (putInResult.getData().PutInEntites.size() > 0)
                            {
                                putInResult.getData().PutInEntites.forEach(item -> {
                                    if(item.CardVoucherRuleID == couponInfo.getRuleID()){
                                        rewardInfoRepository.updateRewardCoupon(request.getMallID(), globalConfigSaveOrUpdate.getId(), item.PutInID);
                                        couponInfo.setPutID(item.PutInID);
                                        finalEntity.setCouponInfo(couponInfo);
                                    }
                                });
                            }else{
                                if(putInEntity.PICMID > 0){
                                    rewardInfoRepository.updateRewardCoupon(request.getMallID(), globalConfigSaveOrUpdate.getId(), putInEntity.PICMID);
                                    couponInfo.setPutID(putInEntity.PICMID);
                                    finalEntity.setCouponInfo(couponInfo);
                                }
                            }
                        }else{
                            //投放失败
                            rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 2, null);
//                        throw new BizException(0, "操作异常，券投放失败！");
                            return new BizResult<>(1, "操作异常，券投放失败！", false);

                        }
                    }else{
                        if(request.getNumberChange() != null && request.getNumberChange() != 0){
                            //已有投放，投放数量 有变更
                            putInEntity.PICMID = couponInfo.getPutID();
                            putInEntity.OperationCount = request.getNumberChange();
                            putInParam.PutInfoList.add(putInEntity);
                            var putInResult = openServiceClient.customCouponPutIn(putInParam);
                            if(putInResult.getCode() != 1){
                                //增加投放失败，还原奖赏数量
                                rewardInfoRepository.updateRewardInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), -request.getNumberChange(), 2);
//                            throw new BizException(0, "操作异常，券投放失败！");
                                return new BizResult<>(1, "操作异常，券投放失败！", false);

                            }
                        }
                    }
                }
            }

            // 3rd CRM 更新奖赏
            CreateRewardDTO createRequest = updateRewardInfoDTO(finalEntity, request);
            var updateTenant = thirdApi.AnyMallCard(new AnyRequest("CreateReward", new ArrayList<>() {
                {
                    add(JsonUtil.obj2String(createRequest));
                }
            }, request.getMallID()));

            if (updateTenant.getCode() == 1) {
                //更新成功
                rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 1, finalEntity.getStatusCode());
//            return true;
                return new BizResult<>(true);

            }
            Integer sc = 100000000; //异常
            if(request.getStatusCode() != null){
                sc = request.getStatusCode();
            }

            //CRM 创建更新失败 //创建时，该条数据状态记录为“异常”
            rewardInfoRepository.updateCRMRewardInfo(request.getMallID(), globalConfigSaveOrUpdate.getId(), 2, sc);
//        throw new BizException(0, updateTenant.getMessage());
            return new BizResult<>(1, updateTenant.getMessage(), false);

        }catch (Exception ex){
            return new BizResult<>(1, ex.getMessage(), false);
        }
    }

    //endregion 奖赏

    //region 处理reward
    public CreateRewardDTO updateRewardInfoDTO(HLRewardInfo finalEntity, UpdateRewardInfoRequest request){
        if(finalEntity == null){
            return null;
        }
        CreateRewardDTO createRequest = ModelConverterUtil.toVo(finalEntity, CreateRewardDTO.class);
        if(finalEntity.getRewardType() == 100000010){
            if(finalEntity.getCouponInfo() != null && finalEntity.getCouponInfo().getPutID() > 0){
                createRequest.setMallCooCoupon(finalEntity.getCouponInfo().getRuleNo());
                createRequest.setPicmid(String.valueOf(finalEntity.getCouponInfo().getPutID()));
            }
        }
        if(finalEntity.getRewardType() == 100000014){
            if(finalEntity.getGameInfo() != null && finalEntity.getGameInfo().getGameId() > 0){
                createRequest.setMallCooCoupon(finalEntity.getGameInfo().getGameId().toString());
            }
        }

        if(request != null){
            if(request.getDiscountAvailableStore() == 100000000){
                createRequest.setDesignatedMallList(null);
                createRequest.setSpanMallQualifiedGradeList(null);
            }else {
                if(request.getDiscountAvailableStore() != 100000003){
                    createRequest.setDesignatedMallList(null);
                }
                if(request.getDiscountAvailableStore() == 100000001){
                    createRequest.setHomeMallQualifiedGradeList(null);
                }
            }
            if(request.getNumberChange() != null && request.getNumberChange() != 0){
                createRequest.setNumberChange(request.getNumberChange());
                createRequest.setRestReward(0);
            }else{
                //新增剩余库存字段
                createRequest.setRestReward(createRequest.getInventoryQuantity());
                if(request.getId() > 0){
                    //编辑奖赏，不传
                    createRequest.setRestReward(0);
                }
            }
        }
        if(finalEntity.getRedempBeginDate() != null){
            createRequest.setRedempBeginDate(DateTimeUtil.getLocalDateTimeToStr(finalEntity.getRedempBeginDate(),""));
        }
        if(finalEntity.getRedempEndDate() != null){
            createRequest.setRedempEndDate(DateTimeUtil.getLocalDateTimeToStr(finalEntity.getRedempEndDate(),""));
        }
        if(finalEntity.getUseStartTime() != null){
            createRequest.setUseStartTime(DateTimeUtil.getLocalDateTimeToStr(finalEntity.getUseStartTime(),""));
        }
        if(finalEntity.getUseEndTime() != null){
            createRequest.setUseEndTime(DateTimeUtil.getLocalDateTimeToStr(finalEntity.getUseEndTime(),""));
        }
        if(finalEntity.getRetentionDate() != null){
            createRequest.setRetentionDate(DateTimeUtil.getLocalDateToStr(finalEntity.getRetentionDate(),"yyyy-MM-dd"));
        }
        if(finalEntity.getRetentionPeriod() == null){
            createRequest.setRetentionPeriod(0);
        }

        return createRequest;

    }

    //endregion


}
