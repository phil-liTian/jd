const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getServiceOrderCount, orderCount } from '../../extra/apis/user/index'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // banner
      banner: '',
      orderUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/hardwareLease/orderPolymers`,
      // 服务数据源
      serviceArr: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getGatherServiceId()
      this.getOrderCount()
    },
    getOrderCount () {
      Promise.all([getServiceOrderCount(), orderCount()]).then(([res1, res2]) => {
        if (res1.bizCode !== 1 || res2.bizCode !== 1) {
          return
        }
        this.setData({
          orderCount: res1.data + res2.data,
        })
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      const { mallId } = getApp().globalData
      this.setData({
        mallId,
        isWhVersion: mallId === 10553 || mallId === 10552 || mallId === 10435,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () {},

    // 获取荟聚服务主键ID
    getGatherServiceId () {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'WHHJ_GATHERSERVICE_KEY',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            that.getServiceDetailAndArticle(data?.ConfigValue)
          }
        },
      })
    },

    // 获取一级服务详情和一级服务下所配置的文章
    getServiceDetailAndArticle (id) {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        Cid: id,
        ShowArt: '1',
        Pi: 1,
        Ps: 50,
      }
      common.invokeAPI(`${this.domain}api/content/article/GetList?_type=3`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            that.setData({
              banner: common.formatImgUrl(data?.c?.p, 750, 380, 0, 100, '_raw'),
            })
            that.getServiceData(id, data?.l || [])
          }
        },
      })
    },

    // 获取一级服务下二级分类
    getServiceData (id, articleList) {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        Pid: id,
        Pi: 1,
        Ps: 50,
      }
      common.invokeAPI(`${this.domain}api/content/Category/GetList?_type=3`, requestData, {
        successCallback (res) {
          if (res.m === 1) {
            const data = res.d
            const secondList = data?.l || []
            const serviceArr = secondList.map((item, index) => {
              const secondArticleList = articleList.filter(articleItem => {
                return articleItem.scid === item.ID
              })
              return {
                icon: common.formatImgUrl(item.ps, 88, 88, 0, 100, '_raw'),
                bg: common.formatImgUrl(item.p, 750, 380, 0, 100, '_raw'),
                color: item.st || '#EB9118',
                name: item.t,
                list: secondArticleList.map(secondArticleItem => {
                  return {
                    icon: common.formatImgUrl(secondArticleItem.ps, 160, 160, 0, 100, '_raw'),
                    name: secondArticleItem.t,
                    ID: secondArticleItem.ID,
                    olu: secondArticleItem.olu,
                    iol: secondArticleItem.iol,
                  }
                }),
                isExpand: true,
              }
            })
            that.setData({
              serviceArr,
            })
          }
        },
      })
    },

    // 服务面板展开/收起
    handleToggleService (e) {
      const tapIndex = e.currentTarget.dataset.index
      const serviceArr = this.data.serviceArr.map((item, index) => {
        if (index === tapIndex) {
          item.isExpand = !item.isExpand
        }
        return item
      })
      this.setData({
        serviceArr,
      })
    },

    // 跳转文章详情
    gotoArticleDetail (e) {
      const { id, name, olu, iol } = e.currentTarget.dataset
      let url
      if (iol) {
        url = olu
      } else {
        url = `${this.domain}a/content/${getApp().globalData.mallId}/article/detail?id=${id}&t=${name}`
      }
      common.goRoutePage(url)
    },
  })
)
