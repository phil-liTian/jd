// views/shopping/winegroup/index/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')

import initAreaPicker, { getAreaData, showAreaPicker } from '../../../../template/AreaPicker/index'

let initAddr = ''
let initAddrCode = ''
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showpage: false,
      myGroupUrl: '', // 我的酒局
      GroupUrl: '', // 酒局首页
      homeUrl: '', // 首页地址
      confirmUrl: '', // 订单支付页

      animationData1: {}, // 圆环
      animationData2: {}, // 五张卡片
      animationData3: {}, // 合成的卡片
      isshowcard1: false,
      isshowcard2: false,
      iscompose: false, // 是否合成卡片
      showarchpop: false,// 是否显示领券弹框
      showarchbtn: false,// 显示领券按钮
      codepop: false, // 二维码弹框无动画
      getarched: false,// 显示已收入券包

      showinfoPopConten: {
        tit: '设定一个酒局',
        isShowBottomBtn: false, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '50%',
      },
      lightedPopConten: {
        tit: '输入姓名',
        isShowBottomBtn: false, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '45%',
      },
      islightpop: false, // 点亮人输入姓名弹框
      isSetGroup: false, // 设定酒局弹框
      winetime: '', // 设置酒局时间
      citydata: '', // 设置酒局市级
      wnickname: '', // 设置用户昵称
      initAddrCode: '',
      provincialAreas: '',
      isLogin: false, // 是否登录
      userdata: {
        NickName: '',
        NickNamenew: '',
        HeadImg: '',
        IsMyWine: '',
        isNormal: '', // false说明有创建自己的酒局,true说明没有创建酒局
      }, // 用户信息
      isShowPop: false, // 是否显示生成海报弹框
      posterdata: '', // 海报数据
      setTimeInterval: null, // 活动倒计时定时器
      WineActData: {}, // 活动配置数据
      wData: {}, // 接口获取酒局信息数据
      winedata: {
        wineID: '', // 酒局活动ID
        iscreated: '', // 组局进行中
        creatdone: '', // 已经组成酒局
        ParticipantList: '', // 参与人列表
      }, // 酒局数据
      lightNamepop: false, // 点亮酒杯弹框
      lightbtntaped: '', // 是否点击了点亮酒杯按钮
      lightmore: false, // 只能点亮一次弹框
      isInvited: false, // 是否是被邀请人默认不是
      topHht: '', // 头部高度
      setwineInterval: null, // 刷新活动是否结束
      clightpop: false,
      isHide: false,
      TacID: '',// 活动ID
    },

    autologinCallback () {
      let isLogin = common.isLogin() ? true : false
      this.setData({
        isLogin,
      })

      this.initData()
    },

    initData (callback) {
      this.activityisover(() => {
        // 活动倒计时
        this.timeInterval()

        this.getshareWine(() => {
          let wnickname = this.data.wnickname
          this.setData({
            lnickname: !common.isNullOrEmpty(wnickname) && wnickname.substring(0, 2) == '用户' ? '' : wnickname,
            showpage: true,
          })

          // 如果点击了点亮酒杯按钮登录回来后,且该用户未帮人点亮过,且是 非组局人打开的则直接显示修改昵称弹框
          if (this.data.lightbtntaped && !this.data.winedata.IsLighten && !this.data.userdata.IsMyWine) {
            this.setData({
              lightNamepop: true,
            })
          }

          // 如果组局人已经加了企微码且组局成功了且还没领券，则调用发券接口显示去领酒弹框
          if (this.data.WineActData.IsFollowEnChat && this.data.wData.ComposedAnimate && !this.data.winedata.GetCoupon) {
            this.getcoupon()
          }
          // 组局人每30秒调用一次
          this.timeInterval1()
        })
        callback && callback()
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      // 从分享地址获取酒局ID
      let winedata = this.data.winedata
      let TacID = this.data.TacID
      let Code = this.data.Code
      winedata.wineID = options.wineID
      console.log('---------options', options)
      if (options.role == 'invited') {
        // 说明当前用户是被邀请人，应该显示‘点亮酒杯’
        this.setData({
          isInvited: true,
        })
      }
      // 如果点击了点亮酒杯按钮登录回来后,如果该用户未帮人点亮过则直接显示弹框
      if (options.lighted == 'true') {
        this.setData({
          lightbtntaped: true,
        })
      }
      TacID = options.tacid ? options.tacid : ''
      Code = options.code ? options.code : ''

      getAreaData()

      let confirmUrl = `${this.domain}a/shopping/${getApp().globalData.mallId}/Order/Confirm?IsTastWine=true`
      this.setData({
        winedata,
        TacID,
        Code,
        homeUrl: `${this.domain}a/home/${getApp().globalData.mallId}`,
        confirmUrl: confirmUrl,
      })

      // 扫码进来用户有code，如果没有登录 则先跳转登录，如果已登录直接调绑定接口
      if (this.data.Code) {
        if (!common.isLogin()) {
          common.goRoutePage(
            `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?_ops_id=28887&redirectUrl=${options.pageUrl}`
          )
        } else {
          this.binduser()
        }
      }
    },

    timeInterval1 () {
      if (this.data.userdata.IsMyWine) {

        // 如果当前是组局人且已组局成功，则更新页面状态
        if (this.data.wData.ComposedAnimate) {
          console.log('进来了哦')
          this.activityisover(() => {
            this.getshareWine(() => {
              // 如果组局人已经加了企微码且组局成功了且还没领券，则调用发券接口显示去领酒弹框
              if (this.data.WineActData.IsFollowEnChat && this.data.wData.ComposedAnimate && !this.data.winedata.GetCoupon) {
                console.log('发券了，去下单弹框')
                this.setData({
                  iscompose: false,
                })
                this.getcoupon()
              }
            })
          })
          return
        }

        // 如果当前是组局人且未组局成功则组局人每隔30s自动刷新一次，直到组局成功就不再刷新
        if (this.data.wData.ActStatus == '10') {
          this.data.setwineInterval = setInterval(() => {
            this.activityisover(() => {
              this.getshareWine()
            })
          }, 30000)
        }
      }
    },

    timeInterval () {
      if (this.data.setTimeInterval) return
      this.data.setTimeInterval = setInterval(() => {
        this.countdown()
      }, 1000)
    },

    // 酒局活动倒计时
    countdown () {
      let WineActData = this.data.WineActData
      let nowTime = new Date()
      let endTime = WineActData.ActEndTime
      let ntime = +new Date(nowTime)
      let etime = +new Date(endTime)
      if (ntime < etime) {
        const diffTime = parseInt((etime - ntime) / 1000)
        // 1天=24*60*60*1000（毫秒）
        // 总时间x  总秒数s=x/1000  总天数d=s/86400  总小时数h=s/3600%24  总分钟m=s/60%60
        const day = parseInt(diffTime / 86400)
        const hour = parseInt((diffTime / 3600) % 24)
        const minutes = parseInt((diffTime / 60) % 60)
        const seconds = parseInt(diffTime % 60)
        WineActData.daytime = { day: day, hour: hour, min: minutes, seconds: seconds }
        this.setData({
          WineActData,
        })
      } else {
        clearInterval(this.data.setTimeInterval)
        this.data.setTimeInterval = null

        this.activityisover(() => {
          this.getshareWine(() => { })
        })
        return
      }
    },

    // 开盒有礼绑定上下级接口
    binduser () {
      var postData = {
        MallID: getApp().globalData.mallId,
        TacID: this.data.TacID,
        Code: this.data.Code,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/CustomerBind`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if(res.m==1){
            console.log('绑定成功')
          }
        },
        errorCallback: res => {
          common.showToast(res?.e)
        },
      })
    },

    // 确认领券
    getcoupon () {
      var postData = {
        MallID: getApp().globalData.mallId,
        TacID: this.data.TacID,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/ConfirmGetCoupon`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          let showarchbtn = this.data.showarchbtn
          let showarchpop = this.data.showarchpop
          let getarched = this.data.getarched
          if (res.m == 1) {
            // res.d为true 可以显示获得券弹框
            if (res?.d) {
              // 如果已经合成过动画了，则不再显示企微领券弹框
              showarchpop = this.data.iscompose ? false : true
              getarched = true
              showarchbtn = false
            }

            this.setData({
              showarchbtn,
              showarchpop,
              getarched,
            })
          }
        },
        errorCallback: res => {
          common.showToast(res?.e)
        },
      })
    },

    // 点击去领券
    gotoadd () {
      // 显示没有动画的二维码弹框
      this.setData({
        codepop: true,
      })
      this.getEnChatCode()
    },

    // 判断组局活动是否已结束
    activityisover (callback) {
      var postData = {
        MallID: getApp().globalData.mallId,
        TacID: this.data.TacID,
        Code: this.data.Code,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/GetWineActConfig`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && res.d) {
            let result = res.d
            let wnickname = this.data.wnickname
            let WineActData = this.data.WineActData

            // 库存
            WineActData.StoreCount = common.numSeparateFormat(result.StoreCount)
            WineActData.StoreOverCount = common.numSeparateFormat(result.StoreOverCount)
            WineActData.ActStatus = result.ActStatus
            WineActData.CanCreateAct = result.CanCreateAct
            WineActData.IsEnable = result.IsEnable
            WineActData.IsFollowEnChat = result.IsFollowEnChat
            WineActData.EnChatCodeID = result.EnChatCodeID
            WineActData.IsActFinaly = result.IsActFinaly
            wnickname = !common.isNullOrEmpty(result.NickName) && result.NickName.substring(0, 2) == '用户' ? '' : result.NickName
            let wobj = Object.assign({}, result, WineActData)
            this.setData({
              wnickname,
              WineActData: wobj,
            })
          }
          callback && callback()
        },
        errorCallback: res => {
          common.showToast(res?.e)
          callback && callback()
        },
      })
    },

    // 获取企微二维码图，注意一定要在dom显示后再去执行
    getEnChatCode () {
      // 拿到企微码后获取企微二维码图
      this.selectComponent('#mcQyCode').init({
        businessConfigId: this.data.WineActData.EnChatCodeID, // 配置id
        extend: {
          codeType: 4,
          width: 424, // 码宽度，可选，默认值256，内部单位rpx
          height: 424, // 码高度，可选，默认值256，内部单位rpx
        },
      })
    },

    // 点亮酒杯
    lightcup () {
      if (!common.isLogin()) {
        let id = this.data.winedata.wineID ? this.data.winedata.wineID : ''
        let TacID = this.data.TacID
        let url = `${this.domain}a/shopping/${getApp().globalData.mallId}/winegroup/tasingIndex?tacid=${TacID}&code=${this.data.Code}&wineID=${id}&lighted=true`
        common.goAuthPage(url)
        return
      }
      this.setData({
        lightNamepop: true,
      })
    },

    // 点亮酒杯调用接口
    lighttap () {
      if (common.isNullOrEmpty(this.data.lnickname)) {
        common.showToast('请先输入您的姓名')
        return
      }

      var postData = {
        MallID: getApp().globalData.mallId,
        TaID: this.data.winedata.wineID ? this.data.winedata.wineID : 0,
        TacID: this.data.TacID,
        NickName: this.data.lnickname,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/LightenWineGlass`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            // 点亮酒杯成功
            this.setData({
              lightNamepop: false,
              isLightpop: true,
            })
          }
        },
        errorCallback: res => {
          if (res?.m == '9201') {
            // 表示已经点亮过酒局，无法再点亮
            this.setData({
              lightNamepop: false,
              lightmore: true,
            })
          }
        },
      })
    },
    // 关闭点亮人输入姓名弹框
    closelnamepop () {
      this.setData({
        lightNamepop: false,
      })
    },

    // 关闭点亮弹框
    closeLightpop () {
      this.setData({
        isLightpop: false,
        clightpop: true,
      })
      // 关闭点亮成功弹框后刷新数据,但同时不必再显示一次提示弹框给clightpop置为true
      this.getshareWine()
      // 更新下页面剩余库存
      this.activityisover()
    },

    // 关闭再次点亮弹框
    closelightmore () {
      this.setData({
        lightmore: false,
      })
    },

    // 已经点亮过用户点击我也组局
    usersetGroup () {
      let winedata = this.data.winedata
      // 如果用户已经组过局了，回到他自己组的局，如果用户没有组过局，则唤起组局弹框
      // 如果已经组过局
      winedata.wineID = ''
      this.setData({
        winedata,
      })
      // 如果该用户已经没有组局机会了则关闭弹框即可
      if (!this.data.WineActData.CanCreateAct) {
        this.setData({
          lightmore: false,
        })
      }
      this.activityisover(() => {
        this.getshareWine(() => {
          if ((this.data.userdata.isNormal || this.data.winedata.creatdone) && this.data.WineActData.IsEnable) {
            // 说明用户没有组过局
            this.gosetgroup()
            this.setData({
              lightmore: false,
              winetime: '',
              initAddr: '',
            })
          } else {
            this.setData({
              lightmore: false,
            })
          }
        })
      })
    },

    // 获取分享的酒局
    getshareWine (callback) {
      var postData = {
        MallID: getApp().globalData.mallId,
        TaID: this.data.winedata.wineID ? this.data.winedata.wineID : 0,
        TacID: this.data.TacID,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/GetShareWine`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          let TacID = this.data.TacID
          let userdata = this.data.userdata
          let winedata = this.data.winedata
          let winetime = this.data.winetime
          let initAddrCode = this.data.initAddrCode
          let citydata = this.data.citydata
          let winetimenew = this.data.winetimenew
          let citydatanew = this.data.citydatanew
          let showarchbtn = this.data.showarchbtn
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            // 当前用户是否是组局人
            userdata.IsMyWine = result.IsMyWine

            // 组局人昵称&头像
            userdata.NickName = result.NickName
            userdata.NickNamenew = result.NickName.length > 8 ? `${result.NickName.substring(0, 7)}...` : result.NickName
            userdata.HeadImg = common.formatImgUrl(result.HeadImg, 96, 96, 1, 100, '_raw')

            // 组局人时间和地址
            winetime = `${result.ActivityTime.substring(0, 4)}年${result.ActivityTime.substring(5, 7)}月`
            initAddr = `${result.Province} ${result.City}`
            initAddrCode = `${result.ProvinceID} ${result.CityID}`
            citydata = result.City.replace('市', '')
            winetimenew = winetime
            citydatanew = citydata

            // 参与人数量
            winedata.ParticipantCount = result.ParticipantCount

            // 参与人列表
            let warr = result.ParticipantList
            warr.map(item => {
              item.HeadImg = common.formatImgUrl(item.HeadImg, 46, 46, 1, 100, '_raw')
            })

            // 如果参与人不足5人要填充数组满5个位置
            if (warr.length < 5) {
              let oitem = {
                NickName: '待入席',
                HeadImg: 'https://i1.mallcoo.cn/sp_mall/7593fdc7-02bc-4765-b4e4-c69ae734f3a9.png',
              }
              let onum = 5 - winedata.ParticipantCount
              let narr = new Array(onum)
              let b = narr.fill(oitem, 0, onum)
              warr.push(...b)
            } else if (warr.length > 5) {
              // 被邀请人是5的倍数就直接展示数据，不是的倍数就凑齐
              if (warr.length % 5 != 0) {
                let sitem = {
                  NickName: '待入席',
                  HeadImg: 'https://i1.mallcoo.cn/sp_mall/7593fdc7-02bc-4765-b4e4-c69ae734f3a9.png',
                }
                let a = parseInt(winedata.ParticipantCount / 5)
                let snum = Number((a + 1) * 5)
                let b = snum - winedata.ParticipantCount
                let narr = new Array(b)
                let c = narr.fill(sitem, 0, b)
                warr.push(...c)
              }
            }
            winedata.ParticipantList = warr

            // 是否已领券
            winedata.GetCoupon = result.GetCoupon

            // 是否已点亮
            winedata.IsLighten = result.IsLighten

            // 被邀请人如果已经点亮过则，点击我也来组局时刷新到当前自己的酒局
            if (!this.data.userdata.IsMyWine && this.data.winedata.IsLighten && !this.data.clightpop) {
              this.setData({
                lightmore: true,
              })
            }
            if (result.ActStatus == 10) {
              // 组局进行中
              winedata.iscreated = true
              winedata.creatdone = false
            } else if (result.ActStatus == 20) {
              // 已组局
              winedata.iscreated = false
              winedata.creatdone = true

              // 当前是组局人，已经组局且没有触发过动画，则调用合成动画接口（注意当消耗最后一个库存时IsEnable已经变为了false，但仍然要合成动画）
              // IsEnable表示活动是否可用，当没有库存或者已下线时为false,否则为true
              if (userdata.IsMyWine && !result.ComposedAnimate) {
                this.setData({
                  iscompose: true,
                })
                // 执行动画
                this.actAnimate()

                // 如果组局人组局成功又已经加过企微了，发券
                if (this.data.WineActData.IsFollowEnChat) {
                  this.getcoupon()
                }

                // 调用动画接口
                setTimeout(() => {
                  this.composeAnimate()
                }, 6000)
              }

            }

            // 如果已组局且还没有领券则显示去领券按钮
            if (result.ActStatus == 20 && !result.GetCoupon) {
              showarchbtn = true
            } else {
              showarchbtn = false
            }
            // 海报数据
            winedata.wineID = result.ID
            let miniurl = `${this.domain}a/shopping/${getApp().globalData.mallId}/winegroup/tasingIndex?tacid=${TacID}&code=${this.data.Code}&wineID=${result.ID}&role=invited`
            console.log('miniurl', miniurl)
            let posterdata = {
              miniQrcode:
                `${api.ApiRootUrl_LiteApp
                }WxMiniAppCode/GetWxaShortCode?appId=${getApp().globalData.appId
                }&path=${encodeURIComponent(miniurl)
                }&mallId=${getApp().globalData.mallId}`, // 分享链接地址
              inviteword: `邀请你共同参与${winetimenew}的${citydatanew}酒局`,
              zjrAvater: userdata.HeadImg,
              zjrName: userdata.NickName,
              shareword: `春光和煦，好酒友许久未见，邀请你共同参与${winetimenew}的${citydatanew}酒局，点亮酒杯，一起约起来，共同分享酒鬼私定好酒。`,
            }

            this.selectComponent('#cposter').getCanvasImgOnly()
            userdata.isNormal = false
            this.setData({
              winedata,
              wData: result,
              winetime,
              winetimenew,
              citydata,
              citydatanew,
              initAddr,
              initAddrCode,
              posterdata,
              showarchbtn,
            })
          } else {
            // 说明是普通打开用户，既未组局也未分享
            console.log('说明没有创建过酒局')
            userdata.isNormal = true
            let oitem = {
              NickName: '待入席',
              HeadImg: 'https://i1.mallcoo.cn/sp_mall/7593fdc7-02bc-4765-b4e4-c69ae734f3a9.png',
            }
            let narr = new Array(5)
            winedata.ParticipantCount = 0
            winedata.ParticipantList = narr.fill(oitem, 0, 5)
            this.setData({
              wData: {},
            })
          }
          this.setData(
            {
              userdata,
              winedata,
              GroupUrl: `${this.domain}a/shopping/${getApp().globalData.mallId}/winegroup/tasingIndex?tacid=${TacID}&code=${this.data.Code}&wineID=${winedata.wineID ? winedata.wineID : ''}`,
            },
            () => {
              // 在setData数据更新成功后在回调中去获取头部信息高度
              setTimeout(() => {
                this.gethdHht()
              }, 200)

              callback && callback()
            }
          )
        },
        errorCallback: res => {
          callback && callback()
        },
      })
    },
    // 获取头部内容块高度
    gethdHht () {
      wx.createSelectorQuery()
        .select('#shadowtop')
        .boundingClientRect(rect => {
          if (rect != null) {
            this.setData({
              topHht: rect.height - 100,
            })
          }
        })
        .exec()
    },

    // 合成酒瓶动画
    composeAnimate () {
      var postData = {
        MallID: getApp().globalData.mallId,
        TacID: this.data.TacID,
        TaID: this.data.winedata.wineID ? this.data.winedata.wineID : 0,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/ComposedAnimation`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            // 集齐一组，合成动画成功，调用接口之后不再合成动画
          }
        },
        errorCallback: res => {
          common.showToast(res?.e)
        },
      })
    },

    // 我来组局
    creatGroup () {
      let TacID = this.data.TacID
      let winetime = this.data.winetime
      let initAddr = this.data.initAddr
      let initAddrCode = this.data.initAddrCode
      let wnickname = this.data.wnickname
      let Code = this.data.Code
      let time = `${winetime.substring(0, 4)}/${winetime.substring(5, 7)}/01 00:00:00`
      let arr1 = initAddr.split(' ')
      let arr2 = initAddrCode.split(' ')
      let winedata = this.data.winedata
      var postData = {
        MallID: getApp().globalData.mallId,
        NickName: wnickname,
        ActivityTime: time,
        ProvinceID: arr2[0],
        Province: arr1[0],
        CityID: arr2[1],
        City: arr1[1],
        TacID: TacID,
        Code: Code,
      }
      var url = `${api.ApiRootUrl_Shopping}TastingActivity/WineSubmit`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            winedata.wineID = result.ID
            // 组局成功
            this.getshareWine()
          } else {
            common.showToast(res.e)
          }
          let userdata = this.data.userdata
          userdata.NickName = res.d.NickName
          // 昵称处理下长度
          userdata.NickNamenew = res.d.NickName.length > 8 ? `${res.d.NickName.substring(0, 7)}...` : res.d.NickName
          userdata.HeadImg = common.formatImgUrl(res.d.HeadImg, 96, 96, 1, 100, '_raw')

          this.setData({
            userdata,
            winedata,
          })
        },
        errorCallback: res => {
          if (res?.m == '9203') {
            // 提示限制
            common.showToast(res?.e)
          }
        },
      })
    },

    // 点击分享按钮
    beginshare () {
      let wData = this.data.wData
      if (common.isLogin()) {
        if (wData.NickName && wData.City && wData.ActivityTime) {
          this.setData({
            isShowPop: true,
          })
          this.selectComponent('#cposter').createBill()
        } else {
          common.showToast('请先设定一个酒局')
        }
      } else {
        common.goAuthPage(this.data.GroupUrl)
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    // 跳转我的酒局
    gomyGroup () {
      const myGroupUrl = `${this.domain}a/shopping/${getApp().globalData.mallId}/winegroup/tasingList?TacID=${this.data.TacID}`
      if (!common.isLogin()) {
        common.goAuthPage(myGroupUrl)
      } else {
        common.goRoutePage(myGroupUrl)
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      console.log('重新回到了活动页')
      // 是否隐藏区县选择栏，默认显示
      initAreaPicker({
        hideDistrict: true,
      })
      this.setData({
        iscompose: false,
      })
      if (this.data.isHide) {
        this.timeInterval()
        this.timeInterval1()
        this.data.isHide = false
      }
    },

    // 执行合成卡片
    actAnimate () {
      if (this.data.iscompose) {
        this.animation1 = wx.createAnimation({ timingFunction: 'ease', duration: 50 })
        this.animation2 = wx.createAnimation({ timingFunction: 'ease', duration: 50 })
        this.animation3 = wx.createAnimation({ timingFunction: 'ease', duration: 50 })

        // 初始化
        this.animation1.opacity(0.2).step()
        this.animation3.scale(0).step()
        // 导出动画栈
        this.setData({
          animationData1: this.animation1.export(),
          animationData2: this.animation2.export(),
          animationData3: this.animation3.export(),
        })
        // 立即合成
        this.rotateFn()
      }
    },

    // 立即合成
    rotateFn () {
      this.animation1 = wx.createAnimation({
        duration: 600,
        timingFunction: 'linear',
      })
      this.animation2 = wx.createAnimation({
        duration: 600,
        timingFunction: 'linear',
      })

      this.animation1.opacity(1).step() // 圆环 变亮
      this.animation1.scale(0.1).step({ duration: 2000, delay: 2900 }) // 2900后缩小

      this.animation2.rotate(360).step({ duration: 3000 }) // 旋转
      this.animation2.scale(0.01).step({ duration: 2000 }) // 缩小

      // 导出动画栈
      this.setData({
        animationData1: this.animation1.export(),
        animationData2: this.animation2.export(),
      })
      this.setData({
        isshowcard1: true,
      })

      // 获取二维码
      if (!this.data.WineActData.IsFollowEnChat) {
        this.getEnChatCode()
      }
      setTimeout(() => {
        this.setData({
          isshowcard2: true,
        })
      }, 5000)

      setTimeout(() => {
        this.animation3 = wx.createAnimation({
          duration: 600,
          timingFunction: 'linear',
        })
        this.animation3.scale(1.2).step({ duration: 1000, delay: 4000 }) // 4000后放大
        this.animation3.scale(1).step({ duration: 300 }) // 变正常
        this.setData({
          animationData3: this.animation3.export(),
        })
      }, 1000)
    },

    // 关闭第一次合成弹框
    closecard1 () {
      this.setData({
        iscompose: false,
      })
      // 跳去我的券包页
      const couponurl = `${this.domain}a/coupon/${getApp().globalData.mallId}`
      common.goRoutePage(couponurl)
    },

    // 关闭第二次合成弹框
    closecard2 () {
      this.setData({
        iscompose: false,
        WineActData: {},
      })
      // 关闭二次合成弹框后主动刷新页面
      this.clearPageInterval()
      this.initData()
    },

    // 关闭二维码弹框
    closecard3 () {
      this.setData({
        codepop: false,
      })
    },

    // 关闭获取券弹框
    closearchpop () {
      this.setData({
        showarchpop: false,
      })
    },

    // 关闭设置酒局弹框
    closepop () {
      this.setData({
        isSetGroup: false,
      })
    },

    // 确定设置酒局
    confirmtap () {
      if (!(this.data.wnickname && this.data.initAddr && this.data.winetime)) return
      if (this.data.initAddr) {
        let adsdata = this.data.initAddr
        let adsarr = adsdata.split(' ')
        let newcity = adsarr[1].replace('市', '')
        this.setData({
          citydata: newcity,
        })
      }
      this.creatGroup()
      this.setData({
        isSetGroup: false,
        isLightpop: false,
        winetimenew: this.data.winetime,
        citydatanew: this.data.citydata,
      })
    },

    // 设置选取的时间
    selectTime: function (e) {
      const str = e.detail.value
      const arr = str.split('-')
      const strlast = `${arr[0]}年${arr[1]}月`
      this.setData({
        winetime: strlast,
      })
      // common.setCookie('_winetime', strlast)
    },

    /**
     * 点击选择地区
     */
    getSelecedData: function () {
      if (this.data.areaPicker._bottom == '0px') {
        return
      }
      showAreaPicker({
        defaultValue: this.data.areaPicker.address,
        defaultCodes: this.data.areaPicker.codes,
      })
      this.data.areaPicker._bottom = '0px'
      this.setData({
        areaPicker: this.data.areaPicker,
      })
    },

    /**
     * 点击地址选择框的确定按钮
     */
    cfmbtap: function () {
      initAddr = this.data.areaPicker.address
      initAddrCode = this.data.areaPicker.codes
      let arr = this.data.areaPicker.selected
      let citydata = arr[1].name
      this.setData({
        initAddr,
        initAddrCode,
        citydata,
        'areaPicker._bottom': '-100%',
        isDisabled: !this.isNullOrEmptyData(), // 大致验证数据显示按钮
      })
    },

    /**
     * 大致判断数据是不是都填写完成
     */
    isNullOrEmptyData: function () {
      if (common.isNullOrEmpty(this.data.areaPicker.address)) {
        return false
      }
      return true
    },
    /**
     * 点击地址选择框的取消按钮
     */
    canceltap: function () {
      this.setData({
        'areaPicker._bottom': '-100%',
        'areaPicker.address': initAddr,
        'areaPicker.codes': initAddrCode,
      })
    },

    // 我来组局
    gosetgroup () {
      if (!common.isLogin()) {
        common.goAuthPage(this.data.GroupUrl)
        return
      }

      // 用户没有组过局
      let winedata = this.data.winedata
      winedata.wineID = ''

      // 用户没组过局，就刷新到当前的组局信息
      this.activityisover(() => {
        this.getshareWine(() => {
          // 如果是被邀请人设置酒局则清掉之前上家的酒局选择信息
          if (!this.data.userdata.IsMyWine) {
            common.removeCookie('_winetime')
            common.removeCookie('_initAddr')
            this.setData({
              winetime: '',
              initAddr: '',
            })
          }

          // 如果用户已经组过局
          if ((winedata.creatdone || this.data.userdata.isNormal) && this.data.WineActData.CanCreateAct) {
            this.setData({
              isSetGroup: true,
            })
          }
          this.setData({
            isLightpop: false,
          })
        })
      })
    },

    // 我也来组局
    setmygroup () {
      let winedata = this.data.winedata
      winedata.wineID = ''
      // 当库存结束后用户点亮酒局后也要自己组个局时要刷新下库存，看活动是否已结束
      this.activityisover(() => {
        this.getshareWine(() => {
          // 如果被邀请人有自己的酒局则直接刷新到自己的酒局，
          // 如果没有自己的酒局则弹框选择酒局信息（如果之前创建过酒局则带入之前酒局的信息，如果没有创建过则直接弹框）,并清空组局弹框中的上家选择的酒局信息
          // 同时活动未结束时才可以选择酒局
          if ((this.data.userdata.isNormal || this.data.winedata.creatdone) && this.data.WineActData.CanCreateAct) {
            // 说明没有创建过自己酒局，则要清空上家选择的酒局信息
            if (this.data.userdata.isNormal) {
              this.setData({
                winetime: '',
                initAddr: '',
              })
            }
            this.setData({
              isSetGroup: true,
              lightmore: false,
            })
          }
        })
      })
    },

    // 生成图片准备中
    imgready () {
      common.showToast('图片准备中...')
      this.selectComponent('#cposter').getCanvasImgOnly(true)
    },

    // 组局人输入昵称
    entryname (e) {
      let name = e.detail.value
      this.setData({
        wnickname: name,
      })
    },

    // 点亮人输入昵称
    entrylname (e) {
      let name = e.detail.value
      this.setData({
        lnickname: name,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.data.isHide = true
      this.clearPageInterval()
      this.setData({
        iscompose: false,
      })
    },

    clearPageInterval () {
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setwineInterval)
      this.data.setTimeInterval = null
      this.data.setwineInterval = null
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.clearPageInterval()
      this.setData({
        iscompose: false,
      })
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      this.setData({
        WineActData: {},
      })
      this.clearPageInterval()
      this.initData()
      setTimeout(() => {
        wx.stopPullDownRefresh()
      })
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let miniurl = `${this.domain}a/shopping/${getApp().globalData.mallId}/winegroup/tasingIndex?tacid=${this.data.TacID}&code=${this.data.Code}&wineID=${this.data.winedata.wineID}&role=invited`
      let shareUrl = `/pages/index/index?q=${encodeURIComponent(miniurl)}`
      console.log('------miniurl', miniurl)
      return {
        path: shareUrl,
        title: '点我领酒鬼私定品鉴装好酒',
        imageUrl: 'https://i1-t.mallcoo.cn/sp_mall/7cedm5b3-cdd4-4cb0-916c-9da608516601.png',
      }
    },
  })
)
