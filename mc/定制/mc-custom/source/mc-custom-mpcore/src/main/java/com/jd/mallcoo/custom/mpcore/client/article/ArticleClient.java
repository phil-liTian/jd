package com.jd.mallcoo.custom.mpcore.client.article;

import com.github.lianjiatech.retrofit.spring.boot.annotation.Intercept;
import com.github.lianjiatech.retrofit.spring.boot.annotation.RetrofitClient;
import com.jd.mallcoo.custom.mpcore.client.McBaseResponse;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryResponse;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleSubCategoryRequest;
import com.jd.mallcoo.trace.utility.TraceInterceptor;

import retrofit2.http.Body;
import retrofit2.http.POST;

/**
 * 文章服务(content)
 */
@RetrofitClient(baseUrl = "${content.service.url:http://content.service-t.mallcoo.cn/}")
@Intercept(handler = TraceInterceptor.class)
public interface ArticleClient {

    /**
     * 文章分类列表
     */
    @POST("Article/GetArticleCategoryList")
    ArticleCategoryResponse GetArticleCategoryList(@Body ArticleCategoryRequest request);

    /**
     * 内容二级分类列表
     */
    @POST("Article/GetSubCategoryList")
    McBaseResponse<Object> GetSubCategoryList(@Body ArticleSubCategoryRequest request);
}