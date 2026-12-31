package com.jd.mallcoo.custom.mpcore.service.custom;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mpcore.client.article.ArticleClient;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryResponse;
import com.jd.mallcoo.custom.mpcore.client.content.ContentClient;
import com.jd.mallcoo.custom.mpcore.client.content.dto.GetModuleListRequest;
import com.jd.mallcoo.custom.mpcore.client.content.dto.ModuleModel;
import com.jd.mallcoo.custom.mpcore.client.content.ContentClient;
import com.jd.mallcoo.custom.mpcore.client.content.dto.GetModuleListRequest;
import com.jd.mallcoo.custom.mpcore.client.content.dto.ModuleModel;
import com.jd.mallcoo.custom.mpcore.client.article.ArticleClient;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.article.dto.ArticleCategoryResponse;
import com.jd.mallcoo.custom.mpcore.client.gift.GiftClient;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftCategoryRequest;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftCategoryResponse;
import com.jd.mallcoo.custom.mpcore.client.gift.dto.GiftListRequest;
import com.jd.mallcoo.custom.mpcore.client.hui.HuiClient;
import com.jd.mallcoo.custom.mpcore.client.hui.dto.PromotionListWithTotalRequest;
import com.jd.mallcoo.custom.mpcore.client.medal.MedalClient;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.MedalRequest;
import com.jd.mallcoo.custom.mpcore.client.medal.dto.getMedalListByMallIDRequest;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-07-06
 */
@Service
public class CommonService extends ServiceBase {

    //region 积分换礼
    @Autowired
    private GiftClient giftClient;

    /**
     * 获取礼品列表
     *
     * @param request
     * @return
     */
    public ResultVO getGiftList(GiftListRequest request) {
        return giftClient.GetGiftList(request);
    }

    /**
     * 获取礼品分类
     *
     * @return
     */
    public GiftCategoryResponse getGiftCategoryList(GiftCategoryRequest request) {
        return giftClient.GetGiftCategoryList(request);
    }

    //endregion

    //region 文章
    @Autowired
    private ArticleClient articleClient;

    /**
     * 获取文章分类列表
     *
     * content 服务约定：ParentID=0 只返回根节点(IsRoot=true)，ParentID>0 返回该父级下的直接子级。
     * 当调用方未指定 ParentID（null 或 0）时，第一层业务分类实际挂在根节点之下，
     * 因此需要查询两次：先用 ParentID=0 拿到根节点，再用根节点 ID 查询其子级作为第一层返回。
     *
     * @param request
     * @return
     */
    public ArticleCategoryResponse getArticleCategoryList(ArticleCategoryRequest request) {
        boolean queryFirstLevel = request.ParentID == null || request.ParentID == 0L;
        if (!queryFirstLevel) {
            return articleClient.GetArticleCategoryList(request);
        }

        // 第一次：查询根节点（ParentID=0）
        request.ParentID = 0L;
        ArticleCategoryResponse rootResp = articleClient.GetArticleCategoryList(request);
        if (rootResp == null || rootResp.getCode() != 1
                || rootResp.getData() == null || rootResp.getData().isEmpty()) {
            return rootResp;
        }

        // 第二次：用根节点 ID 查询其子级作为第一层分类
        Long rootId = rootResp.getData().get(0).ID;
        if (rootId == null) {
            return rootResp;
        }
        request.ParentID = rootId;
        return articleClient.GetArticleCategoryList(request);
    }
    //endregion

    //region 活动
    @Autowired
    private HuiClient huiClient;

    /**
     * 获取活动列表
     *
     * @param request
     * @return
     */
    public ResultVO getActivityList(PromotionListWithTotalRequest request) {
        return huiClient.GetListWithTotal(request);
    }
    //endregion


    //region 勋章
    @Autowired
    private MedalClient medalClient;

    /**
     * 获取勋章列表
     *
     * @param request
     * @return
     */
    public ResultVO getMedalList(MedalRequest request) {
        return medalClient.getMedalList(request);
    }

    /**
     * 获取勋章列表
     *
     * @param request
     * @return
     */
    public ResultVO getMedalListByMallID(BaseMallIDRequest request) {
        return medalClient.getMedalListByMallID(new getMedalListByMallIDRequest() {{
            setMallId(request.getMallID());
        }});
    }
    //endregion

    //region 商场服务模块
    @Autowired
    private ContentClient contentClient;

    /**
     * 获取商场服务列表
     *
     * @param request 请求参数，包含商场ID、状态、分页信息
     * @return 商场服务模块列表
     */
    public BizResult<List<ModuleModel>> getModuleList(GetModuleListRequest request) {
        var response = contentClient.GetModuleList(request);
        if (response.getCode() == 1) {
            return new BizResult<>(response.getData());
        }
        return new BizResult<>(response.getCode(), response.getMessage());
    }
    //endregion

    //region
    //endregion
}
