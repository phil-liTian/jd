package com.jd.mallcoo.mp.host.mp.controller;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.ExcelWriter;
import com.alibaba.excel.metadata.data.CellData;
import com.alibaba.excel.write.metadata.WriteSheet;
import com.jd.mallcoo.mp.common.enums.*;
import com.jd.mallcoo.mp.common.util.ImageUtility;
import com.jd.mallcoo.mp.common.util.PinyinUtil;
import com.jd.mallcoo.mp.host.mp.util.ShopPromotionDateParser;
import com.jd.mallcoo.mp.host.mp.advice.service.impl.OssService;
import com.jd.mallcoo.mp.host.mp.model.ShopExcelImportDto;
import com.jd.mallcoo.mp.mp.contract.response.shop.DownShopLogoResponse;
import com.jd.mallcoo.mp.mp.contract.response.shop.ExcelUploadResponse;
import com.jd.mallcoo.mp.mp.contract.response.shop.ImportExportPageResponse;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MallCategoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ShopConfigRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.ShopRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.ExportExcelRepo;
import com.jd.mallcoo.mp.mp.core.service.ShopService;
import com.jd.mallcoo.mp.pojo.entity.*;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.host.mp.vo.ShopExcelImportVO;
import com.jd.mallcoo.mp.host.mp.vo.ShopExcelVO;
import com.jd.mallcoo.mp.mp.contract.response.ApiResponse;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.bson.Document;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.PageRequest;
import org.springframework.data.domain.Pageable;
import org.springframework.http.HttpHeaders;
import org.springframework.http.MediaType;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import jakarta.servlet.http.HttpServletResponse;
import java.io.*;
import java.net.URI;
import java.net.URLEncoder;
import java.net.http.HttpClient;
import java.net.http.HttpRequest;
import java.net.http.HttpResponse;
import java.nio.charset.StandardCharsets;
import java.nio.file.*;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.concurrent.CompletableFuture;
import java.util.stream.Collectors;
import java.util.zip.ZipEntry;
import java.util.zip.ZipOutputStream;

/**
 * 商户Excel控制器 - Excel导入导出、批量操作
 * 对应 .NET: Mc.Mall.MP.WebSite.Controllers.ShopController (Excel相关部分)
 *
 * 功能范围：
 * 1. 商户信息Excel导出
 * 2. 商户Logo打包下载
 * 3. Excel批量导入商户
 * 4. Excel批量更新商户
 * 5. 批量导入Logo/Photo页面
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("Shop/")
@Tag(name = "商户管理-Excel操作")
public class ShopExcelController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ShopExcelController.class);

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private ShopRepository shopRepository;

    @Autowired
    private ShopService shopService;

    @Autowired
    private MallCategoryRepo mallCategoryRepo;

    @Autowired
    private ShopConfigRepo shopConfigRepo;

    @Autowired
    private ExportExcelRepo exportExcelRepo;

    @Autowired
    private OssService ossService;

    // ==================== 1. 导入导出页面入口 ====================

    /**
     * 导入商家信息页面
     */
    @GetMapping("Excel")
    @Operation(summary = "导入商家")
    public ApiResponse<ImportExportPageResponse> excel(@RequestParam("mallid") Long mallid) {
        ImportExportPageResponse result = new ImportExportPageResponse();
        result.setMallId(mallid);
        result.setUserId(getCurrentUserId());
        result.setSelMenu("Shop");
        return success(result);
    }

    /**
     * 批量修改商家信息页面
     */
    @GetMapping("ExcelUpdate")
    @Operation(summary = "批量修改商家")
    public ApiResponse<ImportExportPageResponse> excelUpdate(@RequestParam("mallid") Long mallid) {
        ImportExportPageResponse result = new ImportExportPageResponse();
        result.setMallId(mallid);
        result.setUserId(getCurrentUserId());
        result.setSelMenu("Shop");
        return success(result);
    }

    /**
     * 批量导入Logo页面
     */
    @GetMapping("ImportLogo")
    @Operation(summary = "批量导入Logo")
    public ApiResponse<ImportExportPageResponse> importLogo(@RequestParam("mallid") Long mallid) {
        ImportExportPageResponse result = new ImportExportPageResponse();
        result.setMallId(mallid);
        result.setUserId(getCurrentUserId());
        return success(result);
    }

    /**
     * 批量导入Photo页面
     */
    @GetMapping("ImportPhoto")
    @Operation(summary = "批量导入Photo")
    public ApiResponse<ImportExportPageResponse> importPhoto(@RequestParam("mallid") Long mallid) {
        ImportExportPageResponse result = new ImportExportPageResponse();
        result.setMallId(mallid);
        result.setUserId(getCurrentUserId());
        return success(result);
    }

    // ==================== 2. Excel导出功能 ====================

    /**
     * 下载商户Excel
     * 使用EasyExcel导出
     */
    @GetMapping("DownSearchExcel")
    @Operation(summary = "下载商户Excel")
    public void downSearchExcel(
            @RequestParam(value = "mallid", required = false) Long mallID,
            @RequestParam(value = "shopType", required = false) Integer shopType,
            @RequestParam(value = "commercialTypeID", required = false) Integer commercialTypeID,
            @RequestParam(value = "status", required = false) Integer status,
            @RequestParam(value = "floorID", required = false) Integer floorID,
            @RequestParam(value = "doorNo", required = false) String doorNo,
            @RequestParam(value = "infoID", required = false) Integer infoID,
            @RequestParam(value = "blockID", required = false) Integer blockID,
            @RequestParam(value = "shopCode", required = false) String shopCode,
            @RequestParam(value = "keyword", required = false) String keyword,
            @RequestParam(value = "shelfOffStatus", defaultValue = "0") Integer shelfOffStatus,
            @RequestParam(value = "opStatus", defaultValue = "0") Integer opStatus,
            HttpServletResponse response) throws IOException {
        
        try {
            Mall mall = mallRepository.findById(mallID);
            if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
                response.setContentType("text/html;charset=UTF-8");
                response.getWriter().write("<script>alert('商场已被冻结无法进行此操作')</script>");
                return;
            }
            
            Pageable pageable = PageRequest.of(0, Integer.MAX_VALUE);
            List<Shop> list = shopService.getList(
                mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword,
                shelfOffStatus, opStatus, pageable);

            String fileName = String.format("商户信息_搜索%s_%s.xlsx", 
                new Random().nextInt(99), LocalDateTime.now().format(DateTimeFormatter.ofPattern("MM-dd")));
            
            if (list == null || list.isEmpty()) {
                response.setContentType("text/html;charset=UTF-8");
                response.getWriter().write("<script>alert('没有任何数据')</script>");
                return;
            }
            
            // 填充核销口令
            for (Shop item : list) {
                ShopConfig shopconfig = shopConfigRepo.findByShopId(item.getId());
                if (shopconfig != null) {
                    item.setUpdator(shopconfig.getPasswordForVerify());
                } else {
                    item.setUpdator("");
                }
            }
            
            // 使用EasyExcel导出
            response.setContentType("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            response.setHeader(HttpHeaders.CONTENT_DISPOSITION,
                "attachment;filename=\"" + URLEncoder.encode(fileName, StandardCharsets.UTF_8) + "\"");
            
            ExcelWriter excelWriter = EasyExcel.write(response.getOutputStream()).build();
            WriteSheet writeSheet = EasyExcel.writerSheet("商户信息").head(ShopExcelVO.class).build();
            
            List<ShopExcelVO> excelData = convertToExcelVO(list);
            excelWriter.write(excelData, writeSheet);
            excelWriter.finish();
            
            response.flushBuffer();
            
        } catch (Exception e) {
            logger.error("导出Excel失败", e);
            response.setContentType("text/html;charset=UTF-8");
            response.getWriter().write("<script>alert('导出失败: " + e.getMessage() + "')</script>");
        }
    }

    /**
     * 下载商户Logo
     */
    @GetMapping("DownShopLogo")
    @Operation(summary = "下载商户Logo")
    public ApiResponse<DownShopLogoResponse> downShopLogo(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "shopType", required = false) Integer shopType,
            @RequestParam(value = "commercialTypeID", required = false) Integer commercialTypeID,
            @RequestParam(value = "status", required = false) Integer status,
            @RequestParam(value = "floorID", required = false) Integer floorID,
            @RequestParam(value = "doorNo", required = false) String doorNo,
            @RequestParam(value = "infoID", required = false) Integer infoID,
            @RequestParam(value = "blockID", required = false) Integer blockID,
            @RequestParam(value = "shopCode", required = false) String shopCode,
            @RequestParam(value = "keyword", required = false) String keyword) {
        
        try {
            String sf = "Rank";
            String sd = "desc";
            Pageable pageable = PageRequest.of(0, 999999);
            List<Shop> list = shopService.getList(
                mallID, shopType, commercialTypeID, status, floorID, doorNo, infoID, blockID, shopCode, keyword,
                null,null, pageable);

            ExportExcel exportExcel = new ExportExcel();
            exportExcel.setUid(getCurrentUserId());
            exportExcel.setMallID(mallID);
            exportExcel.setExportType(ExportExcelType.SHOP_LOGO.getCode());
            exportExcel.setExportExcelStatus(ExportExcelStatus.EXPORT_IN.getCode());
            exportExcel.setExportInTime(LocalDateTime.now());
            exportExcelRepo.insert(exportExcel);

            if (list != null && !list.isEmpty()) {
                // 异步处理图片下载和打包
                processShopLogoExport(list, mallID, exportExcel.getId());

                return success(DownShopLogoResponse.ok("请等待一段时间后去下载中心下载"));
            } else {
                return success(DownShopLogoResponse.fail("没有可导出的数据"));
            }
        } catch (Exception e) {
            logger.error("下载商户Logo失败", e);
            return success(DownShopLogoResponse.fail("导出失败: " + e.getMessage()));
        }
    }

    /**
     * 异步处理商户Logo导出
     * 使用CompletableFuture实现异步处理
     */
    private void processShopLogoExport(List<Shop> shopList, Long mallID, Long exportId) {
        CompletableFuture.runAsync(() -> {
            Path tempDir = null;
            try {
                // 1. 创建临时目录
                tempDir = Files.createTempDirectory("shopLogo_" + exportId);
                logger.info("创建临时目录: {}", tempDir.toString());
                
                // 2. 下载商户Logo和头图
                HttpClient httpClient = HttpClient.newBuilder()
                        .connectTimeout(java.time.Duration.ofSeconds(30))
                        .build();
                
                int successCount = 0;
                int failCount = 0;
                
                for (Shop shop : shopList) {
                    if (shop.getLogo() != null && !shop.getLogo().isEmpty()) {
                        try {
                            Path logoPath = tempDir.resolve(String.format("%d_Logo.png", shop.getId()));
                            downloadImage(httpClient, shop.getLogo(), logoPath);
                            successCount++;
                        } catch (Exception e) {
                            logger.error("商户Logo导出失败ShopID: {}", shop.getId(), e);
                            failCount++;
                        }
                    }
                    if (shop.getPhoto() != null && !shop.getPhoto().isEmpty()) {
                        try {
                            Path photoPath = tempDir.resolve(String.format("%d_Head.png", shop.getId()));
                            downloadImage(httpClient, shop.getPhoto(), photoPath);
                            successCount++;
                        } catch (Exception e) {
                            logger.error("商户头图导出失败ShopID: {}", shop.getId(), e);
                            failCount++;
                        }
                    }
                }
                
                logger.info("图片下载完成 - 成功: {}, 失败: {}", successCount, failCount);
                
                // 3. 打包为ZIP
                String zipFileName = String.format("%dShopImg.zip", mallID);
                Path zipPath = tempDir.resolve(zipFileName);
                
                try (ZipOutputStream zos = new ZipOutputStream(new FileOutputStream(zipPath.toFile()))) {
                    Files.list(tempDir)
                            .filter(path -> !path.equals(zipPath))
                            .forEach(path -> {
                                try {
                                    ZipEntry zipEntry = new ZipEntry(path.getFileName().toString());
                                    zos.putNextEntry(zipEntry);
                                    Files.copy(path, zos);
                                    zos.closeEntry();
                                } catch (IOException e) {
                                    logger.error("添加文件到ZIP失败: {}", path, e);
                                }
                            });
                }
                
                logger.info("ZIP打包完成: {}", zipPath.toString());
                
                // 4. 上传到OSS
                String rawOssUrl = ossService.getUploadUrl(
                        "shopLogo/" + mallID + "/" + zipPath.getFileName().toString(),
                        zipPath.toFile().getAbsolutePath());

                if (rawOssUrl != null) {
                    String ossUrl = rawOssUrl + "?alias=" + URLEncoder.encode(zipFileName, StandardCharsets.UTF_8);
                    // 5. 更新导出记录状态为成功
                    exportExcelRepo.updateStatus(exportId,
                            ExportExcelStatus.EXPORT_SUCCESS.getCode(),
                            "导出成功",
                            ossUrl);
                    logger.info("商户Logo导出成功, ExportID: {}", exportId);
                } else {
                    throw new RuntimeException("OSS上传失败");
                }
                
            } catch (Exception e) {
                logger.error("商户Logo导出失败, ExportID: {}", exportId, e);
                // 更新导出记录状态为失败
                exportExcelRepo.updateStatus(exportId, 
                        ExportExcelStatus.FAILURE.getCode(), 
                        "导出失败: " + e.getMessage(), 
                        null);
            } finally {
                // 清理临时目录
                if (tempDir != null) {
                    try {
                        deleteDirectory(tempDir);
                        logger.info("清理临时目录: {}", tempDir.toString());
                    } catch (IOException e) {
                        logger.error("清理临时目录失败: {}", tempDir, e);
                    }
                }
            }
        });
    }
    
    /**
     * 下载图片
     */
    private void downloadImage(HttpClient httpClient, String imageUrl, Path savePath) throws Exception {
        // 如果是完整外部 URL（如 https://i1-t.mallcoo.cn/sp_mall/xxx.jpg），提取域名后的路径部分交给 getPhotoByUrl 处理
        String urlForResize = imageUrl;
        if (imageUrl != null && (imageUrl.startsWith("http://") || imageUrl.startsWith("https://"))) {
            int pathStart = imageUrl.indexOf("/", imageUrl.indexOf("//") + 2);
            if (pathStart > 0) {
                urlForResize = imageUrl.substring(pathStart + 1); // 去掉开头的 /，得到 sp_mall/xxx.jpg
            }
        }
        String fullUrl = ImageUtility.getPhotoByUrl(urlForResize);
        // getPhotoByUrl 返回空时（未配置 photoResizePath）fallback 到原始 URL
        if (fullUrl == null || fullUrl.isEmpty()) {
            fullUrl = imageUrl;
        }
        if (!fullUrl.startsWith("http://") && !fullUrl.startsWith("https://")) {
            fullUrl = "https://" + fullUrl;
        }
        
        HttpRequest request = HttpRequest.newBuilder()
                .uri(URI.create(fullUrl))
                .timeout(java.time.Duration.ofSeconds(30))
                .GET()
                .build();
        
        HttpResponse<byte[]> response = httpClient.send(request, HttpResponse.BodyHandlers.ofByteArray());
        
        if (response.statusCode() == 200) {
            Files.write(savePath, response.body());
        } else {
            throw new IOException("下载失败, HTTP状态码: " + response.statusCode());
        }
    }

    /**
     * 递归删除目录
     */
    private void deleteDirectory(Path dir) throws IOException {
        Files.walk(dir)
                .sorted(Comparator.reverseOrder())
                .forEach(path -> {
                    try {
                        Files.delete(path);
                    } catch (IOException e) {
                        logger.error("删除文件失败: {}", path, e);
                    }
                });
    }

    // ==================== 3. Excel导入功能 ====================

    /**
     * 上传Excel更新商户
     * 完整实现Excel解析和商户更新逻辑
     */
    @PostMapping("UploadExcelUpdateShop")
    @Operation(summary = "上传Excel更新商户")
    public ApiResponse<ExcelUploadResponse> uploadExcelUpdateShop(
            @RequestParam("mallID") Long mallID,
            @RequestParam(value = "userID",required = false) Long userID,
            @RequestParam("Filedata") MultipartFile file) {

        StringBuilder sbError = new StringBuilder();

        try {
            // 检查用户和商场
            var user = getCurrentUser();
            Mall mall = mallRepository.findById(mallID);
            if (mall == null || mall.getStatus() != Status.Normal.getCode()) {
                return ApiResponse.fail("商场已被冻结无法进行此操作");
            }

            // 读取Excel数据
            List<ShopExcelImportVO> excelDataList = EasyExcel.read(file.getInputStream())
                    .sheet("商户")
                    .head(ShopExcelImportVO.class)
                    .headRowNumber(2)
                    .doReadSync();

            if (excelDataList.isEmpty()) {
                return ApiResponse.fail("表格数据格式有误，无法读取到相关的数据");
            }
            
            // 获取业态列表
            List<MallCategory> mallCategoryList = mallCategoryRepo.findListByMallIDAndParentIDAndStatus(
                mallID, 0, Status.Normal.getCode());
            // 使用 findsubCategoryListByMallIDAndParentIDAndStatus 获取二级业态（ParentID != 1）
            List<MallCategory> subMallCategoryList = mallCategoryRepo.findsubCategoryListByMallIDAndParentIDAndStatus(mallID);
            
            // 处理每一行数据
            List<Shop> shopList = new ArrayList<>();
            Map<Long, String> dicSearchNum = new HashMap<>();
            Map<Long, String> dicPasswordForVerify = new HashMap<>();
            List<Long> idIndex = new ArrayList<>();
            
            int nI = 0; // 从第2行开始（第1行是表头）
            for (ShopExcelImportVO rowData : excelDataList) {
                nI++;
                idIndex.add(0L);
                StringBuilder sb = new StringBuilder();
                
                // 检查商户ID
                Long shopID = null;
                if (rowData.getId() == null || rowData.getId().toString().trim().isEmpty()) {
                    nI++;
                    continue;
                }
                
                try {
                    shopID = Long.parseLong(rowData.getId().toString().trim());
                } catch (NumberFormatException e) {
                    sb.append(String.format("第%d行的商户编号请填入正确的格式</br>", nI));
                    sbError.append(sb);
                    nI++;
                    continue;
                }
                
                Shop shop = shopRepository.findByMallIdAndId(mallID, shopID);
                if (shop == null) {
                    sb.append(String.format("第%d行的商户编号或商户名查询不到对应商户</br>", nI));
                    sbError.append(sb);
                    nI++;
                    continue;
                }
                
                if (shop.getStatus() == Status.Deleted.getCode()) {
                    sb.append(String.format("第%d行的商户编号是删除状态，无法更新</br>", nI));
                    sbError.append(sb);
                    nI++;
                    continue;
                }
                
                if (dicSearchNum.containsKey(shop.getId())) {
                    int index = idIndex.indexOf(shop.getId());
                    sb.append(String.format("第%d行的商户编号与第%d行重复，请检查</br>", nI, index + 3));
                    sbError.append(sb);
                    nI++;
                    continue;
                } else {
                    dicSearchNum.put(shop.getId(), "");
                    dicPasswordForVerify.put(shop.getId(), "");
                }
                
                idIndex.set(idIndex.size() - 1, shop.getId());
                
                // 处理商户名称
                if (checkNotNull(rowData.getName())) {
                    String shopName = rowData.getName().trim();
                    if (!shopName.isEmpty()) {
                        if (shopName.length() > 50) {
                            sb.append(String.format("第%d行的商户名称长度不能超过50个字符</br>", nI));
                        } else {
                            shop.setName(shopName);
                            try {
                                if (PinyinUtil.containsChinese(shopName)) {
                                    shop.setPinYin(PinyinUtil.convertChineseToPinyin(shopName, false, true)
                                            .toLowerCase().trim());
                                } else {
                                    shop.setPinYin(PinyinUtil.convertChineseToPinyin(shopName, false, false).toLowerCase().trim());
                                }
                            } catch (Exception ex) {
                                logger.warn("转换拼音失败", ex);
                            }
                        }
                    } else {
                        sb.append(String.format("第%d行的商户名称不允许为空</br>", nI));
                    }
                }
                
                // 处理商户类型
                if (checkNotNull(rowData.getShopType())) {
                    String strShopType = rowData.getShopType().trim();
                    if (!strShopType.isEmpty()) {
                        ShopType shopType = CommonEnum.getEnumByDesc(strShopType,ShopType.class);
                        if (shopType == null) {
                            sb.append(String.format("第%d行的商户类型填的内容不能识别，请按下拉框的内容填写</br>", nI));
                        } else {
                            shop.setShopType(shopType.getCode());
                        }
                    } else {
                        sb.append(String.format("第%d行的商户类型不允许为空</br>", nI));
                    }
                }
                
                // 处理商户别名
                if (checkNotNull(rowData.getSecondaryName())) {
                    String secondaryName = rowData.getSecondaryName().trim();
                    if (secondaryName.length() > 50) {
                        sb.append(String.format("第%d行的商户别名长度不能超过50个字符</br>", nI));
                    } else {
                        shop.setSecondaryName(secondaryName);
                    }
                }
                
                // 地图楼层功能暂停：模板不再包含所在街区，不校验或更新街区信息。

            /* 地图楼层功能暂停：批量更新暂停楼层铺位的解析、校验和写入
                // 处理楼层铺位号
                if (checkNotNull(rowData.getFloorDoorNo())) {
                    List<ShopFloor> shopFloorList = new ArrayList<>();
                    String floorDoorNo = rowData.getFloorDoorNo().trim();
                    if (!floorDoorNo.isEmpty()) {
                        List<String> aList = Arrays.stream(floorDoorNo.split("[;；]"))
                            .distinct()
                            .collect(Collectors.toList());
                        
                        for (String strFloorDoorNo : aList) {
                            String[] itemFloorDoorNo = strFloorDoorNo.split("[,，]");
                            String strFloorName = itemFloorDoorNo.length > 0 ? itemFloorDoorNo[0] : "";
                            String strDoorNo = itemFloorDoorNo.length > 1 ? itemFloorDoorNo[1] : "";
                            
                            if (strFloorName.isEmpty()) {
                                sb.append(String.format("第%d行的所在楼层没填</br>", nI));
                                continue;
                            }
                            
                            ShopFloor shopFloor = new ShopFloor();
                            if (block != null && block.getFloorList() != null) {
                                var floor = block.getFloorList().stream()
                                    .filter(c -> strFloorName.equals(c.getName()))
                                    .findFirst()
                                    .orElse(null);
                                if (floor != null) {
                                    shopFloor.setFloorID(floor.getId());
                                    shopFloor.setFloorName(floor.getName());
                                    shopFloor.setDoorNo(strDoorNo);
                                } else {
                                    sb.append(String.format("第%d行的填的楼层无法与街区关联</br>", nI));
                                }
                            } else {
                                if (mall.getFloorList() != null) {
                                    var floor = mall.getFloorList().stream()
                                        .filter(c -> strFloorName.equals(c.getName()))
                                        .findFirst()
                                        .orElse(null);
                                    if (floor != null) {
                                        shopFloor.setFloorID(floor.getId());
                                        shopFloor.setFloorName(floor.getName());
                                        shopFloor.setDoorNo(strDoorNo);
                                    } else {
                                        sb.append(String.format("第%d行的填的所在楼层无法在数据库中找到</br>", nI));
                                    }
                                }
                            }
                            shopFloorList.add(shopFloor);
                        }
                        shop.setShopFloorList(shopFloorList);
                        if (!shopFloorList.isEmpty()) {
                            shop.setDoorNo(shopFloorList.get(0).getDoorNo());
                        }
                    } else {
                        sb.append(String.format("第%d行的所在楼层不允许为空</br>", nI));
                    }
                }
                
            */
                // 处理一级业态
                if (checkNotNull(rowData.getCommercialTypeName())) {
                    String commercialTypeName = rowData.getCommercialTypeName().trim();
                    if (!commercialTypeName.isEmpty()) {
                        commercialTypeFormat(commercialTypeName);
                        var commercialType = mallCategoryList.stream()
                            .filter(p -> commercialTypeName.equals(p.getName()))
                            .findFirst()
                            .orElse(null);
                        if (commercialType == null) {
                            sb.append(String.format("第%d行的填的商家一级业态无法在数据库中找到</br>", nI));
                        } else {
                            shop.setCommercialTypeID(commercialType.getCode());
                            shop.setCommercialTypeName(commercialTypeName);
                        }
                    } else {
                        sb.append(String.format("第%d行的填的商家一级业态不允许为空</br>", nI));
                    }
                }
                
                // 处理二级业态
                if (checkNotNull(rowData.getSubCommercialTypeName())) {
                    String subCommercialTypeName = rowData.getSubCommercialTypeName().trim();
                    if (!subCommercialTypeName.isEmpty()) {
                        commercialTypeFormat(subCommercialTypeName);
                        var subCommercialType = subMallCategoryList.stream()
                            .filter(p -> subCommercialTypeName.equals(p.getName()) 
                                && p.getParentID().equals(shop.getCommercialTypeID()))
                            .findFirst()
                            .orElse(null);
                        if (subCommercialType == null) {
                            sb.append(String.format("第%d行的填的商家二级业态无法在数据库中找到</br>", nI));
                        } else {
                            shop.setSubCommercialTypeName(subCommercialTypeName);
                            shop.setSubCommercialTypeID(subCommercialType.getCode());
                        }
                    } else {
                        sb.append(String.format("第%d行的填的商家二级业态不允许为空</br>", nI));
                    }
                }
                
                // 处理人均消费
                if (checkNotNull(rowData.getPerCost())) {
                    String strPerCost = rowData.getPerCost().trim();
                    if (!strPerCost.isEmpty()) {
                        try {
                            int perCost = Integer.parseInt(strPerCost);
                            shop.setPerCost(Double.valueOf(perCost));
                        } catch (NumberFormatException e) {
                            sb.append(String.format("第%d行的填的人均消费不是数字格式</br>", nI));
                        }
                    } else {
                        shop.setPerCost(0D);
                    }
                }
                
                // 处理营业状态
                if (checkNotNull(rowData.getOpStatus())) {
                    String strOpStatus = rowData.getOpStatus().trim();
                    if (!strOpStatus.isEmpty()) {
                        OperatingStatus opStatus = CommonEnum.getEnumByDesc(strOpStatus, OperatingStatus.class);
                        if (opStatus == null) {
                            sb.append(String.format("第%d行的营业状态填的内容不能识别</br>", nI));
                        } else {
                            shop.setOpStatus(opStatus.getCode());
                        }
                    } else {
                        sb.append(String.format("第%d行的营业状态填的内容不能识别</br>", nI));
                    }
                }
                
                // 处理营业时间
                if (checkNotNull(rowData.getBusinessHours())) {
                    String businessHours = rowData.getBusinessHours().trim();
                    if (businessHours.length() > 100) {
                        sb.append(String.format("第%d行的营业时间字符串不能超过100</br>", nI));
                    } else {
                        shop.setBusinessHours(businessHours);
                    }
                }
                
                // 处理简介
                if (checkNotNull(rowData.getDesc())) {
                    shop.setDesc(rowData.getDesc().trim());
                }
                
                // 处理联系电话
                if (checkNotNull(rowData.getTelphoneList())) {
                    List<TelPhone> telphoneList = new ArrayList<>();
                    String telphoneStr = rowData.getTelphoneList();
                    if (telphoneStr != null && !telphoneStr.trim().isEmpty()) {
                        String[] telArr = telphoneStr.split("/");
                        for (String temp : telArr) {
                            TelPhone telModel = new TelPhone();
                            if (!temp.contains("：") && !temp.contains(":")) {
                                telModel.setPhone(temp.trim());
                            } else {
                                if (temp.contains("：")) {
                                    String[] tempArr = temp.split("：");
                                    telModel.setPhoneRemark(tempArr[0].trim());
                                    telModel.setPhone(tempArr[1].trim());
                                } else if (temp.contains(":")) {
                                    String[] tempArr = temp.split(":");
                                    telModel.setPhoneRemark(tempArr[0].trim());
                                    telModel.setPhone(tempArr[1].trim());
                                }
                            }
                            telphoneList.add(telModel);
                        }
                        shop.setTelphoneList(telphoneList);
                    } else {
                        shop.setTelphoneList(null);
                    }
                }
                
                // 处理卡优惠
                if (checkNotNull(rowData.getPromotionInfo())) {
                    String promotionInfo = rowData.getPromotionInfo();
                    if (promotionInfo.length() > 200) {
                        sb.append(String.format("第%d行的商户卡优惠长度不能超过200个字符</br>", nI));
                    } else {
                        shop.setPromotionInfo(promotionInfo);
                    }
                }
                
                // 处理自定义编号
                if (checkNotNull(rowData.getShopCode())) {
                    String shopCode = rowData.getShopCode();
                    if (shopCode.length() > 50) {
                        sb.append(String.format("第%d行的自定义编号长度不能超过50个字符</br>", nI));
                    } else {
                        shop.setShopCode(shopCode);
                    }
                }
                
                // 处理地址
                if (checkNotNull(rowData.getAddress())) {
                    String address = rowData.getAddress();
                    if (address.length() > 50) {
                        sb.append(String.format("第%d行的地址长度不能超过50个字符</br>", nI));
                    } else {
                        shop.setAddress(address);
                    }
                }
                
                // 处理快速查询号
                if (checkNotNull(rowData.getSearchNum())) {
                    String searchNum = rowData.getSearchNum();
                    if (searchNum.length() > 50) {
                        sb.append(String.format("第%d行的快速查询号长度不能超过50个字符</br>", nI));
                    } else {
                        dicSearchNum.put(shop.getId(), searchNum);
                        shop.setSearchNum(searchNum);
                    }
                }
                
                // 处理营业面积
                if (checkNotNull(rowData.getArea())) {
                    String strArea = rowData.getArea().trim();
                    if (!strArea.isEmpty()) {
                        try {
                            double area = Double.parseDouble(strArea);
                            shop.setArea(area);
                        } catch (NumberFormatException e) {
                            sb.append(String.format("第%d行的填的营业面积不是数字格式</br>", nI));
                        }
                    } else {
                        shop.setArea(0.0);
                    }
                }
                
                // 处理标签
                if (checkNotNull(rowData.getTagList())) {
                    String tagList = rowData.getTagList();
                    if (tagList != null && !tagList.trim().isEmpty()) {
                        shop.setTagList(Arrays.asList(tagList.split("/")));
                    } else {
                        shop.setTagList(null);
                    }
                }
                
                // 处理角标
                if (checkNotNull(rowData.getCorner())) {
                    String corner = rowData.getCorner();
                    if (corner.length() > 3) {
                        sb.append(String.format("第%d行的角标长度不能超过3个字符</br>", nI));
                    } else {
                        shop.setCorner(corner);
                    }
                }
                
                // 处理角标颜色
                if (checkNotNull(rowData.getConerColor())) {
                    String conerColor = rowData.getConerColor().trim();
                    if (conerColor.length() > 0 && conerColor.length() != 7) {
                        sb.append(String.format("第%d行的角标颜色格式不正确</br>", nI));
                    } else {
                        shop.setConerColor(conerColor);
                    }
                }
                
                // 处理点赞数
                if (checkNotNull(rowData.getPraiseSum())) {
                    String strPraiseSum = rowData.getPraiseSum().trim();
                    if (!strPraiseSum.isEmpty()) {
                        try {
                            int praiseSum = Integer.parseInt(strPraiseSum);
                            shop.setPraiseSum(praiseSum);
                        } catch (NumberFormatException e) {
                            sb.append(String.format("第%d行的填的点赞数不是数字格式</br>", nI));
                        }
                    } else {
                        shop.setPraiseSum(0);
                    }
                }
                
                // 处理排序权重
                if (checkNotNull(rowData.getRank())) {
                    String strRank = rowData.getRank().trim();
                    if (!strRank.isEmpty()) {
                        try {
                            int rank = Integer.parseInt(strRank);
                            shop.setRank(rank);
                        } catch (NumberFormatException e) {
                            sb.append(String.format("第%d行的填的排序权重不是数字格式</br>", nI));
                        }
                    } else {
                        shop.setRank(0);
                    }
                }
                
                // 处理主数据系统ID
                if (checkNotNull(rowData.getMainID())) {
                    shop.setMainID(rowData.getMainID().trim());
                }
                
                // 处理核销口令
                if (checkNotNull(rowData.getPasswordForVerify())) {
                    String passwordForVerify = rowData.getPasswordForVerify();
                    if (passwordForVerify.length() > 12) {
                        sb.append(String.format("第%d行的核销口令长度不能超过12个字符</br>", nI));
                    } else {
                        dicPasswordForVerify.put(shop.getId(), passwordForVerify);
                    }
                }
                
                // 处理卡优惠结束时间
                if (checkNotNull(rowData.getPromotionEndTime())) {
                    String strPromotionEndTime = rowData.getPromotionEndTime().trim();
                    if (!strPromotionEndTime.isEmpty()) {
                        try {
                            // 尝试解析Excel日期格式
                            LocalDateTime promotionEndTime = ShopPromotionDateParser.parse(strPromotionEndTime);
                            shop.setPromotionEndTime(promotionEndTime);
                        } catch (Exception e) {
                            sb.append(String.format("第%d行的填的卡优惠结束时间格式不正确</br>", nI));
                        }
                    } else {
                        shop.setPromotionEndTime(null);
                    }
                }
                
                // 检查是否有错误
                if (sb.length() == 0) {
                    shopList.add(shop);
                }
                sbError.append(sb);
                
                nI++;
            }
            
            // 保存商户数据
            int successCount = 0;
            for (Shop item : shopList) {
                // 检查快速查询号重复
                String searchNum = dicSearchNum.get(item.getId());
                if (searchNum != null && !searchNum.isEmpty()) {
                    Shop sp = shopRepository.findByMallIdAndSearchNumAndIdNotAndStatusNot(
                        item.getMallID(), searchNum, item.getId(), Status.Deleted);
                    if (sp != null) {
                        sbError.append(String.format("商户编号\"%d\"的快速查询号已被其他商户占用</br>", item.getId()));
                        continue;
                    }
                }

                // 检查核销口令重复
                String passwordForVerify = dicPasswordForVerify.get(item.getId());
                if (passwordForVerify != null && !passwordForVerify.isEmpty()) {
                    ShopConfig sp = shopConfigRepo.findByMallIdAndPasswordForVerifyAndShopIdNotAndStatusNot(
                        item.getMallID(), passwordForVerify, item.getId(), Status.Deleted);
                    if (sp != null) {
                        sbError.append(String.format("商户编号\"%d\"的核销口令已被其他商户占用</br>", item.getId()));
                        continue;
                    }
                }

                // 更新商户
                Shop nShop = shopRepository.findById(item.getId());
                item.setUpdateTime(LocalDateTime.now());
                item.setUpdator(user.getName());
                item.setUpdatorID(user.getId());

                // 处理核销口令
                if (passwordForVerify != null && !passwordForVerify.isEmpty()) {
                    ShopConfig spConfig = shopConfigRepo.findByMallIdAndShopId(item.getMallID(), item.getId());
                    if (spConfig == null) {
                        spConfig = new ShopConfig();
                        spConfig.setPasswordForVerify(passwordForVerify);
                        spConfig.setShopID(nShop.getId());
                        spConfig.setMallID(nShop.getMallID());
                        spConfig.setCreateTime(LocalDateTime.now());
                        spConfig.setCreator(user.getName());
                        spConfig.setCreatorID(user.getId());
                        spConfig.setUpdateTime(LocalDateTime.now());
                        spConfig.setUpdator(user.getName());
                        spConfig.setUpdatorID(user.getId());
                        shopConfigRepo.insert(spConfig);
                    } else {
                        spConfig.setPasswordForVerify(passwordForVerify);
                        spConfig.setUpdateTime(LocalDateTime.now());
                        spConfig.setUpdator(user.getName());
                        spConfig.setUpdatorID(user.getId());
                        shopConfigRepo.update(spConfig.getId(),spConfig);
                    }
                }
                
                shopRepository.updateWithAudit(item.getId(), item);
                successCount++;
            }

            // 至少有部分商户更新成功：m=1，由 d.err 区分全部成功/部分成功
            if (successCount > 0) {
                return ApiResponse.success(new ExcelUploadResponse(true, sbError.toString()));
            }
            // 没有任何商户被更新：m=0，错误信息放入 e
            return ApiResponse.fail("更新失败，没有商户被更新</br>" + sbError.toString());

        } catch (Exception e) {
            logger.error("上传Excel更新商户失败", e);
            return ApiResponse.fail("数据错误，请重试！");
        }
    }

    /**
     * 检测空值
     */
    private boolean checkNotNull(Object value) {
        return value != null && !value.toString().trim().isEmpty();
    }

    /**
     * 格式化业态名称
     */
    private void commercialTypeFormat(String commercialType) {
        if (commercialType != null && !commercialType.isEmpty()) {
            commercialType = commercialType.replace("_", "/");
            if (commercialType.endsWith("/")) {
                commercialType = commercialType.substring(0, commercialType.length() - 1);
            }
        }
    }

    // ==================== 4. 数据转换工具方法 ====================

    /**
     * 转换商户列表为Excel VO
     */
    private List<ShopExcelVO> convertToExcelVO(List<Shop> shopList) {
        List<ShopExcelVO> list = new ArrayList<>();
        for (Shop shop : shopList) {
            ShopExcelVO vo = new ShopExcelVO();
            vo.setId(shop.getId());
            vo.setName(shop.getName());
            vo.setSecondaryName(shop.getSecondaryName());
            // vo.setBlockName(shop.getBlockName());
            vo.setShopType(shop.getShopType() != null ? CommonEnum.getEnum(shop.getShopType(), ShopType.class).getDesc() : "");
            vo.setCommercialTypeName(shop.getCommercialTypeName());
            vo.setSubCommercialTypeName(shop.getSubCommercialTypeName());
            vo.setPerCost(shop.getPerCost());
            vo.setTelphoneList(formatTelphoneList(shop.getTelphoneList()));
            vo.setPromotionInfo(shop.getPromotionInfo());
            vo.setOpStatus(shop.getOpStatus() != null ? CommonEnum.getEnum(shop.getOpStatus(), OperatingStatus.class) != null ? CommonEnum.getEnum(shop.getOpStatus(), OperatingStatus.class).getDesc() : "" : "");
            vo.setBusinessHours(shop.getBusinessHours());
            vo.setDesc(shop.getDesc());
            vo.setShopCode(shop.getShopCode());
            vo.setAddress(shop.getAddress());
            vo.setSearchNum(shop.getSearchNum());
            vo.setPasswordForVerify(shop.getUpdator());
            vo.setArea(shop.getArea());
            vo.setTagList(formatTagList(shop.getTagList()));
            vo.setCorner(shop.getCorner());
            vo.setConerColor(shop.getConerColor());
            vo.setPraiseSum(shop.getPraiseSum());
            vo.setRank(shop.getRank());
            vo.setPinYin(shop.getPinYin());
            vo.setCommentCount(shop.getCommentCount());
            vo.setMainID(shop.getMainID());
            vo.setShelfOff(shop.getShelfOff() != null && shop.getShelfOff() ? "下架" : "上架");
            
            /* 地图楼层功能暂停：导出暂停读取楼层铺位号
            // 楼层铺位号
            if (shop.getShopFloorList() != null && !shop.getShopFloorList().isEmpty()) {
                StringBuilder floorDoorNo = new StringBuilder();
                for (ShopFloor sf : shop.getShopFloorList()) {
                    if (floorDoorNo.length() > 0) {
                        floorDoorNo.append(";");
                    }
                    floorDoorNo.append(sf.getFloorName());
                    if (sf.getDoorNo() != null && !sf.getDoorNo().isEmpty()) {
                        floorDoorNo.append(",").append(sf.getDoorNo());
                    }
                }
                vo.setFloorDoorNo(floorDoorNo.toString());
            }
            
            */
            list.add(vo);
        }
        return list;
    }

    private String formatTelphoneList(List<TelPhone> telphoneList) {
        if (telphoneList == null || telphoneList.isEmpty()) {
            return "";
        }
        StringBuilder sb = new StringBuilder();
        for (TelPhone tel : telphoneList) {
            if (sb.length() > 0) {
                sb.append("/");
            }
            if (tel.getPhoneRemark() != null && !tel.getPhoneRemark().isEmpty()) {
                sb.append(tel.getPhoneRemark()).append("：");
            }
            sb.append(tel.getPhone());
        }
        return sb.toString();
    }

    private String formatTagList(List<String> tagList) {
        if (tagList == null || tagList.isEmpty()) {
            return "";
        }
        return String.join("/", tagList);
    }
}
