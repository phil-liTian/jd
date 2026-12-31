package com.jd.paas.custom.api.contract.response.page;


import lombok.Data;

/**
 * 链接配置
 */
@Data
public class LinkConfigDTO {
    private String ID ;
   
    private Long MallID ;
   
    private Integer CmsType ;
   
    private String Url ;
   
    private Integer OptionType ;
   
    private String OptionTypeName ;
   
    private Integer OptionLevel1 ;
   
    private String optionLevel1Name ;
   
    private Integer OptionLevel2 ;
   
    private String OptionLevel2Name ;
   
    private String CategoryID ;
   
    private String SubCategoryID ;
   
    private Long RefID ;
   
    private String RefName ;
   
    private String JsEvent ;
   
    private String CategoryValue ;
   
    private Miniprogram Miniprogram ;
   
    private String ResDesc;

    @Data
    public static class Miniprogram
    {
       
        private String AppID ;
       
        private String Path;
       
        private String ExtraData ;
    }

}
