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
import { getArticleList } from '../../../extra/apis/home/index';
const scrollHeight = getApp().globalData.windowHeight;
Page(master.build({
    data: {
        scrollHeight: scrollHeight,
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/jywy/article/brandRecommend',
            _signid: 0,
            _tit: '品牌种草',
        },
        activeTab: 0,
        loading: false,
        rightArr: [],
        leftArr: [],
        tabs: [],
        list: [],
        pagination: {
            pi: 1,
            ps: 10,
        },
        /*  下拉刷新状态 */
        triggered: false,
    },
    onLoad: function () {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.options);
        this.getList();
    },
    /**
     * @describe: 获取积分列表
     * @user: holmes
     * @date: 2021/11/30
     * @params:
     * @return: promise
     */
    getList: function () {
        return __awaiter(this, void 0, void 0, function* () {
            const { pagination, list } = this.data;
            const { scid, cid, showart } = this.options;
            const res = yield getArticleList(Object.assign(Object.assign({}, pagination), { cid,
                scid, showArt: showart }));
            if (res.d && res.m) {
                const { domain, mallId } = getApp().globalData;
                const { c, l } = res.d;
                const listArr = list.concat(l.map(n => (Object.assign(Object.assign({}, n), { tagTitle: c.t, url: `${domain}a/content/${mallId}/article/detail?id=${n.ID}&t=${n.t}` }))));
                this.setData({
                    list: listArr,
                    loading: true,
                });
            }
        });
    },
    /* 下拉刷新 */
    onRefresh: function () {
        return __awaiter(this, void 0, void 0, function* () {
            if (this._freshing)
                return;
            this._freshing = true;
            this.data.list = [];
            this.data.pagination.pi = 1;
            try {
                yield this.getList();
            }
            catch (e) {
                console.log('%c onRefresh Error===>', 'font-size:20px;color:#5c5c;', e);
            }
            this.setData({
                triggered: false,
            });
            this._freshing = false;
        });
    },
    /* 上拉加载 */
    loadMore() {
        const { list, pagination: { ps, pi }, pagination, } = this.data;
        if (list.length % ps === 0) {
            pagination.pi = pi + 1;
            this.getList();
        }
    },
    //获取图片的宽高
    imgLoad(e) {
        let allLoad = true;
        const { index } = e.currentTarget.dataset;
        const { list } = this.data;
        list[index].width = e.detail.width;
        list[index].height = e.detail.height;
        list.map(item => {
            if (!item.height) {
                allLoad = false;
            }
        });
        //校验是否加载完毕
        if (allLoad) {
            this.setData({
                loading: false,
            });
            this.setLongImgArr();
        }
    },
    //设置数组的位置
    setLongImgArr() {
        const sourceArr = this.data.list;
        const leftArr = [];
        const rightArr = [];
        //处理数据
        sourceArr.forEach(item => {
            var leftHeight = this.getHeight(leftArr); //获取左边的高度
            var rightHeight = this.getHeight(rightArr); //获取右边的高度
            if (leftHeight > rightHeight) {
                rightArr.push(item);
            }
            else {
                leftArr.push(item);
            }
        });
        this.setData({
            rightArr,
            leftArr,
        });
    },
    getHeight(arr) {
        if (arr.length === 0)
            return 0;
        //计算各个位置的高度
        let total = 0;
        arr.map(item => {
            let imgHeight = (item.height / item.width) * 331;
            let titleHeight = item.t ? 28 + 12 : 0;
            let subtitleHeight = item.s ? 24 + 16 : 0;
            let authorHeight = item.a ? 67 : 0;
            let zanHeight = (item.rc === 0 || item.lc === 0 || item.rc || item.lc) && !item.iol && !item.isndb ? 62 : 0;
            total += imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight;
        });
        return total;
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
    onPullDownRefresh: function () { },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },
    /**
     * 用户点击右上角分享
     */
}));
