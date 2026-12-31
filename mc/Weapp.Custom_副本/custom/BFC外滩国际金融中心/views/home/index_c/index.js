const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const getOpenId = require("../../../utils/auth/getOpenId");
import instance from '../../../extra/apis/instance'
import { customV3BaseUrl, customV3Options } from '../../../extra/apis/apiConfig'
import getDataByTemplate from "../../../extra/extraUtils/getDataByTemplate2"
const { moduleName } = require('../../../extra/const')
let timer
Page(
  master.build({
    autologinCallback: function () {
      var _that = this
      setTimeout(function () {
        console.log('身份获取结束 === ' + common.isLogin())
        let pageJson = _that.data.pageJson
        let mdata = pageJson.find(item => {
          return item && item.Name === 'BFC外滩国际金融中心-小程序-首页定制模块'
        })
        if (mdata) {
          _that.getBFCComponentsCardConfig()
          _that.getMyCouponCountByCustom()
        }
      }, 500)
    },

    data: {
      isFirstIn: true, //是否首次进入
      ua_page: 'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData: {},
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 503,
          template: null,
        },
      ],
      IsGrayTheme: '',
      messageList: [],
      moreMessage: false,
      messageHeight: 0,
      messageAnim: null,
      messageIconInfo: {},
      ...(function () {
        const { domain, mallId } = getApp().globalData
        return {
          url: `${domain}a/user/${mallId}/Notice/List`,
        }
      }()),
      btnInfo: {},
      tagList: {},
      rawMessageList: [],
      count: 0,
      hideMessage: getApp().globalData.hideMessage ?? false, //是否隐藏消息栏
    },

    onReady: function () {

    },
    onShow: function () {
      this.getPageTemplateBtn()
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (common.isLogin()) {
        this.getPageTemplate()
        this.getMessageList()
        this.getMessageCount()
        const hideMessage = getApp().globalData.hideMessage ?? false
        if (!hideMessage) {
          getApp().globalData.hideMessage = hideMessage
          this.setData({ hideMessage })
        }
      }
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      this.directMallGet()
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount();
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage();
            this.getUserGiftPackageForMemerInfo();
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus();
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary();
          } else if (item && item.Name === 'BFC外滩国际金融中心-小程序-首页定制模块') {
            this.getBFCComponentsCardConfig()
            this.getMyCouponCountByCustom()
          }
        })
        console.log(this.data.pageJson);
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    async getPageTemplate() {
      console.log('获取用户标签', common.isLogin())
      let { d: { bizCode, data } } = await instance(`${customV3BaseUrl}/Common/GetUserTags`, { group: false }, false, customV3Options)
      console.log(bizCode, data, '获取用户标签')
      if (bizCode != 1) {
        // this.getPageTemplate()
        return
      }
      const promises = [
        getDataByTemplate(moduleName, 'module2', ['labelgroup', 'labelname']),
        getDataByTemplate(moduleName, 'module3', ['tagname', 'image']),
        getDataByTemplate(moduleName, 'module4', ['button']),
      ]
      let [arr2, arr3, arr4] = await Promise.all(promises)
      if (arr2.list) {
        //过滤tab
        // !data && (data = [{'tag_group':'BI标签1','tag_name':'写字楼会员'}])
        !data && (data = [])
        const tagObj = new Map //数据标签
        const userTags = [] //用户标签
        arr2.list.forEach(item => {
          tagObj.set(() => `${item.labelgroup},${item.labelname}`, item)
        })
        data.forEach(item => {
          userTags.push(`${item.tag_group},${item.tag_name}`)
        })
        for (const k of tagObj.keys()) {
          if (!userTags.includes(k())) {
            tagObj.delete(k)
          }
        }

        arr2.list = Array.from(tagObj.values())
        //处理 数据结构
        arr2.list.forEach(item => {
          arr3.list.forEach(child => {
            if (item.name === child.tagname) {
              (item.children ??= []).push({ ...child, image: common.formatImgUrl(child.image) })
            }
          })
        })
      }
      const obj4 = arr4 || {}
      if (arr4.list.length > 0) {
        const item = arr4.list[0]
        obj4.list[0].button = item.button ? common.formatImgUrl(item.button) : ''
      }
      console.log(arr2, '22222222222')
      this.setData({
        tabList: arr2 || {},
        btnInfo: obj4 || {},
      })
      console.log(this.data.tabList, 'tabList')

    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true
      })
      clearInterval(this.data.setListInterval);
    },
    onHide: function () {
      clearInterval(this.data.setListInterval);
    },
    onLoad: function (options) {
      let id = options.id;
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      this.directMallGet()
      let loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
    computedHeight(arr) {
      let height = 0
      arr.forEach((_, idx) => {
        if (idx === 0) {
          height += 120
        } else {
          height += 120 * 0.7
        }
      })
      return height
    },
    getMessageList() {
      common.invokeAPI(getApp().globalData.domain + 'api/msg2/notifyMessage/getMessageList', { MallID: getApp().globalData.mallId }, {
        successCallback: ({ m, d }) => {
          if (m === 1) {
            const arr = d.filter(i => i.isUnRead)
            // const arr = [{}]
            if (arr.length > 15) {
              arr.length = 15
            }
            let messageList = arr.length <= 2 ? arr : arr.slice(0, 2)
            let height = this.computedHeight(messageList)
            this.setData({
              rawMessageList: arr,
              messageList,
              messageHeight: height,
              count: arr.length
            })
            if (!this.data.moreMessage) {
              this.timeMessage()
            }
          }
        },
      })
    },
    //获取未读消息数
    getMessageCount() {
      common.invokeAPI(getApp().globalData.domain + 'api/msg2/notifyMessage/getUnReadMessageCount', { MallID: getApp().globalData.mallId }, {
        successCallback: ({ m, d }) => {
          if (m === 1) {
            this.setData({
              count: d.count,
            })
          }
        },
      })
    },
    // 下箭头
    bottomArrow() {
      this.setData({
        messageList: this.data.rawMessageList,
        messageHeight: 0,
        moreMessage: true,
      })
    },
    infoItem(e) {
      // common.goRoutePage(e.currentTarget.dataset.item.messageId)
      wx.navigateTo({
        url: `/views/user/message/detail/index?id=${e.currentTarget.dataset.item.messageId}`,
      })
      this.hideMessageAlert()
    },
    lookMore() {
      common.goRoutePage(this.data.url)
    },
    hideMessageAlert() {
      // 隐藏消息弹窗时执行动画 上箭头
      const animation = wx.createAnimation({
        duration: 500,
        timingFunction: 'ease',
      })
      animation.opacity(0).step()
      this.setData({
        messageAnim: animation.export(),
      })
      setTimeout(() => {
        getApp().globalData.hideMessage = true
        this.setData({ hideMessage: true, moreMessage: false })
      }, 500)
    },
    //获取 消息按钮信息
    async getPageTemplateBtn() {
      const res = await getDataByTemplate(moduleName, 'module1', ['Icon'])
      if (res.list.length > 0) {
        res.list.forEach(i => {
          i.Icon = i.Icon ? common.formatImgUrl(i.Icon) : ''
        })
      }
      this.setData({
        messageIconInfo: res,
        buoy: { Photo: res.list[0].Icon, Url: this.data.url },
      })
    },
    // 全部已读
    clearUnReadMsg() {
      common.invokeAPI(getApp().globalData.domain + 'api/msg2/notifyMessage/clearUnReadMsg', { MallID: getApp().globalData.mallId }, {
        successCallback: ({ m, d }) => {
          if (m === 1) {
            this.hideMessageAlert()
            this.getMessageCount()
          }
        },
      })
    },
    // 设置定时 3s后隐藏消息提示
    timeMessage() {
      timer && clearTimeout(timer)
      timer = setTimeout(() => {
        !this.data.moreMessage && this.hideMessageAlert()
        timer = null
      }, 3000)
    },
  })
)
