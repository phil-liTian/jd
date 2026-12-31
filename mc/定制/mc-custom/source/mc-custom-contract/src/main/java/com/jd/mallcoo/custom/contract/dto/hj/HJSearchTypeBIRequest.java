package com.jd.mallcoo.custom.contract.dto.hj;

import cn.hutool.core.util.StrUtil;

public class HJSearchTypeBIRequest extends HJSearckKeyBIRequest {
    /**
     * 查找类型
     */
    private String searchType;
    /**
     * 选择项id
     */
    private Long chekedId;
    /**
     * 选择项title
     */
    private String checkedTitle;

    public String getSearchType() {
        return searchType;
    }

    public void setSearchType(String searchType) {
        this.searchType = searchType;
    }

    public Long getChekedId() {
        return chekedId;
    }

    public void setChekedId(Long chekedId) {
        this.chekedId = chekedId;
    }

    public String getCheckedTitle() {
        return checkedTitle;
    }

    public void setCheckedTitle(String checkedTitle) {
        this.checkedTitle = checkedTitle;
    }

    @Override
    public String validate() {
        if(StrUtil.isEmpty(searchType)){
            return "查找类型不能为空";
        }
        if(chekedId<=0){
            return "选择项ID错误";
        }
        return super.validate();
    }


    
}
