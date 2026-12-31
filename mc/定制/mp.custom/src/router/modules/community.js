import Layout from "@/layout";
const bfc = [
  {
    path: "/a/custom/community",
    component: Layout,
    redirect: "/a/custom/community/tagList",
    children: [
      {
        path: "tagList",
        component: () => import("@/views/custom/community/tag/tagList.vue"),
        name: "TagList",
        meta: { title: "兴趣标签管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "banner",
        component: () => import("@/views/custom/community/config/banner.vue"),
        name: "Banner",
        meta: { title: "Banner位管理", icon: "custom", affix: true, mall: true }
      }
      ,
      {
        path: "recommendCircles",
        component: () => import("@/views/custom/community/config/recommendCircles.vue"),
        name: "RecommendCircles",
        meta: { title: "塘--推荐管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "externalLinkList",
        component: () => import("@/views/custom/community/externalLink/externalLinkList.vue"),
        name: "ExternalLinkList",
        meta: { title: "跳转管理", icon: "custom", affix: true, mall: true }
      }
      ,
      {
        path: "draftCircleList",
        component: () => import("@/views/custom/community/circle/draftCircleList.vue"),
        name: "DraftCircleList",
        meta: { title: "塘审核管理", icon: "custom", affix: true, mall: true }
      }
      ,
      {
        path: "draftCircleEdit",
        component: () => import("@/views/custom/community/circle/draftCircleEdit.vue"),
        name: "DraftCircleEdit",
        meta: { title: "塘申请详情", icon: "custom", affix: true, mall: true ,activeMenu: "DraftCircleList"}
      }
      ,
      {
        path: "circleList",
        component: () => import("@/views/custom/community/circle/circleList.vue"),
        name: "CircleList",
        meta: { title: "塘管理", icon: "custom", affix: true, mall: true }
      }
      ,
      {
        path: "circleEdit",
        component: () => import("@/views/custom/community/circle/circleEdit.vue"),
        name: "CircleEdit",
        meta: { title: "塘详情", icon: "custom", affix: true, mall: true ,activeMenu: "CircleList"}
      },
      {
        path: "commentList",
        component: () => import("@/views/custom/community/comment/commentList.vue"),
        name: "CommentList",
        meta: { title: "评论管理", icon: "custom", affix: true, mall: true }
      }
      ,
      {
        path: "articleList",
        component: () => import("@/views/custom/community/article/articleList.vue"),
        name: "ArticleList",
        meta: { title: "帖管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "articleEdit",
        component: () => import("@/views/custom/community/article/articleEdit.vue"),
        name: "ArticleEdit",
        meta: { title: "帖详情", icon: "custom", affix: true, mall: true ,activeMenu: "ArticleList"}
      },
      {
        path: "extendConfig",
        component: () => import("@/views/custom/community/config/extendConfig.vue"),
        name: "ExtendConfig",
        meta: { title: "研发配置", icon: "custom", affix: true, mall: true }
      },
      {
        path: "channelList",
        component: () => import("@/views/custom/community/channel/list.vue"),
        name: "ChannelList",
        meta: { title: "频道管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "labelList",
        component: () => import("@/views/custom/community/label/list.vue"),
        name: "LabelList",
        meta: { title: "标签管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "topicList",
        component: () => import("@/views/custom/community/topic/list.vue"),
        name: "TopicList",
        meta: { title: "话题管理", icon: "custom", affix: true, mall: true }
      },
      {
        path: "config",
        component: () => import("@/views/custom/community/config/config.vue"),
        name: "Config",
        meta: { title: "基础信息管理", icon: "custom", affix: true, mall: true }
      },
      {
        path:"recommendArticle",
        component: () => import("@/views/custom/community/article/recommendArticle.vue"),
        name: "RecommendArticle",
        meta: { title: "帖推荐管理", icon: "custom", affix: true, mall: true }
      }
    ]
  }
];
export default bfc;
