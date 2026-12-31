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
const common = require('../../../utils/common.js');
import { getCategoryListAll, getPromotionList } from '../../../extra/apis/promotion/index';
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: null,
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        tabs: [],
        promotions: [],
        activeTab: 0,
        triggered: false,
        pageSize: 10,
        type: '2',
    },
    onLoad: function (option) {
        if (option.t) {
            this.setData({
                type: option.t,
            });
        }
        if (this.data.type === '1') {
            this.setActiveTabs();
        }
        else {
            this.getCategoryListAll();
        }
    },
    onTabCLick() { },
    /**
     * @description 切换swiper
     * @param e
     * @returns
     */
    onChange(e) {
        var _a, _b;
        const index = e.detail.index;
        this.setData({
            activeTab: index,
        });
        // 存在数据则不请求
        if ((_b = (_a = this.data.promotions[index]) === null || _a === void 0 ? void 0 : _a.list) === null || _b === void 0 ? void 0 : _b.length) {
            return;
        }
        this.getPromotionList();
    },
    onReady: function () { },
    /**
     * @description 下拉重置筛选条件，刷新列表
     * @date 2021年11月30日
     * @returns
     */
    onRefresh() {
        if (this.data.triggered)
            return;
        this.setData({
            [`promotions[${this.data.activeTab}].list`]: [],
            [`promotions[${this.data.activeTab}].loadOtherMore`]: this.data.tabs[this.data.activeTab].title === '全部' || this.data.type === '2' ? true : false,
        });
        this.getPromotionList();
    },
    /**
     * @description 触底加载更多loadMore：加载正常列表; loadOtherMore：加载结束数据
     * @date 2021年11月30日
     * @returns
     */
    loadMore() {
        if (this.data.promotions[this.data.activeTab].loadMore) {
            this.getPromotionList(false);
            return;
        }
        if (this.data.promotions[this.data.activeTab].loadOtherMore) {
            this.getPromotionList(false, true);
        }
    },
    /**
     * @description 获取限时优惠tabs列表
     * @date 2021年11月30日
     */
    getCategoryListAll() {
        return __awaiter(this, void 0, void 0, function* () {
            this.data.tabs = [];
            const res = yield getCategoryListAll(2);
            if (Array.isArray(res === null || res === void 0 ? void 0 : res.d) && res.d.length) {
                res.d.map(tab => {
                    this.data.tabs.push({
                        title: tab.Name,
                        value: tab.ID,
                    });
                    this.data.promotions.push({
                        pageIndex: 1,
                        loadMore: true,
                        loadOtherMore: tab.Name === '全部' || this.data.type === '2',
                        list: [],
                    });
                });
                this.setData({
                    tabs: this.data.tabs,
                    promotions: this.data.promotions,
                    _st_data: {
                        _cp: 'wsk_custom/njjywy/promotionList',
                        _signid: 0,
                        _tit: '限时优惠',
                    },
                });
                this.getPromotionList();
            }
        });
    },
    /**
     * @description 获取活动tabs
     * @date 2021年11月30日
     */
    setActiveTabs() {
        const tbs = ['全部', '进行中', '已结束'];
        tbs.map((name, index) => {
            this.data.tabs.push({
                title: name,
                value: index - 1,
            });
            this.data.promotions.push({
                pageIndex: 1,
                loadMore: true,
                loadOtherMore: name === '全部' || this.data.type === '2',
                list: [],
            });
        });
        this.setData({
            tabs: this.data.tabs,
            promotions: this.data.promotions,
            _st_data: {
                _cp: 'wsk_custom/njjywy/activeList',
                _signid: 0,
                _tit: '活动报名',
            },
        });
        this.getPromotionList();
    },
    /**
     * @description 获取优惠列表
     * @param categoryID tabID
     */
    getPromotionList(refresh = true, other = false) {
        var _a;
        return __awaiter(this, void 0, void 0, function* () {
            const data = {
                MallID: getApp().globalData.mallId,
                Type: this.data.type,
                pageSize: this.data.pageSize,
                pageIndex: refresh ? 1 : this.data.promotions[this.data.activeTab].pageIndex + 1,
                dataType: other ? 1 : this.data.type === '1' ? this.data.tabs[this.data.activeTab].value : -1,
                orderField: 1,
                shopID: null,
                CategoryID: this.data.type === '2' ? this.data.tabs[this.data.activeTab].value : -2,
                SubCategoryID: -1,
                timeType: 0,
                isNeedSign: null,
            };
            wx.showLoading({
                title: '内容加载',
                mask: true,
            });
            const res = yield getPromotionList(data).finally(() => {
                this.setData({
                    triggered: false,
                });
                wx.hideLoading();
            });
            const moreKey = `promotions[${this.data.activeTab}].${other ? 'loadOtherMore' : 'loadMore'}`;
            if (Array.isArray((_a = res === null || res === void 0 ? void 0 : res.d) === null || _a === void 0 ? void 0 : _a.PromotionModelList)) {
                let PromotionModelList = this.formatList(res.d.PromotionModelList);
                this.setData({
                    [`promotions[${this.data.activeTab}].list`]: refresh ? PromotionModelList : this.data.promotions[this.data.activeTab].list.concat(PromotionModelList),
                    [`promotions[${this.data.activeTab}].pageIndex`]: PromotionModelList.length ? data.pageIndex : data.pageIndex - 1,
                    [moreKey]: PromotionModelList.length === data.pageSize,
                });
                this.setQuery(other);
                return;
            }
            this.setData({
                [moreKey]: false,
            });
            this.setQuery(other);
        });
    },
    /**
     * @description loadMore加载完，重置page参数加载loadOtherMore
     * @date 2021年11月30日
     * @param other
     */
    setQuery(other) {
        if (!other && (this.data.tabs[this.data.activeTab].title === '全部' || this.data.type === '2') && !this.data.promotions[this.data.activeTab].loadMore) {
            this.setData({
                [`promotions[${this.data.activeTab}].pageIndex`]: 0,
            });
            // 当前配置没有数据，请求已结束的数据
            this.getPromotionList(false, true);
        }
    },
    /**
     * @description 格式化活动|优惠列表
     * @param PromotionModelList
     * @returns
     */
    formatList(PromotionModelList) {
        PromotionModelList.forEach(promotion => {
            promotion.date = `有效期至${common.dateFormat(promotion.EndTime, 'yyyy.MM.dd')}`;
            promotion.SEDate = common.dateFormat(promotion.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(promotion.EndTime, 'yyyy.MM.dd');
            promotion.PhotoSmall = common.formatImgUrl(common.isNullOrEmpty(promotion.PhotoSmall) ? promotion.Photo : promotion.PhotoSmall, 360, 360, 1, 100, '_raw');
            promotion.Photo = common.formatImgUrl(promotion.Photo);
            const globalData = getApp().globalData;
            if (this.data.type === '2') {
                promotion.hrefUrl = `${globalData.domain}a/hui/${globalData.mallId}/promotion/detail?id=${promotion.ID}`;
            }
            else {
                promotion.hrefUrl = `${globalData.domain}a/hui/${globalData.mallId}/activity/detail${promotion.Version === 2 ? 'V2' : ''}?id=${promotion.ID}`;
            }
            switch (promotion.Status) {
                case 1:
                    promotion.tagName = '进行中';
                    promotion.btnName = '立即领取';
                    promotion.tagClassName = 'ing';
                    break;
                case 2:
                    promotion.tagName = '即将开始';
                    promotion.btnName = '优惠未开始';
                    promotion.tagClassName = 'wait';
                    break;
                case 3:
                    promotion.tagName = '已结束';
                    promotion.btnName = '优惠过期';
                    promotion.tagClassName = 'end';
                    break;
                default:
                    break;
            }
            if (promotion.Avatars && promotion.Avatars.length > 0) {
                for (var n in promotion.Avatars) {
                    if (common.isNullOrEmpty(promotion.Avatars[n])) {
                        promotion.Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png';
                    }
                    else {
                        if (promotion.Avatars[n].indexOf('http') == -1) {
                            promotion.Avatars[n] = common.formatImgUrl(promotion.Avatars[n], 32, 32, 1, 80);
                        }
                    }
                }
            }
        });
        return PromotionModelList;
    },
    onShareAppMessage() {
        return {};
    },
}));
