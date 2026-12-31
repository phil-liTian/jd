import master from '../../../utils/app/master'
import {getCategoryList, getList} from './api'
import {getRect} from '../../../extra/util'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
function initData (options) {
    const {domain, mallId} = getApp().globalData
    return {
        goodsDetailUrl: `${domain}a/content/${mallId}/article/detail?id=`,
        searchUrl: `${domain}a/custom/${mallId}/goodsListSearch?cid=${options.cid}`,
    }
}
Page(master.build({
    behaviors: [paginationBehaviors],
    data: {
        pageSize: 9999,
    },
    onLoad () {
        this.getCategoryList()
        this.getList()
        this.setData(initData(this.options))
    },
    async getListApi (params) {
        const { key,selectedCategory} = this.data
        const res = await getList({
            cid: this.options.cid,
            pi: params.pageIndex,
            ps: params.pageSize,
            showArt: 1,
            scid: selectedCategory === 0 ? '' : selectedCategory,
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
    init () {
        getRect(this,'.category-list').then(res => {
            const {width } = res[0]
            const {windowWidth} = wx.getSystemInfoSync()
            console.log(width, windowWidth / 375 * 350, res[0])
            if(width > windowWidth / 375 * 350 ) {
                this.setData({
                    hasMoreCategory: true,
                })
            }
        })
    },
    getCategoryList () {
        getCategoryList({
            pi: 1,
            ps: 999,
            pid: this.options.cid,
        }).then(res => {
            if(!res.d) {
                return
            }
            const {l} = res.d
            this.setData({
                categoryList: [{
                    t: '全部',
                    ID: 0,
                }].concat(l),
            }, () => {
                this.init()

            })
        })
    },
    clearKey (){
        this.setData({
            key: '',
        })
    },
    inputBlur () {
        if(!this.data.key) {
            this.setData({
                showInput: false,
            })
        }
    },
    selectedCategory (e) {
        const { id } = e.currentTarget.dataset
        const { selectedCategory } = this.data
        this.setData({
            selectedCategory: id === selectedCategory ? '' : id,
            isShowMore: false,
        })
        if(id !== selectedCategory) {
            this.data.pageIndex = 1
            this.getList(true)
        }
    },
    showMore (e) {
        this.setData({
            isShowMore: e.currentTarget.dataset.show,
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
        this.setData({
            hideCategory: this.data.key,
        })
    },
}))
