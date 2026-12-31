package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.alibaba.fastjson.JSON;
import com.jd.mallcoo.auto.repository.BaseRepository;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequest;
import com.jd.mallcoo.custom.contract.base.IdRequestExtendsRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.comm.Element;
import com.jd.mallcoo.custom.contract.dto.comm.ModuleRequest;
import com.jd.mallcoo.custom.contract.dto.hj.RefundforServiceRequest;
import com.jd.mallcoo.custom.contract.dto.jm.*;
import com.jd.mallcoo.custom.contract.request.jm.QueryDestroyUserInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.MallServiceApiV2;
import com.jd.mallcoo.custom.core.client.mall.dto.AddShopRequestV2Request;
import com.jd.mallcoo.custom.core.client.mall.dto.GetMallInfoRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.UpdateCategoryStatusRequest;
import com.jd.mallcoo.custom.core.client.mall.dto.UpdateShopInfoV2Request;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.jm.JMBonusConvertRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.jm.JMConvertDateConfigRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.core.service.comm.CustomPageService;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.HJServiceReceiveOrder;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.ReceiveOrderCouponInfoModel;
import com.jd.mallcoo.custom.pojo.mongo.custom.jm.JMBonusConvertRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.jm.JMCategoryMapping;
import com.jd.mallcoo.mallservice.contract.service.*;
import com.jd.mallcoo.mallservice.contract.service.dto.MallCategoryDTO;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopSimDTO;
import com.jd.mallcoo.mallservice.contract.service.pojo.ShopFloor;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.*;
import java.util.stream.Collectors;

@Service
public class JinMaoService extends ServiceBase {
    @Autowired
    private ThirdApi thirdApiClient;
    @Autowired
    private ClientUser clientuser;
    @Autowired
    private JMConvertDateConfigRepository jmConvertDateConfigRepository;
    @Autowired
    private JMBonusConvertRecordRepository jmBonusConvertRecordRepository;
    @Autowired
    private MallClient mallClient;
    @Resource
    private MallServiceApiV2 mallServiceApiV2;
    @Resource(name = "JMCategoryMappingRepository")
    private BaseRepository<JMCategoryMapping> jmCategoryMappingRepository;
    @Resource
    private AsyncService asyncService;
    @Resource
    private CustomPageService customPageService;
    @Autowired
    private RedisUtils redisUtils;

    /**
     * 查询会员是否需要进行积分清洗
     *
     * @param request
     * @return
     */
    public GetUserCanConvertResponse getUserCanConvert(BaseUserIdRequest request) {
        var config = jmConvertDateConfigRepository.queryOneByMallId(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到显示日期配置");
        }
        var currUser = getCurrUser(request);
        var carddata = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), currUser.getID(), null, null) {{
            setiSRealBonus(true);
        }});
        if (carddata.getCode() == 1) {
            var thirdResponse = thirdApiClient.AnyMallCard(new AnyRequest("assertIntegralTransform", new ArrayList<>() {{
                add(carddata.getData().getRefID());
                add(request.Header.Token);
//                add("863547760440448");
            }}, request.getMallID()));
            if (thirdResponse.getCode() == 1) {
                var resp = thirdResponse.getFormatData(AssertIntegralTransformResponse.class);
                return new GetUserCanConvertResponse() {{
                    setTransform(resp.getTransform());
                    setActivationTime(config.getActivationTime());
                    setIcon(config.getIcon());
                    setBackGroundImg(config.getBackGroundImg());
                    setBonus(resp.getHistoryCoin());
                }};
            } else {
                throw new BizException(0, thirdResponse.getMessage());
            }
        } else {
            throw new BizException(carddata.getCode(), carddata.getMessage());
        }

    }

    /**
     * 历史积分转换
     *
     * @param request
     * @return
     */
    public Boolean bonusConvert(BaseUserIdRequest request) {
        var config = jmConvertDateConfigRepository.queryOneByMallId(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到显示日期配置");
        }
        if (config.getCanShow()) {
            JMBonusConvertRecord entity = JMBonusConvertRecord.CreateEntity(JMBonusConvertRecord.class);
            var malldata = mallClient.GetMallInfo(new GetMallInfoRequest() {{
                setMallid(request.getMallID());
            }});
            if (malldata.getCode() == 1) {
                entity.setMallName(malldata.getData().MallName);
            }
            entity.setMallid(request.getMallID());
            try {
                var currUser = getCurrUser(request);
                entity.setUserId(currUser.getID());
                var carddata = clientuser.getMallCard(new GetMallCardRequest(request.getMallID(), currUser.getID(), null, null));
                if (carddata.getCode() == 1) {
                    entity.setMobile(carddata.getData().getMobile());
                    entity.setCardNo(carddata.getData().getCardNo());
                    var thirdResponse = thirdApiClient.AnyMallCard(new AnyRequest("integralTransform", new ArrayList<>() {{
                        add(carddata.getData().getRefID());
                        add(request.Header.Token);
//                        add("863547760440448");
                    }}, request.getMallID()));
                    entity.setRemark(thirdResponse.getData());
                    if (thirdResponse.getCode() == 1) {
                        var temp = thirdResponse.getFormatData(IntegralTransformResponse.class);
                        if (temp.getCode() == 200) {
                            entity.setOperateResult(1);
                        } else {
                            entity.setOperateResult(0);
                            throw new BizException(0, temp.getMsg());
                        }
                        return true;
                    } else {
                        entity.setOperateResult(0);
                        throw new BizException(0, thirdResponse.getMessage());
                    }
                } else {
                    throw new BizException(carddata.getCode(), carddata.getMessage());
                }
            } catch (BizException ex) {
                if (StrUtil.isEmpty(entity.getRemark())) {
                    entity.setRemark(ex.getMessage());
                }
                throw ex;
            } finally {
                jmBonusConvertRecordRepository.saveEntity(entity);
            }
        } else {
            throw new BizException(0, "不可转换");
        }
    }

    public Boolean CreateMemberNotify(MQOpenOrBindingMallCardModel request) {
        var resp = thirdApiClient.AnyMallCard(new AnyRequest() {{
            setMethod("boundMemberProject");
            setMallID(request.MallID);
            setArgs(new ArrayList<>() {{
                add(request.getRefID());
            }});
        }});
        return resp.getCode() == 1 && Objects.equals(resp.getData(), "1");
    }

    public Boolean SyncCategory(SyncCategoryRequest request) {
        var where = Criteria.where("CategoryId").is(request.getCategoryId());
        JMCategoryMapping mapping = jmCategoryMappingRepository.queryOne(where);
        if (mapping == null) {
            mapping = JMCategoryMapping.CreateEntity(JMCategoryMapping.class);
            mapping.setMallCooCategoryHashMap(new HashMap<>());
        } else {
            mapping = mapping.CreateEntity();
        }
        mapping.setCategoryId(request.getCategoryId());
        mapping.setCategoryParentId(request.getCategoryParentId());
        mapping.setCategoryName(request.getCategoryName());
        mapping.setApprovalStatus(request.getApprovalStatus());
        mapping.setBizStatus(request.getIsEnabledFlag());
        mapping.setUpdator(request.getUpdator());
//        mapping.setUpdatorId(request.getUpdatorId());
        jmCategoryMappingRepository.saveEntity(mapping);
        SyncCategoryMallcoo(request.getCategoryId(), request.getCategoryParentId(), null);
        return true;
    }

    public Boolean SyncCategoryMallcooV2(IdRequestExtendsRequest request) {
        List<Long> sourceMallid;
        if (request.getSource() != null) {
            sourceMallid = request.getSource().getElementList().stream().map(x -> Long.parseLong(x.getName())).collect(Collectors.toList());
        } else {
            sourceMallid = new ArrayList<>();
        }
        List<Long> newMallid = new ArrayList<>();
        if (request.getNewModule() != null) {
            newMallid = request.getNewModule().getElementList().stream().map(x -> Long.parseLong(x.getName())).collect(Collectors.toList());
        }
        return SyncCategoryMallcoo(null, null, newMallid.stream().filter(x -> !sourceMallid.contains(x)).collect(Collectors.toList()));
    }

    public Boolean SyncCategoryMallcoo(String CategoryId, String CategoryParentId, List<Long> mallId) {

        asyncService.asyncDo(() -> {
            try {
                Thread.sleep(1500L);
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }
            var customPage = customPageService.getModulsByName(new ModuleRequest() {{
                setMallID(10000);
                setConfigNo("JM_CategoryMallids");
            }});
            var list = jmCategoryMappingRepository.query(Criteria.where("ApprovalStatus").is(40));
            if (!StrUtil.isEmpty(CategoryId)) {
                list = list.stream().filter(x -> x.getCategoryId().equals(CategoryId) || x.getCategoryId().equals(CategoryParentId)).collect(Collectors.toList());
            }
            for (Element element : customPage.get(0).getElementList()) {
                var mallid = Long.parseLong(element.getName());
                if (mallId != null && !mallId.contains(mallid)) {
                    continue;
                }
                var pageIndex = 1;
                var pageSize = 1000;
                List<MallCategoryDTO> pageData = new ArrayList<>();
                var iswhere = true;
                do {
                    int finalPageIndex = pageIndex;
                    var categoryList = mallServiceApiV2.getCategoryList(new GetMallCategoryListRequest() {{
                        setMallId(mallid);
                        setPageIndex(finalPageIndex);
                        setPageSize(pageSize);
                    }});
                    if (categoryList.data.getData().getData().size() < pageSize) {
                        iswhere = false;
                    }
                    pageData.addAll(categoryList.data.getData().getData());
                    pageIndex += 1;
                } while (iswhere);
                for (JMCategoryMapping jmCategoryMapping : list) {
                    try {
                        if (jmCategoryMapping.getCategoryId().equals(CategoryParentId)) {
                            continue;
                        }
                        saveToMP(jmCategoryMapping, pageData, list, mallid);
                    } catch (Exception ex) {

                    }
                }
            }
        });
        return true;
    }

    private Boolean saveToMP(JMCategoryMapping mapping, List<MallCategoryDTO> pageData, List<JMCategoryMapping> list, Long mallid) {
        JMCategoryMapping dbMap = mapping.CreateEntity();
        dbMap.setMallCooCategoryHashMap(mapping.getMallCooCategoryHashMap());

        Optional<JMCategoryMapping> parent = Optional.empty();
        if (!StrUtil.isEmpty(mapping.getCategoryParentId())) {
            parent = list.stream().filter(x -> x.getCategoryId().equals(mapping.getCategoryParentId())).findFirst();
            if (parent.isEmpty()) {
                return false;
            }
//            parent.ifPresent(jmCategoryMapping -> saveToMP(jmCategoryMapping, pageData, list, mallid));
        }

        if (dbMap.getMallCooCategoryHashMap().containsKey(mallid) && dbMap.getMallCooCategoryHashMap().get(mallid).getId() > 0) {
            changeCategoryStatus(mapping, mallid, dbMap.getMallCooCategoryHashMap().get(mallid).getId().intValue(), 1);
            var updateCategoryResult = mallServiceApiV2.updateCategory(new UpdateMallCategoryRequest() {{
                setMallId(mallid);
                setId(dbMap.getMallCooCategoryHashMap().get(mallid).getId().intValue());
                setName(mapping.getCategoryName());
                setOrder(0);
                setUpdator(mapping.getUpdator());
                setUpdatorId(mapping.getUpdatorId());

            }});
            if (updateCategoryResult.code == 1 && updateCategoryResult.data.getBizCode() == 1) {
                dbMap.getMallCooCategoryHashMap().get(mallid).setParentId((long) updateCategoryResult.data.getData().getParentId());
                dbMap.getMallCooCategoryHashMap().get(mallid).setId((long) updateCategoryResult.data.getData().getCode());
            }
        } else {
            int parentId = 0;
            if (parent.isPresent()) {
                parentId = parent.get().getMallCooCategoryHashMap().get(mallid).getId().intValue();
            }
            int finalParentId = parentId;
            var id = 0L;
            var mallcooCategory = pageData.stream().filter(x -> x.getName().equals(mapping.getCategoryName()) && finalParentId == x.getParentId()).findFirst();
            if (mallcooCategory.isEmpty()) {

                var addCategoryResult = mallServiceApiV2.addCategory(new AddMallCategoryRequest() {{
                    setMallId(mallid);
                    setName(mapping.getCategoryName());
                    setOrder(0);
                    setParentId(finalParentId);
                    setCreator(mapping.getUpdator());
//                    setCreatorId(mapping.getUpdatorId());
                }});
                if (addCategoryResult.code == 1 && addCategoryResult.data.getBizCode() == 1) {
                    id = addCategoryResult.data.getData().getCode();
                }


            } else {
                changeCategoryStatus(mapping, mallid, mallcooCategory.get().getCode(), 1);
                var updateCategoryResult = mallServiceApiV2.updateCategory(new UpdateMallCategoryRequest() {{
                    setMallId(mallid);
                    setId(mallcooCategory.get().getCode());
                    setName(mapping.getCategoryName());
                    setOrder(0);
                    setUpdator(mapping.getUpdator());
//                    setUpdatorId(mapping.getUpdatorId());

                }});
                if (updateCategoryResult.code == 1 && updateCategoryResult.data.getBizCode() == 1) {
                    id = updateCategoryResult.data.getData().getCode();
                }
            }
            long finalId = id;
            dbMap.getMallCooCategoryHashMap().put(mallid, new JMCategoryMapping.JMMallCooCategory() {{
                setId(finalId);
                setParentId((long) finalParentId);
            }});
        }

        asyncService.asyncDo(() -> {
            changeCategoryStatus(mapping, mallid, dbMap.getMallCooCategoryHashMap().get(mallid).getId().intValue(), mapping.getBizStatus());
        });

        jmCategoryMappingRepository.saveEntity(dbMap);
        return true;
    }

    private Boolean changeCategoryStatus(JMCategoryMapping mapping, long mallid, Integer CategoryId, Integer status) {
        var changeData = mallServiceApiV2.updateCategoryStatus(new UpdateCategoryStatusRequest() {{
            setMallId(mallid);
            setId(CategoryId);
            setStatus(status);
            setUpdator(mapping.getUpdator());
            setUpdatorId(mapping.getUpdatorId());
        }});
        try {
            Thread.sleep(200);
        } catch (InterruptedException e) {
            throw new RuntimeException(e);
        }
        return true;
    }

    public ShopSimDTO SyncShop(SyncShopRequest request) {
        ResultVO<BizResult<ShopSimDTO>> data;
        Long OneCategoryId = 0L, TwoCategoryId = 0L;
        String OneCategoryName = null, TwoCategoryName = null;

        String lockKey = String.format("MallID_%d:ShopCode:%s", request.getMallId(), request.getShopCode());

        try {
            if(redisUtils.getLock(lockKey, 1, 3000L)) {
                if (!StrUtil.isEmpty(request.getCommercialTypeID())) {
                    var OneCategory = jmCategoryMappingRepository.queryOne(Criteria.where("CategoryId").is(request.getCommercialTypeID()));
                    if (OneCategory == null) {
                        throw new BizException(0, String.format("未匹配到业态%s", request.getCommercialTypeID()));
                    }
                    if (OneCategory.getMallCooCategoryHashMap().containsKey(request.getMallId())) {
                        OneCategoryId = OneCategory.getMallCooCategoryHashMap().get(request.getMallId()).getId();
                        OneCategoryName = OneCategory.getCategoryName();
                    } else {
                        throw new BizException(0, String.format("业态%s未同步到目标商场", request.getCommercialTypeID()));
                    }
                }
                if (!StrUtil.isEmpty(request.getSubCommercialTypeID())) {
                    var TwoCategory = jmCategoryMappingRepository.queryOne(Criteria.where("CategoryId").is(request.getSubCommercialTypeID()));
                    if (TwoCategory == null) {
                        throw new BizException(0, String.format("未匹配到业态%s", request.getSubCommercialTypeID()));
                    }
                    if (TwoCategory.getMallCooCategoryHashMap().containsKey(request.getMallId())) {
                        TwoCategoryId = TwoCategory.getMallCooCategoryHashMap().get(request.getMallId()).getId();
                        TwoCategoryName = TwoCategory.getCategoryName();
                    } else {
                        throw new BizException(0, String.format("业态%s未同步到目标商场", request.getCommercialTypeID()));
                    }
                }

                var floorMapData = getExtConfig(request.getMallId(), "JM_floorMap");
                HashMap<String, Integer> floorMap = JSON.parseObject(floorMapData, HashMap.class);
                var floors = mallServiceApiV2.getFloorList(new GetFloorListRequest() {{
                    setMallId(request.getMallId());
                }});
                if (floors.code != 1 || floors.data.getBizCode() != 1) {
                    throw new BizException(0, floors.msg);
                }
                ArrayList<ShopFloor> floorList = new ArrayList<>();
                for (com.jd.mallcoo.custom.contract.base.ShopFloor shopFloor : request.getShopFloorList()) {
                    if (!floorMap.containsKey(shopFloor.getFloorCode())) {
                        throw new BizException(0, String.format("楼层编码%s未映射", shopFloor.getFloorCode()));
                    }
                    var floor = floors.data.getData().stream().filter(x -> x.getId() == floorMap.get(shopFloor.getFloorCode())).findFirst();
                    if (floor.isEmpty()) {
                        throw new BizException(0, "未匹配到楼层信息");
                    }
                    floorList.add(new ShopFloor() {{
                        setDoorNo(shopFloor.getDoorNo());
                        setFloorId(floor.get().getId());
                        setFloorName(floor.get().getName());
                    }});
                }
                var shopInfoData = mallServiceApiV2.getShopInfo(new GetShopInfoRequest() {{
                    setMallId(request.getMallId());
                    setShopCode(request.getShopCode());
                    setIsIgoredStatus(true);
                }});
                if (shopInfoData.code != 1) {
                    throw new BizException(0, shopInfoData.msg);
                }
                if (shopInfoData.data.getBizCode() == 1) {
                    var updateShopInfoRequest = ModelConverterUtil.toVo(request, UpdateShopInfoV2Request.class);
                    updateShopInfoRequest.setCommercialTypeID(OneCategoryId.intValue());
                    updateShopInfoRequest.setCommercialTypeName(OneCategoryName);
                    updateShopInfoRequest.setSubCommercialTypeID(TwoCategoryId.intValue());
                    updateShopInfoRequest.setSubCommercialTypeName(TwoCategoryName);
                    updateShopInfoRequest.setShopFloorList(floorList);
                    updateShopInfoRequest.setShopId(shopInfoData.data.getData().getId());
                    updateShopInfoRequest.setUpdatorId(request.getMallId());
                    updateShopInfoRequest.setUpdator(request.getUpdator());
                    if (request.getOpStatus() == 0) {
                        updateShopInfoRequest.setOpStatus(null);
                    }
                    data = mallServiceApiV2.updateShopInfoV2(updateShopInfoRequest);
                } else {
                    var addShopRequest = ModelConverterUtil.toVo(request, AddShopRequestV2Request.class);
                    addShopRequest.setCommercialTypeID(OneCategoryId.intValue());
                    addShopRequest.setCommercialTypeName(OneCategoryName);
                    addShopRequest.setSubCommercialTypeID(TwoCategoryId.intValue());
                    addShopRequest.setSubCommercialTypeName(TwoCategoryName);
                    addShopRequest.setShopFloorList(floorList);
                    addShopRequest.setUpdatorId(request.getMallId());
                    addShopRequest.setUpdator(request.getUpdator());
                    if (request.getOpStatus() == 0) {
                        addShopRequest.setOpStatus(null);
                    }
                    data = mallServiceApiV2.addShopV2(addShopRequest);
                }
                if (data.code == 1 && data.data.getBizCode() == 1) {
                    return data.data.getData();
                } else {
                    throw new BizException(0, StrUtil.isEmpty(data.msg) ? data.data.getMsg() : data.msg);
                }

            }else{
                throw new BizException(0, "频繁重复请求");
            }

        }finally {
            redisUtils.releaseLock(lockKey);
        }

    }

    public Boolean delJMCategoryMap(IdRequest request) {
        var map = jmCategoryMappingRepository.queryById(request.getId());
        if (map != null && map.getMallCooCategoryHashMap() != null && !map.getMallCooCategoryHashMap().isEmpty()) {
            for (Long mallid : map.getMallCooCategoryHashMap().keySet()) {
                mallServiceApiV2.updateCategoryStatus(new UpdateCategoryStatusRequest() {{
                    setMallId(mallid);
                    setId(map.getMallCooCategoryHashMap().get(mallid).getId().intValue());
                    setStatus(-1);
                    setUpdator("接口删除");
                    setUpdatorId(10000L);
                }});
            }
            return jmCategoryMappingRepository.delById(request.getId());
        }
        return false;
    }

    /**
     * 根据手机号查询用是否处于冷静期
     * @return
     */
    public  BizResult queryDestroyUserInfo(QueryDestroyUserInfoRequest request)
    {
        var thirdResponse = thirdApiClient.AnyMallCard(new AnyRequest("QueryDestroyUserInfo", new ArrayList<>() {{
            add(request.getMobile());
        }}, request.getMallID()));
        if (thirdResponse.getCode() == 1) {
            var resp = thirdResponse.getFormatData(QueryDestroyUserInfoDto.class);
            return new BizResult(resp);
        } else {
            throw new BizException(0, thirdResponse.getMessage());
        }
    }
}