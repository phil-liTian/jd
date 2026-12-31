const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js') 
const api = require('../../utils/config/api.js')
const siteCommon = require('../../utils/config/site.js')
const {getCustomConfig} = require('../../extra/apis/common')
Page(
  master.build({
    data:{
      btns:[{
        icon:'https://i1.mallcoo.cn/sp_mall/8899yc9d-b9fe-486e-9c14-b76ce1003f16.png',
        name:'拍照积荟豆',
        height:360,
        events:'selectCamera',
      },
      {
        icon:'https://i1.mallcoo.cn/sp_mall/899by16f-29e8-4a2a-8f5f-bcae92014ed1.png',
        name:'客服台积荟豆',
        height:256,
        href:'',
        configKey:'giftStyleConfig1',
      },
      {
        icon:'https://i1.mallcoo.cn/sp_mall/8995ya18-5529-44c5-a350-ef5d85d2fab8.png',
        name:'无感荟豆补录申请',
        height:256,
        href:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/wxBusinessCircle`,
      },
      {
        icon:'https://i1.mallcoo.cn/sp_mall/8898ydb7-345a-4be4-9b43-81a43592cf22.png',
        name:'扫码积荟豆',
        height:360,
        events:'scanCode',
        configKey:'giftStyleConfig2',
      }],
      historyUrl:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/applyrecord`, //无ai小票
      isNotMember: true, //判断是否开卡
      mpdata: {},
      isAiInvoice:false, //是否上线ai小票
      hasGiftList: false, //是否有礼品推荐数据
      //布局默认值：接口未返回时按“两固定入口并排”兜底，避免页面空白
      fixedBtns: [],
      extraBtns: [],
      layoutMode: 'simple-only',
    },

    onLoad (){
      this.getdata()
      this.getVersion()
      this.getHomeData()
      this.getMarketingData()
    },
    //获取推广 广告数据
    async getMarketingData (){
      const {d:{bizCode,data}} = await common.invokeAPI(`${getApp().globalData.domain}api/paas-custom/MarketingAdConfig/GetMarketingAdConfigByMallAndPageKey`,
        {MallID: getApp().globalData.mallId, pageKey: 'ai_points_success'})
      if(bizCode == 1){
        const r = data.map(i=>{
          i.imageUrl = common.formatImgUrl(i.imageUrl, 590, 261, 4, 100, '_raw')
          return {
            src:common.formatImgUrl(i.imageUrl, 590, 261, 4, 100, '_raw'),
            path:i.redirectUrl,
          }
        })
        this.setData({swiperList:r})
      }
    },
    async getHomeData (){
      const {d:{bizCode,data:{configValuesJson}}} = await getCustomConfig({key: 'zsHomeConfig'})
      if(bizCode == 1){
        const config = JSON.parse(configValuesJson || '{}')
        const {servicePoints} = config
        const btns = this.data.btns
        btns[1].href = servicePoints?.Url
        //『快速积荟豆配置』：select 选“是”才显示对应入口
        btns.forEach(btn => {
          if(btn.configKey){
            btn._show = config[btn.configKey] === '是'
          }
        })
        //计算布局：固定入口(无configKey)始终展示，配置入口仅 _show 时展示
        const fixedBtns = btns.filter(btn => !btn.configKey)
        const extraBtns = btns.filter(btn => btn.configKey && btn._show)
        const showCount = extraBtns.length
        //layoutMode: 'all' 两配置入口都展示走瀑布流; 'simple-only' 都不展示固定两块并排; 'simple-extra' 展示一个固定两块并排+配置块独占行
        let layoutMode
        if(showCount >= 2){
          layoutMode = 'all'
        }else if(showCount === 1){
          layoutMode = 'simple-extra'
        }else{
          layoutMode = 'simple-only'
        }
        this.setData({
          btns,
          fixedBtns,
          extraBtns,
          layoutMode,
        })
      }
    },
    gotoPageHistory (){
      if(this.data.isAiInvoice){
        this.goPlugin('applyrecord')
        // this.goPlugin()
      }else{
        common.goRoutePage(this.data.historyUrl)
      }
    },
    handlerTap (e){
      const {events,href} = e.currentTarget.dataset.item
      events && this[events]()
      href && common.goRoutePage(href)
    },
    // 礼品推荐数据加载完成回调
    onGiftListChange (e){
      this.setData({hasGiftList: !!e.detail.hasData})
    },

    getdata: function () {
      let self = this
      //需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(`${api.ApiRootUrl_User}User/GetSelfIntegralGuide`, {
          MallID: getApp().globalData.mallId,
        }, {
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
        })
      } else {
      //self.GetscanType(scanType);
      }
      //页面元素赋值获取会员信息
      self.getMallCard()

      //扫码积分配置
      self.getConsumeConfig()
      //我的积分跳转到积分详情
      var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
      //跳转到拍照申请记录
      var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`

      //跳转到积分指南
      var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
      //扫码积分
      const _token = common.getCookie(siteCommon.Cookie_TokenName).split(',')[0]
      self.setData({
        mybonusUrl: mybonusUrl, //我的积分url
        applyRecordUrl: applyRecordUrl, //拍照记录
        applyRecordUrlOcr: `${applyRecordUrl}?ocr=1`,
        selfintegralGuideUrl,
        selfintegralGuideUrlOcr: `${selfintegralGuideUrl}?ocr=2`, //新版积分规则
      })
    },

    // 拍照积芸豆
    selectCamera (){
      if(this.data.isAiInvoice){
        this.goPlugin()
      }else{
        this.cameraBtnclick()
      }
    },
    getVersion () {
      const self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}Mall/GetMallConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback (res) {
            if(res?.d) {
              self.setData({isAiInvoice:!!res.d.IsOpenAIBonus})
            }
            self.setData({pageLoading: false})
          },
          errorCallback (res) {
            self.setData({pageLoading: false})
          },
        }
      )
    },
    // 跳ai小票
    goPlugin (url = 'photobonus') {
      // applyrecord 申请记录  photobonus 首页
      const self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/passport/authorize/exchange/token`,
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback (res) {
            if(res?.d?.accessToken) {
              let mode = getApp().globalData.domain.includes('-t') ? 'test' : ''
              wx.navigateTo({
                url: `plugin://aipj-plugin/${url}?RefMallId=${getApp().globalData.mallId}&AuthToken=${res.d.accessToken}&ContractCode=ZS2025pxT08&mode=${mode}&scanCodePath=${encodeURIComponent('/views/user/selfintegral/index')}&integralOkPath=${encodeURIComponent('/views/user/selfintegralok/index')}&homeurl=${encodeURIComponent('/views/home/index_c/index')}&ads=${encodeURIComponent(JSON.stringify(this.data.swiperList))}`,
                fail (err) {
                  console.warn('[拍照积分] 打开插件失败', err && err.errMsg)
                  common.showToast('拍照积分打开失败，请稍后重试')
                },
              })
            }
          },
          errorCallback (res) {
          //
          },
        }
      )
    },
    
    //拍照积分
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
        await self.requestSubscribeMessageByMsgkey(500)
        wx.chooseImage({
          count: self.data.maxnum,
          sourceType: ['album', 'camera'],
          success: async function (res) {
            wx.showLoading({
              title: '上传中...',
            })
            let resFiles = []
            for (let i = 0, len = res.tempFiles.length; i < len; i++) {
              try {
                let wxFilePath = await self.getCompressWxImage(res.tempFiles[i])
                try{
                  let resFile = await common.getUploadImageData(wxFilePath)
                  if(resFile) {
                    resFiles.push(resFile)
                  }
                  wx.showLoading({
                    title: '上传中...',
                  })
                }catch(e){}
              } catch (e) {
                return
              }
            }
            self.isUploadUserInfo(resFiles[0])
            self.setData({resFiles})
          },
          fail: function (res) {
            if (res.errMsg.search('fail cancel') == -1) {
              common.showToast(`图片选取失败 ：${res.errMsg}`)
            }
          },
        })
      }
    }, 3000),
    getCompressWxImage: function (file) {
      let qlt = 0
      return new Promise((resolve, reject) => {
        if (file.size <= 1024 * 500) {
          qlt = 100
        } else if (file.size <= 1024 * 1024 * 1) {
          qlt = 80
        } else if (file.size <= 1024 * 1024 * 2) {
          qlt = 50
        } else if (file.size <= 1024 * 1024 * 3) {
          qlt = 40
        } else if (file.size <= 1024 * 1024 * 5) {
          qlt = 30
        } else {
          qlt = 20
        }
        wx.compressImage({
          src: file.path,
          quality: qlt,
          success: (res) => {
            resolve(res.tempFilePath)
          },
          fail: () => {
            reject()
          },
        })
      })
    },
    isUploadUserInfo: function (res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      common.invokeAPI(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: function (res2) {
          wx.hideLoading()
          if (res2.m == 1) {
            if (res2.d) { // 跳转到用户资料页面
              wx.hideLoading()
              common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${imageUrl}&resFiles=${encodeURIComponent(self.data.resFiles.map(m => m.filePath))}`)

            } else { // 直接返回成功
              wx.showLoading()
              common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, {
                MallID: getApp().globalData.mallId,
                PosTicketPhotoList: bonusImgList,
              }, {
                successCallback: function (res) {
                  wx.hideLoading()
                  if (res.m == 1) {
                    common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`, 'reLaunch')
                  }
                },
                errorCallback: function (res) {
                  //如果没有会员卡的话，就跳转到开卡页面
                  if (res.m == 403) {
                    self.gotoOBC()
                  }else if (res.m == 299) {
                    common.goRoutePage(`${self.domain}a/newPoints/${getApp().globalData.mallId}/newPoints/risk`)
                  } else {
                    common.showToast(common.errMsg(res.e))
                    //ui_ctrl.showError(errMsg(res.e));
                  }
                },
              })
            }

          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
        },
      })
    },
    getMallCard: function () {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCardInfo`, {
        MallID: getApp().globalData.mallId,
      }, {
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
              cardnoformat += (`${cardnoArr[i]} `)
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
          if(data.Bonus > 0) {
            data.Bonus = data.Bonus.toLocaleString()
          }
          self.setData({
            mallCardData: data,
          })

        },
        errorCallback: function (res) {
          wx.hideLoading()
          //如果没有会员卡的话，就跳转到开卡页面
          if (res.m == 403) {
            self.gotoOBC()
          } else {
            common.showToast(common.errMsg(res.e))
          //ui_ctrl.showError(errMsg(res.e));
          }
        },
      })
    },
    //扫码积分配置
    getConsumeConfig: function () {
      let self = this
      common.invokeAPI(`${api.ApiRootUrl_User}user/GetConsumeConfig`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          if (!common.isNullOrEmpty(res.d)) {
            var data = res.d
            if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
              data.ConsumeDesc = data.ConsumeDesc
            } else {
              data.ConsumeDesc = ''
            }
            //跳转到积分指南
            var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
            var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
            var lightDes = `自助${getApp().globalData.jifen}指南`
            if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
              var desc = res.d.ConsumeCenterDesc
              var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
              if (common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == '' || subDesc.replace(/{/g, '').replace(/}/g, '') == '') {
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
      })
    },
    // 扫码
    scanCode: function () {
      let self = this
      if (self.data.isNotMember) {
      // self.gotoOBC();
        return
      }
      common.scanQRCode(function (res) {
        common.goRoutePage(res.result)
      })
    },
  })
)