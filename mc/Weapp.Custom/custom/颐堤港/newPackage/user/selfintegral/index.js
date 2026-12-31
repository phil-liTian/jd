const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import {getMallExtentionConfig,getArticleContent} from '../../../extra/apis/common'
import {getListSearch, getShopPointConfig} from '../../../extra/apis/shop/index'
import { goBack } from '../../../extra/extraUtils/extraUtils.js'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showDetail4: false,
      articles: [{id: 21503},{id: 21504},{id: 21505}],
      selectedShop: {
      },
      shopList: [],
      showConfirm: false,
      windowHeight: getApp().globalData.windowHeight,
      scanType: -1, //
      mallCardData: {}, // 会员卡数据
      consumeConfigData: {}, // 扫码积分配置数据
      urldata: {}, // 页面跳转地址
      mybonusUrl: '', // 我的积分url
      applyRecordUrl: '', // 拍照记录
      isNotMember: true, // 判断是否开卡
      mpdata: {},
      isOpenInvoiceDiscern: false, // 是否支持小票ai识别
      isInvoiceAutomaticPass: false, // 是否自动审核通过
      regeneratorRuntime: require('../../../lib/runtime'),
      subscribeMessageConfig: [
        {
          msgkey: 500,
          template: null,
        },
      ],
      actList: [],
      toolsList: [],
      selfintegralGuideUrl: '',
      pageIndex: 1,
      pageSize: 10,
    },
    _getModule () {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '自助积分',
      }
      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: res => {
          const list = res.d.data
          const activites = list.filter(ele => ele.moduleId === 'module1')
          const tools = list.filter(ele => ele.moduleId === 'module2')
          const ruleConfig = list.find(ele => ele.name === '规则配置')
          if (activites && activites.length > 0) {
            const actList = activites[0].elementList
            for (const item of actList) {
              item.property.module1ele0.value = common.formatImgUrl(item.property.module1ele0.value, 686, 248, 1, 100, '_raw')
            }
            this.setData({
              actList,
            })
          }
          if (tools && tools.length > 0) {
            const toolsList = tools[0].elementList
            for (const item of toolsList) {
              item.property.module2ele1.value = common.formatImgUrl(item.property.module2ele1.value, 40, 40, 1, 100, '_raw')
            }
            this.setData({
              toolsList,
              ruleConfig: {
                text: ruleConfig?.elementList?.[0]?.property?.text?.value,
                url: ruleConfig?.elementList?.[0]?.linkConfig?.url,
              },
            })
          }
        },
      })
    },

    getdata: function () {
      let self = this
      // 需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          `${api.ApiRootUrl_User}User/GetSelfIntegralGuide`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: function (res) {
              var scanType
              if (res.m == 1) {
                if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
                  scanType = 3
                } else if (res.d.IsScanBonus) {
                  scanType = 2
                } else if (res.d.IsPhotoBonus) {
                  scanType = 1
                }
              } else {
                scanType = 3
              }
              self.setData({
                scanType: scanType,
                mpdata: res.d,
              })
              // self.GetscanType(scanType);
            },
          }
        )
      } else {
        // self.GetscanType(scanType);
      }
      // 页面元素赋值获取会员信息
      self.getMallCard()

      // 扫码积分配置
      self.getConsumeConfig()
      // 我的积分跳转到积分详情
      var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
      // 跳转到拍照申请记录
      var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`

      // 跳转到积分指南
      var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
      // 扫码积分
      self.setData({
        selfintegralGuideUrl,
        mybonusUrl: mybonusUrl, // 我的积分url
        applyRecordUrl: applyRecordUrl, // 拍照记录
      })
    },
    gotomini () {
      // wx.navigateToMiniProgram({
      //   appId: 'wx7b429d727c55d89b', // APPID
      // })
      // common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/businessCircle`)
      common.goRoutePage('https://m.mallcoo.cn/a/view/11944/page/index?id=36472')
    },
    scanCode: function () {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },
    // 拍照积分
    cameraBtnclick: common.throttle(async function () {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
        self.setData({
          isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
        })
        self.selectComponent('#aiCamera').takealum()
      } else {
        wx.chooseImage({
          count: 1,
          sizeType: ['original'],
          sourceType: ['album', 'camera'],
          success: async function (res) {
            let file = res.tempFiles[0]
            try {
              let wxFilePath = await common.getCompressWxImage(file)
              try {
                let resFile = await common.getUploadImageData(wxFilePath)
                self.isUploadUserInfo(resFile)
              } catch (e) {}
            } catch (e) {}
          },
          fail: function (res) {
            if (res.errMsg.search('fail cancel') == -1) {
              common.showToast(`图片选取失败 ：${res.errMsg}`)
            }
          },
        })
      }
    }, 3000),
    isUploadUserInfo: function (res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/IsUploadUserInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res2) {
            wx.hideLoading()
            if (res2.m == 1) {
              if (res2.d) {
                // 跳转到用户资料页面
                wx.hideLoading()
                common.goRoutePage(
                  `${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${imageUrl}`
                )
              } else {
                // 直接返回成功
                wx.showLoading()
                common.invokeAPI(
                  `${api.ApiRootUrl_User}user/RegisterPosTicket`,
                  {
                    MallID: getApp().globalData.mallId,
                    PosTicketPhotoList: bonusImgList,
                  },
                  {
                    successCallback: function (res) {
                      wx.hideLoading()
                      if (res.m == 1) {
                        common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`, 'reLaunch')
                      }
                    },
                    errorCallback: function (res) {
                      // 如果没有会员卡的话，就跳转到开卡页面
                      if (res.m == 403) {
                        self.gotoOBC()
                      } else {
                        common.showToast(common.errMsg(res.e))
                        // ui_ctrl.showError(errMsg(res.e));
                      }
                    },
                  }
                )
              }
            }
          },
          errorCallback: function (res) {
            wx.hideLoading()
          },
        }
      )
    },
    gotoOBC: function (message) {
      let self = this
      let localurl = `${self.domain}a/user/${getApp().globalData.mallId}/selfintegral`
      var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
      common.goRoutePage(url, 'reLaunch')
    },

    // 扫码积分配置
    getConsumeConfig: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetConsumeConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res.d)) {
              var data = res.d
              if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
                data.ConsumeDesc = data.ConsumeDesc
              } else {
                data.ConsumeDesc = ''
              }
              // 跳转到积分指南
              var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
              var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
              var lightDes = `自助${getApp().globalData.jifen}指南`
              if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
                var desc = res.d.ConsumeCenterDesc
                var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
                if (
                  common.isNullOrEmpty(res.d.ConsumeCenterDescURL) ||
                  desc.indexOf('{') == -1 ||
                  desc.lastIndexOf('}') == -1 ||
                  subDesc == '' ||
                  subDesc.replace(/{/g, '').replace(/}/g, '') == ''
                ) {
                  desc = desc.replace(/{/g, '').replace(/}/g, '')
                  nomorlDes = desc
                  lightDes = ''
                  selfintegralGuideUrl = ''
                } else {
                  var strDesc = subDesc.replace(/{/g, '').replace(/}/g, '')
                  lightDes = strDesc
                  nomorlDes = desc.substring(0, desc.indexOf('{'))
                  selfintegralGuideUrl = res.d.ConsumeCenterDescURL
                }
              }
              data.nomorlDes = nomorlDes
              data.lightDes = lightDes
              data.url = selfintegralGuideUrl
              self.setData({
                consumeConfigData: data,
              })
            }
          },
        }
      )
    },
    getMallCard: function () {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetMallCardInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            wx.hideLoading()
            self.setData({
              isNotMember: false,
            })
            var data = res.d
            var cardnoArr = res.d.CardNo.split('')
            var cardnoformat = ''
            for (var i = 0; i < cardnoArr.length; i++) {
              if ((i + 1) % 4 != 0) {
                cardnoformat += cardnoArr[i]
              } else {
                cardnoformat += `${cardnoArr[i]} `
              }
            }
            data.cardnoformat = cardnoformat
            var img
            if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
              img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
            } else {
              img = `${self.domain_res}mobile/css/1.0.0/images/card.png`
            }
            data.img = img
            self.setData({
              mallCardData: data,
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            // 如果没有会员卡的话，就跳转到开卡页面
            if (res.m == 403) {
              self.gotoOBC()
            } else {
              common.showToast(common.errMsg(res.e))
              // ui_ctrl.showError(errMsg(res.e));
            }
          },
        }
      )
    },

    initMallRule: function (e) {
      let res = e.detail.res
      if (res && res.m == 1 && res.d) {
        this.setData({
          isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
        })
      }
    },

    aiChooseImage: function () {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function ({descIds}) {
      this.setData({
        jifen: getApp().globalData.jifen,
      })
      if(descIds) {
        this.setData({
          articles: JSON.parse(descIds || '[]'),
        })
      }

      getMallExtentionConfig({
        ConfigKey: 'YDG_selfIntegralProtocolsArticleId',
      }).then(res => {
        if (res.d) {
          this.getContent(res.d?.ConfigValue)
        }
      })
    },

    showConfirmHandler () {
      this.setData({
        showConfirm: true,
      })
    },
    confirmHandler () {
      this.cameraBtnclick()
    },
    getContent (id, key = 'modalContent') {
      return getArticleContent({
        id,
      }).then(res => {
        if (res.d) {
          this.setData({
            [key]: res.d?.c,
          }, () => {
            this.showConfirmHandler()
          })
          
        }
      })
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
    },
    focusHandler () {
      this.setData({
        inputIsFocus: true,
      })
    },
    blurHandler () {
      this.setData({
        inputIsFocus: false,
      })
    },
    inputHandler ({detail: {value}}) {
      this.data.keyword = value
      this.data.pageIndex = 1
      if(!value) {
        this.clearAndHideList()
        return
      }
      this.getList()
    },
    selectShop (e) {
      const {item} = e.currentTarget.dataset
      this.setData({
        selectedShop: item,
      })
      this.clearAndHideList()
    },
    cancelSelectedShop () {
      this.setData({
        selectedShop: {},
      })
    },
    clearAndHideList () {
      this.setData({
        shopList: [],
        showShopList: false,
      })
    },
    closeHandler () {
      this.setData({
        keyword: '',
      })
      this.clearAndHideList()
    },
    loadMoreShop () {
      const {shopList, pageSize} = this.data
      if(shopList.length % pageSize === 0 ) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
    getList () {
      const {keyword, pageIndex, pageSize} = this.data
      if(pageIndex === 1) {
        this.data.shopList = []
      }
      getListSearch({
        Key: keyword,
        pageIndex,
        pageSize,
      }, {
        notShowLoading: true,
      }).then(res => {
        if(!res.d){
          if(pageIndex === 1) {
            this.clearAndHideList()
          }
          return
        }
        this.setData({
          shopList: this.data.shopList.concat(res.d),
          showShopList: true,
        })
      })
    },
    async toPointHandler () {
      try{
        await this.requestSubscribeMessageByMsgkey(500)
      }catch (e) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;' )
      }
      const res = await getShopPointConfig({
        ShopId: this.data.selectedShop.ID,
      })
      if(res.d.bizCode) {
        const data = res.d.data
        const {PointType: selfPointType, PointContentId} = data
        if(!selfPointType){
          this.setData({
            showErrorModal: true,
            errorContent: '此商户不参与商场积分',
          })
          return
        }
        let type = ''
        /* 拍照积分 */
        if(selfPointType === 'photo') {
          type = 1
        } else if(selfPointType === 'scan') {
          /* 扫码积分 */
          type = 2
        } else if(selfPointType === 'ai') {
          /* 小票 */
          type = 5
          /* 支付及积分，无感积分 */
        } else if(selfPointType === 'wxminiprogram') {
          type = 3
          this.gotomini()
          return
        }
        this.setData({
          'selectedShop.selfPointType' : type,
        })

        if(type !== 4) {
          const {domain, mallId} = getApp().globalData
          common.goRoutePage(`${domain}a/custom/${mallId}/ydg/selfintegralDetail?desId=${PointContentId}&type=${type}`)
        } else if(type === 4 ) {
          this.setData({
            showDetail: true,
          })
        }
      }
    },
    closeShowDetail () {
      this.setData({
        showDetail: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
      this._getModule()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    goBack () {
      goBack()
    },
  })
)
