package com.jd.mallcoo.mp.host.mp;

import com.alibaba.excel.EasyExcel;
import com.jd.mallcoo.mp.host.mp.model.ShopExcelImportDto;
import com.jd.mallcoo.mp.host.mp.vo.ShopExcelImportVO;
import org.apache.poi.hssf.usermodel.HSSFWorkbook;
import org.apache.poi.ss.usermodel.Row;
import org.apache.poi.ss.usermodel.Sheet;
import org.junit.jupiter.api.Test;

import java.io.ByteArrayInputStream;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.util.List;

import static org.junit.jupiter.api.Assertions.assertEquals;

public class ShopExcelTemplateParsingTest {

    @Test
    public void 新增商户模板移除街区后其余列仍可导入() throws IOException {
        String[] headers = {"ShopType", "Name", "SecondaryName", "CommercialTypeName", "SubCommercialTypeName",
                "PerCost", "TelphoneList", "PromotionInfo", "PromotionEndTime", "OpStatus", "BusinessHours",
                "Desc", "ShopCode", "Address", "SearchNum", "PasswordForVerify", "Area", "TagList", "Corner",
                "ConerColor", "PraiseSum", "Rank", "MainID"};
        byte[] xls = createXls(headers, 3, 21, 22);
        List<ShopExcelImportDto> rows = EasyExcel.read(new ByteArrayInputStream(xls))
                .sheet("商户").headRowNumber(2).head(ShopExcelImportDto.class).doReadSync();

        assertEquals(1, rows.size());
        assertEquals("餐饮", rows.get(0).getCommercialTypeName());
        assertEquals(42, rows.get(0).getRank());
        assertEquals("主数据-1", rows.get(0).getMainID());
    }

    @Test
    public void 批量更新模板移除街区后其余列仍可导入() throws IOException {
        String[] headers = {"ID", "ShopType", "Name", "SecondaryName", "CommercialTypeName",
                "SubCommercialTypeName", "PerCost", "TelphoneList", "PromotionInfo", "PromotionEndTime",
                "OpStatus", "BusinessHours", "Desc", "ShopCode", "Address", "SearchNum", "PasswordForVerify",
                "Area", "TagList", "Corner", "ConerColor", "PraiseSum", "Rank", "MainID"};
        byte[] xls = createXls(headers, 4, 22, 23);
        List<ShopExcelImportVO> rows = EasyExcel.read(new ByteArrayInputStream(xls))
                .sheet("商户").headRowNumber(2).head(ShopExcelImportVO.class).doReadSync();

        assertEquals(1, rows.size());
        assertEquals(100L, rows.get(0).getId());
        assertEquals("餐饮", rows.get(0).getCommercialTypeName());
        assertEquals("42", rows.get(0).getRank());
        assertEquals("主数据-1", rows.get(0).getMainID());
    }

    private byte[] createXls(String[] headers, int categoryColumn, int rankColumn, int mainIdColumn)
            throws IOException {
        try (HSSFWorkbook workbook = new HSSFWorkbook(); ByteArrayOutputStream output = new ByteArrayOutputStream()) {
            Sheet sheet = workbook.createSheet("商户");
            Row englishHeader = sheet.createRow(0);
            Row chineseHeader = sheet.createRow(1);
            for (int i = 0; i < headers.length; i++) {
                englishHeader.createCell(i).setCellValue(headers[i]);
                chineseHeader.createCell(i).setCellValue(headers[i]);
            }
            Row data = sheet.createRow(2);
            data.createCell(0).setCellValue(100);
            data.createCell(categoryColumn).setCellValue("餐饮");
            data.createCell(rankColumn).setCellValue(42);
            data.createCell(mainIdColumn).setCellValue("主数据-1");
            workbook.write(output);
            return output.toByteArray();
        }
    }
}
