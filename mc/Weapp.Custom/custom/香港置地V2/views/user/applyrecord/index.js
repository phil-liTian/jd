const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const { formatMoney } = require('../../../extra/extraUtils/money')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageIndex: 1,
      pageSize: 15,
      lastId: '',
      over: false,
      loading: false,
      loadmsg: '',
      dataNone: 'none',
      pageData: [],
      backurl: '',
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      isOcr: false,
      pageLoading: false,
      version: '',
    },
    getdata: function () {
      if(this.data.isOcr) {
        this.handleOcrData()
      }else {
        this.handleData()
      }
    },
    handletaplist () {
      this.setData({
        pageIndex: 1,
        pageSize: 15,
        lastId: '',
        over: false,
        loading: false,
        loadmsg: '',
        dataNone: 'none',
        pageData: [],
      })
      const isOcr = this.data.isOcr
      this.setData({
        isOcr: !isOcr,
      })
      if(!isOcr) {
        this.handleOcrData()
      }else {
        this.handleData()
      }
    },
    // 设计稿「申请记录」时间为中文格式：2026年9月11日下午12:00:39
    formatCnTime (value) {
      if (!value) return ''
      const str = String(value)
      if (str.indexOf('年') > -1) return str
      const d = new Date(str.replace(/-/g, '/').replace('T', ' '))
      if (isNaN(d.getTime())) return str
      const pad = n => (n < 10 ? `0${n}` : `${n}`)
      const h = d.getHours()
      const period = h < 12 ? '上午' : '下午'
      const hour12 = h % 12 === 0 ? 12 : h % 12
      return `${d.getFullYear()}年${d.getMonth() + 1}月${d.getDate()}日${period}${pad(hour12)}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`
    },
    handleOcrData () {
      const self = this
      if (self.data.over) {
        return false
      }
      self.setData({
        loading: true,
      })
      const requestData = {
        mallId: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        lastId: self.data.lastId,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/photobonus/Ticket/GetList`,
        requestData,
        {
          successCallback (res) {
            if(res?.d?.data) {
              const result = res.d.data.data
              if (self.data.pageIndex != 1) {
                if (result != null && result.length < self.data.pageSize) {
                  if (self.data.dataNone == 'none') {
                    self.setData({
                      loadmsg: '以上为全部',
                      over: true,
                    })
                  }
                  if (result.length == 0) {
                    return
                  }
                } else {
                  self.setData({
                    loadmsg: '正在加载中...',
                  })
                }
              }
              self.setData({
                pageIndex: self.data.pageIndex + 1,
              })
              if(result?.length) {
                const listAll = self.data.pageData
                result.forEach(f => {
                  if(f.receiptInfo) {
                    const item = f.receiptInfo
                    if(item.shopInfo?.length) {
                      if(item.shopInfo[0].shopLogo) {
                        item.shopInfo[0].shopLogo = common.formatImgUrl(item.shopInfo[0].shopLogo, 80, 80, 3, 100, '_row')
                      }
                      Object.assign(item, item.shopInfo[0])
                    }
                    Object.assign(f, item)
                  }
                  if(!f.shopLogo) {
                    f.shopLogo = 'https://i1.mallcoo.cn/sp_mall/89f3xbb6-2479-469d-af04-ac188943640b.png'
                  }
                  if(!f.shopName) {
                    f.shopName = '暂未识别店铺'
                  }
                  f.submitTime = self.formatCnTime(f.submitTime)
                  f.url = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecordDetals?orderNo=${f.orderNo}&ocr=1`
                  listAll.push(f)
                })
                if (result.length < self.data.pageSize) {
                  self.setData({
                    loadmsg: '以上为全部',
                    over: true,
                  })
                }
                self.setData({
                  pageData: listAll,
                })
              } else {
                self.setData({
                  dataNone: 'block',
                })
              }
            }
            self.setData({
              loading: false,
            })
          },
          errorCallback (res) {
            
          },
        }
      )
    },
    handleData () {
      let self = this
      if (self.data.over) {
        return false
      }
      // 加载中
      self.data.loading = true
      var requestData = { MallID: getApp().globalData.mallId, PageIndex: self.data.pageIndex, PageSize: self.data.pageSize }
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetPosTicketBonusListAll`, requestData, {
        successCallback: function (res) {
          var result = res.d
          if (self.data.pageIndex != 1) {
            // 最后一页
            if (result != null && result.length < self.data.pageSize) {
              //self.data.over = true;
              if (self.data.dataNone == 'none') {
                self.setData({
                  loadmsg: '以上为全部',
                  over: true,
                })
              }
              if (result.length == 0) {
                return
              }
            } else {
              self.setData({
                loadmsg: '正在加载中...',
              })
            }
          }
          self.data.pageIndex += 1
          self.setData({
            pageIndex: self.data.pageIndex,
          })
          if (res.m == 1) {
            var listall = self.data.pageData
            var list = result
            if (list.length > 0) {
              for (var i = 0; i < list.length; i++) {
                var datalist = list[i]
                datalist.img = common.formatImgUrl(`${common.img_folder}/${list[i].PosTicketPhoto}`, 100, 100, 3, 100, '_row') //common.img_folder + "/" +
                datalist.url = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecordDetals?id=${datalist.ID}`
                if (list[i].Status == 1) {
                  if (list[i].IsOnlyMark) {
                    datalist.strconsume = `消费${formatMoney(list[i].Amount)}元 审核通过`
                  } else {
                    datalist.strconsume = `消费${formatMoney(list[i].Amount)}元 获得${list[i].Bonus}${getApp().globalData.jifen}`
                  }
                }
                list[i].CreateTime = common.dateFormat(list[i].CreateTime, 'yyyy-MM-dd HH:mm:ss')
                list[i] = datalist
                listall.push(datalist)
              }

              if (list.length < self.data.pageSize) {
                self.setData({
                  loadmsg: '以上为全部',
                  over: true,
                })
              }
              self.setData({
                pageData: listall,
              })
            } else {
              self.setData({
                dataNone: 'block',
              })
            }
            self.setData({
              loading: false,
            })
          }
        },
      })
    },
    getVersion () {
      const self = this
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          `${getApp().globalData.domain}api/photobonus/Ticket/GetBonusVersion`,
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback (res) {
              if(res?.d?.data) {
                self.setData({
                  isOcr: res.d.data === 'V2',
                  version: res.d.data,
                })
              }
              resolve(res.d.data)
            },
            errorCallback (res) {
              resolve('')
            },
          }
        )
      })
      
    },
    onLoad: async function (options) {
      let backurl = this.data.backurl
      let url = `${this.domain}a/user/${getApp().globalData.mallId}/selfintegral`
      backurl = options.preveurl == 'selfintegral' ? '' : url
      this.setData({
        backurl,
        pageLoading: true,
      })
      await this.getVersion()
      this.getdata(false)
    },
    loadMore: function () {
      this.getdata(true)
    },
  })
)
