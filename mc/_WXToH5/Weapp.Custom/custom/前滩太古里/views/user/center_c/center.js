import { getUserAndMallCard, getNewMallCardPreDeCondition, getUserAllTag, getMallCardInfo} from '../../../extra/apis/user/index'
const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {setImages} from '../../../extra/extraUtils/setImageTemplate'
Page(
  master.build({
    data: {
      vipMonthCount: 12,
      ua_page: 'center',
      backgroundValue: 'rgba(255,255,255,0)',
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      cardLevel: '',
      domain: getApp().globalData.domain,
      mallId: getApp().globalData.mallId,

      isShowTaskPop: false,
      taskPopCurMcwxSwiperIdx: 1, // tasklist swiper
      taskPopImgLineMove: '', // tasklist 滑动条位置
      TaskList: [],
      isShowLoading: true,
    },
    autologinCallback () {
      this.setData({
        gotLoginStatus: true,
      })
      if(common.isLogin()) {
        this.getMallCardPreDeConditionV3()

      }
    },
    /**
     * @describe: 会员有效期
     * @user: holmes
     * @date: 2023/3/29
     * @return:
     */
    getMallCardPreDeConditionV3 () {
      getNewMallCardPreDeCondition().then(res => {
        if(res.d.bizCode === 1 && res.d?.data?.EndTime) {
          this.setData({
            expirationDate : common.dateFormat(res.d?.data?.EndTime, 'yyyy.MM.dd'),
          })
        }else {
          getMallCardInfo().then(res => {
            if(res.d.CardLevel === 1) {
              return
            }
            const CreateTime = res.d.CreateTime
            const date = new Date(CreateTime.replace(/-/g, '/'))
            date.setDate(date.getDate()-1)
            date.setMonth(date.getMonth() + 12)
            this.setData({
              expirationDate : common.dateFormat(date, 'yyyy.MM.dd'),
            })
          })
        }
      })
    },
    /* 设置是否开启降级 */
    setDegradeStatus (e) {
      this.setData({
        degradeStatus: e.detail,
      })
    },
    /* 设置升级时间 */
    setUpLevelDate (e) {
      this.setData({
        upLevelDate: e.detail,
      })
      this.setVipExpirationDate()
    },
    onReady: function () {},
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 101) {
            this.getMyCouponCount()
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },

    onHide: function () {},
    getPictureConfig () {
      const images =  ['allIcon', 'taskIcon', 'memberRightIcon']
      getDataByTemplate('homeConfig', 'pictureConfig',images).then(res => {
        this.setData({
          imagesConfig: setImages(res?.list?.[0], images),
        })
      })
    },
    onLoad (options) {
      this.getPictureConfig()
      let id = options.id
      initPageData.setPage(this)
      this.pageUrl = getApp().globalData.homePageUrl
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()
      let loadPageData = {
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
      this.getcardlevel()
      this.getTaskConfig()
    },
    onReachBottom () {
      this.reachBottom()
    },

    getcardlevel () {
      if(!common.isLogin()) {
        return
      }
      Promise.all([
        getUserAndMallCard(),
        getDataByTemplate('vipCardConfig', 'cardLevelConfig', ['level']),
        getDataByTemplate('vipCardConfig', 'tagConfig', ['monthCount']),
      ]).then(([res, res2, res3]) => { 
        let { CardLevel} = res.d
        const imageConfig = {
          1: 'https://i1.mallcoo.cn/sp_mall/66u9s941-76d7-47ab-bfcf-93b3de1ae8b7.png',
          2: 'https://i1.mallcoo.cn/sp_mall/60ucsfbe-9569-4bf7-9fcb-fadbd9992d54.png',
          3: 'https://i1.mallcoo.cn/sp_mall/6fu1s8ee-cc43-4666-89d1-05cc0e057af5.png',
          4: 'https://i1.mallcoo.cn/sp_mall/6cu2r369-424f-423b-acce-89a233cb5b6e.png',
          5: 'https://i1.mallcoo.cn/sp_mall/60u3r788-08dc-41ca-9d1f-9012ac3780cc.png',
        }
        const vipCardLevel = +res2?.list?.[0]?.level
        if (vipCardLevel === CardLevel) { 
          this.getVipMonthCont(res3?.list)
        }
        this.setData({
          vipCardLevel,
          cardLevelImg: imageConfig[CardLevel] || imageConfig[5] ,
        })
      })
      
    },
    /* 愉越卡根据bi标签设置有效期 */
    getVipMonthCont (configList) {
      getUserAllTag().then(res => {
        if (res.m !== 1) {
          return
        }
        const tagList = res.d
        if (!tagList) {
          this.setVipExpirationDate()
          return
        }
        const configItem = configList.find(n => tagList.some(m => n.name === m.tag_name))
        if (configItem) {
          // const { monthCount } = configItem
          // this.setData({
          //   vipExpirationDate: '2025年12月31日',
          // })
          this.data.tagVipUserDate = '2025年12月31日'
          this.setVipExpirationDate('2025年12月31日')

        }else {
          this.setVipExpirationDate()
        }
      })
    },
    setVipExpirationDate (date) {
      if(date || this.data.tagVipUserDate) {
        this.setData({
          vipExpirationDate: date || this.data.tagVipUserDate,
        })
        return
      }
      let { vipMonthCount, upLevelDate } = this.data
      if (vipMonthCount && upLevelDate) { 
        const date = new Date(upLevelDate.replace(/-/g, '/'))
        date.setDate(date.getDate()-1)
        date.setMonth(date.getMonth() + vipMonthCount)
        this.setData({
          vipExpirationDate: common.dateFormat(date, 'yyyy.MM.dd'),
        })
      }
    },
    showTaskPop: function () {
      const {TaskList, ua_page, pageJson} = this.data
      if(TaskList.length === 1) {
        const item = TaskList[0]
        this.tapProxy({
          currentTarget: {
            dataset: {
              url: item.JumpUrl,
              iconname: item.Title,
              eventarg: `${ua_page}_122_${pageJson.length + 1}_${1}`,
              'ua_type': '2',
              tap: 'gotoPage',
            },
          },
        })
      }else {
        this.setData({
          isShowTaskPop: true,
        })
      }
    },
    handleScrollTaskList: function (e) {
      let l = this.data.TaskList.length
      let c = e.detail.current
      let p = `${(240 / l) * c}rpx`
      this.setData({
        taskPopCurMcwxSwiperIdx: c + 1,
        taskPopImgLineMove: p,
      })
    },
    getTaskConfig: function () {
      let data = { MallID: getApp().globalData.mallId, Type: 3 }
      common.invokeAPI(`${this.domain}api/custom/TGL/GetComponentsConfig`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let { TaskList } = res.d
            TaskList.forEach((item, index, arr) => {
              // item.tabCurMcwxSwiperIdx = 0;
              item.ImageUrl = common.formatImgUrl(item.ImageUrl, 240, 320, 1, 80, '_raw')
            })
            this.setData({
              TaskList,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : '获取任务列表失败',
          })
        },
      })
    },
  })
)
