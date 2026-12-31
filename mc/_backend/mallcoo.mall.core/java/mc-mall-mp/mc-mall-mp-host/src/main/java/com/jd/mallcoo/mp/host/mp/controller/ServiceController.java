package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.google.zxing.qrcode.decoder.ErrorCorrectionLevel;
import com.jd.mallcoo.mp.common.client.liteapp.LiteAppClient;
import com.jd.mallcoo.mp.common.client.liteapp.dto.request.GetWxMiniAppWxaCodePathRequest;
import com.jd.mallcoo.mp.common.client.liteapp.dto.response.WxaCodeModel;
import com.jd.mallcoo.mp.common.client.mall.MallClient;
import com.jd.mallcoo.mp.common.client.mall.dto.request.GetRegionListRequest;
import com.jd.mallcoo.mp.common.client.mall.dto.response.RegionModel;
import com.jd.mallcoo.mp.common.client.tuan.TuanClient;
import com.jd.mallcoo.mp.common.client.tuan.dto.request.GetCategorysRequest;
import com.jd.mallcoo.mp.common.client.tuan.dto.response.CategoryModel;
import com.jd.mallcoo.mp.common.dto.ClientResponse;
import com.jd.mallcoo.mp.common.enums.ShopType;
import com.jd.mallcoo.mp.common.enums.OperatingStatus;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.util.PinyinUtil;
import com.jd.mallcoo.mp.common.util.FileUploadUtil;
import com.jd.mallcoo.mp.common.util.QRCodeUtil;
import com.jd.mallcoo.mp.host.mp.advice.service.impl.OssService;
import com.jd.mallcoo.mp.host.mp.converter.ShopConverter;
import com.jd.mallcoo.mp.host.mp.model.MallCategoryExcelImportDto;
import com.jd.mallcoo.mp.host.mp.model.MallCategorySubExcelImportDto;
import com.jd.mallcoo.mp.host.mp.model.ShopExcelImportDto;
import com.jd.mallcoo.mp.host.mp.util.ShopPromotionDateParser;
import com.jd.mallcoo.mp.mp.contract.response.shop.ShopSimpleMapper;
import com.jd.mallcoo.mp.mp.core.config.WebConfig;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.RegionRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallFloorPlanRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.SPShopRepository;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.picks.Icon;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import com.jd.mallcoo.mp.mp.contract.response.PicUploadConfig;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import com.jd.mallcoo.mp.mp.contract.response.mapper.RegionMapper;
import com.jd.mallcoo.mp.mp.contract.response.service.*;
import com.jd.mallcoo.multimedia.upload.client.UploadUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import lombok.Data;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.MediaType;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.io.File;
import java.io.IOException;
import java.time.LocalDateTime;
import java.util.*;

import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;

/**
 * 公共服务 Controller
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ServiceController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Service/")
@Tag(name = "公共服务")
public class ServiceController extends BaseController {

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private MallConfigRepo mallConfigRepo;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    @Autowired
    private AutoIncrementedRepo autoIncrementedRepo;

    @Autowired
    private OssService ossService;

    @Autowired
    private UploadUtil uploadUtil;

    @Autowired
    private RegionRepo regionRepository;

    @Autowired
    private IconRepo iconRepo;

    @Autowired
    private TuanClient tuanClient;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private LiteAppClient liteAppClient;

    @Autowired
    private ShopRepo shopRepository;

    @Autowired
    private SPShopRepository spShopRepository;

    @Autowired
    private MallFloorPlanRepo mallFloorPlanRepo;

    @Autowired
    private ShopConfigRepo shopConfigRepo;

    @Autowired
    private ProductModuleRepo productModuleRepo;

    /**
     * 生成二维码图
     *
     * @param qr 二维码内
     * @param w 宽度
     * @param h 高度
     * @param l 纠错级别
     * @return 图片字节数组
     */
    @GetMapping(value = "QrCode", produces = MediaType.IMAGE_PNG_VALUE)
    @Operation(summary = "生成二维码图")
    public byte[] qrCode(
            @RequestParam("qr") String qr,
            @RequestParam("w") Integer w,
            @RequestParam("h") Integer h,
            @RequestParam(value = "l", required = false) String l) {
        ErrorCorrectionLevel level = ErrorCorrectionLevel.M;
        if (l != null) {
            try {
                level = ErrorCorrectionLevel.valueOf(l);
            } catch (IllegalArgumentException e) {
                level = ErrorCorrectionLevel.M;
            }
        }
        return QRCodeUtil.generateQRCode(qr, w, h, level);
    }

    /**
     * 根据父级ID获取区域列表
     *
     * @param parentId 父级ID
     * @return 区域列表
     */
    @PostMapping("GetRegionListByParentId")
    @Operation(summary = "根据父级ID获取区域列表")
    public ApiResponse<RegionListByParentIdResponse> getRegionListByParentId(@RequestParam(value = "parentId", required = false) Integer parentId) {
        List<Region> list = java.util.Collections.emptyList();
        if (parentId != null && parentId > 0) {
            list = regionRepository.getListByParentId(parentId);
        }

        RegionListByParentIdResponse response = new RegionListByParentIdResponse();
        response.setTotal(list.size());
        response.setList(RegionMapper.INSTANCE.toDtoList(list));

        return ApiResponse.success(response);
    }

    /**
     * 获取小程序二维码Base64
     * 对应 C#: Service/GetQrCodeBase64
     *
     * @param appId 应用ID
     * @param mallId 商场ID
     * @param pageId 页面ID
     * @return 操作结果
     */
    @GetMapping("GetQrCodeBase64")
    @Operation(summary = "获取小程序二维码Base64")
    public ApiResponse<String> getQrCodeBase64(
            @RequestParam("appId") String appId,
            @RequestParam("mallId") Long mallId,
            @RequestParam("pageId") Long pageId) {
        try {
            // 构建小程序页面路径，对应 C#: WebConfig.Site_AppletsUrl
            String path = String.format(WebConfig.getSiteAppletsUrl(), mallId, pageId);

            // 调用 LiteApp 服务获取小程序码
            GetWxMiniAppWxaCodePathRequest request = new GetWxMiniAppWxaCodePathRequest();
            request.setMallID(mallId);
            request.setMiniAppId(appId);
            request.setCodeWidth(300.0);
            request.setPath(path);

            ClientResponse<WxaCodeModel> codeResult = liteAppClient.getPathWxaCode(request);

            if (codeResult == null || codeResult.getCode() == 0 || codeResult.getData() == null) {
                return ApiResponse.fail("获取小程序码失败");
            }

            String base64String = "data:image/png;base64," + codeResult.getData().getImageBASE64Data();
            return ApiResponse.success(base64String);
        } catch (Exception e) {
            return ApiResponse.fail("生成二维码失败: " + e.getMessage());
        }
    }

    /**
     * 初始化产品模
     *
     * @param mallID 商场ID
     * @return 操作结果
     */
    @GetMapping("InitProductModule")
    @Operation(summary = "初始化产品模")
    public ApiResponse<InitProductModuleResponse> initProductModule(@RequestParam("mallID") Long mallID) {
        try {
            // 创建蜂鸟3D版地图模
            com.jd.mallcoo.mp.pojo.entity.ProductModule pm103 = new com.jd.mallcoo.mp.pojo.entity.ProductModule();
            pm103.setModuleCode("FengNiao3D");
            pm103.setParentID(29L);
            pm103.setModuleName("地图");
            pm103.setVersionName("蜂鸟3D");
            productModuleRepo.save(pm103);
            
            return ApiResponse.success(InitProductModuleResponse.ok("初始化成"));
        } catch (Exception e) {
            return ApiResponse.success(InitProductModuleResponse.fail("初始化失败：" + e.getMessage()));
        }
    }

    /**
     * 查CMS用户是否存在
     *
     * @param name 用户
     * @return 操作结果
     */
    @GetMapping("BoolCMSUserExist")
    @Operation(summary = "查CMS用户是否存在")
    public ApiResponse<Boolean> boolCMSUserExist(@RequestParam("name") String name) {
        // TODO: 调用账号接口查用户是否存
        // 目前返回false，表示用户不存在
        return ApiResponse.success(false);
    }

    /**
     * 获取汉字拼音
     *
     * @param name 名称
     * @return 拼音
     */
    @PostMapping("GetPinYin")
    @Operation(summary = "获取汉字拼音")
    public ApiResponse<GetPinYinResponse> getPinYin(@RequestParam("name") String name) {
        if (name == null || name.isEmpty()) {
            return ApiResponse.success(GetPinYinResponse.of(""));
        }
        boolean isContainsChineseLetter = PinyinUtil.isContainsChineseLetter(name);
        String fullPinyin = PinyinUtil.convertChineseToPinyin(name, false, isContainsChineseLetter);
        String firstLetters = PinyinUtil.convertChineseToPinyin(name, true, isContainsChineseLetter);
        String py = fullPinyin.toLowerCase();
        String fl = firstLetters.toLowerCase();
        String result = py.equals(fl) ? py : py + "," + fl;
        return ApiResponse.success(GetPinYinResponse.of(result));
    }

    /**
     * 获取商户列表（已废弃
     *
     * @param mallId 商场ID
     * @return 操作结果
     */
    @GetMapping("GetShopList")
    @Operation(summary = "获取商户列表")
    public ApiResponse<Map<String, Object>> getShopList(@RequestParam("mallId") Long mallId) {
        try {
            // 使用标准版ShopRepository查询
            List<Shop> result = spShopRepository.findByMallIdAndStatus(mallId, 1);

            // 按业态分
            Map<Integer, List<Shop>> groupedByType = result.stream()
                    .collect(java.util.stream.Collectors.groupingBy(s -> s.getCommercialTypeID() != null ? s.getCommercialTypeID() : 0));

            List<Map<String, Object>> commercialTypeList = new java.util.ArrayList<>();
            for (Map.Entry<Integer, List<Shop>> entry : groupedByType.entrySet()) {
                Map<String, Object> type = new java.util.HashMap<>();
                type.put("ID", entry.getKey());
                Shop firstShop = entry.getValue().get(0);
                type.put("Name", firstShop.getCommercialTypeName() != null ? firstShop.getCommercialTypeName() : "其它");
                commercialTypeList.add(type);
            }

            // 构建商户列表
            List<Map<String, Object>> shopList = new java.util.ArrayList<>();
            for (Shop shop : result) {
                Map<String, Object> item = new java.util.HashMap<>();
                item.put("ID", shop.getId());
                item.put("Name", shop.getName());
                Map<String, Object> mct = new java.util.HashMap<>();
                mct.put("ID", shop.getCommercialTypeID());
                mct.put("Name", shop.getCommercialTypeName() != null ? shop.getCommercialTypeName() : "其它");
                item.put("MCT", mct);
                shopList.add(item);
            }

            // 构建商户ID字符
            String shopId = result.stream()
                    .map(s -> String.valueOf(s.getId()))
                    .collect(java.util.stream.Collectors.joining(","));

            Map<String, Object> response = new java.util.HashMap<>();
            response.put("success", true);
            response.put("ShopList", shopList);
            response.put("CommercialTypeList", commercialTypeList);
            response.put("ShopId", shopId);
            return ApiResponse.success(response);
        } catch (Exception e) {
            Map<String, Object> error = new java.util.HashMap<>();
            error.put("success", false);
            error.put("message", e.getMessage());
            return ApiResponse.success(error);
        }
    }

    /**
     * 获取商户列表V2
     *
     * @param mallId 商场ID
     * @param groupBy 分组方式（commercialType-业�，floor-楼层
     * @return 操作结果
     */
    @GetMapping("GetShopListV2")
    @Operation(summary = "获取商户列表V2")
    public ApiResponse<Map<String, Object>> getShopListV2(
            @RequestParam("mallId") Long mallId,
            @RequestParam(value = "groupBy", required = false) String groupBy) {
        try {
            // 使用标准版ShopRepository查询
            List<Shop> result = spShopRepository.findByMallIdAndStatus(mallId, 1);

            List<Map<String, Object>> data;
            if (groupBy == null || groupBy.isEmpty() || "commercialType".equalsIgnoreCase(groupBy)) {
                // 按业态分
                data = result.stream()
                        .collect(java.util.stream.Collectors.groupingBy(s -> s.getCommercialTypeID() != null ? s.getCommercialTypeID() : 0))
                        .entrySet().stream()
                        .map(entry -> {
                            Map<String, Object> group = new java.util.HashMap<>();
                            Shop first = entry.getValue().get(0);
                            group.put("ID", entry.getKey());
                            group.put("Name", first.getCommercialTypeName());
                            group.put("Shops", entry.getValue().stream()
                                    .map(s -> {
                                        Map<String, Object> shop = new java.util.HashMap<>();
                                        shop.put("ShopId", s.getId());
                                        shop.put("ShopName", s.getName());
                                        return shop;
                                    })
                                    .collect(java.util.stream.Collectors.toList()));
                            return group;
                        })
                        .collect(java.util.stream.Collectors.toList());
            } else {
                // 按楼层分
                data = result.stream()
                        .filter(s -> s.getShopFloorList() != null && !s.getShopFloorList().isEmpty())
                        .map(s -> {
                            ShopFloor floor = s.getShopFloorList().get(0);
                            Map<String, Object> map = new java.util.HashMap<>();
                            map.put("FloorId", floor.getFloorID() != null ? floor.getFloorID() : -100);
                            map.put("FloorName", floor.getFloorName() != null ? floor.getFloorName() : "");
                            map.put("ShopId", s.getId());
                            map.put("ShopName", s.getName());
                            return map;
                        })
                        .collect(java.util.stream.Collectors.groupingBy(m -> (Integer) m.get("FloorId")))
                        .entrySet().stream()
                        .sorted(java.util.Map.Entry.comparingByKey())
                        .map(entry -> {
                            Map<String, Object> group = new java.util.HashMap<>();
                            List<Map<String, Object>> list = entry.getValue();
                            group.put("ID", entry.getKey());
                            group.put("Name", list.get(0).get("FloorName"));
                            group.put("Shops", list.stream()
                                    .map(m -> {
                                        Map<String, Object> shop = new java.util.HashMap<>();
                                        shop.put("ShopId", m.get("ShopId"));
                                        shop.put("ShopName", m.get("ShopName"));
                                        return shop;
                                    })
                                    .collect(java.util.stream.Collectors.toList()));
                            return group;
                        })
                        .collect(java.util.stream.Collectors.toList());
            }

            Map<String, Object> response = new java.util.HashMap<>();
            response.put("success", true);
            response.put("data", data);
            return ApiResponse.success(response);
        } catch (Exception e) {
            Map<String, Object> error = new java.util.HashMap<>();
            error.put("success", false);
            error.put("data", new java.util.ArrayList<>());
            error.put("message", e.getMessage());
            return ApiResponse.success(error);
        }
    }

    /**
     * 获取楼层平面
     *
     * @param mallid 商场ID
     * @param floorid 楼层ID
     * @return SVG内容
     */
    @GetMapping("GetFloorPlanSVG")
    @Operation(summary = "获取楼层平面")
    public ApiResponse<GetFloorPlanSVGResponse> getFloorPlanSVG(
            @RequestParam("mallid") Long mallid,
            @RequestParam("floorid") Integer floorid) {
        MallFloorPlan floorPlan = mallFloorPlanRepo.findByMallIdAndFloorId(mallid, floorid);
        GetFloorPlanSVGResponse response = new GetFloorPlanSVGResponse();
        if (floorPlan != null && floorPlan.getSvg() != null) {
            response.setSvgContent(floorPlan.getSvg());
        } else {
            response.setSvgContent("");
        }
        return ApiResponse.success(response);
    }

    /**
     * 获取图片上传配置
     *
     * @return 图片上传配置
     */
    @PostMapping("GetPicUploadConfig")
    @Operation(summary = "获取图片上传配置")
    public ApiResponse<PicUploadConfig> getPicUploadConfig() {
        PicUploadConfig config = new PicUploadConfig();
        // 从配置文件或常量中获
        config.setUploadBasePath("/upload/");
        config.setDynamicImagePath("/dynamic/");
        return ApiResponse.success(config);
    }

    /**
     * 获取商户列表（Suggest Metronic
     *
     * @param mallId 商场ID
     * @param name 商户名称
     * @return 操作结果
     */
    @PostMapping("GetShopListForSuggest")
    @Operation(summary = "获取商户列表")
    public ApiResponse<Map<String, Object>> getShopListForSuggest(
            @RequestParam("mallId") Long mallId,
            @RequestParam(value = "name", required = false) String name) {
        List<Shop> shopList;
        if (name != null && !name.isEmpty()) {
            shopList = shopRepository.getShopByLikeName(mallId, name);
        } else {
            shopList = shopRepository.findByMallIDAndStatus(mallId, 1); // 正常状
        }

        List<Map<String, Object>> dataList = new java.util.ArrayList<>();
        if (shopList != null) {
            for (Shop shop : shopList) {
                Map<String, Object> item = new java.util.HashMap<>();
                item.put("ID", shop.getId());
                item.put("Name", shop.getName());
                item.put("Logo", shop.getLogo() != null ? shop.getLogo() : "");
                dataList.add(item);
            }
        }

        Map<String, Object> result = new java.util.HashMap<>();
        result.put("total", dataList.size());
        result.put("shops", dataList);
        return ApiResponse.success(result);
    }

    /**
     * 根据商场ID获取商户列表
     *
     * @param mallId 商场ID
     * @return 操作结果
     */
    @GetMapping("GetShopListByMall")
    @Operation(summary = "根据商场ID获取商户列表")
    public ApiResponse<ShopListByMallResponse> getShopListByMall(@RequestParam("MallId") Long mallId) {
        List<Shop> shopList = shopRepository.getShopListByMallId(mallId);
        int total = shopList != null ? shopList.size() : 0;
        
        ShopListByMallResponse response = new ShopListByMallResponse();
        response.setTotal(total);
        response.setShopList(ShopSimpleMapper.INSTANCE.toDtoList(shopList));
        
        return ApiResponse.success(response);
    }

    /**
     * 批量导入商户Logo或Photo
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param uploadImgType 上传图片类型0-Logo1-Photo
     * @return 操作结果
     */
    @PostMapping("UploadShopLogoOrPhoto")
    @Operation(summary = "批量导入商户Logo或Photo")
    public ApiResponse<UploadExcelResult> uploadShopLogoOrPhoto(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "userID",required = false) Long userID,
            @RequestParam("uploadImgType") Integer uploadImgType,
            @RequestParam("Filedata") MultipartFile filedata) {
        // 创建临时目录
        String tempDir = System.getProperty("java.io.tmpdir");
        String timestamp = LocalDateTime.now().toString().replace(":", "-").replace(".", "-") + "-" + (int)(Math.random() * 99);
        String unzipDir = tempDir + File.separator + timestamp;

        try {
            // 校验登录状态
//            Long currentUserId = getCurrentUserId();
//            if (userID == null || !Objects.equals(currentUserId, userID)) {
//                return ApiResponse.fail("用户未登录");
//            }

            // 校验商场状态
            Mall mall = mallRepository.findById(mallID);
            if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.fail("商场已被冻结无法进行此操作");
            }

            if (filedata == null || filedata.isEmpty()) {
                return ApiResponse.fail("请选择要上传的ZIP文件");
            }

            String originalFilename = filedata.getOriginalFilename();
            if (!originalFilename.toLowerCase().endsWith(".zip")) {
                return ApiResponse.fail("请上传ZIP格式的压缩文件");
            }

            // 创建临时目录
            new File(unzipDir).mkdirs();

            // 解压ZIP文件（直接从输入流读取，不保存到临时文件）
            List<File> extractedFiles = unzip(filedata.getInputStream(), unzipDir);

            if (extractedFiles.isEmpty()) {
                return ApiResponse.fail("ZIP文件中未找到图片文件");
            }

            // 验证图片尺寸
            int expectedWidth = (uploadImgType == 0) ? 200 : 750;
            int expectedHeight = (uploadImgType == 0) ? 200 : 564;
            List<String> invalidSizeFiles = new ArrayList<>();
            List<File> validImageFiles = new ArrayList<>();

            for (File file : extractedFiles) {
                if (FileUploadUtil.isImageFile(file.getName())) {
                    try {
                        if (!FileUploadUtil.validateImageDimensions(file, expectedWidth, expectedHeight)) {
                            invalidSizeFiles.add(file.getName());
                        } else {
                            validImageFiles.add(file);
                        }
                    } catch (Exception e) {
                        invalidSizeFiles.add(file.getName() + "(读取失败)");
                    }
                }
            }

            // 图片大小不合适
            if (!invalidSizeFiles.isEmpty()) {
                String imgType = (uploadImgType == 0) ? "Logo" : "Photo";
                String sizeStr = (uploadImgType == 0) ? "200像素*200像素" : "750像素*564像素";
                return ApiResponse.fail(String.join(",", invalidSizeFiles) + "这些" + imgType + "图片尺寸不符合" + sizeStr);
            }

            // 图片无法完全匹配商场编号
            List<String> noExistPic = new ArrayList<>();
            List<File> matchedFiles = new ArrayList<>();

            for (File file : validImageFiles) {
                // 从文件名中提取商户编号（文件名就是shopId）
                String fileNameWithoutExt = file.getName().substring(0, file.getName().lastIndexOf("."));
                Long shopId;
                try {
                    shopId = Long.parseLong(fileNameWithoutExt);
                } catch (NumberFormatException e) {
                    noExistPic.add(file.getName());
                    continue;
                }

                // 校验商户是否存在且属于该商场
                Shop shop = shopRepository.findByIdAndMallIdAndStatusNot(shopId, mallID, Status.Deleted);
                if (shop == null) {
                    noExistPic.add(file.getName());
                } else {
                    matchedFiles.add(file);
                }
            }

            // 图片无法完全匹配商场编号
            if (!noExistPic.isEmpty()) {
                return ApiResponse.fail(String.join(",", noExistPic) + "这些图片无法匹配商场编号");
            }

            // 上传图片并更新商户
            int successCount = 0;
            StringBuilder failMsg = new StringBuilder();
            for (File file : matchedFiles) {
                // 上传到图片服务器（传入文件路径）
                String imageUrl = ossService.getUploadUrl( "sp_mall", file.getAbsolutePath());
                if (imageUrl == null || imageUrl.isEmpty()) {
                    failMsg.append(file.getName()).append("图片上传失败</br>");
                    continue;
                }

                // 从文件名中提取商户编号
                String fileNameWithoutExt = file.getName().substring(0, file.getName().lastIndexOf("."));
                Long shopId = Long.parseLong(fileNameWithoutExt);

                // 更新商户的Logo或Photo
                Shop shop = shopRepository.findByIdAndMallIdAndStatusNot(shopId, mallID, Status.Deleted);
                if (shop != null) {
                    if (uploadImgType == 0) {
                        shop.setLogo(imageUrl);
                    } else {
                        shop.setPhoto(imageUrl);
                    }
                    shop.setUpdateTime(LocalDateTime.now());
                    shopRepository.save(shop);
                    successCount++;
                } else {
                    failMsg.append(file.getName()).append("匹配不到商户</br>");
                }
            }

            // 至少有部分图片导入成功：m=1，由 d.err 区分全部成功/部分成功
            if (successCount > 0) {
                UploadExcelResult result = new UploadExcelResult();
                if (failMsg.length() > 0) {
                    result.setSuccess(false);
                    result.setErr(failMsg.toString());
                } else {
                    result.setSuccess(true);
                    result.setErr("");
                }
                return ApiResponse.success(result);
            }
            // 没有任何图片被导入：m=0，错误信息放入 e
            return ApiResponse.fail("更新失败，没有商户图片被导入</br>" + failMsg.toString());

        } catch (Exception e) {
            return ApiResponse.fail("处理失败" + e.getMessage());
        } finally {
            // 清理临时目录
            deleteDirectory(new File(unzipDir));
        }
    }

    /**
     * 从输入流解压ZIP文件
     *
     * @param inputStream ZIP文件输入流
     * @param destDir 解压目标目录
     * @return 解压后的文件列表
     */
    private List<File> unzip(java.io.InputStream inputStream, String destDir) throws IOException {
        List<File> extractedFiles = new ArrayList<>();
        java.util.zip.ZipInputStream zipIn = new java.util.zip.ZipInputStream(inputStream);
        java.util.zip.ZipEntry entry;

        while ((entry = zipIn.getNextEntry()) != null) {
            String fileName = entry.getName();
            // 跳过目录
            if (!entry.isDirectory() && FileUploadUtil.isImageFile(fileName)) {
                File file = new File(destDir, fileName);
                // 确保文件名只取最后一级（去掉可能的路劲前缀）
                String simpleName = fileName.contains("/")
                    ? fileName.substring(fileName.lastIndexOf("/") + 1)
                    : fileName;
                File outFile = new File(destDir, simpleName);

                try (java.io.FileOutputStream fos = new java.io.FileOutputStream(outFile)) {
                    byte[] buffer = new byte[2048];
                    int len;
                    while ((len = zipIn.read(buffer)) > 0) {
                        fos.write(buffer, 0, len);
                    }
                }
                extractedFiles.add(outFile);
            }
            zipIn.closeEntry();
        }
        zipIn.close();
        return extractedFiles;
    }

    private void deleteDirectory(File directory) {
        if (directory.isDirectory()) {
            File[] files = directory.listFiles();
            if (files != null) {
                for (File file : files) {
                    deleteDirectory(file);
                }
            }
        }
        directory.delete();
    }

    /**
     * 上传Excel并导入商户数
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @return 操作结果
     */
    @PostMapping("UploadExcelShop")
    @Operation(summary = "上传Excel并导入商户")
    public ApiResponse<UploadExcelResult> uploadExcelShop(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "userID", required = false) Long userID,
            @RequestParam("Filedata") MultipartFile filedata) {
        // 校验商场状态
        Mall mall = mallRepository.findById(mallID);
        if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
            return ApiResponse.fail("商场不存在或已被冻结，无法进行此操作");
        }

        if (filedata == null || filedata.isEmpty()) {
            return ApiResponse.fail("请选择要上传的Excel文件");
        }

        String originalFilename = filedata.getOriginalFilename();
        if (originalFilename == null ||
            (!originalFilename.toLowerCase().endsWith(".xls") && !originalFilename.toLowerCase().endsWith(".xlsx"))) {
            return ApiResponse.fail("请上传Excel文件(.xls或.xlsx格式)");
        }

        try {
            // 使用EasyExcel读取Excel（直接从输入流读取，不需要临时文件）
            List<ShopExcelImportDto> importList = EasyExcel.read(filedata.getInputStream())
                    .sheet("商户")
                    .headRowNumber(2)
                    .head(ShopExcelImportDto.class)
                    .doReadSync();

            if (importList == null || importList.isEmpty()) {
                return ApiResponse.fail("Excel文件中没有找到商户数据");
            }

            // 获取业态列表
            List<MallCategory> categoryList = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(mallID, 0, Status.Normal.getCode());
            List<MallCategory> subCategoryList = mallCategoryRepo.findsubCategoryListByMallIDAndParentIDAndStatus(mallID);

            if (categoryList == null || categoryList.isEmpty()) {
                return ApiResponse.fail("请先添加一级业态");
            }

            // 处理每一行数据
            int successCount = 0;
            int failCount = 0;
            StringBuilder errorMsg = new StringBuilder();
            List<Shop> shopList = new ArrayList<>();

            LocalDateTime now = LocalDateTime.now();
            Long currentUserId = getCurrentUserId();
            String currentUserName = getCurrentUserName();
            // 用于存储每个商户的核销口令（key为商户名称）
            Map<String, String> passwordForVerifyMap = new HashMap<>();

            for (int i = 0; i < importList.size(); i++) {
                ShopExcelImportDto dto = importList.get(i);
                int rowNum = i + 2; // Excel行号从2开始（1行是表头）

                StringBuilder rowError = new StringBuilder();
                Shop shop = new Shop();
                shop.setMallID(mallID);
                shop.setCreateTime(now);
                shop.setCreatorID(currentUserId);
                shop.setCreator(currentUserName);
                shop.setUpdateTime(now);
                shop.setUpdatorID(currentUserId);
                shop.setUpdator(currentUserName);

                // 校验商户类型
                if (isEmpty(dto.getShopType())) {
                    rowError.append(String.format("第%d行的商户类型没填<br>", rowNum));
                } else {
                    Integer shopType = parseShopType(dto.getShopType());
                    if (shopType == null) {
                        rowError.append(String.format("第%d行的商户类型填的内容不能识别<br>", rowNum));
                    } else {
                        shop.setShopType(shopType);
                    }
                }

                // 校验商户名称
                if (isEmpty(dto.getName())) {
                    rowError.append(String.format("第%d行的商户名称没填<br>", rowNum));
                } else {
                    String shopName = dto.getName().trim();
                    if (shopName.length() > 50) {
                        rowError.append(String.format("第%d行的商户名称长度不能超过50个字符<br>", rowNum));
                    } else {
                        shop.setName(shopName);
                    }
                }

                // 校验商户别名
                if (!isEmpty(dto.getSecondaryName())) {
                    String secondaryName = dto.getSecondaryName().trim();
                    if (secondaryName.length() > 50) {
                        rowError.append(String.format("第%d行的商户别名长度不能超过50个字符<br>", rowNum));
                    } else {
                        shop.setSecondaryName(secondaryName);
                    }
                }

                // 设置拼音
                if (!isEmpty(shop.getName())) {
                    try {
                        shop.setPinYin(PinyinUtil.getPinyin(shop.getName()));
                    } catch (Exception e) {
                        shop.setPinYin("");
                    }
                }

                // 校验业态
                if (isEmpty(dto.getCommercialTypeName())) {
                    rowError.append(String.format("第%d行的商家一级业态没填<br>", rowNum));
                }
                if (isEmpty(dto.getSubCommercialTypeName())) {
                    rowError.append(String.format("第%d行的商家二级业态没填<br>", rowNum));
                }

                if (!isEmpty(dto.getCommercialTypeName())) {
                    MallCategory category = categoryList.stream()
                            .filter(c -> c.getName().equals(dto.getCommercialTypeName()))
                            .findFirst().orElse(null);
                    if (category == null) {
                        rowError.append(String.format("第%d行的填的商家一级业态无法在数据库中找到对应的业态<br>", rowNum));
                    } else {
                        shop.setCommercialTypeID(category.getCode());
                        shop.setCommercialTypeName(category.getName());

                        // 校验二级业态
                        if (!isEmpty(dto.getSubCommercialTypeName())) {
                            if (subCategoryList == null || subCategoryList.isEmpty()) {
                                rowError.append(String.format("请先添加二级业态<br>", rowNum));
                            } else {
                                MallCategory subCategory = subCategoryList.stream()
                                        .filter(c -> c.getName().equals(dto.getSubCommercialTypeName()) && c.getParentID().equals(category.getCode()))
                                        .findFirst().orElse(null);
                                if (subCategory == null) {
                                    rowError.append(String.format("第%d行的填的商家二级业态无法在数据库中找到对应的业态<br>", rowNum));
                                } else {
                                    shop.setSubCommercialTypeID(subCategory.getCode());
                                    shop.setSubCommercialTypeName(subCategory.getName());
                                }
                            }
                        }
                    }
                }

                // 校验人均消费
                if (dto.getPerCost() != null) {
                    shop.setPerCost(dto.getPerCost().doubleValue());
                }

                // 校验营业状态
                if (isEmpty(dto.getOpStatus())) {
                    rowError.append(String.format("第%d行的营业状态没填或没选<br>", rowNum));
                } else {
                    Integer opStatus = parseOpStatus(dto.getOpStatus());
                    if (opStatus == null) {
                        rowError.append(String.format("第%d行的营业状态填的内容不能识别<br>", rowNum));
                    } else {
                        shop.setOpStatus(opStatus);
                    }
                }

                // 校验营业时间
                if (!isEmpty(dto.getBusinessHours())) {
                    String businessHours = dto.getBusinessHours();
                    if (businessHours.length() > 100) {
                        rowError.append(String.format("第%d行的营业时间字符串不能超过100<br>", rowNum));
                    } else {
                        shop.setBusinessHours(businessHours);
                    }
                }

                // 设置简介
                shop.setDesc(dto.getDesc());

                // 校验电话列表
                if (!isEmpty(dto.getTelphoneList())) {
                    List<TelPhone> telphoneList = parseTelPhoneList(dto.getTelphoneList());
                    shop.setTelphoneList(telphoneList);
                }

                // 校验卡优惠
                if (!isEmpty(dto.getPromotionInfo())) {
                    String promotionInfo = dto.getPromotionInfo();
                    if (promotionInfo.length() > 200) {
                        rowError.append(String.format("第%d行的商户卡优惠长度不能超过200个字符<br>", rowNum));
                    } else {
                        shop.setPromotionInfo(promotionInfo);
                    }
                }

                // 校验自定义编号
                if (!isEmpty(dto.getShopCode())) {
                    String shopCode = dto.getShopCode();
                    if (shopCode.length() > 50) {
                        rowError.append(String.format("第%d行的自定义编号长度不能超过50个字符<br>", rowNum));
                    } else {
                        shop.setShopCode(shopCode);
                    }
                }

                // 校验地址
                if (!isEmpty(dto.getAddress())) {
                    String address = dto.getAddress();
                    if (address.length() > 50) {
                        rowError.append(String.format("第%d行的地址长度不能超过50个字符<br>", rowNum));
                    } else {
                        shop.setAddress(address);
                    }
                }

                // 校验快速查询号
                if (!isEmpty(dto.getSearchNum())) {
                    String searchNum = dto.getSearchNum();
                    if (searchNum.length() > 50) {
                        rowError.append(String.format("第%d行的快速查询号长度不能超过50个字符<br>", rowNum));
                    } else {
                        shop.setSearchNum(searchNum);
                    }
                }

                // 校验营业面积
                if (dto.getArea() != null) {
                    shop.setArea(dto.getArea());
                }

                // 校验标签列表
                if (!isEmpty(dto.getTagList())) {
                    List<String> tagList = Arrays.asList(dto.getTagList().split("/"));
                    shop.setTagList(tagList);
                }

                // 校验角标
                if (!isEmpty(dto.getCorner())) {
                    String corner = dto.getCorner();
                    if (corner.length() > 3) {
                        rowError.append(String.format("第%d行的角标长度不能超过3个字符<br>", rowNum));
                    } else {
                        shop.setCorner(corner);
                    }
                }

                // 校验角标颜色
                if (!isEmpty(dto.getCornerColor())) {
                    String cornerColor = dto.getCornerColor();
                    if (cornerColor.length() != 7) {
                        rowError.append(String.format("第%d行的角标颜色格式不正确<br>", rowNum));
                    } else {
                        shop.setConerColor(cornerColor);
                    }
                }

                // 校验点赞数
                if (dto.getPraiseSum() != null) {
                    shop.setPraiseSum(dto.getPraiseSum());
                }

                // 校验排序权重
                if (dto.getRank() != null) {
                    shop.setRank(dto.getRank());
                }

                // 校验主数据ID
                if (dto.getMainID() != null) {
                    shop.setMainID(String.valueOf(dto.getMainID()));
                }

                // 校验核销口令
                String passwordForVerify = null;
                if (!isEmpty(dto.getPasswordForVerify())) {
                    String pwd = dto.getPasswordForVerify();
                    if (pwd.length() > 12) {
                        rowError.append(String.format("第%d行的核销口令长度不能超过12个字符<br>", rowNum));
                    } else {
                        passwordForVerify = pwd;
                    }
                }

                // 暂存核销口令到Map中
                if (!isEmpty(passwordForVerify)) {
                    passwordForVerifyMap.put(dto.getName().trim(), passwordForVerify);
                }

                // 校验优惠结束时间
                if (!isEmpty(dto.getPromotionEndTime())) {
                    try {
                        LocalDateTime promotionEndTime = ShopPromotionDateParser.parse(dto.getPromotionEndTime());
                        shop.setPromotionEndTime(promotionEndTime);
                    } catch (Exception e) {
                        rowError.append(String.format("第%d行的填的卡优惠结束时间格式不正确<br>", rowNum));
                    }
                }

                if (rowError.length() > 0) {
                    errorMsg.append(rowError);
                    failCount++;
                    continue;
                }

                shop.setStatus(Status.Normal.getCode());
                shopList.add(shop);
            }

            if (shopList.isEmpty()) {
                return ApiResponse.fail("没有可导入的商户数据<br>错误信息：<br>" + errorMsg.toString());
            }

            // 第二阶段：插入或更新商户
            for (Shop item : shopList) {
                StringBuilder rowError = new StringBuilder();

                // 检查商户是否已存在
                Query existQuery = new Query(
                        Criteria.where("MallID").is(item.getMallID())
                                .and("Name").is(item.getName())
                                .and("Status").ne(Status.Deleted.getCode())
                );
                Shop existShop = shopRepository.getMongoTemplate().findOne(existQuery, Shop.class);

                // 校验快速查询号唯一性
                if (!isEmpty(item.getSearchNum())) {
                    Shop existBySearchNum = shopRepository.findByMallIdAndSearchNumAndStatusNot(item.getMallID(), item.getSearchNum(), Status.Deleted);
                    if (existBySearchNum != null && (existShop == null || !existBySearchNum.getId().equals(existShop.getId()))) {
                        rowError.append(String.format("商户\"%s\"的快速查询号已存在<br>", item.getName()));
                        errorMsg.append(rowError);
                        failCount++;
                        continue;
                    }
                }

                // 校验核销口令唯一性
                String passwordForVerify = passwordForVerifyMap.get(item.getName());
                if (!isEmpty(passwordForVerify)) {
                    ShopConfig existByPwd = shopConfigRepo.findByMallIdAndPasswordForVerifyAndShopIdNotAndStatusNot(
                            item.getMallID(), passwordForVerify,
                            existShop != null ? existShop.getId() : -1L, Status.Deleted);
                    if (existByPwd != null) {
                        rowError.append(String.format("商户\"%s\"的核销口令已存在<br>", item.getName()));
                        errorMsg.append(rowError);
                        failCount++;
                        continue;
                    }
                }

                if (existShop == null) {
                    // 新增
                    shopRepository.insert(item);

                    // 处理核销口令
                    if (!isEmpty(passwordForVerify)) {
                        ShopConfig shopConfig = new ShopConfig();
                        shopConfig.setMallID(item.getMallID());
                        shopConfig.setShopID(item.getId());
                        shopConfig.setPasswordForVerify(passwordForVerify);
                        shopConfig.setStatus(Status.Normal.getCode());
                        shopConfig.setCreateTime(now);
                        shopConfig.setCreator(currentUserName);
                        shopConfig.setCreatorID(currentUserId);
                        shopConfig.setUpdateTime(now);
                        shopConfig.setUpdator(currentUserName);
                        shopConfig.setUpdatorID(currentUserId);
                        shopConfigRepo.insert(shopConfig);
                    }
                } else {
                    // 更新
                    existShop.setName(item.getName());
                    existShop.setShopType(item.getShopType());
                    existShop.setPinYin(item.getPinYin());
                    existShop.setSecondaryName(item.getSecondaryName());
                    existShop.setCommercialTypeID(item.getCommercialTypeID());
                    existShop.setCommercialTypeName(item.getCommercialTypeName());
                    existShop.setSubCommercialTypeID(item.getSubCommercialTypeID());
                    existShop.setSubCommercialTypeName(item.getSubCommercialTypeName());
                    existShop.setOpStatus(item.getOpStatus());
                    existShop.setPerCost(item.getPerCost());
                    existShop.setTelphoneList(item.getTelphoneList());
                    existShop.setDesc(item.getDesc());
                    existShop.setShopCode(item.getShopCode());
                    existShop.setSearchNum(item.getSearchNum());
                    existShop.setAddress(item.getAddress());
                    existShop.setArea(item.getArea());
                    existShop.setTagList(item.getTagList());
                    existShop.setCorner(item.getCorner());
                    existShop.setConerColor(item.getConerColor());
                    existShop.setPraiseSum(item.getPraiseSum());
                    existShop.setRank(item.getRank());
                    existShop.setMainID(item.getMainID());
                    existShop.setPromotionInfo(item.getPromotionInfo());
                    existShop.setPromotionEndTime(item.getPromotionEndTime());
                    existShop.setBusinessHours(item.getBusinessHours());
                    existShop.setUpdateTime(now);
                    existShop.setUpdator(currentUserName);
                    existShop.setUpdatorID(currentUserId);
                    shopRepository.update(existShop);

                    // 处理核销口令
                    if (!isEmpty(passwordForVerify)) {
                        ShopConfig existConfig = shopConfigRepo.findByMallIdAndShopIdAndStatusNot(item.getMallID(), existShop.getId(), Status.Deleted);
                        if (existConfig == null) {
                            ShopConfig shopConfig = new ShopConfig();
                            shopConfig.setMallID(item.getMallID());
                            shopConfig.setShopID(existShop.getId());
                            shopConfig.setPasswordForVerify(passwordForVerify);
                            shopConfig.setStatus(Status.Normal.getCode());
                            shopConfig.setCreateTime(now);
                            shopConfig.setCreator(currentUserName);
                            shopConfig.setCreatorID(currentUserId);
                            shopConfig.setUpdateTime(now);
                            shopConfig.setUpdator(currentUserName);
                            shopConfig.setUpdatorID(currentUserId);
                            shopConfigRepo.insert(shopConfig);
                        } else {
                            existConfig.setPasswordForVerify(passwordForVerify);
                            existConfig.setUpdateTime(now);
                            existConfig.setUpdator(currentUserName);
                            existConfig.setUpdatorID(currentUserId);
                            shopConfigRepo.update(existConfig);
                        }
                    }
                }
                successCount++;
            }

            // 至少有部分商户导入成功：m=1，由 d.err 区分全部成功/部分成功
            if (successCount > 0) {
                UploadExcelResult result = new UploadExcelResult();
                if (failCount > 0) {
                    result.setSuccess(false);
                    result.setErr(errorMsg.toString());
                } else {
                    result.setSuccess(true);
                    result.setErr("");
                }
                return ApiResponse.success(result);
            }
            // 没有任何商户被导入：m=0，错误信息放入 e
            return ApiResponse.fail("更新失败，没有商户被导入<br>" + errorMsg.toString());

        } catch (Exception e) {
            return ApiResponse.fail("Excel解析失败，请检查文件格式是否正确");
        }
    }

    private boolean isEmpty(String str) {
        return str == null || str.trim().isEmpty();
    }

    private Integer parseShopType(String shopTypeStr) {
        if (shopTypeStr == null) return null;
        shopTypeStr = shopTypeStr.trim();
        for (ShopType type : ShopType.values()) {
            if (type.getDesc().equals(shopTypeStr) || type.name().equalsIgnoreCase(shopTypeStr)) {
                return type.getCode();
            }
        }
        return null;
    }

    private Integer parseOpStatus(String opStatusStr) {
        if (opStatusStr == null) return null;
        opStatusStr = opStatusStr.trim();
        for (OperatingStatus status : OperatingStatus.values()) {
            if (status.getDesc().equals(opStatusStr) || status.name().equalsIgnoreCase(opStatusStr)) {
                return status.getCode();
            }
        }
        return null;
    }

    private List<TelPhone> parseTelPhoneList(String telphoneStr) {
        List<TelPhone> telphoneList = new ArrayList<>();
        if (isEmpty(telphoneStr)) {
            return telphoneList;
        }
        String[] telArr = telphoneStr.split("/");
        for (String tel : telArr) {
            TelPhone telPhone = new TelPhone();
            if (!tel.contains("：") && !tel.contains(":")) {
                telPhone.setPhone(tel.trim());
            } else {
                String[] parts = tel.contains("：") ? tel.split("：") : tel.split(":");
                telPhone.setPhoneRemark(parts[0].trim());
                telPhone.setPhone(parts.length > 1 ? parts[1].trim() : "");
            }
            telphoneList.add(telPhone);
        }
        return telphoneList;
    }

    private MallCategory findCategoryByName(List<MallCategory> categoryList, String name) {
        for (MallCategory category : categoryList) {
            if (category.getName().equals(name.trim())) {
                return category;
            }
        }
        return null;
    }

    /**
     * 上传图标
     *
     * @param mallID 商场ID
     * @param filedata 文件数据
     * @return 操作结果
     */
    @PostMapping("UploadIcon")
    @Operation(summary = "上传图标")
    public ApiResponse<String> uploadIcon(
            @RequestParam("mallID") Long mallID,
            @RequestParam("filedata") MultipartFile filedata) {
        try {
            if (filedata == null || filedata.isEmpty()) {
                return ApiResponse.fail("请�择要上传的文件");
            }

            // 查文件类
            String originalFilename = filedata.getOriginalFilename();
            if (!FileUploadUtil.isImageFile(originalFilename)) {
                return ApiResponse.fail("请上传图片文件（支持jpg、jpeg、png、gif、bmp、webp格式");
            }

            // 保存临时文件
            String tempDir = System.getProperty("java.io.tmpdir");
            String tempPath = FileUploadUtil.saveFile(filedata, tempDir, "icon_temp");
            File tempFile = new File(tempPath);

            try {
                // 上传到图片服务器（这里模拟上传过程）
                // 实际项目中应该调用图片服务器上传接口
                String uploadUrl = "/upload/icon/";
                String fileName = UUID.randomUUID().toString().replace("-", "") + 
                    FileUploadUtil.getFileExtension(originalFilename);
                String iconUrl = uploadUrl + fileName;

                // 保存到Icon
                Icon icon = new Icon();
                icon.setMallID(mallID);
                icon.setName(originalFilename);
                icon.setIconURL(iconUrl);
                icon.setStatus(1);
                icon.setCreateTime(LocalDateTime.now());
                icon.setCreatorID(getCurrentUserId());
                icon.setCreator("admin"); // 化处理，实际应该从用户信息中获取
                iconRepo.save(icon);

                // 删除临时文件
                FileUploadUtil.deleteFile(tempPath);

                return ApiResponse.success(iconUrl);
            } catch (Exception e) {
                FileUploadUtil.deleteFile(tempPath);
                return ApiResponse.fail("上传失败" + e.getMessage());
            }
        } catch (Exception e) {
            return ApiResponse.fail("上传失败" + e.getMessage());
        }
    }

    /**
     * 获取团购分类列表
     *
     * @param mallID 商场ID
     * @return 分类列表
     */
    @PostMapping("GetTuanCategoryList")
    @Operation(summary = "获取团购分类列表")
    public ApiResponse<List<CategoryModel>> getTuanCategoryList(@RequestParam("mallID") Long mallID) {
        GetCategorysRequest request = new GetCategorysRequest();
        request.setMallID(mallID);
        return ApiResponse.success(tuanClient.getCategorys(request).data);
    }

    /**
     * 获取上传文件内容
     *
     * @param filedata 文件数据
     * @return 文件内容
     */
    @PostMapping("GetUploadFileContent")
    @Operation(summary = "获取上传文件内容")
    public ApiResponse<byte[]> getUploadFileContent(@RequestParam("filedata") MultipartFile filedata) {
        try {
            return ApiResponse.success(filedata.getBytes());
        } catch (Exception e) {
            return ApiResponse.fail("读取文件失败");
        }
    }

    /**
     * 上传Excel并导入业态数
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @param level 级别1-级业态，2-二级业�）
     * @return 操作结果
     */
    @PostMapping("UploadExcelCategory")
    @Operation(summary = "上传Excel并导入业态数")
    public ApiResponse<UploadExcelResult> uploadExcelCategory(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "userID",required = false) Long userID,
            @RequestParam("level") Integer level,
            @RequestParam("Filedata") MultipartFile filedata) {
        // 校验level参数
        if (level == null || (level != 1 && level != 2)) {
            return ApiResponse.fail("level参数错误，必须为1或2");
        }

        // 校验商场状态
        Mall mall = mallRepository.findById(mallID);
        if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
            return ApiResponse.fail("商场不存在或已被冻结，无法进行此操作");
        }

        if (filedata == null || filedata.isEmpty()) {
            return ApiResponse.fail("请选择要上传的Excel文件");
        }

        String originalFilename = filedata.getOriginalFilename();
        if (originalFilename == null ||
            (!originalFilename.toLowerCase().endsWith(".xls") && !originalFilename.toLowerCase().endsWith(".xlsx"))) {
            return ApiResponse.fail("请上传Excel文件(.xls或.xlsx格式)");
        }

        try {
            List<?> dataList;
            if (level == 1) {
                dataList = EasyExcel.read(filedata.getInputStream())
                        .head(MallCategoryExcelImportDto.class)
                        .headRowNumber(2)
                        .sheet()
                        .doReadSync();
            } else {
                dataList = EasyExcel.read(filedata.getInputStream())
                        .head(MallCategorySubExcelImportDto.class)
                        .headRowNumber(2)
                        .sheet()
                        .doReadSync();
            }

            if (dataList == null || dataList.isEmpty()) {
                return ApiResponse.fail("Excel文件中没有找到业态数据");
            }

            int successCount = 0;
            int failCount = 0;
            StringBuilder errorMsg = new StringBuilder();

            LocalDateTime now = LocalDateTime.now();
            Integer normalStatus = Status.Normal.getCode();
            Long currentUserId = getCurrentUserId();
            String currentUserName = getCurrentUserName();

            for (int i = 0; i < dataList.size(); i++) {
                Object rowData = dataList.get(i);
                int rowNum = i + 2;

                StringBuilder rowError = new StringBuilder();
                MallCategory category = new MallCategory();
                category.setMallID(mallID);
                category.setStatus(normalStatus);
                category.setCreateTime(now);
                category.setCreatorID(currentUserId);
                category.setCreator(currentUserName);
                category.setUpdateTime(now);
                category.setUpdatorID(currentUserId);
                category.setUpdator(currentUserName);

                if (level == 1) {
                    MallCategoryExcelImportDto dto = (MallCategoryExcelImportDto) rowData;

                    // 校验名称
                    if (isEmpty(dto.getName())) {
                        rowError.append(String.format("第%d行的业态名称没填<br>", rowNum));
                    } else {
                        String categoryName = dto.getName().trim();
                        if (categoryName.length() > 20) {
                            rowError.append(String.format("第%d行的业态名称长度不能超过20个字符<br>", rowNum));
                        } else {
                            category.setName(categoryName);
                        }
                    }

                    // 校验颜色格式
                    if (!isEmpty(dto.getColor())) {
                        String color = dto.getColor().trim();
                        if (color.length() != 7) {
                            rowError.append(String.format("第%d行的地图显示颜色格式不正确<br>", rowNum));
                        } else {
                            category.setColor(color);
                        }
                    }

                    // 校验排序权重
                    if (dto.getOrder() != null) {
                        if (dto.getOrder() < 0) {
                            rowError.append(String.format("第%d行的排序权重不能小于0<br>", rowNum));
                        } else {
                            category.setOrder(dto.getOrder());
                        }
                    }

                    if (rowError.length() > 0) {
                        errorMsg.append(rowError);
                        failCount++;
                        continue;
                    }

                    category.setLevel(1);
                    category.setParentID(0);

                    // 检查是否已存在，存在则更新
                    MallCategory existCategory = mallCategoryRepo.getByMallIDAndNameAndLevelAndStatusNot(
                            mallID, category.getName(), 1, Status.Deleted.getCode());
                    if (existCategory != null) {
                        existCategory.setColor(category.getColor());
                        existCategory.setOrder(category.getOrder());
                        existCategory.setUpdateTime(now);
                        existCategory.setUpdatorID(currentUserId);
                        existCategory.setUpdator(currentUserName);
                        mallCategoryRepo.update(existCategory);
                    } else {
                        // 计算自增Code
                        MallCategory maxCate = mallCategoryRepo.getTopByMallIDAndStatusNotOrderByCodeDesc(mallID, Status.Deleted.getCode());
                        long def = (maxCate != null ? maxCate.getCode() : 0) + 20;
                        Long code = autoIncrementedRepo.getIncValue(mallID, "MallCategory", "ParentCode", 20, def);
                        category.setCode(code.intValue());
                        mallCategoryRepo.insert(category);
                    }
                    successCount++;

                } else {
                    MallCategorySubExcelImportDto dto = (MallCategorySubExcelImportDto) rowData;

                    // 校验名称
                    if (isEmpty(dto.getName())) {
                        rowError.append(String.format("第%d行的业态名称没填<br>", rowNum));
                    } else {
                        String categoryName = dto.getName().trim();
                        if (categoryName.length() > 20) {
                            rowError.append(String.format("第%d行的业态名称长度不能超过20个字符<br>", rowNum));
                        } else {
                            category.setName(categoryName);
                        }
                    }

                    // 校验父业态
                    Integer parentCode = null;
                    if (isEmpty(dto.getParentName())) {
                        rowError.append(String.format("第%d行的父业态名称没填<br>", rowNum));
                    } else {
                        String parentName = dto.getParentName().trim();
                        MallCategory parentCategory = mallCategoryRepo.getByMallIDAndNameAndLevelAndStatusNot(
                                mallID, parentName, 1, Status.Deleted.getCode());
                        if (parentCategory == null) {
                            rowError.append(String.format("父业态\"" + parentName + "\"不存在<br>", rowNum));
                        } else {
                            parentCode = parentCategory.getCode();
                        }
                    }

                    // 校验排序权重
                    if (dto.getOrder() != null) {
                        if (dto.getOrder() < 0) {
                            rowError.append(String.format("第%d行的排序权重不能小于0<br>", rowNum));
                        } else {
                            category.setOrder(dto.getOrder());
                        }
                    }

                    if (rowError.length() > 0) {
                        errorMsg.append(rowError);
                        failCount++;
                        continue;
                    }

                    category.setLevel(2);
                    category.setParentID(parentCode);

                    // 检查是否已存在，存在则更新
                    MallCategory existCategory = mallCategoryRepo.getByMallIDAndParentIDAndNameAndStatusNot(
                            mallID, parentCode, category.getName(), Status.Deleted.getCode());
                    if (existCategory != null) {
                        existCategory.setName(category.getName());
                        existCategory.setOrder(category.getOrder());
                        existCategory.setUpdateTime(now);
                        existCategory.setUpdatorID(currentUserId);
                        existCategory.setUpdator(currentUserName);
                        mallCategoryRepo.update(existCategory);
                    } else {
                        // 计算自增Code
                        MallCategory maxCate = mallCategoryRepo.getTopByMallIDAndStatusNotOrderByCodeDesc(mallID, Status.Deleted.getCode());
                        long def = (maxCate != null ? maxCate.getCode() : 0) + 1;
                        Long code = autoIncrementedRepo.getIncValue(mallID, "MallCategory", "ChildCode", 1, def);
                        category.setCode(code.intValue());
                        mallCategoryRepo.insert(category);
                    }
                    successCount++;
                }
            }

            // 至少有部分业态导入成功：m=1，由 d.err 区分全部成功/部分成功
            if (successCount > 0) {
                UploadExcelResult result = new UploadExcelResult();
                if (failCount > 0) {
                    result.setSuccess(false);
                    result.setErr(errorMsg.toString());
                } else {
                    result.setSuccess(true);
                    result.setErr("");
                }
                return ApiResponse.success(result);
            }
            // 没有任何业态被导入：m=0，错误信息放入 e
            return ApiResponse.fail("更新失败，没有业态被导入<br>" + errorMsg.toString());

        } catch (Exception e) {
            return ApiResponse.fail("Excel解析失败，请检查文件格式是否正确");
        }
    }

    @PostMapping("UploadMallCategoryIcon")
    @Operation(summary = "上传业态图标")
    public ApiResponse<UploadExcelResult> uploadMallCategoryIcon(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "userID", required = false) Long userID,
            @RequestParam("Filedata") MultipartFile filedata) {
        // 创建临时目录
        String tempDir = System.getProperty("java.io.tmpdir");
        String timestamp = LocalDateTime.now().toString().replace(":", "-").replace(".", "-") + "-" + (int)(Math.random() * 99);
        String unzipDir = tempDir + File.separator + timestamp;

        try {
            // 校验登录状态
            Long currentUserId = getCurrentUserId();

            // 校验商场状态
            Mall mall = mallRepository.findById(mallID);
            if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.fail("商场已被冻结无法进行此操作");
            }

            if (filedata == null || filedata.isEmpty()) {
                return ApiResponse.fail("请选择要上传的ZIP文件");
            }

            String originalFilename = filedata.getOriginalFilename();
            if (originalFilename == null || !originalFilename.toLowerCase().endsWith(".zip")) {
                return ApiResponse.fail("请上传ZIP格式的压缩文件");
            }

            // 创建临时目录
            new File(unzipDir).mkdirs();

            // 解压ZIP文件（直接从输入流读取，不保存到临时文件）
            List<File> extractedFiles = unzip(filedata.getInputStream(), unzipDir);

            if (extractedFiles.isEmpty()) {
                return ApiResponse.fail("ZIP文件中未找到图标文件");
            }

            // 验证图片尺寸60x60像素
            List<String> invalidSizeFiles = new ArrayList<>();
            List<File> validImageFiles = new ArrayList<>();
            for (File file : extractedFiles) {
                if (FileUploadUtil.isImageFile(file.getName())) {
                    try {
                        if (!FileUploadUtil.validateImageDimensions(file, 60, 60)) {
                            invalidSizeFiles.add(file.getName());
                        } else {
                            validImageFiles.add(file);
                        }
                    } catch (Exception e) {
                        invalidSizeFiles.add(file.getName() + "(读取失败)");
                    }
                }
            }

            if (!invalidSizeFiles.isEmpty()) {
                return ApiResponse.fail(String.join(",", invalidSizeFiles) + "这些图标图片尺寸不符合60像素*60像素");
            }

            // 获取该商场的一级业态（只处理一级业态图标）
            List<MallCategory> categoryList = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(mallID, 0, Status.Normal.getCode());
            Map<Long, MallCategory> categoryMap = new HashMap<>();
            for (MallCategory category : categoryList) {
                categoryMap.put(category.getId(), category);
            }

            // 匹配图片和一级业态
            List<String> noExistPic = new ArrayList<>();
            List<File> matchedFiles = new ArrayList<>();
            LocalDateTime now = LocalDateTime.now();
            String currentUserName = getCurrentUserName();

            for (File file : validImageFiles) {
                String fileNameWithoutExt = file.getName().substring(0, file.getName().lastIndexOf("."));
                Long categoryId;
                try {
                    categoryId = Long.parseLong(fileNameWithoutExt);
                } catch (NumberFormatException e) {
                    noExistPic.add(file.getName());
                    continue;
                }

                MallCategory category = categoryMap.get(categoryId);
                if (category == null) {
                    noExistPic.add(file.getName());
                } else {
                    matchedFiles.add(file);
                }
            }

            // 图片无法完全匹配一级业态
            if (!noExistPic.isEmpty()) {
                return ApiResponse.fail(String.join(",", noExistPic) + "这些图片无法匹配一级业态ID");
            }

            // 上传图片并更新业态
            int successCount = 0;
            StringBuilder failMsg = new StringBuilder();
            for (File file : matchedFiles) {
                // 上传图片到OSS（传入文件路径）
                String imageUrl = ossService.getUploadUrl("sp_mall", file.getAbsolutePath());
                if (imageUrl == null || imageUrl.isEmpty()) {
                    failMsg.append(file.getName()).append("图标上传失败</br>");
                    continue;
                }

                // 从文件名提取业态ID
                String fileNameWithoutExt = file.getName().substring(0, file.getName().lastIndexOf("."));
                Long categoryId = Long.parseLong(fileNameWithoutExt);

                // 更新业态图标
                MallCategory category = categoryMap.get(categoryId);
                if (category != null) {
                    category.setIcon(imageUrl);
                    category.setUpdateTime(now);
                    category.setUpdatorID(currentUserId);
                    category.setUpdator(currentUserName);
                    mallCategoryRepo.update(category);
                    successCount++;
                } else {
                    failMsg.append(file.getName()).append("匹配不到一级业态</br>");
                }
            }

            // 至少有部分图标导入成功：m=1，由 d.err 区分全部成功/部分成功
            if (successCount > 0) {
                UploadExcelResult result = new UploadExcelResult();
                if (failMsg.length() > 0) {
                    result.setSuccess(false);
                    result.setErr(failMsg.toString());
                } else {
                    result.setSuccess(true);
                    result.setErr("");
                }
                return ApiResponse.success(result);
            }
            // 没有任何图标被导入：m=0，错误信息放入 e
            return ApiResponse.fail("更新失败，没有业态图标被导入</br>" + failMsg.toString());

        } catch (Exception e) {
            return ApiResponse.fail("处理失败" + e.getMessage());
        } finally {
            // 清理临时目录
            deleteDirectory(new File(unzipDir));
        }
    }

    /**
     * 修复商场在线状
     *
     * @return 操作结果
     */
    @PostMapping("RepairMallOnlineStatus")
    @Operation(summary = "修复商场在线状")
    public ApiResponse<Boolean> repairMallOnlineStatus() {
        org.springframework.data.mongodb.core.query.Criteria criteria = org.springframework.data.mongodb.core.query.Criteria.where("_id").gt(0L);
        org.springframework.data.mongodb.core.query.Query query = org.springframework.data.mongodb.core.query.Query.query(criteria);
        org.springframework.data.mongodb.core.query.Update update = new org.springframework.data.mongodb.core.query.Update()
                .set("IsOnline", true);
        mallRepository.updateMany(query, update);
        return ApiResponse.success(true);
    }

    /**
     * 测试延迟
     *
     * @param ms 延迟毫秒
     * @return 延迟结果
     */
    @GetMapping("Delay")
    @Operation(summary = "测试延迟")
    public ApiResponse<DelayResponse> delay(@RequestParam(value = "ms", defaultValue = "500") Integer ms) {
        long begin = System.currentTimeMillis();
        String err = "";
        try {
            Thread.sleep(ms);
        } catch (InterruptedException e) {
            err = e.getMessage();
        }
        long end = System.currentTimeMillis();
        long resultMs = (long) Math.floor(end - begin);
        
        DelayResponse response = new DelayResponse();
        response.setErr(err);
        response.setMs(ms);
        response.setResultMs(resultMs);
        return ApiResponse.success(response);
    }

    /**
     * 根据子集ID查询属父
     *
     * @param id 子集ID
     * @return 区域列表
     */
    @GetMapping("GetRegionListBySubsetID")
    @Operation(summary = "根据子集ID查询属父")
    public ApiResponse<List<RegionModel>> getRegionListBySubsetID(@RequestParam("id") Long id) {
        if (id < 1) {
            return ApiResponse.success(java.util.Collections.emptyList());
        }
        GetRegionListRequest request = new GetRegionListRequest();
        request.setId(id);
        return ApiResponse.success(mallClient.getRegionListBySubsetID(request).getData());
    }

    /**
     * 根据父类ID查询子类信息
     *
     * @param parentId 父类ID
     * @return 区域列表
     */
    @GetMapping("GetRegionListByParent")
    @Operation(summary = "根据父类ID查询子类信息")
    public ApiResponse<RegionListResponse> getRegionListByParent(@RequestParam("parentId") Long parentId) {
        if (parentId < 0) {
            RegionListResponse response = new RegionListResponse();
            response.setCount(0);
            response.setMess("传入父类ID错误");
            return ApiResponse.success(response);
        }
        GetRegionListRequest request = new GetRegionListRequest();
        request.setParentID(parentId);
        List<RegionModel> list = mallClient.getRegionListByParentID(request).data;
        
        RegionListResponse response = new RegionListResponse();
        response.setCount(list != null ? list.size() : 0);
        response.setMess("");
        response.setData(list);
        return ApiResponse.success(response);
    }

    /**
     * 按分组ID获取商场列表
     *
     * @return 商场分组列表
     */
    @GetMapping("GetMallListGroupByGoupID")
    @Operation(summary = "按分组ID获取商场列表")
    public ApiResponse<GetMallListGroupByGroupIDResponse> getMallListGroupByGoupID() {
        GetMallListGroupByGroupIDResponse model = new GetMallListGroupByGroupIDResponse();
        List<GetMallListGroupByGroupIDResponse.MallBaseInfoModel> data = new java.util.ArrayList<>();
        List<GetMallListGroupByGroupIDResponse.GroupBaseInfoModel> data2 = new java.util.ArrayList<>();

        // 获取有有效商
        List<com.jd.mallcoo.mp.pojo.entity.group.Mall> mallList = mallRepository.findAll();
        if (mallList != null && !mallList.isEmpty()) {
            // 按GroupID分组
            Map<Long, List<com.jd.mallcoo.mp.pojo.entity.group.Mall>> groupedMalls = mallList.stream()
                    .collect(java.util.stream.Collectors.groupingBy(mall -> mall.getGroupID() != null ? mall.getGroupID() : 0L));

            for (Map.Entry<Long, List<com.jd.mallcoo.mp.pojo.entity.group.Mall>> entry : groupedMalls.entrySet()) {
                Long groupId = entry.getKey();
                List<com.jd.mallcoo.mp.pojo.entity.group.Mall> malls = entry.getValue();

                GetMallListGroupByGroupIDResponse.GroupBaseInfoModel groupModel = new GetMallListGroupByGroupIDResponse.GroupBaseInfoModel();
                groupModel.setId(groupId);
                groupModel.setName(groupId == 0 ? "未分" : malls.get(0).getGroupName());

                for (com.jd.mallcoo.mp.pojo.entity.group.Mall mall : malls) {
                    GetMallListGroupByGroupIDResponse.MallBaseInfoModel mallBaseInfoModel = new GetMallListGroupByGroupIDResponse.MallBaseInfoModel();
                    mallBaseInfoModel.setId(mall.getId());
                    mallBaseInfoModel.setName(mall.getName());
                    mallBaseInfoModel.setGroupID(groupId);
                    data.add(mallBaseInfoModel);
                }

                // 去重添加分组
                boolean exists = data2.stream().anyMatch(g -> g.getId().equals(groupId));
                if (!exists) {
                    data2.add(groupModel);
                }
            }
        }

        model.setData(data);
        model.setData2(data2);
        return ApiResponse.success(model);
    }

    /**
     * 上传Excel导入商户结果
     */
    @Data
    public static class UploadExcelResult {
        /**
         * 是否全部成功
         */
        private boolean isSuccess;
        /**
         * 错误信息
         */
        private String err;
    }
}
