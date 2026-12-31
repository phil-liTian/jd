package com.jd.mallcoo.mp.task.core.service;

import com.jd.mallcoo.mp.common.enums.OperatingStatus;
import com.jd.mallcoo.mp.pojo.entity.Shop;
import com.jd.mallcoo.mp.task.core.repository.mongo.ShopRepository;
import org.apache.poi.ss.usermodel.*;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.File;
import java.io.FileInputStream;
import java.io.IOException;
import java.io.InputStream;
import java.time.LocalDateTime;
import java.util.HashMap;
import java.util.Map;

/**
 * 大悦城商铺导入服
 * 对应 .NET: DayuechengShopJob.ShopService
 */
@Service
public class DayuechengShopService {

    private static final Logger logger = LoggerFactory.getLogger(DayuechengShopService.class);

    @Autowired
    private ShopRepository shopRepository;

    // MarketID MallID 的映射表
    private static final Map<Integer, Integer> MARKET_TO_MALL_MAP = new HashMap<>();

    static {
        MARKET_TO_MALL_MAP.put(1, 10024);
        MARKET_TO_MALL_MAP.put(2, 10023);
        MARKET_TO_MALL_MAP.put(3, 12787);
        MARKET_TO_MALL_MAP.put(4, 10025);
        MARKET_TO_MALL_MAP.put(5, 10029);
        MARKET_TO_MALL_MAP.put(6, 12786);
        MARKET_TO_MALL_MAP.put(7, 12984);
        MARKET_TO_MALL_MAP.put(9, 10026);
        MARKET_TO_MALL_MAP.put(23, 10064);
        MARKET_TO_MALL_MAP.put(26, 10201);
        MARKET_TO_MALL_MAP.put(22, 13030);
        MARKET_TO_MALL_MAP.put(10, 10669);
        MARKET_TO_MALL_MAP.put(17, 10895);
        MARKET_TO_MALL_MAP.put(14, 10911);
        MARKET_TO_MALL_MAP.put(21, 11657);
        MARKET_TO_MALL_MAP.put(20, 11403);
        MARKET_TO_MALL_MAP.put(19, 13031);
        MARKET_TO_MALL_MAP.put(24, 13032);
        MARKET_TO_MALL_MAP.put(27, 13033);
        MARKET_TO_MALL_MAP.put(28, 12289);
        MARKET_TO_MALL_MAP.put(30, 11703);
        MARKET_TO_MALL_MAP.put(32, 11843);
        MARKET_TO_MALL_MAP.put(31, 12812);
        MARKET_TO_MALL_MAP.put(33, 12983);
        MARKET_TO_MALL_MAP.put(34, 11999);
        MARKET_TO_MALL_MAP.put(36, 12291);
        MARKET_TO_MALL_MAP.put(35, 12986);
        MARKET_TO_MALL_MAP.put(38, 12596);
        MARKET_TO_MALL_MAP.put(37, 12631);
        MARKET_TO_MALL_MAP.put(40, 12353);
        MARKET_TO_MALL_MAP.put(41, 12575);
        MARKET_TO_MALL_MAP.put(50, 12830);
        MARKET_TO_MALL_MAP.put(44, 12790);
        MARKET_TO_MALL_MAP.put(51, 12985);
        MARKET_TO_MALL_MAP.put(25, 10029);
    }

    /**
     * 处理Excel文件
     * 读取excel目录下的有xlsx文件，导入商铺数
     */
    public void processExcelFiles() {
        int totalExistingCount = 0;
        int totalNewCount = 0;

        try {
            // 获取excel目录
            String excelFolder = getExcelFolderPath();
            File folder = new File(excelFolder);

            if (!folder.exists() || !folder.isDirectory()) {
                logger.warn("Excel folder does not exist: {}", excelFolder);
                return;
            }

            File[] excelFiles = folder.listFiles((dir, name) -> name.toLowerCase().endsWith(".xlsx"));

            if (excelFiles == null || excelFiles.length == 0) {
                logger.info("No Excel files found in: {}", excelFolder);
                return;
            }

            for (File excelFile : excelFiles) {
                logger.info("Processing file: {}", excelFile.getName());

                int fileExistingCount = 0;
                int fileNewCount = 0;

                try (InputStream is = new FileInputStream(excelFile);
                     Workbook workbook = new XSSFWorkbook(is)) {

                    Sheet sheet = workbook.getSheetAt(0);

                    // 从第2行开始读取（跳过标题行）
                    for (int rowNum = 1; rowNum <= sheet.getLastRowNum(); rowNum++) {
                        Row row = sheet.getRow(rowNum);
                        if (row == null) {
                            continue;
                        }

                        // 读取market_id（第2列，索引1
                        Cell marketIdCell = row.getCell(1);
                        // 读取name（第3列，索引2
                        Cell nameCell = row.getCell(2);
                        // 读取shop_no（第11列，索引10
                        Cell shopNoCell = row.getCell(10);

                        if (marketIdCell == null || nameCell == null || shopNoCell == null) {
                            continue;
                        }

                        int marketId = getIntCellValue(marketIdCell);
                        String name = getStringCellValue(nameCell);
                        String shopNo = getStringCellValue(shopNoCell);

                        if (name == null || name.trim().isEmpty() || shopNo == null || shopNo.trim().isEmpty()) {
                            continue;
                        }

                        // 查找对应的MallID
                        Integer mallId = MARKET_TO_MALL_MAP.get(marketId);

                        if (mallId != null && mallId > 10000) {
                            Shop existingShop = shopRepository.getShop(mallId.longValue(),shopNo);

                            if (existingShop != null) {
                                // 记录存在
                                fileExistingCount++;
                                logger.info("Existing shop found: MallID={}, ShopCode={}", mallId, shopNo);
                            } else {
                                // 新增Shop数据
                                Shop newShop = new Shop();
                                newShop.setMallID(mallId.longValue());
                                newShop.setName(name);
                                newShop.setShopCode(shopNo);
                                newShop.setUpdateTime(LocalDateTime.now());
                                newShop.setUpdator("dayuecheng");
                                newShop.setUpdatorID(0L);
                                newShop.setCreateTime(LocalDateTime.now());
                                newShop.setCreator("dayuecheng");
                                newShop.setCreatorID(0L);
                                newShop.setShelfOff(true);
                                newShop.setStatus(0);
                                newShop.setOpStatus(OperatingStatus.Close.getCode());
                                newShop.setIsShowMP(false);

                                try {
                                    shopRepository.insert(newShop);
                                    fileNewCount++;
                                    logger.info("New shop added: MallID={}, ShopCode={}", mallId, shopNo);
                                } catch (Exception ex) {
                                    logger.error("Error inserting shop: MallID={}, ShopCode={}", mallId, shopNo, ex);
                                }
                            }
                        }
                    }
                } catch (IOException e) {
                    logger.error("Error reading Excel file: {}", excelFile.getName(), e);
                }

                totalExistingCount += fileExistingCount;
                totalNewCount += fileNewCount;
                logger.info("File processing complete. Existing shops: {}, New shops: {}",
                        fileExistingCount, fileNewCount);
            }

            logger.info("All files processed. Total existing shops: {}, Total new shops: {}",
                    totalExistingCount, totalNewCount);

        } catch (Exception ex) {
            logger.error("Error processing Excel files", ex);
        }
    }

    /**
     * 获取Excel文件夹路
     */
    private String getExcelFolderPath() {
        // 优先从配置读取，否则使用默认路径
        String userDir = System.getProperty("user.dir");
        return userDir + File.separator + "excel";
    }

    /**
     * 获取单元格的整数
     */
    private int getIntCellValue(Cell cell) {
        if (cell == null) {
            return 0;
        }
        switch (cell.getCellType()) {
            case NUMERIC:
                return (int) cell.getNumericCellValue();
            case STRING:
                try {
                    return Integer.parseInt(cell.getStringCellValue().trim());
                } catch (NumberFormatException e) {
                    return 0;
                }
            default:
                return 0;
        }
    }

    /**
     * 获取单元格的字符串
     */
    private String getStringCellValue(Cell cell) {
        if (cell == null) {
            return "";
        }
        switch (cell.getCellType()) {
            case STRING:
                return cell.getStringCellValue().trim();
            case NUMERIC:
                if (DateUtil.isCellDateFormatted(cell)) {
                    return cell.getDateCellValue().toString();
                }
                // 处理数字类型，去掉小数点后的.0
                double numericValue = cell.getNumericCellValue();
                if (numericValue == (long) numericValue) {
                    return String.valueOf((long) numericValue);
                }
                return String.valueOf(numericValue);
            case BOOLEAN:
                return String.valueOf(cell.getBooleanCellValue());
            case FORMULA:
                try {
                    return cell.getStringCellValue();
                } catch (Exception e) {
                    return String.valueOf(cell.getNumericCellValue());
                }
            default:
                return "";
        }
    }
}
