package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.MallServiceApiV2;
import com.jd.mallcoo.custom.core.client.mall.dto.*;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.SpendConsumeModel;
import com.jd.mallcoo.custom.core.client.user.dto.SpendConsumeRequest;
import com.jd.mallcoo.custom.core.repository.mongo.sanlitun.OneIdUserRelationRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.CommercialMapperRepository;
import com.jd.mallcoo.custom.core.repository.mongo.tgl.TglMemberLevelConfigRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.CommercialMapper;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.OneIdUserRelation;
import com.jd.mallcoo.custom.pojo.mongo.custom.taikoo.TglMemberLevelConfig;
import com.jd.mallcoo.mallservice.contract.service.GetShopListRequest;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopDTO;
import com.jd.mallcoo.mallservice.contract.service.dto.ShopSimDTO;
import com.jd.mallcoo.mallservice.contract.utils.Pager;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Objects;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ThreadPoolExecutor;
import java.util.stream.Collectors;

/**
 * @Author penghaiqing3
 * @Date 2025/4/29 14:39
 * @Desc TODO
 */
@Service
public class TaikooPocService  extends ServiceBase {

    @Autowired
    private TglMemberLevelConfigRepository tglMemberLevelConfigRepository;

    @Autowired
    private CommercialMapperRepository commercialMapperRepository;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private MallServiceApiV2 mallServiceApiV2;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private OneIdUserRelationRepository oneIdUserRelationRepository;

    @Autowired
    private ThreadPoolExecutor threadPoolExecutor;

    //region 商户、业态数据同步
    public BizResult syncShop(BaseMallIDRequest request) {
        try {
            // 1、查询所有关联的商场
            List<TglMemberLevelConfig> configList = tglMemberLevelConfigRepository.query();
            if(request.getMallID()>0)
            {
                configList = configList.stream().filter(e -> e.getRelatedMallId() == request.getMallID()).collect(Collectors.toList());
            }
            Map<Long, List<TglMemberLevelConfig>> groupedMalls = configList.stream()
                    .filter(mall -> mall.getRelatedMallId() != null)
                    .collect(Collectors.groupingBy(TglMemberLevelConfig::getMallid));

            // 2.查询对应商场的业态并同步
            for (Map.Entry<Long, List<TglMemberLevelConfig>> entry : groupedMalls.entrySet()) {
                Long mallId = entry.getKey();
                List<TglMemberLevelConfig> malls = entry.getValue();

                for (TglMemberLevelConfig mall : malls) {
                    // 3. 分页查询商户信息
                    // processShops(mall, mallId);
                    CompletableFuture.runAsync(()->processShops(mall, mallId),threadPoolExecutor);
                }
            }
            return BizResultUtil.success();
        } catch (Exception e) {
            // 记录详细的异常信息
            return BizResultUtil.fail("同步商户信息失败: " + e.getMessage());
        }
    }

    // 处理商店数据
    private void processShops(TglMemberLevelConfig mall, Long mallId) {
        final int pageSize = 200;
        int pageIndex = 1;
        boolean hasMoreData = true;

        while (hasMoreData) {
            GetShopListRequest request = createShopListRequest(mall.getRelatedMallId(), pageIndex, pageSize);
            ResultVO<BizResult<Pager<ShopDTO>>> response = mallServiceApiV2.getShopList(request);

            // 检查响应是否有效
            if (!isValidResponse(response)) {
                break;
            }

            List<ShopDTO> shops = response.data.getData().getData();

            // 处理当前页的商店数据
            for (ShopDTO shopDTO : shops) {
                processShop(shopDTO, mallId, mall.getRelatedMallId());
            }

            // 判断是否还有更多数据
            if (shops.size() < pageSize) {
                hasMoreData = false;
            } else {
                pageIndex++;
            }
        }
    }

    // 创建商店列表请求
    private GetShopListRequest createShopListRequest(Long mallId, int pageIndex, int pageSize) {
        GetShopListRequest request = new GetShopListRequest();
        request.setMallId(mallId);
        request.setPageIndex(pageIndex);
        request.setPageSize(pageSize);
        return request;
    }

    // 检查响应是否有效
    private boolean isValidResponse(ResultVO<BizResult<com.jd.mallcoo.mallservice.contract.utils.Pager<ShopDTO>>> response) {
        return response.code == 1 &&
                response.data.bizCode == 1 &&
                response.data.getData() != null &&
                !response.data.getData().getData().isEmpty();
    }

    // 处理单个商店
    private void processShop(ShopDTO shopDTO, Long mallId, long sourceMallId) {
        CommercialMapper commercialMapper = getCommercialMapper(shopDTO, mallId, sourceMallId);
        if(commercialMapper == null)
            return;

        // 标准化商店数据
        normalizeShopData(shopDTO);

        // 检查商店是否存在，决定新增或更新
        com.jd.mallcoo.mallservice.contract.service.GetShopInfoRequest getShopInfoRequest =
                createShopInfoRequest(mallId, shopDTO.getId());
        ResultVO<BizResult<ShopDTO>> existingShopInfo = mallServiceApiV2.getShopInfo(getShopInfoRequest);

        if (!shopExists(existingShopInfo)) {
            addShop(shopDTO, mallId, commercialMapper);
        } else if (needsUpdate(shopDTO, existingShopInfo.data.getData())) {
            updateShop(shopDTO, mallId, commercialMapper, existingShopInfo.data.getData().getId());
        }
    }

    private CommercialMapper getCommercialMapper(ShopDTO shopDTO, Long mallId, long sourceMallId) {
        CommercialMapper commercialMapper = null;
        if(shopDTO.getSubCommercialTypeId()>0 && shopDTO.getCommercialTypeId()>0)
            commercialMapper = commercialMapperRepository
                .getSubCommercial(mallId, sourceMallId,
                        shopDTO.getSubCommercialTypeId(), shopDTO.getCommercialTypeId());
        if (commercialMapper == null && shopDTO.getCommercialTypeId() > 0) {
            // 没有找到对应的业态映射，默认设置一个
            commercialMapper = commercialMapperRepository.getDefaultSubCommercial(mallId, sourceMallId,
                    shopDTO.getCommercialTypeId());
        }
        if(commercialMapper == null)
        {
            // 随机取一个业态
            commercialMapper = commercialMapperRepository.getRandomSubCommercial(mallId, sourceMallId);
        }
        return commercialMapper;
    }

    // 标准化商店数据
    private void normalizeShopData(ShopDTO shopDTO) {
        // 验证并修正操作状态
        if (shopDTO.getOpStatus() < 1 || shopDTO.getOpStatus() > 4) {
            shopDTO.setOpStatus(1);
        }

        // 验证并修正商店模式
        if (shopDTO.getShopMode() != 1 && shopDTO.getShopMode() != 2) {
            shopDTO.setShopMode(1);
        }
    }

    // 创建获取商店信息的请求
    private com.jd.mallcoo.mallservice.contract.service.GetShopInfoRequest createShopInfoRequest(Long mallId, Long shopId) {
        com.jd.mallcoo.mallservice.contract.service.GetShopInfoRequest request =
                new com.jd.mallcoo.mallservice.contract.service.GetShopInfoRequest();
        request.setMallId(mallId);
        request.setShopId(0);
        request.setShopCode(shopId + "");
        request.setIsIgoredStatus(true);
        return request;
    }

    // 检查商店是否存在
    private boolean shopExists(ResultVO<BizResult<ShopDTO>> shopInfoResponse) {
        return shopInfoResponse.code == 1 &&
                shopInfoResponse.data != null &&
                shopInfoResponse.data.getData() != null;
    }

    // 检查是否需要更新
    private boolean needsUpdate(ShopDTO newShop, ShopDTO existingShop) {
        return newShop.getUpdateTime().compareTo(existingShop.getUpdateTime()) > 0 || existingShop.getCommercialTypeId() == 0;
    }

    // 添加新商店
    private void addShop(ShopDTO shopDTO, Long mallId, CommercialMapper commercialMapper) {
        AddShopRequestV2Request request = new AddShopRequestV2Request();
        fillAddShopRequest(request, shopDTO, mallId, commercialMapper, "自动同步添加");

        ResultVO<BizResult<ShopSimDTO>> result = mallServiceApiV2.addShopV2(request);
        if (result.code != 1 || result.data.bizCode != 1) {
            var msg = result.msg;
        }
    }

    // 更新商店
    private void updateShop(ShopDTO shopDTO, Long mallId, CommercialMapper commercialMapper, Long shopId) {
        UpdateShopInfoV2Request request = new UpdateShopInfoV2Request();
        fillUpdateShopRequest(request, shopDTO, mallId, commercialMapper, shopId, "自动同步更新");

        ResultVO<BizResult<ShopSimDTO>> result = mallServiceApiV2.updateShopInfoV2(request);
        if (result.code != 1 || result.data.bizCode != 1) {
            var msg = result.msg;
        }
    }

    // 填充添加商店请求
    private void fillAddShopRequest(AddShopRequestV2Request request, ShopDTO shopDTO, Long mallId,
                                    CommercialMapper commercialMapper, String updator) {
        request.setOpStatus(shopDTO.getOpStatus());
        request.setMallId(mallId);
        request.setName(shopDTO.getName());
        request.setSecondaryName(shopDTO.getSecondaryName());
        request.setShopCode(shopDTO.getId() + "");
        request.setPinYin(shopDTO.getPinYin());
        request.setCommercialTypeID(commercialMapper.getParentCommercialId());
        request.setSubCommercialTypeID(commercialMapper.getCommercialId());
        request.setShopType(1);
        request.setShopMode(shopDTO.getShopMode());
        request.setDesc(shopDTO.getDesc());
        request.setAddress(shopDTO.getAddress());
        request.setTelPhoneList(shopDTO.getTelphoneList());
        request.setLogo(shopDTO.getLogo());
        request.setPhoto(shopDTO.getPhoto());
        request.setShopFloorList(shopDTO.getShopFloorList());
        request.setBusinessHours(shopDTO.getBusinessHours());
        request.setBlockName(shopDTO.getBlockName());
        request.setMainId(shopDTO.getMainId());
        request.setStatus(shopDTO.getStatus());
        request.setUpdatorId(shopDTO.getMallId());
        request.setUpdator(updator);
        request.setShelOff(shopDTO.getShelfOff());
    }

    // 填充更新商店请求
    private void fillUpdateShopRequest(UpdateShopInfoV2Request request, ShopDTO shopDTO, Long mallId,
                                       CommercialMapper commercialMapper, Long shopId, String updator) {
        request.setOpStatus(shopDTO.getOpStatus());
        request.setMallId(mallId);
        request.setShopId(shopId);
        request.setName(shopDTO.getName());
        request.setSecondaryName(shopDTO.getSecondaryName());
        request.setShopCode(shopDTO.getId() + "");
        request.setPinYin(shopDTO.getPinYin());
        request.setCommercialTypeID(commercialMapper.getParentCommercialId());
        request.setSubCommercialTypeID(commercialMapper.getCommercialId());
        request.setShopType(1);
        request.setShopMode(shopDTO.getShopMode());
        request.setDesc(shopDTO.getDesc());
        request.setAddress(shopDTO.getAddress());
        request.setTelPhoneList(shopDTO.getTelphoneList());
        request.setLogo(shopDTO.getLogo());
        request.setPhoto(shopDTO.getPhoto());
        request.setShopFloorList(shopDTO.getShopFloorList());
        request.setBusinessHours(shopDTO.getBusinessHours());
        request.setBlockName(shopDTO.getBlockName());
        request.setMainId(shopDTO.getMainId());
        request.setStatus(shopDTO.getStatus());
        request.setUpdatorId(shopDTO.getMallId());
        request.setUpdator(updator);
        request.setShelOff(shopDTO.getShelfOff());
    }

    /**
     * 同步商业业态信息
     * @return 业务结果
     */
    public BizResult syncCommercial(BaseMallIDRequest request) {
        try {
            // 1、查询所有关联的商场
            List<TglMemberLevelConfig> mallList = tglMemberLevelConfigRepository.query();
            if(request.getMallID()>0)
            {
                mallList = mallList.stream().filter(e -> e.getRelatedMallId() == request.getMallID()).collect(Collectors.toList());
            }
            Map<Long, List<TglMemberLevelConfig>> groupedMalls = mallList.stream()
                    .filter(mall -> mall.getRelatedMallId() != null)
                    .collect(Collectors.groupingBy(TglMemberLevelConfig::getMallid));

            // 2.查询对应商场的业态并同步
            for (Long mallId : groupedMalls.keySet()) {
                CompletableFuture.runAsync(()->syncMallCommercials(mallId, groupedMalls.get(mallId)),threadPoolExecutor);
            }

            return BizResultUtil.success();
        } catch (Exception e) {
            return BizResultUtil.fail("同步业态信息失败: " + e.getMessage());
        }
    }

    /**
     * 同步指定商场的业态信息
     * @param mallId 商场ID
     * @param mallConfigs 商场配置列表
     */
    private void syncMallCommercials(Long mallId, List<TglMemberLevelConfig> mallConfigs) {
        for (TglMemberLevelConfig mall : mallConfigs) {
            // 创建或更新一级业态
            CommercialMapper parentCommercial = createOrUpdateParentCommercial(mallId, mall);
            if (parentCommercial == null) {
                continue; // 如果一级业态创建失败，跳过该商场
            }

            // 创建或更新二级业态
            createOrUpdateSubCommercials(mallId, mall, parentCommercial);
        }
    }

    /**
     * 创建或更新一级业态
     * @param mallId 商场ID
     * @param mall 商场配置
     * @return 一级业态映射对象，失败返回null
     */
    private CommercialMapper createOrUpdateParentCommercial(Long mallId, TglMemberLevelConfig mall) {
        CommercialMapper parentCommercial = commercialMapperRepository.getParentCommercial(mallId, mall.getRelatedMallId());

        if (parentCommercial == null) {
            // 创建新的一级业态
            InsertMallCateRequest insertRequest = new InsertMallCateRequest();
            insertRequest.setMallID(mallId);
            insertRequest.setParentID(0);
            insertRequest.setName(mall.getRelatedMallName());
            insertRequest.setOrder(0);

            var insertRet = mallClient.InsertMallCategory(insertRequest);
            if (insertRet.getCode() != 1) {
                return null;
            }

            // 保存业态映射
            parentCommercial = new CommercialMapper();
            parentCommercial.setSourceMallId(mall.getRelatedMallId());
            parentCommercial.setParentCommercialId(0);
            parentCommercial.setSourceParentCommercialId(0);
            parentCommercial.setCommercialId(insertRet.getData().getId());
            parentCommercial.setCommercialName(mall.getRelatedMallName());
            parentCommercial.setSourceCommercialId(0);
            parentCommercial.setMallid(mallId);
            parentCommercial.setCreateTime(LocalDateTime.now());
            parentCommercial.setUpdateTime(LocalDateTime.now());
            parentCommercial.setIsDel(false);
            commercialMapperRepository.saveEntity(parentCommercial);

        } else if (!mall.getRelatedMallName().equals(parentCommercial.getCommercialName())) {
            // 更新业态名称
            UpdateMallCateRequest updateRequest = new UpdateMallCateRequest();
            updateRequest.setMallID(mallId);
            updateRequest.setId(parentCommercial.getCommercialId());
            updateRequest.setName(mall.getRelatedMallName());
            updateRequest.setOrder(0);
            mallClient.UpdateMallCategory(updateRequest);

            // 更新业态映射
            CommercialMapper updatedParentCommercial = parentCommercial.CreateEntity();
            updatedParentCommercial.setCommercialName(mall.getRelatedMallName());
            commercialMapperRepository.saveEntity(updatedParentCommercial);

            // 使用更新后的对象
            parentCommercial = updatedParentCommercial;
        }

        return parentCommercial;
    }

    /**
     * 创建或更新二级业态
     * @param mallId 商场ID
     * @param mall 商场配置
     * @param parentCommercial 父级业态
     */
    private void createOrUpdateSubCommercials(Long mallId, TglMemberLevelConfig mall, CommercialMapper parentCommercial) {
        // 获取源商场的所有业态
        ResponseModel<List<MallCategoryV2Model>> response = mallClient.getMallCategoryListV2(
                new GetMallCategoryListV2Request(mall.getRelatedMallId(), 1, 10000));

        if (response == null || response.getData() == null) {
            return;
        }

        // 过滤出二级业态
        List<MallCategoryV2Model> subCommercialList = response.getData().stream()
                .filter(e -> e.getParentID() > 0)
                .collect(Collectors.toList());

        // 处理每个二级业态
        for (MallCategoryV2Model mallCategory : subCommercialList) {
            String newCategoryName = mallCategory.getParentName() + "_" + mallCategory.getName();

            CommercialMapper subCommercial = commercialMapperRepository.getSubCommercial(
                    mallId, mall.getRelatedMallId(), mallCategory.getId(), mallCategory.getParentID());

            if (subCommercial == null) {
                createSubCommercial(mallId, mall, parentCommercial, mallCategory, newCategoryName);
            } else if (!newCategoryName.equals(subCommercial.getCommercialName())) {
                updateSubCommercial(mallId, subCommercial, newCategoryName);
            }
        }
    }

    /**
     * 创建二级业态
     */
    private void createSubCommercial(Long mallId, TglMemberLevelConfig mall,
                                     CommercialMapper parentCommercial, MallCategoryV2Model mallCategory, String newCategoryName) {

        InsertMallCateRequest insertRequest = new InsertMallCateRequest();
        insertRequest.setMallID(mallId);
        insertRequest.setParentID(parentCommercial.getCommercialId());
        insertRequest.setName(newCategoryName);
        insertRequest.setOrder(0);

        // 创建二级业态
        var insertRet = mallClient.InsertMallCategory(insertRequest);
        if (insertRet.getCode() != 1) {
            return;
        }

        // 保存业态映射
        CommercialMapper subCommercial = new CommercialMapper();
        subCommercial.setSourceMallId(mall.getRelatedMallId());
        subCommercial.setParentCommercialId(parentCommercial.getCommercialId());
        subCommercial.setSourceParentCommercialId(mallCategory.getParentID());
        subCommercial.setCommercialId(insertRet.getData().getId());
        subCommercial.setCommercialName(newCategoryName);
        subCommercial.setSourceCommercialId(mallCategory.getId());
        subCommercial.setMallid(mallId);
        subCommercial.setCreateTime(LocalDateTime.now());
        subCommercial.setUpdateTime(LocalDateTime.now());
        subCommercial.setIsDel(false);
        commercialMapperRepository.saveEntity(subCommercial);
    }

    /**
     * 更新二级业态
     */
    private void updateSubCommercial(Long mallId, CommercialMapper subCommercial, String newCategoryName) {
        UpdateMallCateRequest updateRequest = new UpdateMallCateRequest();
        updateRequest.setMallID(mallId);
        updateRequest.setId(subCommercial.getCommercialId());
        updateRequest.setName(newCategoryName);
        updateRequest.setOrder(0);
        mallClient.UpdateMallCategory(updateRequest);

        // 更新业态映射
        CommercialMapper updatedSubCommercial = subCommercial.CreateEntity();
        updatedSubCommercial.setCommercialName(newCategoryName);
        commercialMapperRepository.saveEntity(updatedSubCommercial);
    }

    /**
     * 消费积分订阅
     * @param request
     * @return
     */
    public ResultVO consumeBonusNotify(MQConsumeBonus request) {
        // 校验用户OneId关系，不存在关系,数据不处理
        OneIdUserRelation oneIdUserRelation = oneIdUserRelationRepository.getOneIdUserRelationByProject(request.MallID, request.UserID);
        if(oneIdUserRelation == null){
             return new ResultVO<>(0, "用户OneId关系不存在");
        }
        SpendConsumeRequest spendConsumeRequest = new SpendConsumeRequest();
        // 换取实际的用户信息及项目信息
        spendConsumeRequest.MallID = oneIdUserRelation.getVirtualMallId();
        spendConsumeRequest.UserID = oneIdUserRelation.getGroupUserId();

        // 通过商户反查集团商户
        com.jd.mallcoo.mallservice.contract.service.GetShopInfoRequest getShopInfoRequest =
                createShopInfoRequest(spendConsumeRequest.MallID, request.ShopID);
        ResultVO<BizResult<ShopDTO>> existingShopInfo = mallServiceApiV2.getShopInfo(getShopInfoRequest);
        if(!shopExists(existingShopInfo)){
            return new ResultVO<>(0, "商户不存在" + existingShopInfo.msg);
        }
        spendConsumeRequest.ShopID = existingShopInfo.data.getData().getId();
        spendConsumeRequest.ShopCode =  existingShopInfo.data.getData().getShopCode();
        spendConsumeRequest.PayAmount = request.Amount;
        spendConsumeRequest.TradeNO = request.TradeNo;
        spendConsumeRequest.TradeSerialNo = request.TradeSerialNo;
        spendConsumeRequest.TradeTime = request.TradeTime;
        spendConsumeRequest.Channel = 2;// pos
        spendConsumeRequest.BonusChannel = 5; // pos
        spendConsumeRequest.TotalAmount = request.Amount;
        spendConsumeRequest.IsComplate = true;
        // 调用消费积分接口
        UserBaseResponse<SpendConsumeModel> spendConsumeModelUserBaseResponse = clientUser.SpendConsumeV2(spendConsumeRequest);
        if(spendConsumeModelUserBaseResponse.getCode() != 1){
            return new ResultVO<>(0, "消费积分失败," + spendConsumeModelUserBaseResponse.getMessage());
        }
        return new ResultVO<>(1, "消费积分成功");
    }
    //endregion
}
