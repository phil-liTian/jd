package com.jd.mallcoo.cardvoucher.entity.tools;

import lombok.extern.slf4j.Slf4j;
import org.apache.poi.hssf.usermodel.HSSFWorkbook;
import org.apache.poi.ss.usermodel.*;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;

import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.time.ZoneOffset;
import java.util.ArrayList;
import java.util.List;

/**
 * 工具类
 */
@Slf4j
public class Util {

    // region 初始化

    /**
     * 主键
     */
    public static String _id = "_id";

    // endregion

    // region 日志中心配置

    /**
     * 卡券实体完整命名空间 + 点
     */
    public static final String ENTITY_NAMESPACE_DOT = "Mc.CardVoucher.Entity.";

    /**
     * 卡券在日志中心的类别标识
     */
    public static final int BZ_LOG_TYPE = 10;

    // endregion

    // region 将excel中的数据导入到DataTable中

    /**
     * 将excel中的数据导入到DataTable中
     *
     * @param fileName         文件地址
     * @param sheetName        excel工作薄sheet的名称
     * @param isFirstRowColumn 第一行是否是DataTable的列名
     * @return 返回的List<List<String>>
     */
    public static List<List<String>> excelToDataTable(String fileName, String sheetName, boolean isFirstRowColumn) {
        List<List<String>> data = new ArrayList<>();
        Workbook workbook = null;
        FileInputStream fs = null;

        try {
            fs = new FileInputStream(fileName);
            if (fileName.endsWith(".xlsx")) {
                workbook = new XSSFWorkbook(fs);
            } else if (fileName.endsWith(".xls")) {
                workbook = new HSSFWorkbook(fs);
            }

            Sheet sheet;
            if (sheetName != null && !sheetName.isEmpty()) {
                sheet = workbook.getSheet(sheetName);
                if (sheet == null) {
                    sheet = workbook.getSheetAt(0);
                }
            } else {
                sheet = workbook.getSheetAt(0);
            }

            if (sheet != null) {
                Row firstRow = sheet.getRow(0);
                if (firstRow != null) {
                    int cellCount = firstRow.getLastCellNum();
                    int startRow = 0;

                    List<String> headers = new ArrayList<>();
                    if (isFirstRowColumn) {
                        for (int i = firstRow.getFirstCellNum(); i < cellCount; i++) {
                            Cell cell = firstRow.getCell(i);
                            if (cell != null) {
                                String cellValue = getCellValue(cell);
                                if (cellValue != null) {
                                    headers.add(cellValue);
                                }
                            }
                        }
                        startRow = sheet.getFirstRowNum() + 1;
                    }

                    int rowCount = sheet.getLastRowNum();
                    for (int i = startRow; i <= rowCount; i++) {
                        Row row = sheet.getRow(i);
                        if (row == null) continue;

                        List<String> rowData = new ArrayList<>();
                        for (int j = row.getFirstCellNum(); j < cellCount; j++) {
                            Cell cell = row.getCell(j);
                            if (cell != null) {
                                rowData.add(getCellValue(cell));
                            } else {
                                rowData.add("");
                            }
                        }
                        data.add(rowData);
                    }
                }
            }

            return data;
        } catch (Exception ex) {
            log.error("Exception: {}", ex.getMessage(), ex);
            return null;
        } finally {
            try {
                if (fs != null) fs.close();
                if (workbook != null) workbook.close();
            } catch (IOException e) {
                log.error("Close resource error: {}", e.getMessage());
            }
        }
    }

    /**
     * 获取单元格值
     */
    private static String getCellValue(Cell cell) {
        if (cell == null) return "";
        switch (cell.getCellType()) {
            case STRING:
                return cell.getStringCellValue();
            case NUMERIC:
                if (DateUtil.isCellDateFormatted(cell)) {
                    return cell.getDateCellValue().toString();
                }
                return String.valueOf(cell.getNumericCellValue());
            case BOOLEAN:
                return String.valueOf(cell.getBooleanCellValue());
            case FORMULA:
                return cell.getCellFormula();
            default:
                return "";
        }
    }

    // endregion

    // region 导出Excel

    /**
     * 导出Excel
     *
     * @param dataList 数据列表
     * @param path     输出路径
     * @param fileName 文件名称
     * @param headers  表头
     */
    public static void exportExcel(List<List<String>> dataList, String path, String fileName, List<String> headers) {
        exportExcel(dataList, path, fileName, headers, "Sheet1");
    }

    /**
     * 导出Excel
     *
     * @param dataList 数据列表
     * @param path     输出路径
     * @param fileName 文件名称
     * @param headers  表头
     * @param tableName 表名
     */
    public static void exportExcel(List<List<String>> dataList, String path, String fileName, 
                                    List<String> headers, String tableName) {
        Workbook workbook = new HSSFWorkbook();
        Sheet sheet = workbook.createSheet(tableName);

        // 创建表头样式
        CellStyle headerCellStyle = workbook.createCellStyle();
        headerCellStyle.setBorderBottom(BorderStyle.THIN);
        headerCellStyle.setBorderLeft(BorderStyle.THIN);
        headerCellStyle.setBorderRight(BorderStyle.THIN);
        headerCellStyle.setBorderTop(BorderStyle.THIN);
        headerCellStyle.setAlignment(HorizontalAlignment.CENTER);

        Font headerFont = workbook.createFont();
        headerFont.setBold(true);
        headerCellStyle.setFont(headerFont);

        // 创建数据单元格样式
        CellStyle cellStyle = workbook.createCellStyle();
        cellStyle.setBorderBottom(BorderStyle.THIN);
        cellStyle.setBorderLeft(BorderStyle.THIN);
        cellStyle.setBorderRight(BorderStyle.THIN);
        cellStyle.setBorderTop(BorderStyle.THIN);

        // 写入表头
        Row headerRow = sheet.createRow(0);
        for (int i = 0; i < headers.size(); i++) {
            Cell cell = headerRow.createCell(i);
            cell.setCellValue(headers.get(i));
            cell.setCellStyle(headerCellStyle);
        }

        // 写入数据
        for (int i = 0; i < dataList.size(); i++) {
            Row dataRow = sheet.createRow(i + 1);
            List<String> rowData = dataList.get(i);
            for (int j = 0; j < rowData.size(); j++) {
                Cell cell = dataRow.createCell(j);
                cell.setCellValue(rowData.get(j));
                cell.setCellStyle(cellStyle);
            }
        }

        // 创建目录并写入文件
        try {
            Path dirPath = Paths.get(path);
            if (!Files.exists(dirPath)) {
                Files.createDirectories(dirPath);
            }

            FileOutputStream file = new FileOutputStream(path + File.separator + fileName);
            workbook.write(file);
            file.flush();
            file.close();
            workbook.close();
        } catch (IOException e) {
            log.error("Export excel error: {}", e.getMessage(), e);
        }
    }

    // endregion

    // region 递归删除文件夹目录及文件

    /**
     * 递归删除文件夹目录及文件
     *
     * @param dir 目录路径
     */
    public static void deleteFolder(String dir) {
        Path path = Paths.get(dir);
        if (Files.exists(path) && Files.isDirectory(path)) {
            File directory = path.toFile();
            File[] files = directory.listFiles();
            if (files != null) {
                for (File file : files) {
                    if (file.isFile()) {
                        file.delete();
                    } else {
                        deleteFolder(file.getAbsolutePath());
                    }
                }
            }
            directory.delete();
        }
    }

    // endregion

    // region 获取当前时间的天数

    /**
     * 获取当前时间的天数
     *
     * @return 天数
     */
    public static long getDaysNumber() {
        return LocalDateTime.now().toEpochSecond(ZoneOffset.UTC) / (24 * 60 * 60);
    }

    // endregion

    // region 获取指定日期的天数

    /**
     * 获取指定日期的天数
     *
     * @param appointDay 指定日期
     * @return 天数
     */
    public static long getAppointDaysNumber(LocalDateTime appointDay) {
        return appointDay.toEpochSecond(ZoneOffset.UTC) / (24 * 60 * 60);
    }

    // endregion

    /**
     * 发送者邮箱
     */
    public static String sendEmailFrom = "SysExcpMonitor@mallcoo.cn";

    /**
     * 发送者邮箱密码
     */
    public static String sendEmailPwd = "SeM190913";

    /**
     * 发件服务器
     */
    public static String emailHost = "smtp.exmail.qq.com";
}
