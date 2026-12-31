import { request } from "@/utils/request";
import { exp } from "mathjs/lib/entry/pureFunctionsAny.generated";
const baseUrl = process.env.VUE_APP_CustomV3

//标签列表
export function getTagList(data) {
    return request({
        url: baseUrl + "/Community/GetTagList",
        data,
    });
}

export function updateTag(data){
    return request({
        url: baseUrl + "/Community/UpdateTag",
        data,
    });
}

export function getSelectTag(data){
    return request({
        url: baseUrl + "/Community/GetSelectTag",
        data,
    });
}

export function getLabel(data){
    return request({
        url: baseUrl + "/Community/GetTag",
        data,
    });
}
//全局配置
export function getConfig(data){
    return request({
        url: baseUrl + "/Community/GetConfig",
        data,
    });
}

export function updateBanner(data){
    return request({
        url: baseUrl + "/Community/UpdateBanner",
        data,
    });
}

export function updateRecommendCircles(data){
    return request({
        url: baseUrl + "/Community/UpdateRecommendCircles",
        data,
    });
}

export function updateThermalValue(data){
    return request({
        url: baseUrl + "/Community/UpdateThermalValue",
        data,
    });
}
//塘
export function getSelectCircle(data){
    return request({
        url: baseUrl + "/Community/GetSelectCircle",
        data,
    });
}

export function getCirclePage(data){
    return request({
        url: baseUrl + "/Community/GetCirclePage",
        data,
    });
}

export function getCircle(data){
    return request({
        url: baseUrl + "/Community/GetCircle",
        data,
    });
}

export function delCircle(data){
    return request({
        url: baseUrl + "/Community/DelCircle",
        data,
    });
}

export function changeCircleShop(data){
    return request({
        url: baseUrl + "/Community/ChangeCircleShop",
        data,
    });
}

//链接
export function getExternalLinkList(data){
    return request({
        url: baseUrl + "/Community/GetExternalLinkList",
        data,
    });
}

export function updateExternalLink(data){
    return request({
        url: baseUrl + "/Community/UpdateExternalLink",
        data,
    });
}

export function getExternalLink(data){
    return request({
        url: baseUrl + "/Community/GetExternalLink",
        data,
    });
}

export function deleteExternalLink(data){
    return request({
        url: baseUrl + "/Community/DeleteExternalLink",
        data,
    });
}

export function updateHasUploadVideo(data){
    return request({
        url: baseUrl + "/Community/UpdateHasUploadVideo",
        data,
    });
}

export function updateManageComment(data){
    return request({
        url: baseUrl + "/Community/UpdateManageComment",
        data,
    });
}

export function getCircleRelationship(data){
    return request({
        url: baseUrl + "/Community/GetCircleRelationship",
        data,
    });
}
//审核塘
export function getDraftCirclePage(data){
    return request({
        url: baseUrl + "/Community/GetDraftCirclePage",
        data,
    });
}

export function getDraftCircle(data){
    return request({
        url: baseUrl + "/Community/GetDraftCircle",
        data,
    });
}

export function auditDraftCircle(data){
    return request({
        url: baseUrl + "/Community/AuditDraftCircle",
        data,
    });
}

//评论
export function getCommentPage(data){
    return request({
        url: baseUrl + "/Community/GetCommentPage",
        data,
    });
}

export function delComment(data){
    return request({
        url: baseUrl + "/Community/DelComment",
        data,
    });
}

//文章
export function getArticlePage(data){
    return request({
        url: baseUrl + "/Community/GetArticlePage",
        data,
    });
}

export function delArticle(data){
    return request({
        url: baseUrl + "/Community/DelArticle",
        data,
    });
}

export function getArticle(data){
    return request({
        url: baseUrl + "/Community/GetArticle",
        data,
    });
}

export function auditArticle(data){
    return request({
        url: baseUrl + "/Community/AuditArticle",
        data,
    });
}

//研发配置
export function getExtendConfig(data){
    return request({
        url: baseUrl + "/Community/GetExtendConfig",
        data,
    });
}

export function updateExtendConfig(data){
    return request({
        url: baseUrl + "/Community/UpdateExtendConfig",
        data,
    });
}

//频道
export function getCommunityChannelList(data){
    return request({
        url: baseUrl + "/Community/GetCommunityChannelList",
        data,
    });
}

export function addCommunityChannel(data){
    return request({
        url: baseUrl + "/Community/AddCommunityChannel",
        data,
    });
}

//大标签，小标签
export function getCommunityLabelList(data){
    return request({
        url: baseUrl + "/Community/GetCommunityLabelList",
        data,
    });
}


export function addCommunityLabel(data){
    return request({
        url: baseUrl + "/Community/AddCommunityLabel",
        data,
    });
}

export function  getSelectLabel(data){
    return request({
        url: baseUrl + "/Community/GetSelectLabel",
        data,
    });
}

export function addTopic(data){
    return request({
        url: baseUrl + "/Community/AddTopic",
        data,
    });
}

export function getTopicList(data){
    return request({
        url: baseUrl + "/Community/GetTopicList",
        data,
    });
}

export function updateLabelStatus(data){
    return request({
        url: baseUrl + "/Community/UpdateLabelStatus",
        data,
    });
}


export function getTopic(data){
    return request({
        url: baseUrl + "/Community/GetTopic",
        data,
    });
}

export function bindLabel(data){
    return request({
        url: baseUrl + "/Community/BindLabel",
        data,
    });
}

export function updateTopicStatus(data){
    return request({
        url: baseUrl + "/Community/UpdateTopicStatus",
        data,
    });
}

export function getCommunityChannel(data){
    return request({
        url: baseUrl + "/Community/GetCommunityChannel",
        data,
    });
}

export function updateChannelRank(data){
    return request({
        url: baseUrl + "/Community/UpdateChannelRank",
        data,
    });
}

export function updateCommunityChannel(data){
    return request({
        url: baseUrl + "/Community/UpdateCommunityChannel",
        data,
    });
}

export function updateChannelStatus(data){
    return request({
        url: baseUrl + "/Community/UpdateChannelStatus",
        data,
    });
}

export function getSelectChannel(data){
    return request({
        url: baseUrl + "/Community/GetSelectChannel",
        data,
    });
}

export function getRecommendArticlePage(data){
    return request({
        url: baseUrl + "/Community/GetRecommendArticlePage",
        data,
    });
}

export function addRecommendArticle(data){
    return request({
        url: baseUrl + "/Community/AddRecommendArticle",
        data,
    });
}

export function updateRecommendArticleStatus(data){
    return request({
        url: baseUrl + "/Community/UpdateRecommendArticleStatus",
        data,
    });
}

export function updateRecommendArticleRank(data){
    return request({
        url: baseUrl + "/Community/UpdateRecommendArticleRank",
        data,
    });
}


export function updateThermalValueRange(data){
    return request({
        url: baseUrl + "/Community/UpdateThermalValueRange",
        data,
    });
}

export function updateArticleBaseLikeCount(data){
    return request({
        url: baseUrl + "/Community/UpdateArticleBaseLikeCount",
        data,
    });
}

export function bindChannelLabel(data){
    return request({
        url: baseUrl + "/Community/BindChannelLabel",
        data,
    });
}