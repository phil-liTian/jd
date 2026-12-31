const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 表格对象
      dataTableObj: {
        pageNum: 1,
        pageSize: 10,
        total: 0,
        list: [],
      },
      // 列表滚动loading
      listLoading: false,
      // 列表是否加载完
      listFinished: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.searchList()
    },

    // 下拉刷新
    onPullDownRefresh() {
      this.setData({
        dataTableObj: {
          pageNum: 1,
          list: [],
          total: 0,
        },
        listFinished: false,
      })
      this.searchList()
      // 停止下拉刷新
      wx.stopPullDownRefresh()
    },

    // 上拉加载
    onReachBottom() {
      if (!this.data.listFinished) {
        this.setData({
          listLoading: true,
        })
        this.searchList()
      }
    },

    // 查询数据
    searchList() {
      const that = this
      const para = {
        MallID: getApp().globalData.mallId,
        IncentiveType: 0, // 所有数据
        PageIndex: this.data.dataTableObj.pageNum++,
        PageSize: this.data.dataTableObj.pageSize,
      }
      this.setData({
        ['dataTableObj.pageNum']: this.data.dataTableObj.pageNum,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(`${getApp().globalData.domain}a/incentive/API/IncentiveInfo/GetList?_type=3`, para, {
        successCallback: function(res) {
          that.setData({
            listLoading: false,
          })
          wx.hideLoading()
          if (res.d && res.d.length) {
            res.d = res.d.map(item => {
              item.coverUrl = common.formatImgUrl(item.PictureOne, 750, 340, 1, 100, '_raw')
              item.beginTime = common.dateFormat(item.EnableBeginTime, 'yyyy.MM.dd HH:mm:ss')
              item.endTime = common.dateFormat(item.EnableEndTime, 'yyyy.MM.dd HH:mm:ss')
              return item
            })
            let list = []
            if (that.data.dataTableObj.pageNum === 2) {
              list = res.d
            } else {
              list = that.data.dataTableObj.list.concat(res.d)
            }
            that.setData({
              ['dataTableObj.list']: list,
            })
          } else {
            // 数据全部加载完成
            that.setData({
              listFinished: true,
            })
          }
        },
        errorCallback: function(res) {
          console.log(res)
          wx.hideLoading()

          that.setData({
            listLoading: false,
          })
        },
      })
    },
  })
)
