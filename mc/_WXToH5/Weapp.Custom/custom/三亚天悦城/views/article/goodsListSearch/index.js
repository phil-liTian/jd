import master from '../../../utils/app/master'
import { getList} from './api'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
function initData () {
    const {domain, mallId} = getApp().globalData
    return {
        goodsDetailUrl: `${domain}a/content/${mallId}/article/detail?id=`,
    }
}
Page(master.build({
    behaviors: [paginationBehaviors],
    data: {
        ...initData(),
        showInput: false,
        key: '',
        selectedCategory: 0,
        hasMoreCategory: false,
        pageSize: 9999,
    },
    onLoad () {
    },
    async getListApi (params) {
        const {selectedCategory, key} = this.data
        const res = await getList({
            cid: this.options.cid,
            scid: key || !selectedCategory ? null: selectedCategory,
            pi: params.pageIndex,
            ps: params.pageSize,
            showArt: 1,
        })
        if(!res.d) {
            return []
        }
        const {l} = res.d
        if(!key) {
            return l
        }
        return  l.filter(n => n.t.includes(key))
    },
    clearKey (){
        this.setData({
            key: '',
        })
        wx.navigateBack({
            delta: 1,
        })
    },
    inputHandler (e) {
        this.setData({
            key: e.detail.value,
        })
    },
    searchHandler () {
        this.data.pageIndex = 1
        this.getList(true)
    },
}))
