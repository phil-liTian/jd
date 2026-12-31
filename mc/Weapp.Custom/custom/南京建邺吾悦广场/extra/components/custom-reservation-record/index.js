var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
import common from '../common';
import { getReserveOrderList } from '../../apis/park/index';
Component({
    /**
     * 组件的属性列表
     */
    properties: {},
    lifetimes: {
        attached() {
            this.getReserveOrderList();
        }
    },
    /**
     * 组件的初始数据
     */
    data: {
        tabs: [{
                title: '历史订单',
                value: 1,
            },
            {
                title: '未履约订单',
                value: 2,
            }],
        selTab: 1,
        list: [],
        pageInfo: {
            PageIndex: 1,
            PageSize: 8,
        },
        loadMore: true,
        triggered: false,
    },
    /**
     * 组件的方法列表
     */
    methods: Object.assign(Object.assign({}, common.methods), { changeTab(e) {
            console.log(e);
            this.setData({
                selTab: parseInt(e.currentTarget.dataset.seltab),
            });
            this.getReserveOrderList();
        },
        // 下拉刷新
        onRefresh() {
            if (this.data.triggered)
                return;
            this.setData({
                list: [],
            });
            this.getReserveOrderList();
        },
        // 触底加载
        loadMore() {
            if (this.data.loadMore) {
                this.getReserveOrderList(false);
            }
        },
        getReserveOrderList(refresh = true) {
            return __awaiter(this, void 0, void 0, function* () {
                wx.showLoading({
                    title: '内容加载',
                    mask: true,
                });
                const data = {
                    NeedPage: true,
                    SearchType: this.data.selTab,
                    pageInfo: {
                        PageIndex: refresh ? 1 : this.data.pageInfo.PageIndex + 1,
                        PageSize: this.data.pageInfo.PageSize,
                    },
                };
                const res = yield getReserveOrderList(data).finally(() => {
                    this.setData({
                        triggered: false,
                    });
                    wx.hideLoading();
                });
                if (Array.isArray(res === null || res === void 0 ? void 0 : res.d)) {
                    res.d.forEach(order => {
                        order.link = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/njjywy/reservationDetail?id=${order.id}`;
                    });
                    this.setData({
                        list: refresh ? res.d : this.data.list.concat(res.d),
                        'pageInfo.PageIndex': res.d.length ? data.pageInfo.PageIndex : data.pageInfo.PageIndex - 1,
                    });
                }
                this.setData({
                    loadMore: !res.last,
                });
            });
        } }),
});
