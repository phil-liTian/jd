var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const common = require('../../../utils/common.js');
const master = require('../../../utils/app/master.js');
import { getLostArticleRegistrationRecordList, getServiceRegisterConfig } from '../../../extra/apis/lost/index';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        // 埋点信息
        _st_data: {
            _cp: 'wsk_custom/hj/lostregistrationlist',
            _signid: 0,
            _tit: '招领登记列表',
        },
        scrollHeight: getApp().globalData.windowHeight,
        headBarHeight: getApp().globalData.statusBarHeight + 44,
        serviceInfo: {},
        triggered: false,
        Page: {
            PageIndex: 0,
            PageSize: 8,
        },
        totalCount: 0,
        list: [],
    },
    onLoad: function () {
        this.getLostArticleRegistrationRecordList();
        this.getServiceRegisterConfig();
    },
    onReady: function () { },
    gotoRoute(e) {
        // const { id } = e.currentTarget.dataset
        // const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/wxhj/orderDetail?id=${id}&type=4`
        // common.goRoutePage(url)
    },
    // 触底加载
    loadMore() {
        if (!this.data.triggered && this.data.totalCount > this.data.list.length) {
            this.getLostArticleRegistrationRecordList(false);
        }
    },
    // 下拉刷新
    onRefresh() {
        if (this.data.triggered)
            return;
        this.getLostArticleRegistrationRecordList();
    },
    getLostArticleRegistrationRecordList(refresh = true) {
        return __awaiter(this, void 0, void 0, function* () {
            this.setData({
                triggered: true,
            });
            const data = {
                ProjectType: 1,
                Page: {
                    PageIndex: refresh ? 1 : this.data.Page.PageIndex + 1,
                    PageSize: this.data.Page.PageSize,
                },
            };
            const res = yield getLostArticleRegistrationRecordList(data).finally(() => {
                this.setData({
                    triggered: false,
                });
            });
            const resInfo = (res === null || res === void 0 ? void 0 : res.d) || {};
            this.setData({
                totalCount: resInfo.totalCount || 0,
                list: refresh ? (resInfo.data || []) : this.data.list.concat(resInfo.data || []),
                'Page.PageIndex': data.Page.PageIndex,
            });
        });
    },
    getServiceRegisterConfig() {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            const res = yield getServiceRegisterConfig({ Type: 4 });
            if (Array.isArray((_a = res === null || res === void 0 ? void 0 : res.data) === null || _a === void 0 ? void 0 : _a.Categories)) {
                res.data.Categories.forEach(categorie => {
                    categorie.label = categorie.Name;
                    categorie.value = categorie.ID;
                });
            }
            this.setData({
                serviceInfo: (res === null || res === void 0 ? void 0 : res.data) || {},
            });
        });
    },
}));
