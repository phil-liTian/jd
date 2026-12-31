/*
 * @Author: phil
 * @Date: 2025-07-02 18:08:09
 */
import commonBehavior from '../commonBehavior'
import {getAreaPage} from '../../apis/hbjt'
import {getCategoryList} from '../../apis/article'
import {getPageUrl} from '../../extraUtils/extraUtils'
import {getCachedLocation} from '../../extraUtils/getLocation'
import { frontBaseUrl } from '../../apis/apiConfig'
Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer () {
        // this.getList2()
      },
    },
  },
  data: {
    topIcons: ['https://i1.chudy.cn/sp_mall/860etd90-49ef-4fb4-8f56-3bb372a22fad.png', 'https://i1.chudy.cn/sp_mall/8a02p9d2-4f2b-4b91-9d7a-029925e7ae8d.png', 'https://i1.chudy.cn/sp_mall/8e0bpf6a-eb66-40dc-8ad3-96e3f8966409.png'],
    ...getPageUrl([{
      pre: 'content', next: 'category/list?showart=1&pid=', name: 'categoryList',
    }, {
      pre: 'content', next: 'article/list?showart=1', name: 'categoryItem',
    }]),
    ...(function () {
      const { domain, mallId} = getApp().globalData
      
      return {
        scenicspotsListUrl: `${domain}${frontBaseUrl}/routerPlanner/scenicspotsList?mallId=${mallId}&lat=&lng=`,
        scenicspotsDetailUrl: `${domain}a/custom/13022/scenicspotsDetail/index?`
      }
    })(),
  },
  ready () {
    this.getList()
    getCachedLocation().then(res => {
      const {latitude:lat, longitude: lng } = res
      const { domain, mallId} = getApp().globalData
      this.setData({
        scenicspotsListUrl: `${domain}${frontBaseUrl}/routerPlanner/scenicspotsList?mallId=${mallId}&lat=${lat}&lng=${lng}`,
        scenicspotsDetailUrl: `${domain}a/custom/13022/scenicspotsDetail/index?mallId=${mallId}&lat=${lat}&lng=${lng}&areaNo=`
      })
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', this.data.scenicspotsListUrl, this.data.scenicspotsDetailUrl)
    })

  },
  methods: {
    getList2 () {
      const {customConfig: {jtZone} ,categoryItemUrl, categoryListUrl} = this.data
      if(!jtZone?.contentId) {
        return
      }
      const idArr = jtZone.contentId.split('|') || []
      getCategoryList({
        pid: idArr[0],
        pi: 1,
        ps: 2,
        showArt: '',
      }).then(res => {
        this.setData({
          categoryListUrl: `${categoryListUrl}${idArr[0]}`,
          list2: res.d.l?.map(n => ({
            ...n,
            url: `${categoryItemUrl}&cid=${idArr[0]}&scid=${n.ID}`,
          })),
        })
      })
    },
    getList () {
      getAreaPage({
        pageIndex: 1,
        pageSize: 4,
        areaType: 3,
      }).then(res => {
        if(res.d.bizCode === 1) {
          this.setData({
            list: res.d.data.data,
          })
        }
      })
    },

    gotoDetailPage(e) {
      wx.navigateTo({
        path: ''
      })
    }
  },
})
