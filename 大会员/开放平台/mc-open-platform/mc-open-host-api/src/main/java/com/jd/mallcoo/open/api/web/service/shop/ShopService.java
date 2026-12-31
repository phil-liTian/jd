package com.jd.mallcoo.open.api.web.service.shop;

import com.jd.mallcoo.open.api.web.client.mall.MallClient;
import com.jd.mallcoo.open.api.web.client.promotion.PromotionApiClient;
import com.jd.mallcoo.open.api.web.client.tuan.TuanApiClient;
import com.jd.mallcoo.open.api.web.enums.*;
import com.jd.mallcoo.open.api.web.model.mall.*;
import com.jd.mallcoo.open.api.web.client.promotion.request.GetActListRequest;
import com.jd.mallcoo.open.api.web.client.promotion.response.ActListModel;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.shop.v1.*;
import com.jd.mallcoo.open.api.web.model.shop.v1.param.*;
import com.jd.mallcoo.open.api.web.client.tuan.request.GetShopTuanListRequest;
import com.jd.mallcoo.open.api.web.client.tuan.response.TuanListResultModel;
import com.jd.mallcoo.open.api.web.client.tuan.response.TuanResultModel;
import com.jd.mallcoo.open.api.web.util.ImageUtil;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.io.UnsupportedEncodingException;
import java.math.BigDecimal;
import java.net.URLDecoder;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 商家服务
 * 单日调用量最高: 16024次
 */
@Slf4j
@Service
public class ShopService {

    @Autowired
    private MallClient mallClient;

    @Autowired
    private TuanApiClient tuanApiClient;

    @Autowired
    private PromotionApiClient promotionApiClient;

    // TODO: 需要注入ThirdPartyShopCodeRepository
    // @Autowired
    // private ThirdPartyShopCodeRepository thirdPartyShopCodeRepository;

    /**
     * 获取商场商户列表(建议列表)
     *
     * @param mallID 商场ID
     * @param keyword 搜索关键字
     * @param count 数量
     * @param floorID 楼层编号
     * @return 商户列表
     */
    public APIResponse<List<ShopSuggestModel>> getListSuggest(Long mallID, String keyword, Integer count, Integer floorID) {
        try {
            log.info("获取商户建议列表开始 - MallID: {}, Keyword: {}, Count: {}, FloorID: {}",
                    mallID, keyword, count, floorID);

            GetShopListRequest request = new GetShopListRequest();
            request.setMallID(mallID);
            request.setKeyword(keyword);
            request.setCount(count);
            request.setFloorID(floorID);

            List<ShopInfoResponse> shopList = mallClient.getShopList(request);

            if (shopList == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            if (shopList.isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            List<ShopSuggestModel> result = shopList.stream().map(t -> {
                ShopSuggestModel model = new ShopSuggestModel();
                model.setMcShopID(t.getShopID());
                model.setName(t.getShopName());
                model.setCrmShopID(t.getShopCode());
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商户建议列表异常 - MallID: " + mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商场商户列表(分页)
     *
     * @param mallID 商场ID
     * @param keyword 搜索关键字
     * @param floorID 楼层编号
     * @param blockID 街区编号
     * @param commercialTypeId 业态ID
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @return 商户列表
     */
    public APIResponse<List<ShopModel>> getListAsync(Long mallID, String keyword, Integer floorID,
            Integer blockID, Integer commercialTypeId, Integer pageIndex, Integer pageSize) {
        try {
            log.info("获取商户列表开始 - MallID: {}, Keyword: {}, PageIndex: {}, PageSize: {}",
                    mallID, keyword, pageIndex, pageSize);

            GetShopPageListRequest request = new GetShopPageListRequest();
            request.setMallID(mallID);
            request.setKeyword(keyword);
            request.setFloorID(floorID);
            request.setBlockID(blockID);
            request.setPageIndex(pageIndex);
            request.setPageSize(pageSize);
            request.setCommercialTypeID(commercialTypeId);

            List<ShopInfoResponse> shopList = mallClient.getShopPageList(request);

            if (shopList == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            if (shopList.isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            List<ShopModel> result = shopList.stream().map(t -> {
                ShopModel model = new ShopModel();
                model.setMcShopID(t.getShopID());
                model.setCrmShopID(t.getShopCode());
                model.setName(t.getShopName());
                model.setLogo(ImageUtil.getPhotoByUrl(t.getLogo()));
                model.setShopType(t.getShopType() != null ? ShopType.fromValue(t.getShopType()) : null);
                model.setCommercialTypeID(longToInteger(t.getCommercialTypeID()));
                model.setCommercialTypeName(t.getCommercialTypeName());
                model.setSubCommercialTypeID(longToInteger(t.getSubCommercialTypeID()));
                model.setSubCommercialTypeName(t.getSubCommercialTypeName());
                model.setFloorID(t.getFloorID());
                model.setFloorName(t.getFloorName());
                model.setDoorNo(t.getDoorNo());
                model.setUpdateTime(t.getUpdateTime());
                model.setShopMode(t.getShopMode() != null ? ShopMode.fromValue(t.getShopMode()) : null);
                model.setHasPromotion(t.getHasPromotion());
                model.setHasActivity(t.getHasActivity());
                model.setHasGroupon(t.getHasGroupon());
                model.setPromotionInfo(t.getPromotionInfo());
                model.setBlockID(longToInteger(t.getBlockID()));
                model.setBlockName(t.getBlockName());
                model.setMainShopID(t.getMainID() != null ? String.valueOf(t.getMainID()) : null);
                model.setAddress(t.getAddress());
                model.setOpStatus(t.getOpStatus() != null ? ShopOperatingStatus.fromValue(t.getOpStatus()) : null);
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商户列表异常 - MallID: " + mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商场商户列表(按商场)
     *
     * @param mallID 商场ID
     * @param pageIndex 页码
     * @param pageSize 每页数量
     * @return 商户列表
     */
    public APIResponse<List<ShopModelByMall>> getListByMallAsync(Long mallID, Integer pageIndex, Integer pageSize) {
        try {
            log.info("获取商场商户列表开始 - MallID: {}, PageIndex: {}, PageSize: {}",
                    mallID, pageIndex, pageSize);

            GetShopPageListRequest request = new GetShopPageListRequest();
            request.setMallID(mallID);
            request.setPageIndex(pageIndex);
            request.setPageSize(pageSize);

            List<ShopInfoResponse> shopList = mallClient.getShopPageList(request);

            if (shopList == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            if (shopList.isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            List<ShopModelByMall> result = shopList.stream().map(t -> {
                ShopModelByMall model = new ShopModelByMall();
                model.setShopID(t.getShopID());
                model.setShopName(t.getShopName());
                model.setLogo(ImageUtil.getPhotoByUrl(t.getLogo()));
                model.setShopType(t.getShopType() != null ? ShopType.fromValue(t.getShopType()) : null);
                model.setCommercialTypeID(longToInteger(t.getCommercialTypeID()));
                model.setSubCommercialTypeName(t.getSubCommercialTypeName());
                model.setShopMode(t.getShopMode() != null ? ShopMode.fromValue(t.getShopMode()) : null);
                return model;
            }).collect(Collectors.toList());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商场商户列表异常 - MallID: " + mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商户详情
     *
     * @param mallID 商场ID
     * @param shopID 商户ID
     * @return 商户详情
     */
    public APIResponse<ShopDetailModel> getDetailAsync(Long mallID, Long shopID) {
        try {
            log.info("获取商户详情开始 - MallID: {}, ShopID: {}", mallID, shopID);

            GetShopInfoRequest request = new GetShopInfoRequest();
            request.setMallID(mallID);
            request.setShopID(shopID);

            ShopInfoResponse data = mallClient.getShopInfo(request);

            if (data == null) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            // 处理楼层信息
            ShopFloor shopFloor = new ShopFloor();
            List<ShopFloor> shopFloorList = new ArrayList<>();
            if (data.getShopFloorList() != null && !data.getShopFloorList().isEmpty()) {
                shopFloorList = data.getShopFloorList().stream().map(sf -> {
                    ShopFloor floor = new ShopFloor();
                    floor.setFloorID(sf.getFloorID());
                    floor.setFloorName(sf.getFloorName());
                    floor.setDoorNo(sf.getDoorNo());
                    return floor;
                }).collect(Collectors.toList());
                shopFloor = shopFloorList.get(0);
            }

            // 取固话首条
            String phone = "";
            if (data.getTelphoneList() != null && !data.getTelphoneList().isEmpty()) {
                phone = data.getTelphoneList().get(0).getPhone();
            }

            ShopDetailModel result = new ShopDetailModel();
            result.setId(data.getShopID());
            result.setCrmShopID(data.getShopCode());
            result.setName(data.getShopName());
            result.setPhoto(ImageUtil.getPhotoByUrl(data.getPhoto()));
            result.setLogo(ImageUtil.getPhotoByUrl(data.getLogo()));
            result.setShopType(data.getShopType() != null ? ShopType.fromValue(data.getShopType()) : null);
            result.setCommercialTypeID(longToInteger(data.getCommercialTypeID()));
            result.setCommercialTypeName(data.getCommercialTypeName());
            result.setSubCommercialTypeID(longToInteger(data.getSubCommercialTypeID()));
            result.setSubCommercialTypeName(data.getSubCommercialTypeName());
            result.setFloorID(shopFloor.getFloorID());
            result.setFloorName(shopFloor.getFloorName());
            result.setBlockID(longToInteger(data.getBlockID()));
            result.setBlockName(data.getBlockName());
            result.setDoorNo(shopFloor.getDoorNo());
            result.setShopFloorList(shopFloorList);
            result.setPerCost(data.getPerCost());
            result.setPhone(phone);
            result.setDesc(data.getDesc());
            result.setPromotionEndTime(data.getPromotionEndTime());
            result.setPromotionInfo(data.getPromotionInfo());
            result.setOpStatus(data.getOpStatus() != null ? ShopOperatingStatus.fromValue(data.getOpStatus()) : null);
            result.setBusinessHours(data.getBusinessHours());
            result.setArea(data.getArea());
            result.setAddress(data.getAddress());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取商户详情异常 - MallID: {}, ShopID: {}", mallID, shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取商户ID
     * 根据多种方式获取商户ID: shopID, crmShopID, devShopID
     *
     * @param mallID 商场ID
     * @param shopID 该商户在猫酷系统中的唯一编号
     * @param crmShopID 该商户在商场CRM系统中的唯一编号
     * @param devShopID 该商户在本开发者中的唯一编号
     * @param devID 开发者ID
     * @return 商户ID,找不到返回0
     */
    public Long getShopID(Long mallID, Long shopID, String crmShopID, String devShopID, Long devID) {
        try {
            log.info("获取商户ID - MallID: {}, ShopID: {}, CrmShopID: {}, DevShopID: {}, DevID: {}",
                    mallID, shopID, crmShopID, devShopID, devID);

            // 优先使用shopID
            if (shopID != null && shopID > 0) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(shopID);

                ShopInfoResponse data = mallClient.getShopInfo(request);

                if (data != null && data.getStatus() != null
                        && data.getStatus() == ShopStatus.NORMAL.getCode()) {
                    return data.getShopID();
                }
            }

            // 使用crmShopID
            if (!StringUtils.isEmpty(crmShopID)) {
                GetShopInfoRequest request = new GetShopInfoRequest();
                request.setMallID(mallID);
                request.setShopID(0L);
                request.setShopCode(crmShopID);

                ShopInfoResponse data = mallClient.getShopInfo(request);

                if (data != null && data.getStatus() != null
                        && data.getStatus() == ShopStatus.NORMAL.getCode()) {
                    return data.getShopID();
                }
            }

            // 使用devShopID
            if (!StringUtils.isEmpty(devShopID) && devID != null && devID > 0) {
                // TODO: 调用ThirdPartyShopCodeRepository获取映射关系
                // var tpsc = await tpscRep.Get(mallID, devID.Value, devShopID);
                // if (tpsc != null)
                //     return tpsc.ShopID;

                log.warn("ShopService.getShopID - TODO: 需要通过DevShopID查询(需要ThirdPartyShopCodeRepository)");
            }

            return 0L;

        } catch (Exception ex) {
            log.error("获取商户ID异常 - MallID: {}, ShopID: {}, CrmShopID: {}", mallID, shopID, crmShopID, ex);
            return 0L;
        }
    }

    /**
     * 更新商户(同步)
     *
     * @param mallID 商场ID
     * @param appID 应用ID
     * @param param 更新商户参数
     * @return 响应结果
     */
    public APIResponse<Void> updateAsync(Long mallID, String appID, UpdateShopListParam param) {
        try {
            log.info("更新商户开始 - MallID: {}, AppID: {}, ShopCount: {}",
                    mallID, appID, param.getShopList() != null ? param.getShopList().size() : 0);

            UpdateShopListRequest request = new UpdateShopListRequest();
            request.setMallID(mallID);

            if (param.getShopList() != null) {
                request.setUpdateShopModelList(param.getShopList().stream().map(o -> {
                    com.jd.mallcoo.open.api.web.model.mall.UpdateShopModel model =
                            new com.jd.mallcoo.open.api.web.model.mall.UpdateShopModel();
                    model.setShopID(parseStringToLong(o.getId()));
                    model.setName(urlDecode(o.getName()));
                    model.setSecondaryName(urlDecode(o.getSecondaryName()));
                    model.setPinYin(o.getPinYin());
                    model.setCommercialTypeID(parseStringToLong(o.getCommercialID()));
                    model.setSubCommercialTypeID(parseStringToLong(o.getSubCommercialID()));
                    model.setShopType(o.getShopType() != null ? o.getShopType().getValue() : null);
                    model.setDesc(urlDecode(o.getDesc()));
                    model.setAddress(urlDecode(o.getAddress()));
                    model.setStatus(o.getStatus() != null ? o.getStatus().getValue() : null);
                    model.setSearchNum(parseStringToInteger(o.getSearchNum()));
                    model.setUpdatorID(0L);
                    model.setUpdator("开放平台(" + appID + ")");

                    if (o.getTelphoneList() != null && !o.getTelphoneList().isEmpty()) {
                        model.setTelphoneList(o.getTelphoneList().stream().map(t -> {
                            TelphoneInfo tel = new TelphoneInfo();
                            tel.setPhone(t.getPhone());
                            tel.setPhoneRemark(urlDecode(t.getPhoneRemark()));
                            return tel;
                        }).collect(Collectors.toList()));
                    }

                    return model;
                }).collect(Collectors.toList()));
            }

            Boolean ok = mallClient.updateShopList(request);

            if (ok == null || !ok) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            return ResponseBuilder.success();

        } catch (Exception ex) {
            log.error("更新商户异常 - MallID: " + mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 同步商户属性字段
     *
     * @param mallID 商场ID
     * @param appID 应用ID
     * @param shopID 商户ID
     * @param param 更新商户字段参数
     * @return 响应结果
     */
    public APIResponse<Void> updateShopField(Long mallID, String appID, Long shopID, UpdateShopFieldParam param) {
        try {
            log.info("同步商户属性字段开始 - MallID: {}, AppID: {}, ShopID: {}", mallID, appID, shopID);

            ShopModelRequest request = new ShopModelRequest();
            request.setMallID(mallID);
            request.setShopID(shopID);
            request.setName(urlDecode(param.getName()));
            request.setShopCode(urlDecode(param.getShopCode()));
            request.setArea(param.getArea());
            request.setUpdatorID(0L);
            request.setUpdator("开放平台(" + appID + ")");

            Boolean ok = mallClient.updateShopField(request);

            if (ok == null || !ok) {
                return ResponseBuilder.create(ClientCode.FAIL, "服务调用失败");
            }

            return ResponseBuilder.success();

        } catch (Exception ex) {
            log.error("同步商户属性字段异常 - MallID: {}, ShopID: {}", mallID, shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 获取活动列表
     *
     * @param mallID 商场ID
     * @param shopID 商户ID
     * @return 活动列表响应
     */
    public APIResponse<ActListsModel> getActListAsync(Long mallID, Long shopID) {
        try {
            log.info("获取活动列表开始 - MallID: {}, ShopID: {}", mallID, shopID);

            ActListsModel result = new ActListsModel();
            List<SPModel> spModelList = new ArrayList<>();
            List<SAModel> saModelList = new ArrayList<>();
            List<SGModel> sgModelList = new ArrayList<>();

            // 调用团购服务获取团购列表
            GetShopTuanListRequest tuanRequest = new GetShopTuanListRequest();
            tuanRequest.setMallID(mallID);
            tuanRequest.setShopID(shopID);
            TuanListResultModel tuanResponse = tuanApiClient.getShopTuanList(tuanRequest);

            if (tuanResponse != null && tuanResponse.getTuans() != null) {
                for (TuanResultModel tuan : tuanResponse.getTuans()) {
                    SGModel sg = new SGModel();
                    sg.setGrouponID(tuan.getId());
                    sg.setName(tuan.getName());
                    sg.setPhoto(ImageUtil.getPhotoByUrl(tuan.getBigImage()));
                    sg.setMarketPrice(tuan.getMarketPrice());
                    sg.setPrice(tuan.getPrice());
                    sg.setStartTime(tuan.getBeginTime());
                    sg.setEndTime(tuan.getEndTime());
                    sg.setStock(tuan.getStock());
                    sgModelList.add(sg);
                }
            }

            // 调用促销服务获取活动和优惠列表
            GetActListRequest actRequest = new GetActListRequest();
            actRequest.setMallID(mallID);
            actRequest.setId(shopID);
            ActListModel actResponse = promotionApiClient.getActList(actRequest);

            if (actResponse != null) {
                // 处理优惠列表
                if (actResponse.getSpModelList() != null) {
                    for (com.jd.mallcoo.open.api.web.client.promotion.response.SPModel sp : actResponse.getSpModelList()) {
                        com.jd.mallcoo.open.api.web.model.shop.v1.SPModel spModel = new com.jd.mallcoo.open.api.web.model.shop.v1.SPModel();
                        spModel.setPromotionID(sp.getId());
                        spModel.setName(sp.getName());
                        spModel.setPhoto(ImageUtil.getPhotoByUrl(sp.getPhoto()));
                        spModel.setStartTime(sp.getStartTime());
                        spModel.setEndTime(sp.getEndTime());
                        spModelList.add(spModel);
                    }
                }

                // 处理活动列表
                if (actResponse.getSaModelList() != null) {
                    for (com.jd.mallcoo.open.api.web.client.promotion.response.SPModel sa : actResponse.getSaModelList()) {
                        SAModel saModel = new SAModel();
                        saModel.setActivityID(sa.getId());
                        saModel.setName(sa.getName());
                        saModel.setPhoto(ImageUtil.getPhotoByUrl(sa.getPhoto()));
                        saModel.setStartTime(sa.getStartTime());
                        saModel.setEndTime(sa.getEndTime());
                        saModelList.add(saModel);
                    }
                }

                // 处理团购列表（从促销服务返回的团购，与团购服务合并）
                if (actResponse.getSgModelList() != null) {
                    for (com.jd.mallcoo.open.api.web.client.promotion.response.SGModel sg : actResponse.getSgModelList()) {
                        com.jd.mallcoo.open.api.web.model.shop.v1.SGModel sgModel = new com.jd.mallcoo.open.api.web.model.shop.v1.SGModel();
                        sgModel.setGrouponID(sg.getId());
                        sgModel.setName(sg.getName());
                        sgModel.setPhoto(ImageUtil.getPhotoByUrl(sg.getPhoto()));
                        sgModel.setMarketPrice(sg.getMarketPrice() != null ?
                                BigDecimal.valueOf(sg.getMarketPrice()) : null);
                        sgModel.setPrice(sg.getPrice() != null ?
                                BigDecimal.valueOf(sg.getPrice()) : null);
                        sgModelList.add(sgModel);
                    }
                }
            }

            result.setSpModelList(spModelList);
            result.setSaModelList(saModelList);
            result.setSgModelList(sgModelList);

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取活动列表异常 - MallID: {}, ShopID: {}", mallID, shopID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 通过商户ID获取第三方商户信息
     *
     * @param shopID 商户ID
     * @param mallID 商场ID
     * @return 第三方商户列表模型
     */
    public APIResponse<ThirdPartyShopListModel> getThirdPartyShopListByShopID(Long shopID, Long mallID) {
        try {
            log.info("获取第三方商户信息开始 - ShopID: {}, MallID: {}", shopID, mallID);

            ThirdPartyShopListModel result = new ThirdPartyShopListModel();
            result.setMcShopID(shopID);

            // TODO: 调用ThirdPartyShopCodeRepository获取第三方商户编码列表
            // var list = await tpscRep.GetThirdPartyShopCodeList(mallID, shopID);
            // var thirdDevList = list.Where(t => t.IsInline == true).ToList();
            // var thirdPlatform = list.Where(t => t.IsInline == false).ToList();

            // 调用Mall服务获取CRM商户ID
            GetShopInfoRequest request = new GetShopInfoRequest();
            request.setMallID(mallID);
            request.setShopID(shopID);

            ShopInfoResponse data = mallClient.getShopInfo(request);

            if (data != null && data.getStatus() != null
                    && data.getStatus() == ShopStatus.NORMAL.getCode()) {
                result.setCrmShopID(data.getShopCode());
            }

            result.setThirdDevList(new ArrayList<>());
            result.setThirdPlatformList(new ArrayList<>());

            return ResponseBuilder.success(result);

        } catch (Exception ex) {
            log.error("获取第三方商户信息异常 - ShopID: {}, MallID: {}", shopID, mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * Long转Integer辅助方法
     */
    private Integer longToInteger(Long value) {
        if (value == null) {
            return null;
        }
        return value.intValue();
    }

    /**
     * String转Long辅助方法
     */
    private Long parseStringToLong(String value) {
        if (StringUtils.isEmpty(value)) {
            return null;
        }
        try {
            return Long.parseLong(value);
        } catch (NumberFormatException e) {
            log.warn("String转Long失败: {}", value);
            return null;
        }
    }

    /**
     * String转Integer辅助方法
     */
    private Integer parseStringToInteger(String value) {
        if (StringUtils.isEmpty(value)) {
            return null;
        }
        try {
            return Integer.parseInt(value);
        } catch (NumberFormatException e) {
            log.warn("String转Integer失败: {}", value);
            return null;
        }
    }

    /**
     * URL解码辅助方法
     */
    private String urlDecode(String value) {
        if (StringUtils.isEmpty(value)) {
            return value;
        }
        try {
            return URLDecoder.decode(value, "UTF-8");
        } catch (UnsupportedEncodingException e) {
            log.warn("URL解码失败: {}", value);
            return value;
        }
    }
}
