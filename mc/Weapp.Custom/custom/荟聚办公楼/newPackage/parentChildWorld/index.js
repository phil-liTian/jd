import utils from '../../extra/util'

const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 频道-左
      channelLeft: {},

      // 频道-右上
      channelRightTop: {},

      // 频道-右下
      channelRightBottom: {},

      // banner
      banner: {},

      // 服务
      service: {},

      // 儿童教育
      childrenEducation: {},

      // 人气品牌数据源
      popularityShopArr: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.getParentChildWorldJson()
      this.getPopularityShop()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    // 获取亲子天地JSON
    getParentChildWorldJson() {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'WHHJ_PARENTCHILDWORLD_KEY',
      }
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            const data = res.d
            const options = JSON.parse(data?.ConfigValue)
            that.getCategoryArticle(options)
          }
        },
      })
    },

    // 获取一级分类下所配置的文章
    getCategoryArticle(options) {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        Cid: options.pid,
        ShowArt: '1',
        Pi: 1,
        Ps: 50,
      }
      common.invokeAPI(`${this.domain}api/content/article/GetList?_type=3`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            const data = res.d
            that.getCategoryData(options, data?.l || [])
          }
        },
      })
    },

    // 获取一级分类下二级分类
    getCategoryData(options, articleList) {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
        Pid: options.pid,
        Pi: 1,
        Ps: 50,
      }
      common.invokeAPI(`${this.domain}api/content/Category/GetList?_type=3`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            const data = res.d
            const secondList = data?.l || []
            let channelLeft, channelRightTop, channelRightBottom, banner, service, childrenEducation
            // 聚合二级分类和文章成树状结构
            const categoryArr = secondList.map(item => {
              const secondArticleList = articleList.filter(articleItem => {
                return articleItem.scid === item.ID
              })
              return {
                id: item.ID,
                name: item.t,
                list: secondArticleList.map(secondArticleItem => {
                  return {
                    cover: common.formatImgUrl(secondArticleItem.p, 750, 380, 0, 100, '_raw'),
                    icon: common.formatImgUrl(secondArticleItem.ps, 160, 160, 0, 100, '_raw'),
                    name: secondArticleItem.t,
                    ID: secondArticleItem.ID,
                    olu: secondArticleItem.olu,
                    iol: secondArticleItem.iol,
                  }
                }),
              }
            })
            // 遍历聚合树分别设置各个板块数据
            categoryArr.forEach(item => {
              if (item.id === parseInt(options.adId)) {
                item.list.forEach(listItem => {
                  if (listItem.ID === parseInt(options.channelLeftId)) {
                    channelLeft = listItem
                  }
                  if (listItem.ID === parseInt(options.channelRightTopId)) {
                    channelRightTop = listItem
                  }
                  if (listItem.ID === parseInt(options.channelRightBottomId)) {
                    channelRightBottom = listItem
                  }
                  if (listItem.ID === parseInt(options.bannerId)) {
                    banner = listItem
                  }
                })
              }
              if (item.id === parseInt(options.serviceId)) {
                service = item
              }
              if (item.id === parseInt(options.educationId)) {
                childrenEducation = item
              }
            })
            that.setData({
              channelLeft,
              channelRightTop,
              channelRightBottom,
              banner,
              service,
              childrenEducation,
            })
          }
        },
      })
    },

    // 获取人气品牌
    getPopularityShop() {
      const that = this
      const requestData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/whhj/GetPopularShops`, requestData, {
        successCallback(res) {
          if (res.m === 1) {
            const data = res.d
            const popularityShopArr =
              data?.map(item => {
                const floorID = item.FloorID || 0
                const mapUrl =
                  getApp().globalData.domain +
                  'a/map/' +
                  getApp().globalData.mallId +
                  '/shop/p0#p=p1&mode=shop&fid=' +
                  floorID +
                  '&searchType=3&searchVal=' +
                  item.ShopID
                const logo = item.ShopIcon
                  ? common.formatImgUrl(item.ShopIcon, 160, 160, 0, 100, '_raw')
                  : 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
                const url = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${item.ShopID}`
                return {
                  mapUrl,
                  logo,
                  name: item.ShopName,
                  floorName: item.FloorName,
                  url,
                  ID: item.ShopID,
                }
              }) || []
            that.setData({
              popularityShopArr,
            })
          }
        },
      })
    },

    // 跳转文章详情
    gotoArticleDetail(e) {
      const { id, name, olu, iol } = e.currentTarget.dataset
      let url
      if (iol) {
        url = olu
      } else {
        url = this.domain + 'a/content/' + getApp().globalData.mallId + '/article/detail?id=' + id + '&t=' + name
      }
      common.goRoutePage(url)
    },

    // 跳转页面
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },

    // 跳转百度地图
    goBaiduMap(e) {
      const { type, mcshopid } = e.currentTarget.dataset
      utils.goBaiduMap({
        mid: getApp().globalData.mallId,
        Type: type,
        McShopID: mcshopid,
      })
    },
  }),
)
