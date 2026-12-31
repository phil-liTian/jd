package com.jd.mallcoo.cardvoucher.mp.service.util;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import lombok.extern.slf4j.Slf4j;
import org.apache.poi.ss.usermodel.*;
import org.apache.poi.xssf.usermodel.XSSFWorkbook;
import org.apache.poi.ss.usermodel.Workbook;
import org.springframework.stereotype.Component;
import org.springframework.web.multipart.MultipartFile;

import jakarta.servlet.http.HttpServletResponse;
import java.io.*;
import java.net.URLEncoder;
import java.util.List;
import java.util.Map;
import java.util.UUID;

/**
 * Excel工具类
 * 提供Excel文件的导入导出功能
 */
@Slf4j
@Component
public class ExcelUtil {


    private static final String SuportType="xlsx,xls";

    /**
     * 下载Excel文件
     *
     * @param fileName 文件名（不含扩展名）
     * @param content  HTML表格内容
     * @param response HTTP响应对象
     */
    public static void exportFile(String fileName, String content, HttpServletResponse response) {
        try {
            response.setCharacterEncoding("GB2312");
            response.setContentType("application/vnd.ms-excel;charset=gb2312");

            // 处理firefox文件名乱码问题
            String userAgent = response.getHeader("User-Agent");
            if (userAgent != null && userAgent.toLowerCase().contains("firefox")) {
                response.setHeader("Content-Disposition", 
                        "attachment;filename=\"" + fileName + ".xls\"");
            } else {
                response.setHeader("Content-Disposition", 
                        "attachment;filename=" + URLEncoder.encode(fileName + ".xls", "UTF-8"));
            }

            response.setHeader("Content-Encoding", "GB2312");

            StringWriter writer = new StringWriter();
            writer.write("<meta http-equiv='Content-Type' content='text/html;charset=gb2312'>\n");
            writer.write(content);
            
            response.getWriter().write(writer.toString());
            response.getWriter().flush();
        } catch (IOException e) {
            log.error("导出Excel文件失败", e);
            throw new RuntimeException("导出Excel文件失败", e);
        }
    }

    /**
     * 下载为XLS格式
     *
     * @param dataTable DataTable数据
     * @param title     下载文件名称、表名称
     * @param response  HTTP响应对象
     */
    public static void exportDownload(org.springframework.jdbc.support.rowset.SqlRowSet dataTable, 
                                       String title, HttpServletResponse response) {
        try {
            if (dataTable == null || !dataTable.next()) {
                response.setContentType("text/html;charset=UTF-8");
                response.getWriter().write("<script>alert('抱歉！当前查询暂时没有相关数据！');history.back();</script>");
                return;
            }
            dataTable.beforeFirst();

            StringBuilder printer = new StringBuilder();
            printer.append("<table border='1' width='100%'><tr>");
            
            // 获取列名
            for (int i = 1; i <= dataTable.getMetaData().getColumnCount(); i++) {
                printer.append("<td>").append(dataTable.getMetaData().getColumnName(i)).append("</td>");
            }
            printer.append("</tr>");

            int rowNum = 1;
            while (dataTable.next()) {
                rowNum++;
                printer.append("<tr>");
                for (int i = 1; i <= dataTable.getMetaData().getColumnCount(); i++) {
                    String value = dataTable.getString(i);
                    String columnType = dataTable.getMetaData().getColumnTypeName(i);
                    
                    if ("DECIMAL".equals(columnType) || "INT".equals(columnType) || "BIGINT".equals(columnType)) {
                        printer.append("<td>").append(value).append("</td>");
                    } else if ("DATE".equals(columnType) || "TIMESTAMP".equals(columnType) || "DATETIME".equals(columnType)) {
                        printer.append("<td style='vnd.ms-excel.numberformat:yyyy-M-dd'>").append(value).append("</td>");
                    } else {
                        printer.append("<td style='vnd.ms-excel.numberformat:@'>").append(value).append("</td>");
                    }
                }
                printer.append("</tr>");
            }
            printer.append("</table>");

            exportFile(title, printer.toString(), response);
        } catch (Exception e) {
            log.error("导出Excel失败", e);
            throw new RuntimeException("导出Excel失败", e);
        }
    }

    /**
     * 判断上传文件是否为Excel文件
     *
     * @param file 文件
     * @return 验证结果
     */
    public static Result excelTypeCheck(MultipartFile file) {
        if (file == null || file.isEmpty()) {
            return ResultBuilder.fail("未找到或上传的文件为空，请重试！");
        }

        String fileName = file.getOriginalFilename();
        if (fileName == null) {
            return ResultBuilder.fail(Code.FileNotSpecifiedFormat.getDesc());
        }

        String fileType = fileName.substring(fileName.lastIndexOf(".") + 1);
        String supportTypes = SuportType;
        
        if (supportTypes == null || !supportTypes.toLowerCase().contains(fileType.toLowerCase())) {
            return ResultBuilder.fail(Code.FileNotSpecifiedFormat.getDesc());
        }

        return ResultBuilder.success();
    }


    /**
     * 把文件流转换为DataTable
     *
     * @param file 上传的文件
     * @param path 保存路径
     * @return 返回的数据列表，每行数据用一个Map表示
     */
    public static List<Map<String, Object>> convertDataTable(MultipartFile file, String path) {
        try {
            String localPath = System.getProperty("user.dir") + File.separator + path;
            File dir = new File(localPath);
            if (!dir.exists()) {
                dir.mkdirs();
            }
            // 生成文件名称
            String fileName = UUID.randomUUID().toString().replace("-", "");
            // 文件后缀
            String originalFileName = file.getOriginalFilename();
            String type = originalFileName != null ? 
                    originalFileName.substring(originalFileName.lastIndexOf(".") + 1) : "xlsx";
            // 文件存储路径
            String fileSrc = localPath + File.separator + fileName + "." + type;
            // 保存文件
            file.transferTo(new File(fileSrc));
            // 读取文件并转换成DataTable
            return excelToDataTable(fileSrc, null, true);
        } catch (IOException e) {
            log.error("转换文件失败", e);
            throw new RuntimeException("转换文件失败", e);
        }
    }


    /**
     * 读取Excel文件
     *
     * @param filePath 文件路径
     * @return Workbook对象
     */
    public static Workbook readExcel(String filePath) {
        try (FileInputStream fis = new FileInputStream(filePath)) {
            return new XSSFWorkbook(fis);
        } catch (IOException e) {
            log.error("读取Excel文件失败: {}", filePath, e);
            throw new RuntimeException("读取Excel文件失败", e);
        }
    }

    /**
     * 获取单元格字符串值
     *
     * @param cell 单元格
     * @return 字符串值
     */
    public static String getCellStringValue(Cell cell) {
        if (cell == null) {
            return "";
        }
        switch (cell.getCellType()) {
            case STRING:
                return cell.getStringCellValue();
            case NUMERIC:
                if (DateUtil.isCellDateFormatted(cell)) {
                    return cell.getDateCellValue().toString();
                } else {
                    return String.valueOf((long) cell.getNumericCellValue());
                }
            case BOOLEAN:
                return String.valueOf(cell.getBooleanCellValue());
            case FORMULA:
                return cell.getCellFormula();
            default:
                return "";
        }
    }

    /**
     * 将excel中的数据导入到List<Map>中
     *
     * @param fileName 文件地址
     * @param sheetName excel工作薄sheet的名称
     * @param isFirstRowColumn 第一行是否是列名
     * @return 返回的数据列表，每行数据用一个Map表示，key为列名或索引
     */
    public static java.util.List<Map<String, Object>> excelToDataTable(String fileName, String sheetName, boolean isFirstRowColumn) {
        Workbook workbook = null;
        FileInputStream fis = null;
        Sheet sheet = null;
        java.util.List<java.util.Map<String, Object>> data = new java.util.ArrayList<>();
        int startRow = 0;
        java.util.List<String> columnNames = new java.util.ArrayList<>();
        
        try {
            fis = new FileInputStream(fileName);
            if (fileName.indexOf(".xlsx") > 0) { // 2007版本
                workbook = new XSSFWorkbook(fis);
            } else if (fileName.indexOf(".xls") > 0) { // 2003版本
                workbook = new org.apache.poi.hssf.usermodel.HSSFWorkbook(fis);
            } else {
                log.error("不支持的Excel文件格式: {}", fileName);
                return null;
            }

            if (sheetName != null && !sheetName.isEmpty()) {
                sheet = workbook.getSheet(sheetName);
                if (sheet == null) { // 如果没有找到指定的sheetName对应的sheet，则尝试获取第一个sheet
                    sheet = workbook.getSheetAt(0);
                }
            } else {
                sheet = workbook.getSheetAt(0);
            }
            
            if (sheet != null) {
                Row firstRow = sheet.getRow(0);
                if (firstRow == null) {
                    log.warn("Excel第一行为空");
                    return data;
                }
                
                int cellCount = firstRow.getLastCellNum(); // 一行最后一个cell的编号 即总的列数

                if (isFirstRowColumn) {
                    // 第一行作为列名
                    for (int i = firstRow.getFirstCellNum(); i < cellCount; ++i) {
                        Cell cell = firstRow.getCell(i);
                        if (cell != null) {
                            String cellValue = getCellStringValue(cell);
                            if (cellValue != null && !cellValue.isEmpty()) {
                                columnNames.add(cellValue);
                            } else {
                                columnNames.add("Column" + i);
                            }
                        } else {
                            columnNames.add("Column" + i);
                        }
                    }
                    startRow = sheet.getFirstRowNum() + 1;
                } else {
                    startRow = sheet.getFirstRowNum();
                    // 如果第一行不是列名，则生成默认列名
                    for (int i = 0; i < cellCount; i++) {
                        columnNames.add("Column" + i);
                    }
                }

                // 最后一行的标号
                int rowCount = sheet.getLastRowNum();
                for (int i = startRow; i <= rowCount; ++i) {
                    Row row = sheet.getRow(i);
                    if (row == null) { // 没有数据的行默认是null
                        continue;
                    }

                    java.util.Map<String, Object> dataRow = new java.util.HashMap<>();
                    for (int j = row.getFirstCellNum(); j < cellCount; ++j) {
                        if (j < columnNames.size()) {
                            String columnName = columnNames.get(j);
                            Cell cell = row.getCell(j);
                            if (cell != null) { // 同理，没有数据的单元格都默认是null
                                dataRow.put(columnName, getCellStringValue(cell));
                            } else {
                                dataRow.put(columnName, "");
                            }
                        }
                    }
                    data.add(dataRow);
                }
            }

            return data;
        } catch (Exception ex) {
            log.error("Excel导入异常: {}", ex.getMessage(), ex);
            return null;
        } finally {
            // 关闭资源
            if (fis != null) {
                try {
                    fis.close();
                } catch (IOException e) {
                    log.error("关闭文件流失败", e);
                }
            }
            if (workbook != null) {
                try {
                    workbook.close();
                } catch (IOException e) {
                    log.error("关闭工作簿失败", e);
                }
            }
        }
    }
}
