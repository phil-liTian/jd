package com.jd.mallcoo.mp.user.common.utils;

import com.alibaba.excel.EasyExcel;

import javax.servlet.http.HttpServletResponse;
import java.io.IOException;
import java.net.URLEncoder;
import java.nio.charset.StandardCharsets;
import java.util.List;

/**
 * @auth : xyy
 * @date : 2020-09-04
 */
public class ExcelUtils {
   /**
    * 导出到excel，默认xlsx格式
    */
   public static void exportToExcel(HttpServletResponse response, String fileName, String sheetName, List<?> data, Class<?> clazz) throws IOException {
      response.setContentType("application/vnd.ms-excel");
      fileName = URLEncoder.encode(fileName, StandardCharsets.UTF_8);
      //sheetName = URLEncoder.encode(sheetName, StandardCharsets.UTF_8);
      response.setHeader("Content-disposition", "attachment;filename=" + fileName + ".xlsx");
      try {
         EasyExcel.write(response.getOutputStream(), clazz).sheet(sheetName).doWrite(data);
      } catch (Exception ex) {
         throw new IOException(ex.getMessage());
      }


   }
}
