package com.jd.mallcoo.cardvoucher.common.utils;


import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.metadata.CellData;
import com.alibaba.excel.metadata.CellExtra;
import com.alibaba.excel.read.listener.ReadListener;
import org.apache.poi.hssf.usermodel.HSSFCell;
import org.apache.poi.hssf.usermodel.HSSFCellStyle;
import org.apache.poi.hssf.usermodel.HSSFDataFormat;
import org.apache.poi.hssf.usermodel.HSSFFont;
import org.apache.poi.hssf.usermodel.HSSFRow;
import org.apache.poi.hssf.usermodel.HSSFSheet;
import org.apache.poi.hssf.usermodel.HSSFWorkbook;
import org.apache.poi.ss.usermodel.BorderStyle;
import org.apache.poi.ss.usermodel.HorizontalAlignment;

import java.io.File;
import java.io.FileOutputStream;
import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.ArrayList;
import java.util.List;
import java.util.Map;
import java.util.Scanner;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * Excel帮助类
 * 对应 C#: ExcelHelper
 */
public class ExcelHelper {

    /**
     * 读取 Excel 文件内容到 List 中
     *
     * @param fileName 文件名
     * @param <T>      数据类型
     * @return 数据列表
     */
    public static <T> List<T> readExcel(String fileName, Class<T> clazz) {
        List<T> dataList = new ArrayList<>();

        EasyExcel.read(fileName, clazz, new ReadListener<T>() {
            @Override
            public void onException(Exception e, AnalysisContext analysisContext) throws Exception {

            }

            @Override
            public void invokeHead(Map<Integer, CellData> map, AnalysisContext analysisContext) {

            }

            @Override
            public void invoke(T data, AnalysisContext context) {
                dataList.add(data);
            }

            @Override
            public void extra(CellExtra cellExtra, AnalysisContext analysisContext) {

            }

            @Override
            public void doAfterAllAnalysed(AnalysisContext context) {
                // 读取完成
            }

            @Override
            public boolean hasNext(AnalysisContext analysisContext) {
                return false;
            }
        }).sheet().doRead();

        return dataList;
    }

    /**
     * 读取 Excel 文件（交互式）
     *
     * @param <T> 数据类型
     * @return 数据列表
     */
    public static <T> List<T> readExcelInteractive(Class<T> clazz) {
        Scanner scanner = new Scanner(System.in);
        System.out.println("请输入要读取的文件名(包含磁盘的完整物理路径)");
        String fileName = scanner.nextLine();

        // 输入的文件校验
        if (fileName == null || fileName.trim().isEmpty()) {
            System.out.println("文件名不能为空，请重新操作！");
            System.out.println("------------------------------------------");
            return readExcelInteractive(clazz);
        }

        File file = new File(fileName);
        if (!file.exists()) {
            System.out.println("未找到该文件，请重新输入");
            System.out.println("------------------------------------------");
            return readExcelInteractive(clazz);
        }

        return readExcel(fileName, clazz);
    }

    /**
     * 读取多个excel文件内容到 List 中（要求多个excel的格式相同）
     *
     * @param folderName 文件夹名
     * @param clazz      数据类型
     * @param <T>        数据类型
     * @return 合并后的数据列表
     */
    public static <T> List<T> readBatchExcel(String folderName, Class<T> clazz) throws IOException {
        List<T> result = new ArrayList<>();

        try (Stream<Path> paths = Files.walk(Paths.get(folderName))) {
            List<String> fileNames = paths
                    .filter(Files::isRegularFile)
                    .filter(p -> p.toString().endsWith(".xlsx") || p.toString().endsWith(".xls"))
                    .map(Path::toString)
                    .collect(Collectors.toList());

            for (String fileName : fileNames) {
                result.addAll(readExcel(fileName, clazz));
            }
        }

        return result;
    }

    /**
     * 读取多个excel文件内容（交互式）
     *
     * @param <T> 数据类型
     * @return 合并后的数据列表
     */
    public static <T> List<T> readBatchExcelInteractive(Class<T> clazz) throws IOException {
        Scanner scanner = new Scanner(System.in);
        System.out.println("请输入要读取的文件夹名(包含磁盘的完整物理路径)");
        String folderName = scanner.nextLine();

        // 输入的文件夹路径校验
        if (folderName == null || folderName.trim().isEmpty()) {
            System.out.println("文件夹路径不能为空，请重新操作！");
            System.out.println("------------------------------------------");
            return readBatchExcelInteractive(clazz);
        }

        File folder = new File(folderName);
        if (!folder.exists() || !folder.isDirectory()) {
            System.out.println("未找到该文件夹，请重新输入");
            System.out.println("------------------------------------------");
            return readBatchExcelInteractive(clazz);
        }

        return readBatchExcel(folderName, clazz);
    }


    /**
     * 写入 Excel 文件
     *
     * @param fileName 文件名
     * @param data     数据列表
     * @param <T>      数据类型
     */
    public static <T> void writeExcel(String fileName, List<T> data) {
        EasyExcel.write(fileName, data.get(0).getClass()).sheet().doWrite(data);
    }

    /**
     * 写入 Excel 文件（指定Sheet名称）
     *
     * @param fileName  文件名
     * @param sheetName Sheet名称
     * @param data      数据列表
     * @param <T>       数据类型
     */
    public static <T> void writeExcel(String fileName, String sheetName, List<T> data) {
        EasyExcel.write(fileName, data.get(0).getClass()).sheet(sheetName).doWrite(data);
    }

    /**
     * 简单的无类型Excel读取（返回List<List<String>>）
     *
     * @return 数据表
     */
    public static List<List<String>> readExcel() {
        List<List<String>> dataList = new ArrayList<>();
        Scanner scanner = new Scanner(System.in);
        System.out.println("请输入要读取的文件名(包含磁盘的完整物理路径)");
        String fileName = scanner.nextLine();

        if (fileName == null || fileName.trim().isEmpty()) {
            System.out.println("文件名不能为空，请重新操作！");
            System.out.println("------------------------------------------");
            return readExcel();
        }

        File file = new File(fileName);
        if (!file.exists()) {
            System.out.println("未找到该文件，请重新输入");
            System.out.println("------------------------------------------");
            return readExcel();
        }

        EasyExcel.read(fileName, new ReadListener<List<String>>() {
            @Override
            public void onException(Exception e, AnalysisContext analysisContext) throws Exception {

            }

            @Override
            public void invokeHead(Map<Integer, CellData> map, AnalysisContext analysisContext) {

            }

            @Override
            public void invoke(List<String> data, AnalysisContext context) {
                dataList.add(data);
            }

            @Override
            public void extra(CellExtra cellExtra, AnalysisContext analysisContext) {

            }

            @Override
            public void doAfterAllAnalysed(AnalysisContext context) {
                // 读取完成
            }

            @Override
            public boolean hasNext(AnalysisContext analysisContext) {
                return false;
            }
        }).sheet().doRead();

        return dataList;
    }

    /**
     * 导出Excel
     *
     * @param data         数据列表，每个Map代表一行，key为列名，value为单元格值
     * @param fullFilePath 完整文件路径（包含路径和文件名）
     */
    public static void exportExcel(List<Map<String, Object>> data, String fullFilePath) {
        String path = fullFilePath.substring(0, fullFilePath.lastIndexOf("\\") + 1);
        String fileName = fullFilePath.substring(fullFilePath.lastIndexOf("\\") + 1);
        exportExcel(data, path, fileName, "Sheet1");
    }

    public static void exportExcel(List<Map<String, Object>> data, String path, String fileName) {
        exportExcel(data, path, fileName, "");
    }

    /**
     * 导出Excel
     *
     * @param data      数据列表，每个Map代表一行，key为列名，value为单元格值
     * @param path      输出路径
     * @param fileName  文件名称
     * @param tableName 表名，默认为"Sheet1"
     */
    public static void exportExcel(List<Map<String, Object>> data, String path, String fileName, String tableName) {
        if (tableName == null || tableName.trim().isEmpty()) {
            tableName = "Sheet1";
        }
        HSSFWorkbook hSSFWorkbook = new HSSFWorkbook();
        HSSFSheet sheet = hSSFWorkbook.createSheet(tableName);

        // 创建表头样式
        HSSFCellStyle headerStyle = hSSFWorkbook.createCellStyle();
        headerStyle.setBorderBottom(BorderStyle.THIN);
        headerStyle.setBorderLeft(BorderStyle.THIN);
        headerStyle.setBorderRight(BorderStyle.THIN);
        headerStyle.setBorderTop(BorderStyle.THIN);
        headerStyle.setAlignment(HorizontalAlignment.CENTER);
        HSSFFont font = hSSFWorkbook.createFont();
        font.setBold(true);
        headerStyle.setFont(font);

        // 创建数据样式
        HSSFCellStyle dataStyle = hSSFWorkbook.createCellStyle();
        dataStyle.setDataFormat(HSSFDataFormat.getBuiltinFormat("@"));
        dataStyle.setBorderBottom(BorderStyle.THIN);
        dataStyle.setBorderLeft(BorderStyle.THIN);
        dataStyle.setBorderRight(BorderStyle.THIN);
        dataStyle.setBorderTop(BorderStyle.THIN);
        HSSFFont dataFont = hSSFWorkbook.createFont();
        dataFont.setBold(false);
        dataStyle.setFont(dataFont);

        if (data != null && !data.isEmpty()) {
            // 创建表头行
            Map<String, Object> firstRow = data.get(0);
            HSSFRow headerRow = sheet.createRow(0);
            int columnIndex = 0;
            for (String columnName : firstRow.keySet()) {
                HSSFCell cell = headerRow.createCell(columnIndex);
                cell.setCellValue(columnName);
                cell.setCellStyle(headerStyle);
                columnIndex++;
            }

            // 创建数据行
            for (int rowIndex = 0; rowIndex < data.size(); rowIndex++) {
                HSSFRow row = sheet.createRow(rowIndex + 1);
                Map<String, Object> rowData = data.get(rowIndex);
                columnIndex = 0;
                for (String columnName : firstRow.keySet()) {
                    HSSFCell cell = row.createCell(columnIndex);
                    Object value = rowData.get(columnName);
                    cell.setCellValue(value != null ? value.toString() : "");
                    cell.setCellStyle(dataStyle);
                    columnIndex++;
                }
            }
        }

        // 确保目录存在
        File dir = new File(path);
        if (!dir.exists()) {
            dir.mkdirs();
        }

        // 写入文件
        try (FileOutputStream fileStream = new FileOutputStream(path + fileName)) {
            hSSFWorkbook.write(fileStream);
            fileStream.flush();
        } catch (IOException e) {
            throw new RuntimeException("导出Excel失败", e);
        }
    }
}