import { MockMethod } from "vite-plugin-mock";
import {
    mockDraftModel,
    mockNewDataListJson,
    mockTemplateDataJson,
    mockActivityTypeDict,
} from "./page-v2-edit-mock-data";
import { mockAppTempleteList } from "./page-app-templete-list";

/**
 * 旧版 Page/PageEdit 相关 mock 接口
 * 说明：
 *  - PageEdit 主页面（含 WxMiniLogin 登录页配置入口）由 nunjucks 渲染；
 *    页面加载后 page/pageedit.js 的 getList() 会 POST /Page/PageListView 拉取草稿列表；
 *  - “查看修改历史”打开 PageLogList 页面，page/pageloglist.js 再 POST /Page/PageLogListView 拉取历史列表。
 *  - 对齐新版 PageV2 分离范式：这两个接口返回标准 JSON {m,e,d:{data,pageIndex,pageSize,totalCount}}，
 *    由 PageEdit.njk 内注入的 dataFilter 用 <script id="PageListTemplate"> 模板 nunjucks.renderString 渲染成 HTML，
 *    再交给旧版 pageedit.js/pageloglist.js 的 $(sel).html(res)（旧版 JS 为静态资源不可改，只吃字符串）。
 *  - JSON 结构对齐真实接口 /api/mp/PageV2/PageListView 的返回。
 */

// 草稿列表 JSON（对齐真实接口 /api/mp/PageV2/PageListView 返回结构）
// 派生字段(PageTypeName/ApplyDataHtml/PublishStatusStr 等)由 PageEdit.njk 内 fillPageListItemFields 计算。
const pageListData = () => ({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 2,
    data: [
        {
            ID: 15148, MallID: 13803, AppId: 'wx0000000000000001',
            PlatForm: 1, PlatFormDesc: null,
            PageType: 1, PageTypeDesc: null,
            PageSettingName: '默认配置',
            Creator: 'mc_lsh610341', CreateTime: '2026-06-09 11:37:06',
            Updator: 'mc_lsh610341', UpdateTime: '2026-07-08 14:22:54',
            PublishState: 1, PublishStateDesc: null,
            IsActive: true, IsContainsH5: 1,
            HasJsonDraft: false,
            ApplyToPublish: [], ApplyToNotPublish: ['H5'],
            PageApplyPlatformList: [{ Guid: '', AppID: '|', PlatForm: 1, PlatFormDesc: '微信开放平台' }],
            PageDesc: null, Status: 1, StatusDesc: null, Verson: 2,
        },
        {
            ID: 15149, MallID: 13803, AppId: 'wx0000000000000002',
            PlatForm: 1, PlatFormDesc: null,
            PageType: 2, PageTypeDesc: null,
            PageSettingName: '草稿配置AA',
            Creator: 'mc_lsh610341', CreateTime: '2026-06-10 09:20:00',
            Updator: 'mc_lsh610341', UpdateTime: '2026-07-07 20:04:00',
            PublishState: 0, PublishStateDesc: null,
            IsActive: false, IsContainsH5: 0,
            HasJsonDraft: false,
            ApplyToPublish: [], ApplyToNotPublish: [],
            PageApplyPlatformList: [],
            PageDesc: null, Status: 1, StatusDesc: null, Verson: 2,
        },
    ],
});

// 配置修改历史 JSON（对齐 {m,e,d:{data,...}}，由 PageLogList.njk 内 #PageLogListTemplate渲染）
const pageLogListData = () => ({
    pageIndex: 1,
    pageSize: 10,
    totalCount: 2,
    data: [
        { PageSettingName: '默认配置', UpdateTime: '2026-07-30 10:00', Creator: '管理员', Updator: '管理员', Remark: '调整布局' },
        { PageSettingName: '草稿配置-历史记录', UpdateTime: '2026-07-29 15:30', Creator: '管理员', Updator: '管理员', Remark: '无' },
    ],
});

export default [
    {
        // 旧版编辑器初始化数据（PageEdit.njk appInit 中 getPageEditInitData 拉取后回填隐藏域）
        // 复用新版 page-v2-edit-mock-data 的数据，但走旧版独立路径。
        // pageedit.js initData()/TemplateData.init() 读取 #DraftModel / #NewDataListJson / #TemplateDataJson。
        // url: '/api-mock/mp/Page/PageEditInitData',
        // method: 'get',
        // response: () => ({
        //     m: 1,
        //     e: '',
        //     d: {
        //         EditAction: 'PageEdit',
        //         // 场景标识：对齐源码 PageController 按 action 注入的 platForm/pageType。
        //         // 前后端分离后由本接口返回，njk appInit 回填 #platForm/#pageType 隐藏域。
        //         // PlatForm: WeiXin=1 / Ali=2 / WeixinMini=11；PageType: IndexPage=1 / UCPage=2 / WxMiniLogin=3。
        //         // 当前 mock 给小程序登录场景(11/3)，可按需调整以模拟其它场景。
        //         PlatForm: 11,
        //         PageType: 3,
        //         DraftModel: mockDraftModel,
        //         NewDataListJson: mockNewDataListJson,
        //         TemplateDataJson: mockTemplateDataJson,
        //         ActivityTypeDict: mockActivityTypeDict,
        //         // 以下字段新版来自真实后端，mock-data 未提供，补占位值供 njk appInit 回填隐藏域使用
        //         AppTempleteList: mockAppTempleteList, // #AppTempleteList（rowedit.js selTmpl/getAppTempleteByID 读取的图文模板列表；至少含登录页行组件 TemplateID=107，否则 editPageItem 访问 tmpl.RowListType 报 null）
        //         UcSiteDomain: '', // #UcSiteDomain
        //         IsCanPublish: true, // #btnPub 显示依据
        //         IsAppIdSetting: true, // isAppIdSetting 列表左侧手机区域是否显示
        //         // 草稿配置数量（对应旧版 .cshtml value="@(draftList.Count)"）。
        //         // pageedit.js initEdit() 用 #HasSetting>0 判断显示配置列表(#divList) 还是"未配置页"(#divFirst)。
        //         // 与下方 /Page/PageListView mock 返回的草稿条数保持一致，>0 才会显示列表。
        //         DraftCount: 2,
        //     },
        // }),
    },
    {
        // 草稿列表（pageedit.js getList() 加载后填入 #divList .tableinner）
        // 注意：page/pageedit.js 内 AJAX 原样请求 /Page/PageListView（无 /api-mock/mp 前缀），
        // JS 为源码拷贝的静态资源不便修改，故 mock 直接注册前端实际请求的原始路径。
        // 对齐新版分离范式：返回标准 JSON，由 PageEdit.njk 内 dataFilter + #PageListTemplate 渲染成 HTML。
        // url: '/Page/PageListView',
        // method: 'post',
        // response: () => ({
        //     m: 1,
        //     e: 'success',
        //     d: pageListData(),
        // }),
    },
    {
        // 配置修改历史列表（pageloglist.js 加载后填入 #divList）
        // 对齐新版分离范式：返回标准 JSON，由 PageLogList.njk 内 dataFilter + #PageLogListTemplate 渲染成 HTML。
        // url: '/Page/PageLogListView',
        // method: 'post',
        // response: () => ({
        //     m: 1,
        //     e: 'success',
        //     d: pageLogListData(),
        // }),
    },
    {
        // 删除配置（列表删除弹窗 #btnConfirm_Delete 确定后 pageedit.js doDelete() 请求）。
        // 注意：源码 doDelete() success 读取 res.success / res.err（非标准 {m,e,d}），故按 JS 实际消费格式返回。
        // 该请求为源码 AJAX 原始路径（无 /api-mock/mp 前缀），直接注册前端实际请求路径。
        // url: '/Page/PageDoDelete',
        // method: 'post',
        // response: () => ({
        //     m: 1,
        //     e: 'success',
        //     d: pageLogListData(),
        // }),
    },
    {
        // 会员卡列表（UserInfoEditArea 中 cardUrl 引用）
        // url: '/api-mock/user/Member/CardList',
        // method: 'get',
        // response: () => ({
        //     m: 1,
        //     e: '',
        //     d: [
        //         { ID: 1, Name: '普通会员卡' },
        //         { ID: 2, Name: '银卡' },
        //         { ID: 3, Name: '金卡' },
        //     ],
        // }),
    },
    {
        // 付费会员列表（UserInfoEditArea 中 mpvipUrl 引用）
    //   url: '/api-mock/vip/MemberPlus/List',
    //     method: 'get',
    //     response: () => ({
    //         m: 1,
    //         e: '',
    //         d: [
    //             { ID: 101, Name: '尊享付费会员' },
    //         ],
    //     }),
    },
    {
        // 内容分类（page/flow.js getCategory() 请求 /Page/GetContentCategory）
        // 注意：旧版 flow.js 直接遍历响应作为数组（res[i].ID/Title），故此处返回裸数组而非 {m,e,d} 包装。
        // 该请求为源码 AJAX 原始路径（无 /api-mock/mp 前缀），直接注册前端实际请求路径。
        // url: '/Page/GetContentCategory',
        // method: 'get',
        // response: ({ query}: any) => {
        //     const parentId = Number((query && query.parentId) || 0);
        //     // parentId==0 返回一级分类，否则返回其子分类（此处提供简化 mock 数据）
        //     if (parentId === 0) {
        //         return [
        //             { ID: 54, Title: '推荐分类', ParentID: 0 },
        //             { ID: 55, Title: '生活服务', ParentID: 0 },
        //         ];
        //     }
        //     return [
        //         { ID: 72, Title: '测试王', ParentID: parentId },
        //         { ID: 50, Title: '生活家', ParentID: parentId },
        //         { ID: 35, Title: '娱乐1', ParentID: parentId },
        //     ];
        // },
    },
    {
        // 新建配置-点击“下一步”时校验配置名称是否重名（pageedit.js existsName() POST /Page/ExistsPageSettingName）。
        // 源码请求参数：mallID/platForm/pageType/ID/name。
        // ★关键坑：JS success 回调读取的是 res.data.exists（对象里的字段），不是 res.data 布尔值：
        //   2126 validator.showPageSettingNameValid($el, !res.data.exists, true)
        //   2128 if (res.data.exists == false || id) onNoExists()  // exists=false=不重名，继续下一步
        // 因此必须返回 data:{exists:false}，若误返 data:false 则 res.data.exists=undefined，onNoExists 不执行，编辑区不显示。
        // 该请求为源码 AJAX 原始裸路径（无 /api-mock/mp 前缀），直接注册前端实际请求路径。
        // url: '/Page/ExistsPageSettingName',
        // method: 'post',
        // response: () => ({
        //     success: true,
        //     err: '',
        //     data: { exists: false }, // exists=false=不重名，放行下一步
        // }),
    },
    {
        // 微信小程序登录页(PageType==3)编辑区加载时拉取快捷登录小程序列表（rowedit.js POST /Page/GetAppletConfig/）。
        // 源码 async:false，成功后 res.data.forEach(getHtml) 渲染到 #divRow .customized_login_list（带 bootstrapSwitch 开关）。
        // 返回结构：{data:[{AppletAppId,AppletAppName,IsOpenQuickLogin}]}。注意 URL 末尾带斜杠，与源码一致。
        // url: '/Page/GetAppletConfig/',
        // method: 'post',
        // response: () => ({
        //     data: [
        //         { AppletAppId: 'wxb9a28e310a0d016c', AppletAppName: '猫酷0310', IsOpenQuickLogin: false },
        //         { AppletAppId: 'wx2d72e437c5e8036f', AppletAppName: '艾逛测试66', IsOpenQuickLogin: false },
        //         { AppletAppId: 'wx6bba7e543076f357', AppletAppName: '猫酷0527', IsOpenQuickLogin: false },
        //         { AppletAppId: 'wx4b967a22c172d061', AppletAppName: '艾逛测试07', IsOpenQuickLogin: false },
        //         { AppletAppId: 'wxa92c329274ade7ea', AppletAppName: '新鸿基测试', IsOpenQuickLogin: false },
        //     ],
        // }),
    },
    {
        // 保存草稿 / 保存并发布第一步（pageedit.js doEdit() POST /Page/PageDoEdit）。
        // 源码：doEdit(isValidate, isPublish)。
        //   - 保存草稿 isValidate=0：success 后走 myReload 回列表；
        //   - 保存并发布 isValidate=1：success 后弹出 #divConfirm 确认框（此步仅保存草稿+校验，不发布）。
        // 返回 {success,err,data:新草稿ID}。
        // url: '/Page/PageDoEdit',
        // method: 'post',
        // response: () => ({
        //     success: true,
        //     err: '',
        //     data: 15215, // 新草稿 ID
        // }),
    },
    {
        // 保存并发布第二步：确认弹窗点击确认后，pageedit.js doPublish() POST /Page/PageDoPublish 正式发布。
        // 源码参数：mallID/id/remark/htmlListData/syncPlatForms/syncName/appId。
        // 返回 {success,err,data:发布ID}，success 后 myReload(1) 回列表。
        // url: '/Page/PageDoPublish',
        // method: 'post',
        // response: () => ({
        //     success: true,
        //     err: '',
        //     data: 29460, // 发布后 ID
        // }),
    },
] as MockMethod[];