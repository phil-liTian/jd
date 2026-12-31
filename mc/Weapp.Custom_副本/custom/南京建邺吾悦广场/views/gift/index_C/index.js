var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
const master = require('../../../utils/app/master.js');
import { getGiftInfoList, getGiftCategoryList } from '../../../extra/apis/gift/index';
function initData() {
    const { windowHeight: scrollHeight, statusBarHeight } = getApp().globalData;
    return {
        scrollHeight,
        navigationBarHeight: statusBarHeight + 44,
    };
}
Page(master.build({
    data: Object.assign(Object.assign({}, initData()), { 
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/jywy/gift/index',
            _tit: '积分换礼',
        }, dropDownIndex: null, tabs: [], list: [], pagination: {
            pi: 1,
            ps: 10,
        }, 
        /*  下拉刷新状态 */
        triggered: false, loading: true, categoryActive: '', dropDownList: [
            {
                label: '积分兑换',
                title: '积分兑换',
                name: 'exchange',
                list: [],
                active: false,
            },
            {
                label: '默认排序',
                title: '默认排序',
                notShowPopup: true,
                name: 'order',
                active: false,
            },
            {
                label: '我可兑换',
                title: '我可兑换',
                notShowPopup: true,
                active: false,
                name: 'my',
            },
        ], categoryList: [] }),
    categorySelected(e) {
        var _a;
        const { index } = e.currentTarget.dataset;
        this.setData({
            categoryActive: index,
            [`categoryList[${index}].sort`]: '',
            [`dropDownList[0].activeTitle`]: (_a = this.data.categoryList[index]) === null || _a === void 0 ? void 0 : _a.title,
        });
    },
    sortTap(e) {
        const { sort } = e.currentTarget.dataset;
        const { categoryActive } = this.data;
        if (typeof categoryActive !== 'number') {
            return;
        }
        this.setData({
            [`categoryList[${categoryActive}].sort`]: sort,
        });
        this.getList(true);
    },
    dropdownShow(e) {
        const { show, index } = e.detail;
        /* 点击mask */
        if (typeof index !== 'number') {
            this.getList(true);
            return;
        }
        const { dropDownList } = this.data;
        this.data.dropdownShow = show;
        this.setData({
            dropdownShow: e.detail,
            dropDownIndex: index,
            [`dropDownList[${index}].active`]: !dropDownList[index].active,
        });
        if (dropDownList[index].notShowPopup) {
            this.getList(true);
        }
    },
    onLoad: function () {
        this.getGiftCategoryList();
    },
    getGiftCategoryList() {
        getGiftCategoryList().then(res => {
            var _a;
            if (res.d) {
                /* 过率全部 */
                const categoryList = (_a = res.d) === null || _a === void 0 ? void 0 : _a.map(n => ({
                    value: n.ID,
                    title: n.n,
                }));
                this.setData({
                    categoryList,
                });
                this.getList(true);
            }
        });
    },
    /**
     * @describe: 获取积分列表
     * @user: holmes
     * @date: 2021/11/30
     * @params:
     * @return: promise
     */
    getList: function (clearList) {
        return __awaiter(this, void 0, void 0, function* () {
            if (clearList) {
                this.data.pagination.pi = 1;
            }
            const { pagination, list, categoryList, categoryActive, dropDownList } = this.data;
            const item = categoryList[categoryActive];
            const res = yield getGiftInfoList(Object.assign(Object.assign({}, pagination), { cid: item === null || item === void 0 ? void 0 : item.value, ce: dropDownList[2].active ? 1 : '', bs: dropDownList[1].active ? '' : (item === null || item === void 0 ? void 0 : item.sort) === 'top' ? 0 : (item === null || item === void 0 ? void 0 : item.sort) === 'bottom' ? 1 : '' }));
            const nextList = clearList ? [] : list;
            if (res.d && res.m) {
                const { domain, mallId } = getApp().globalData;
                this.setData({
                    loading: false,
                    total: res.c,
                    list: nextList.concat(res.d.map(n => (Object.assign(Object.assign({}, n), { url: `${domain}a/gift/${mallId}/detail?gid=${n.id}` })))),
                });
            }
        });
    },
    onChange(e) {
        const index = e.detail.index;
        this.data.list = [];
        this.data.pagination.pi = 1;
        this.getList(this.data.tabs[index].value);
        this.setData({
            activeTab: index,
        });
    },
    /* 下拉刷新 */
    onRefresh: function () {
        return __awaiter(this, void 0, void 0, function* () {
            if (this._freshing) {
                return;
            }
            this._freshing = true;
            try {
                yield this.getList(true);
            }
            catch (e) {
                console.log('%c onRefresh Error===>', 'font-size:20px;color:#5c5c;', e);
            }
            wx.stopPullDownRefresh();
            this._freshing = false;
        });
    },
    /* 上拉加载 */
    loadMore() {
        const { list, pagination: { pi }, total, pagination, } = this.data;
        if (total > list.length) {
            pagination.pi = pi + 1;
            this.getList();
        }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
        this.onRefresh();
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
        this.loadMore();
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
        return {};
    },
}));
