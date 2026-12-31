package com.jd.mallcoo.custom.mp.contract.response.taikoo;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 15:09
 * @Desc
 */
public class RelatedCategoryDto {
    private int categoryCode;
    private String categoryName;
    private List<SubCategoryDto> subCategorys;

    public static  class  SubCategoryDto{
        private int code;
        private String name;
        private boolean isMall;

        public int getCode() {
            return code;
        }

        public void setCode(int code) {
            this.code = code;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public boolean isMall() {
            return isMall;
        }

        public void setMall(boolean mall) {
            isMall = mall;
        }
    }

    public int getCategoryCode() {
        return categoryCode;
    }

    public void setCategoryCode(int categoryCode) {
        this.categoryCode = categoryCode;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public List<SubCategoryDto> getSubCategorys() {
        return subCategorys;
    }

    public void setSubCategorys(List<SubCategoryDto> subCategorys) {
        this.subCategorys = subCategorys;
    }
}
