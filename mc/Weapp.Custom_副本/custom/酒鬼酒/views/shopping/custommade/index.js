/* eslint-disable eqeqeq */
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
import { getFocusPhotos } from '../../../extra/apis/common'
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      tabarr: [
        { tit: '主题', btmtit: '配置酒标' },
        { tit: '酒标', btmtit: '配置文字' },
        { tit: '文字', btmtit: '选择酒体' },
        { tit: '酒体', btmtit: '选择风格' },
        { tit: '风格', btmtit: '预览私定' },
      ],
      selectTabNum: 0,
      selectData: {},
      selectRelish: {},
      selectItemIndex: -1,
      selectRelishIndex: 0,
      selectWinLabel: {},
      selectWinLableIndex: -1,
      selcetWinbackLabelBack: {},
      selectWinbackLableIndex: -1,
      selectWinWish: {},
      infoData: [],
      CustomActivityId: 0,
      logoArray: [],
      currentLogo: '', // 当前默认酒标
      currentBg: '', // 当前默认酒标背景
      bgArray: [],
      arrayLen: '',
      curbgName: '',
      choosedata: {}, // h5返回的key和tab索引
      h5choosedata: null, // h5返回的已选择的数据
      popStatus: false,
      editType: 1, // 编辑字体的类型
      editStatus: false,
      IsWordHand: false, // 寄语是否是手动输入
      titleObj: {
        textNum: 20,
        value: '',
        fontType: '正楷体',
        example: '',
        img: 'https://i1.mallcoo.cn/sp_mall/70657ca1-17c0-4eb4-8ff9-6438ab0524d1.png',
        year: '2022',
      },
      messageObj: {
        textNum: 60,
        value: '',
        fontType: '思源黑体',
        example: '',
        img: 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png',
        year: '2022',
      },
      messageObjImgDisPic: 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png',
      iptObj: {
        textNum: 10,
        value: '',
        fontType: '正楷体',
        example: '',
        img: '',
        year: '2022',
      },
      showinfoPopConten: {
        tit: '退换货承诺',
        subtit: '',
        cancleBtn: '', // 为空时候不显示
        confirmBtn: '知道了',
        isShowBottomBtn: true, // 显示底部按钮
        isShowClose: true, // 是否展示X 关闭
        height: '50%',
      },
      isShowRefundInfo: false, // 是否显示注释弹框
      showBatchInfor: false, // 批次说明
      isformPreview: false, // 是否从预览页面
      shopcartfixtype: '', // 购物车修改
      shopcartid: '', // 购物车修改
      titleStatus: 2, // 寄语选择状态
      WCFontSize: 22,
      fontSizeValue: 0,
      fontSizeArr: [
        {
          key: 0,
          val: 22,
        },
        {
          key: 33,
          val: 26,
        },
        {
          key: 66,
          val: 30,
        },
        {
          key: 99,
          val: 34,
        },
        {
          key: 100,
          val: 34,
        },
      ],
      titleFontArr: [
        {
          img: 'https://i1.mallcoo.cn/sp_mall/769ar565-dff7-47cd-b781-b72664fb66d1.png',
          fontType: '正楷体',
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/71bcb528-1478-4ddc-b5a6-5564700ddf62.png',
          fontType: '普惠体',
        },
      ],
      messageFontArr: [
        {
          img: 'https://i1.mallcoo.cn/sp_mall/7b6ddba6-67d1-4596-95c6-de41000fba7a.png',
          fontType: '思源黑体',
        },
        {
          img: 'https://i1.mallcoo.cn/sp_mall/716d8254-e15a-4c90-a433-89cb91645f29.png',
          fontType: '思源宋体',
        },
      ],
      logoUrl: 'https://i1.mallcoo.cn/sp_mall/7cde812e-f380-4e34-8ed2-81dd4008abab.png',
      logoUrl_s: '',
      editfocus: false,
      isShowPreview: false, // 是否显示预览弹框
      reviewpics: {}, // 预览图片数据
      reviewtype: '', // 预览姓名或寄语类型
      distributionCode: '', // 分销用户code // supply经销商自提 经销商自提下单直接跳转到酒标选择
      suplySkuId: '', // 经销商自提skuid
      conentIsBr: false,
      titleObjLen: 0,
      messageObjFontSizeAndImg: {
        fontSize: 0,
        img: null,
      },
      messageExchangeContentArr: [],
      exchangeIndex: -1,
      onlyFixWinLableAndWinWish: false, // 只变更酒标寄语

      UniqueCode: '', // 页面唯一key
      themedata: {}, // 选择主题id
      themelistfir: null, // 主题系列数据
      themelistsec: {}, // 主题列表数据
      themeDetail: {}, // 具体主题详情数据

      ShowthemelistFir: true,
      ShowthemelistSec: false,
      ShowthemeDetail: false,
      pageIndex: 1,
      pageSize: 10,
      loading: false,
      jydata: {}, // 寄语接口入参值
      showfixbtn: false, // 是否显示底部按钮
      rechoosetab: false, // 必须要重新选择酒标
      rechoosebg: false, // 重新选择了酒标背景
      WCTextAlign: 'center',
      WCVerticalAlign: 'center',
      innerClass: '', // 页面底部按钮padding
      isStaffReplaceOrders: false, // 员工代下单模式不需要酒体风格直接跳转下单页面
      onetemplateData: {}, // 主题有一个模板情况数据
      aiStatus: 0,
      aiContentTypeA: 1,
      aiContentTypeB: 1,
      aiContent: '',
      aiNum: 60,
      aiProductContent: '',
      aiLoading: false,
      aiFail: false,
      textInProgress: {
        text: '',
        finish: false,
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      // 用于处理 经销商以及分销员自用提货时候支付完成的支付结果页面单独处理标记
      common.setCookie(`${getApp().globalData.mallId}selfbuy`, 'noselfbuy')
      if (!common.isNullOrEmpty(options?.uid)) {
        common.setCookie(siteCommon.Cookie_InviterID, options.uid)
      }

      // 从h5预览页过来的
      if (options?.choosedata || options?.fixtype) {
        console.log('choosedata', options.choosedata)
        let choosedata = JSON.parse(options.choosedata)
        this.setData({
          isformPreview: true,
        })

        if (options?.choosedata) {
          this.gettabarr(choosedata.tabnum)
          this.setData({
            choosedata,
          })
        }

        // 变更酒窖寄语
        if (
          // 'fixBodegaDetail'酒窖详情页，'fixOrderDetail'订单详情页，'fixoutDetail'酒窖详情寄送记录，'fixTransfer'寄送转库页
          options?.fixtype == 'fixBodegaDetail' ||
          options?.fixtype == 'fromfixBodegaDetail' ||
          options?.fixtype == 'fixOrderDetail' ||
          options?.fixtype == 'fromfixOrderDetail' ||
          options?.fixtype == 'fixoutDetail' ||
          options?.fixtype == 'fromfixoutDetail' ||
          options?.fixtype == 'fixTransfer' ||
          options?.fixtype == 'fromTransfer'
        ) {
          this.modifytabarr(choosedata.tabnum)
          this.setData({
            onlyFixWinLableAndWinWish: true,
          })
        }

        // 解码从3d预览页过来的数据
        this.getArguments(() => {
          // 拿到h5解析好的参数后再到页面调接口，接口获取需要时间所以要在callback中执行
          this.getdata()

          // 从h5回来要查选择的主题是否是单模板的主题，如果是则点击酒标时直接回主题列表
          this.getIsOneTemplate()
          // 如果从h5回来跳到主题tab（主题失效或是老数据）,必须先选择主题再选择酒标
          this.setData({
            showfixbtn: choosedata.tabnum == 0 ? false : true,
          })
        })
      } else {
        // 不是从预览页过来的，则去获取页面唯一key
        this.getUniqKey()
        this.getdata()
      }

      this.setData({
        shopcartfixtype: options?.fixtype || '',
        shopcartid: options?.shopcartid || '',
        distributionCode: options?.distributionCode,
      })

      // 从YOD过来的
      if (!common.isNullOrEmpty(this.data.distributionCode)) {
        if (this.data.distributionCode.indexOf('supply') > -1) {
          // 经销商自提下单
          this.setData({
            tabarr: [
              { tit: '主题', btmtit: '配置酒标' },
              { tit: '酒标', btmtit: '配置文字' },
              { tit: '文字', btmtit: '预览私定' },
            ],
            onlyFixWinLableAndWinWish: true,
            selectTabNum: 0,
            suplySkuId: options.skuId || '',
          })
          // 用于处理 经销商以及分销员自用提货时候支付完成的支付结果页面单独处理标记
          common.setCookie(`${getApp().globalData.mallId}selfbuy`, 'selfbuy')
          this.getWineBodyData(options.skuId, false)
        } else if (this.data.distributionCode.indexOf('buy') > -1) {
          // 购酒换资格
          this.getBuyuser(this.data.distributionCode.split(',')[1])
        } else if (this.data.distributionCode.indexOf('distributer') > -1) {
          // 分销员自用提货
          // 用于处理 经销商以及分销员自用提货时候支付完成的支付结果页面单独处理标记
          common.setCookie(`${getApp().globalData.mallId}selfbuy`, 'selfbuy')
          this.getdata()
        }
        if (this.data.distributionCode.indexOf('staff') > -1) {
          // 经销商自提下单
          this.setData({
            isStaffReplaceOrders: true,
            tabarr: [
              { tit: '主题', btmtit: '配置酒标' },
              { tit: '酒标', btmtit: '配置文字' },
              { tit: '文字', btmtit: '立即下单' },
            ],
            onlyFixWinLableAndWinWish: true,
            selectTabNum: 0,
            suplySkuId: options.skuId || '',
          })
          // 用于处理 经销商以及分销员自用提货时候支付完成的支付结果页面单独处理标记
          common.setCookie(`${getApp().globalData.mallId}selfbuy`, 'selfbuy')
          this.getWineBodyData(options.skuId, true)
        } else {
          // 分销下单
          if (!common.isNullOrEmpty(options?.distributionCode)) {
            this.getDiscode(options)
          }
          this.getdata()
        }
      }
    },

    // 更换页面底部padding的class
    changebmClass () {
      let innerClass = this.data.innerClass
      let selectTabNum = this.data.selectTabNum
      if (selectTabNum == 3) {
        innerClass = 'inner1'
      } else if (selectTabNum == 0 && !this.data.ShowthemeDetail) {
        innerClass = 'inner2'
      } else {
        innerClass = ''
      }
      this.setData({
        innerClass,
      })
    },

    // 正常下单流程tab对应的数据
    gettabarr (tabnum) {
      if (tabnum == 0 || tabnum == 1) {
        // 主题 || 酒标
        this.setData({
          tabarr: [
            { tit: '主题', btmtit: '配置酒标' },
            { tit: '酒标', btmtit: '配置文字' },
            { tit: '文字', btmtit: '保存修改' },
          ],
        })
      } else if (tabnum == 2) {
        // 文字
        this.setData({
          tabarr: [{ tit: '文字', btmtit: '保存修改' }],
        })
      } else if (tabnum == 3) {
        // 酒体
        this.setData({
          tabarr: [{ tit: '酒体', btmtit: '保存修改' }],
        })
      } else if (tabnum == 4) {
        // 风格
        this.setData({
          tabarr: [{ tit: '风格', btmtit: '保存修改' }],
        })
      }
    },

    // 变更酒标寄语tab对应的数据
    modifytabarr (tabnum) {
      if (tabnum == 0 || tabnum == 1) {
        // 主题 || 酒标
        this.setData({
          tabarr: [
            { tit: '主题', btmtit: '配置酒标' },
            { tit: '酒标', btmtit: '保存修改' },
          ],
        })
      } else if (tabnum == 2) {
        // 文字
        this.setData({
          tabarr: [{ tit: '文字', btmtit: '保存修改' }],
        })
      }
    },

    // 获取页面唯一key值用于生成短链跳h5
    getUniqKey () {
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}CustomActivity/GetDataKey`,
        {},
        {
          successCallback: res => {
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              this.setData({
                UniqueCode: res.d,
              })
            } else {
              common.showToast(res?.e)
            }
          },
          errorCallback: err => {
            common.showToast(err?.e)
          },
        }
      )
    },

    // 从h5预览页过来时解析key获取参数
    getArguments (callback) {
      let choosedata = this.data.choosedata
      let url = `${api.ApiRootUrl_Shopping}CustomActivity/GetArguments?uniqueCode=${choosedata.UniqueCode}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: res => {
            if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
              let result = res.d
              this.setData({
                selectTabNum: parseInt(choosedata.tabnum),
                ['themedata.TitleID']: result.TitleID,
                ['themedata.TemplateID']: result.TitleTemplateID,
                ['jydata.ActID']: parseInt(result.ActID),

                ['selectData.ID']: parseInt(result.ActID),
                ['selectData.PropertyValueID']: result.Property1ValueID,
                ['selectData.Price2']: result.Price,
                ['selectData.Price2Show']: common.numSeparateFormat(parseFloat(result.Price).toFixed(2)).split('.'),
                ['selectData.Year']: result.Year,
                WCTextAlign: result.WCTextAlign ? result.WCTextAlign : 'flex-start',
                WCVerticalAlign: result.WCVerticalAlign ? result.WCVerticalAlign : 'top',
                WCFontSize: result.WCFontSize,
                fontSizeValue: this.findValue(result.WCFontSize, 'key'),
                messageObjFontSizeAndImg: {
                  img: result.ContentImg,
                  fontSize: this.findValue(result.WCFontSize, 'key'),
                },
                titleObj: {
                  textNum: 20,
                  value: result.WishTitle,
                  fontType: result.WTFont ? result.WTFont : '正楷体',
                  img: result.TitleImg,
                  year: result.Year,
                },
                messageObj: {
                  textNum: 60,
                  value: result.WishContent,
                  fontType: result.WCFont ? result.WCFont : '思源黑体',
                  img: result.ContentImg,
                },
                messageObjImgDisPic: `${result.ContentImg.split('.png')[0]}_253x468_0_0_80.png`,
                h5choosedata: result,
              })
            } else {
              common.showToast(res?.e)
            }
            callback && callback()
          },
          errorCallback: err => {
            common.showToast(err?.e)
          },
        }
      )
    },

    // 分销下单调用接口
    getDiscode (options) {
      if (!common.isLogin()) {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Login?_ops_id=28889&_ops_data=${JSON.stringify({
            InviterCode: options.distributionCode,
          })}&redirectUrl=${options?.pageUrl}`
        )
      } else {
        common.invokeAPI(
          `${api.ApiRootUrl_Shopping}CustomDistribution/CustomerBind`,
          { MallID: getApp().globalData.mallId, DistributCode: options.distributionCode },
          {
            successCallback: res => { },
          }
        )
      }
    },
    // 购酒资格查询用户是否一个
    getBuyuser (code) {
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}ShoppingUser/CheckDrpUser`,
        { MallID: getApp().globalData.mallId, DistributCode: code },
        {
          successCallback: res => {
            if (res.m == 1) {
              this.getdata()
            } else {
              common.showToast(res?.e || '当前用户不匹配')
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '当前用户不匹配')
          },
        }
      )
    },

    // 经销商自提下单获取酒风酒体数据
    // 员工代下单批量定制不需要酒体风格选择好文字直接跳转到下单页面默认寄送 验证当前登录账号是否一致

    getWineBodyData (skuId, isStaff) {
      let postData = {
        MallID: getApp().globalData.mallId,
        skuID: skuId,
        UserCode: this.data.distributionCode.split(',')[1],
      }
      let url = `${api.ApiRootUrl_Shopping}CustomActivity/GetAgentProductInfo`
      if (isStaff) {
        postData = { MallID: getApp().globalData.mallId, DistributOrderNo: skuId, DistributCode: this.data.distributionCode.split(',')[1] }
        url = `${api.ApiRootUrl_Shopping}/CustomDistribution/CheckStaffIdentity`
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1) {
            if (!isStaff) {
              let result = res.d
              if (!common.isNullOrEmpty(result) && !this.data.isformPreview) {
                this.setData({
                  ['selectData.ID']: parseInt(result.ActID),
                  ['selectData.ProductID']: parseInt(result.ProductID),
                  ['selectData.ShopID']: parseInt(result.ShopID),
                  ['selectData.Price2']: result.Price,
                  ['selectData.PropertyValueID']: result.Property1ValueID,
                  ['selectRelish.PropertyValueID']: result.Property2ValueID,
                })
              }
            }
            this.getdata()
          } else {
            common.showToast(res?.e || '请求失败')
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败')
          // yod自提下单用户不匹配时直接隐藏主题数据不让走下去
          this.setData({
            ShowthemelistFir: false,
          })
        },
      })
    },

    // 获取数据
    getdata () {
      let postData = {}
      let url = ''
      let num = this.data.selectTabNum
      let themedata = this.data.themedata
      switch (num) {
        case 0:
          // 主题
          url = `${api.ApiRootUrl_Shopping}CustomTitle/GetTitleConfigs`
          postData = {
            MallID: getApp().globalData.mallId,
            pi: this.data.pageIndex,
            ps: this.data.pageSize,
          }
          break
        case 1:
          // 酒标
          url = `${api.ApiRootUrl_Shopping}CustomTitle/GetTitleLabels`
          let currentLogo = this.data.currentLogo
          let currentBg = this.data.currentBg
          let logoArray = this.data.logoArray
          let bgArray = this.data.bgArray
          postData = {
            MallID: getApp().globalData.mallId,
            TitleID: themedata.TitleID,
            TemplateID: themedata.TemplateID,
            LabelID: currentLogo ? logoArray[currentLogo].ID : 0,
            LabelBackID: currentBg ? bgArray[currentBg].ID : 0,
          }
          break
        case 2:
          // 寄语,CustomActivityId取酒标页返回的ActID
          url = `${api.ApiRootUrl_Shopping}CustomActivity/GetWishes`
          postData = {
            MallID: getApp().globalData.mallId,
            CustomActivityId: this.data.jydata.ActID,
          }
          // 拉取寄语库
          this.getWishConfig()
          this.getBgAndLogoImg()
          break
        case 3:
          // 酒体
          url = `${api.ApiRootUrl_Shopping}CustomActivity/GetWineBody`
          postData = {
            MallID: getApp().globalData.mallId,
            CustomActivityId: this.data.CustomActivityId,
          }
          break
        case 4:
          // 风格
          url = `${api.ApiRootUrl_Shopping}CustomActivity/GetRelish`
          postData = {
            MallID: getApp().globalData.mallId,
            CustomActivityId: this.data.selectData.ID,
            WineBodyID: this.data.selectData?.PropertyValueID,
          }
          break
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            switch (num) {
              case 0:
                // 主题
                this.handleTheme(res)
                break
              case 1:
                // 酒标
                this.handleWindLabel(res)
                break
              case 2:
                // 寄语
                this.handleWish(res)
                break
              case 3:
                // 酒体
                this.handleWineBody(res)
                break
              case 4:
                // 风格
                this.handleRelish(res)
                break
            }
          } else {
            common.showToast(res?.e || '请求失败，请稍后重试！')
          }
          this.changebmClass()
        },
        errorCallback: res => {
          if (res?.m == '9451') {
            // 说明该主题已下架，跳去主题tab
            common.showToast(res?.e)
            // setTimeout(() => {
            this.setData({
              selectTabNum: 0,
              showfixbtn: false,
              ShowthemelistFir: true,
              ShowthemelistSec: false,
              ['themedata.TemplateID']: 0,
            })
            // }, 1500)
            this.getdata()
          } else {
            common.showToast(res?.e || '请求失败，请稍后重试！')
          }
        },
      })
    },

    // 处理人数万单位
    dealNumber (num) {
      if (num >= 10000) {
        if (num % 10000 === 0) {
          num = `${num / 10000}万`
        } else {
          let a = (num / 10000).toFixed(1)
          num = `${parseFloat(a)}万`
        }
      }
      return num
    },

    // 处理主题系列数据
    handleTheme (res) {
      let result = res.d
      let themelistfir = this.data.themelistfir
      if (!common.isNullOrEmpty(result) && result.TitleConfigs.length > 0) {
        let themedata = result.TitleConfigs
        themedata.forEach(item => {
          item.ThumbImg = common.formatImgUrl(item.ThumbImg, 320, 320, 0, 100, 'jpg')
          item.SumCount = this.dealNumber(item.SumCount)
        })
        let arr = []
        if (!common.isNullOrEmpty(themelistfir)) {
          arr.push(...themelistfir, ...themedata)
        } else {
          arr = themedata
        }

        this.setData({
          themelistfir: arr,
          pageIndex: (this.data.pageIndex += 1),
          loading: result.TitleConfigs.length < 10 ? false : true,
        })
      } else {
        if (this.data.pageIndex === 1) {
          this.setData({
            themelistfir: [],
            loading: false,
          })
        }
      }
    },

    // 处理主题列表数据
    handleThemeList (curid) {
      let url = `${api.ApiRootUrl_Shopping}CustomTitle/GetTitleTemplates`
      let postData = {
        MallID: getApp().globalData.mallId,
        pi: this.data.pageIndex,
        ps: this.data.pageSize,
        TitleID: curid,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            let themelistsec = this.data.themelistsec
            let data = result.TitleTemplates
            if (data.length > 0) {
              data.forEach(item => {
                item.TempImg = common.formatImgUrl(item.TempImg, 320, 320, 0, 100, 'jpg')
                item.SumCount = this.dealNumber(item.SumCount)
              })
              let arr = []
              if (!common.isNullOrEmpty(themelistsec.TitleTemplates)) {
                arr.push(...themelistsec.TitleTemplates, ...data)
              } else {
                arr = data
              }
              themelistsec.TitleTemplates = arr
              themelistsec.TitleName = result.TitleName
              this.setData({
                pageIndex: (this.data.pageIndex += 1),
                loading: arr.length < 10 ? false : true,
              })
            }
            this.setData({
              themelistsec,
            })
          } else {
            if (this.data.pageIndex === 1) {
              this.setData({
                ['themelistsec.TitleTemplates']: [],
                loading: false,
              })
            }
          }
        },
      })
    },

    // 处理具体主题详情数据
    handlethemeDetail (curid) {
      let url = `${api.ApiRootUrl_Shopping}CustomTitle/GetTitleTemplate`
      let postData = {
        MallID: getApp().globalData.mallId,
        TemplateID: curid,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            let themeDetail = res.d
            themeDetail.PrePhoto = common.formatImgUrl(themeDetail.PrePhoto, 580, 580, 0, 100, 'png')
            themeDetail.SumCount = this.dealNumber(themeDetail.SumCount)
            this.setData({
              themeDetail,
            })
          }
        },
      })
    },

    // 主题模板跳预览
    reviewClick (e) {
      let id = e.currentTarget.dataset.id
      common.goRoutePage(`${getApp().globalData.domain}a/view/shopping/winebottle?mallId=${getApp().globalData.mallId}&id=${id}&type=3`)
    },

    // 处理酒体数据
    handleWineBody (res) {
      let h5choosedata = this.data.h5choosedata
      let winedata = res.d.WineBodyList
      let selectNum = this.data.selectItemIndex
      winedata.forEach((item, index) => {
        item.Photo = common.formatImgUrl(item.Photo, 272, 272, 0, 100, 'jpg')
        item.ID = res.d.ID
        item.ProductID = res.d.ProductID
        item.ShopID = res.d.ShopID
        item.Price2Show = common.numSeparateFormat(parseFloat(item.Price2).toFixed(2)).split('.')
        if (item.IsDefault || item.PropertyValueID == h5choosedata?.Property1ValueID) {
          selectNum = index
        }
        let discountA = ''
        let discountB = ''
        if (item.DiscountPrice > 0 && !!item.CurrentDRCardLevel) {
          let rata = String(item.CurrentDRCardLevel.DiscountRate).split('.')[1]
          discountA = `${item.CurrentDRCardLevel.CardLevelDesc}立减${item.DiscountPrice}元`
          discountB = `已享${item.CurrentDRCardLevel.CardLevelDesc}${rata}折优惠`
        }
        item.discountA = discountA
        item.discountB = discountB
        let desc = item.Desc.replace(/↵/g, '\n')
        item.descarr = desc.split('\n')
        item.SkuBatch = common.isNullOrEmpty(item.SkuBatch) ? '' : `(${item.SkuBatch})`
      })
      res.d.windowBodyShow = true
      res.d.BatchDesc = common.isNullOrEmpty(res.d.BatchDesc) ? '由于生产排期和客户下单时滞等原因，您购酒的批次号以实际生产为准。' : res.d.BatchDesc
      res.d.mimg = common.isNullOrEmpty(res.d.WineBodyImg) ? '' : common.formatImgUrl(res.d.WineBodyImg, 750, 600, 0, 100, 'jpg')
      this.setData({
        infoData: res.d,
        selectData: selectNum > -1 ? winedata[selectNum] : {},
        selectItemIndex: selectNum,
      })
      if (h5choosedata) {
        this.setData({
          titleObj: {
            textNum: 20,
            value: h5choosedata?.WishTitle,
            fontType: h5choosedata?.WTFont ? h5choosedata?.WTFont : '正楷体',
            img: h5choosedata?.TitleImg,
            year: h5choosedata?.Year,
          },
        })
      }
    },
    // 处理风格数据
    handleRelish (res) {
      let h5choosedata = this.data.h5choosedata
      let winedata = res.d.RelishList
      let selectNum = this.data.selectRelishIndex
      winedata.forEach((item, index) => {
        item.Photo = common.formatImgUrl(item.Photo, 272, 272, 0, 100, 'jpg')
        if (item.PropertyValueID == h5choosedata?.Property2ValueID) {
          selectNum = index
        }
        item.EstimateTime = res.d.EstimateTime
        let desc = item.Desc.replace(/↵/g, '\n')
        item.descarr = desc.split('\n')
      })
      res.d.mimg = common.isNullOrEmpty(res.d.RelishImg) ? '' : common.formatImgUrl(res.d.RelishImg, 750, 600, 0, 100, 'jpg')
      this.setData({
        infoData: res.d,
        selectRelishIndex: selectNum,
        selectRelish: selectNum > -1 ? res.d.RelishList[selectNum] : {},
      })
    },
    // 处理酒标
    handleWindLabel (res) {
      let arrayLen = this.data.arrayLen
      let h5choosedata = this.data.h5choosedata
      let bgArray = this.handlePhoto(res.d.WineLabelBackList, 1),
        logoArray = this.handlePhoto(res.d.WineLabelList, 2)
      arrayLen = bgArray.length - 1
      // h5预览页回来未修改模板
      if (!common.isNullOrEmpty(h5choosedata) && !this.data.rechoosetab) {
        var currentBg = bgArray.findIndex(item => {
          return item.ID === h5choosedata?.WineLabelBackId
        }),
          currentLogo = logoArray.findIndex(item => {
            return item.ID === h5choosedata?.WineLabelId
          })

        // 如果重新修改酒标寄语时之前选择的酒标logo或背景已删除，则优先展示权重最大的，如果权重均为0，则取默认第一个。
        // 酒标背景
        if (currentBg === -1) {
          currentBg = this.getMaxNum(currentBg, bgArray)
        }
        // 酒标logo
        if (currentLogo === -1) {
          currentLogo = this.getMaxNum(currentLogo, logoArray)
        }
      } else if (this.data.rechoosetab || common.isNullOrEmpty(h5choosedata)) {
        // h5预览回来重新修改了模板 || 正常下单流程
        var currentBg = bgArray.findIndex(item => {
          return item.IsDefault === true
        }),
          currentLogo = logoArray.findIndex(item => {
            return item.IsDefault === true
          })
      }
      this.setData({
        selcetWinbackLabelBack: this.data.selectWinbackLableIndex > -1 ? bgArray[this.data.selectWinbackLableIndex] : bgArray[0],
        selectWinLabel: this.data.selectWinLableIndex > -1 ? logoArray[this.data.selectWinLableIndex] : logoArray[0],
        bgArray,
        arrayLen,
        logoArray,
        currentLogo: currentLogo,
        currentBg: currentBg,
        ['jydata.ActID']: res.d.ActID,
        ['jydata.bgID']: bgArray[currentBg].ID,
      })
      this.getBgAndLogoImg()
    },

    // 取数组中最大的索引
    getMaxNum (curEle, arr) {
      if (arr.length === 1) {
        curEle = 0
      } else {
        let sarr = []
        arr.forEach(item => {
          sarr.push(item.Sort)
        })
        let smaxnum = sarr.indexOf(Math.max(...sarr))
        curEle = smaxnum
      }
      return curEle
    },

    handlePhoto (arr, type) {
      return arr.map(item => {
        if (type == 2) {
          item.Photo = common.formatImgUrl(item.Photo, 176, 187, 0, 100, 'png')
        } else {
          item.Photo = common.formatImgUrl(item.Photo, 532, 172, 0, 100, 'png')
        }
        return item
      })
    },
    // 处理寄语
    handleWish (res) {
      // 判断是否是预览那边返回更改的数据
      let h5choosedata = this.data.h5choosedata
      if (!common.isNullOrEmpty(h5choosedata) && h5choosedata.WishContent) {
        // 如果重新修改了模板或酒标背景，且用户之前不是手动输入，则手动置空默认寄语预览图和寄语,强制用户必须得重新选择寄语
        let confactor = (this.data.rechoosebg || this.data.rechoosetab) && !h5choosedata.IsWordHand
        this.setData({
          messageObj: {
            textNum: 60,
            value: confactor ? '' : h5choosedata.WishContent,
            fontType: h5choosedata.WCFont ? h5choosedata.WCFont : '思源黑体',
            img: h5choosedata.ContentImg,
          },
          messageObjImgDisPic: confactor
            ? 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png'
            : `${h5choosedata.ContentImg.split('.png')[0]}_253x468_0_0_80.png`,
          titleObj: {
            textNum: 20,
            value: h5choosedata.WishTitle,
            fontType: h5choosedata.WTFont ? h5choosedata.WTFont : '正楷体',
            img: h5choosedata.TitleImg,
            year: h5choosedata.Year,
          },
          fontSizeValue: this.findValue(h5choosedata.WCFontSize, 'key'),
          messageObjFontSizeAndImg: {
            img: h5choosedata.ContentImg,
            fontSize: this.findValue(h5choosedata.WCFontSize, 'key'),
          },
        })
      } else {
        // 正常下单流程也可能会重新选择模板或酒标背景
        let confactor = (this.data.rechoosebg || this.data.rechoosetab) && !this.data.IsWordHand
        let meschange = this.data.messageObjFontSizeAndImg.img && !confactor
        this.setData({
          ['messageObj.value']: confactor ? '' : this.data.messageObj.value,
          messageObjImgDisPic: meschange ? this.data.messageObjFontSizeAndImg.img : 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png',
        })
      }
      this.setData({
        selectWinWish: res.d.Wishes,
      })
    },
    // 酒体页注释弹框
    showRefundInfo (e) {
      let type = e.currentTarget.dataset.type
      this.setData({
        ['showinfoPopConten.tit']: type == 'batch' ? '批次说明' : '退换货承诺',
        showBatchInfor: type == 'batch',
        isShowRefundInfo: true,
      })
    },
    closeinfopop () {
      this.setData({
        isShowRefundInfo: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () { },
    // 选择某种酒体或风格
    handleItemClick (e) {
      let curIndex = e.currentTarget.dataset.index
      switch (this.data.selectTabNum) {
        // 酒体
        case 3:
          var data = this.data.infoData.WineBodyList[curIndex]
          if (data.ShowSellOut) return
          this.data.titleObj.year = data.Year
          this.setData({
            selectData: data,
            selectItemIndex: curIndex,
            iptObj: { ...this.data.titleObj },
          })
          this.nextTap()
          break
        case 4:
          // 风格
          var datas = this.data.infoData.RelishList[curIndex]
          if (datas.ShowSellOut) return
          this.setData({
            selectRelishIndex: curIndex,
            selectRelish: this.data.infoData.RelishList[curIndex],
          })
          break
      }
    },

    // 点击tab和底部按钮逻辑
    handleTapClick (e) {
      let curIndex = e.currentTarget.dataset.index
      let showfixbtn = this.data.showfixbtn
      let selectTabNum = this.data.selectTabNum
      let h5choosedata = this.data.h5choosedata
      if (!common.isNullOrEmpty(curIndex)) {
        // 点击tab切换
        if (curIndex >= selectTabNum) {
          // 如果当前点击顺序是从左往右的
          if (!this.judgclick(curIndex)) {
            return
          }
        }
        // 显示底部按钮逻辑
        if (curIndex > 0) {
          showfixbtn = true
        } else if (curIndex === 0) {
          showfixbtn = false
        }
        if (curIndex < this.data.selectTabNum) {
          // 如果从其它tab回到主题页希望展示模板列表,重置数据
          if (curIndex == 0) {
            if (this.data.onetemplatetab) {
              let pageIndex = this.data.pageIndex
              let themelistfir = this.data.themelistfir
              pageIndex = 1
              themelistfir = null

              // 单个模板的直接回到主题列表
              this.setData({
                pageIndex,
                ShowthemelistFir: true,
                ShowthemelistSec: false,
                ShowthemeDetail: false,
                selectTabNum: curIndex,
                showfixbtn: false,
                themelistfir,
              })
              this.getdata()
            } else {
              // 多个模板的回到模板列表
              this.setData({
                pageIndex: 1,
                ShowthemelistFir: false,
                ShowthemelistSec: true,
                ShowthemeDetail: false,
                selectTabNum: curIndex,
                themelistsec: {},
                showfixbtn: false,
              })

              this.handleThemeList(this.data.themedata.TitleID)
            }
            return
          }

          // 如果从酒体或风格回到文字页,避免在用户未更改主题或酒标背景时保留原来数据
          if (curIndex == 2) {
            this.setData({
              rechoosebg: false,
              rechoosetab: false,
            })
          }
        }

        this.setData({
          showfixbtn,
          selectTabNum: curIndex,
        })

        this.getdata()
      } else {
        // 点击固底按钮
        // 如果是变更酒窖寄语过来的且当前不在主题tab上，点击底部按钮直接保存不再走下一步

        // 进入主题详情页点击底部按钮时才表示选择了新的模板
        if (selectTabNum == 0) {
          this.data.themedata.TemplateID = this.data.themedata.TemplateID_n
        }
        if (common.isNullOrEmpty(this.data.choosedata.UniqueCode)) {
          // 这是正常下单流程
          if (!this.judgclick(selectTabNum + 1)) {
            // 没满足条件
            return
          } else {
            // 最后一个tab时进入预览h5 || 从YOD过来只需要选择前三项就跳去h5
            if (selectTabNum == 4 || ((this.data.isStaffReplaceOrders || this.data.onlyFixWinLableAndWinWish) && selectTabNum == 2)) {
              this.handlePreview()
              return
            }
          }
        } else {
          // 正常下单流程h5返回修改或者变更酒标寄语，变更完就直接保存
          // 老数据没有选过主题，必须选择了主题&酒标才可以保存
          if (this.data.selectTabNum == 0) {
            if (!common.isNullOrEmpty(h5choosedata) && this.data.themedata.TemplateID) {
              // 重新修改主题后不管有没有变更都要进到酒标页
              this.setData({
                selectTabNum: 1,
              })
              this.getdata()
              return
            }

            if (this.judgclick(selectTabNum + 1)) {
              this.handlePreview()
              return
            }
          } else if (this.data.selectTabNum == 1) {
            // 酒标页
            if (this.data.onlyFixWinLableAndWinWish) {
              // 变更酒标寄语的，直接保存
              this.handlePreview()
            } else {
              // 非变更酒标寄语的，必须要进入文字页
              this.setData({
                selectTabNum: 2,
              })
              this.getdata()
              return
            }
          } else if (this.data.selectTabNum == 2) {
            // 文字页 如果修改了模板或酒标背景则要校验下是否更新新的寄语
            if (this.data.rechoosebg || this.data.rechoosetab) {
              if (this.judgclick(selectTabNum + 1)) {
                // 保存寄语时判断寄语是否手动输入保存到接口中
                this.judeIsWish(this.data.iptObj.value, () => {
                  this.handlePreview()
                })
              }
            } else {
              this.handlePreview()
            }
          } else {
            this.handlePreview()
            return
          }
        }

        // 只要不是最后一个tab选项就进入下一个tab同时获取页面数据,风格页不需要再获取接口
        if (selectTabNum != this.data.tabarr.length - 1) {
          this.setData({
            selectTabNum: selectTabNum + 1,
          })
        }
        this.setData({
          themedata: this.data.themedata,
        })
        this.getdata()
      }
    },

    // 判断条件是否可点击下一步，点击tab和底部按钮时逻辑处理
    judgclick (curIndex) {
      let selectTabNum = this.data.selectTabNum
      let themedata = this.data.themedata

      // 主题必选
      if (!themedata?.TitleID || !themedata?.TemplateID) {
        if (!themedata?.TitleID) {
          common.showToast('请选择主题')
        } else {
          // 模板详情页时点击头部其它tab 不要展示提示只是拦截
          if (!this.data.ShowthemeDetail) {
            common.showToast('请选择模板')
          }
        }
        return
      } else {
        // 如果选好了主题又点击主题tab则回到初始状态
        if (curIndex == 0) {
          this.setData({
            ShowthemelistFir: true,
            ShowthemelistSec: false,
            ShowthemeDetail: false,
            pageIndex: 1,
            themelistfir: null,
          })
          this.getdata()
          return
        }
        // 从主题tab到酒标不校验
        if (curIndex == 1 && curIndex == selectTabNum + 1) {
          return true
        }
        if (common.isNullOrEmpty(this.data.jydata.ActID)) {
          common.showToast('请选择酒标')
          return
        } else {
          // 酒标tab和文字tab点击自己 || 从酒标tab到文字tab不校验
          if (curIndex <= 2 || (curIndex == 2 && curIndex != selectTabNum)) {
            return true
          }
          // 从文字到酒体需要校验文字
          if (this.judeedit()) {
            // 文字tab点击自己 || 从文字tab到酒体不校验
            if (curIndex <= 3 || (curIndex == 3 && curIndex != selectTabNum)) {
              return true
            }
            if (common.isNullOrEmpty(this.data.selectData.ID)) {
              common.showToast('请选择酒体')
              return
            }
          } else {
            return
          }
        }
      }
      this.setData({
        selectTabNum,
      })
      return true
    },

    // 编辑姓名寄语
    judeedit () {
      if (common.isNullOrEmpty(this.data.titleObj.value || this.data.h5choosedata?.wishTitle)) {
        common.showToast('请填写私定人姓名')
        return
      }

      if (
        common.isNullOrEmpty(this.data.messageObj.value || this.data.h5choosedata?.wishContent || this.data.h5choosedata?.contentImg) ||
        this.data.messageObj.img == 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png'
      ) {
        common.showToast('请填写寄语')
        return
      }
      return true
    },

    // 处理保存的所有数据
    handlePreview () {
      let h5choosedata = this.data.h5choosedata
      let selectData = this.data.selectData
      let choosedata = this.data.choosedata
      let isselfbuy = !common.isNullOrEmpty(this.data.distributionCode) && common.getCookie(`${getApp().globalData.mallId}selfbuy`) == 'selfbuy'
      let postData = {
        UniqueCode: this.data.UniqueCode || choosedata?.UniqueCode,
        ActID: selectData?.ID || h5choosedata?.ActID,
        ProductID: selectData?.ProductID || h5choosedata?.ProductID,
        Property1ValueID: selectData?.PropertyValueID || h5choosedata?.Property1ValueID,
        Property2ValueID: this.data.selectRelish?.PropertyValueID || h5choosedata?.Property2ValueID,
        WineLabelId: this.data.logoArray[this.data.currentLogo]?.ID || h5choosedata?.WineLabelId,
        WineLabelBackId: this.data.bgArray[this.data.currentBg]?.ID || h5choosedata?.WineLabelBackId,
        WishTitle: this.data.titleObj.value || h5choosedata?.WishTitle,
        WTFont: this.data.titleObj.fontType || h5choosedata.wTFont,
        WishContent: this.data.messageObj.value || h5choosedata?.wishContent,
        WCFont: this.data.messageObj.fontType || h5choosedata.wCFont,
        WCFontSize:
          this.data.messageObjFontSizeAndImg.img == this.data.messageObj.img
            ? this.findValue(this.data.messageObjFontSizeAndImg.fontSize, 'val')
            : this.findValue(this.data.fontSizeValue, 'val'),
        Price: this.data.selectData.Price2 || h5choosedata?.Price || '0',
        TitleImg:
          this.data.titleObj.img == 'https://i1.mallcoo.cn/sp_mall/70657ca1-17c0-4eb4-8ff9-6438ab0524d1.png' ? h5choosedata?.TitleImg : this.data.titleObj.img,
        ContentImg:
          this.data.messageObj.img == 'https://i1.mallcoo.cn/sp_mall/7771l2b5-2f5b-4d25-984e-b9e0f8482a3a.png'
            ? h5choosedata?.ContentImg
            : this.data.messageObj.img,
        Year: selectData.Year,
        TitleID: this.data.themedata.TitleID,
        TitleTemplateID: this.data.themedata.TemplateID,
        SelfBuy: isselfbuy,
        IsWordHand: this.data.IsWordHand || h5choosedata?.IsWordHand,
        WCTextAlign: this.data.WCTextAlign || h5choosedata?.WCTextAlign,
        WCVerticalAlign: this.data.WCVerticalAlign || h5choosedata?.WCVerticalAlign,
      }
      let selctdata = {
        MallID: getApp().globalData.mallId,
        ShopID: selectData?.ShopID || choosedata?.ShopID,
        cellid: this.data.shopcartid,
        transcount: choosedata?.transcount,
        AddrID: choosedata?.AddrID,
        COrderID: choosedata.COrderID,
        distributionCode: this.data.distributionCode,
        UniqueCode: this.data.UniqueCode || choosedata?.UniqueCode,
      }

      // 保存C端页面参数（选择的所有参数聚合，之前参数都传到url带到h5的方式改为只带一个code）
      let saveurl = `${api.ApiRootUrl_Shopping}CustomActivity/SaveArguments`
      common.invokeAPI(saveurl, postData, {
        successCallback: res => {
          if (res.m == 1) {
          } else {
            common.showToast(res?.e)
            return
          }
        },
        errorCallback: err => {
          common.showToast(err?.e)
          return
        },
      })

      if (this.data.distributionCode && (this.data.distributionCode.indexOf('supply') > -1 || this.data.distributionCode.indexOf('staff') > -1)) {
        selctdata.skuId = this.data.suplySkuId
      }

      // h5跳转地址
      let url = `${this.domain}a/view/shopping/newpreview?data=${encodeURIComponent(JSON.stringify(selctdata))}&mallId=${getApp().globalData.mallId}&isauth=${common.isLogin() ? 'login' : 'none'
        }`

      // YOD员工代下单
      if (this.data.isStaffReplaceOrders) {
        common.goRoutePage(
          `${this.domain}a/shopping/${getApp().globalData.mallId}/order/confirm?distributionCode=${this.data.distributionCode
          }&transferType=transfer&UniqueCode=${this.data.UniqueCode}&DistributOrderNo=${this.data.suplySkuId}`
        )
        return
      }

      // 购物车修改预览
      if (!common.isNullOrEmpty(this.data.shopcartfixtype)) {
        url += `&fixtype=${this.data.shopcartfixtype}&shopcartid=${this.data.shopcartid}`
      }
      if (!common.isNullOrEmpty(this.data.distributionCode)) {
        url += `&distributionCode=${this.data.distributionCode}`
      }

      // 跳转h5预览页
      if (this.data.isformPreview) {
        common.goRoutePage(url, 'redirectTo') // 去预览页面
      } else {
        common.goRoutePage(url) // 去预览页面
      }
    },

    // 滑动酒标logo
    changeLogo ({ detail: { current } }) {
      this.setData({
        currentLogo: current,
      })
      this.getBgAndLogoImg()
    },

    // 点击logo
    clickLogo (e) {
      const idx = e.currentTarget.dataset.index
      this.setData({
        currentLogo: idx,
      })
      this.getBgAndLogoImg()
    },

    // 滑动酒标背景
    changeBg ({ detail: { current } }) {
      let currentItemId = current
      let bgArray = this.data.bgArray
      if (
        (!common.isNullOrEmpty(this.data.h5choosedata) && this.data.h5choosedata.WineLabelBackId != bgArray[current].ID) ||
        (common.isNullOrEmpty(this.data.h5choosedata) && this.data.currentBg != current)
      ) {
        // 如果更换了酒标那么寄语预览图也要重置
        this.setData({
          rechoosebg: true,
        })
      }
      this.setData({
        currentBg: currentItemId,
        ['jydata.bgID']: bgArray[currentItemId].ID,
      })
      this.getBgAndLogoImg()
    },

    // 点击酒标背景
    clickBg (e) {
      let itemId = e.currentTarget.dataset.itemId
      if (
        (!common.isNullOrEmpty(this.data.h5choosedata) && this.data.h5choosedata.WineLabelBackId != itemId) ||
        (common.isNullOrEmpty(this.data.h5choosedata) && this.data.bgArray[this.data.currentBg].ID != itemId)
      ) {
        // 如果更换了酒标那么寄语预览图也要重置
        this.setData({
          rechoosebg: true,
        })
      }
      this.setData({
        currentBg: itemId,
        ['jydata.bgID']: itemId,
      })
      this.getBgAndLogoImg()
    },

    // 酒图
    getBgAndLogoImg () {
      let that = this
      let h5choosedata = this.data.h5choosedata
      clearTimeout(this.timer)
      this.timer = setTimeout(() => {
        let url = `${api.ApiRootUrl_Shopping}CustomConfig/GetPrePhoto`
        let postData = {
          MallID: getApp().globalData.mallId,
          WineLabelID:
            this.data.logoArray.length > 0 && this.data.currentLogo !== '' ? this.data.logoArray[this.data.currentLogo]?.ID : h5choosedata?.WineLabelId,
          WineLabelBackID:
            this.data.bgArray.length > 0 && this.data.currentBg !== '' ? this.data.bgArray[this.data.currentBg]?.ID : h5choosedata?.WineLabelBackId,
        }
        common.invokeAPI(url, postData, {
          successCallback: res => {
            if (res?.m == 1 && res?.d) {
              that.setData({
                logoUrl: common.formatImgUrl(res.d.Url, 530, 530, 1, 0, 30, 'jpg'),
              })
            } else {
              common.showToast(res?.e || '请求失败，请稍后重试！')
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '请求失败，请稍后重试！')
          },
        })
      }, 300)
    },
    imgLoad () {
      this.setData({
        logoUrl_s: this.data.logoUrl,
      })
    },
    // 获取寄语
    getWishConfig () {
      let postData = {
        MallID: getApp().globalData.mallId,
        TitleID: this.data.themedata.TitleID || this.data.h5choosedata?.TitleID,
        TemplateID: this.data.themedata.TemplateID || this.data.h5choosedata?.TemplateID,
        LabelBackID: this.data.jydata?.bgID || this.data.h5choosedata?.WineLabelBackId, // 选择酒标背景id
      }
      let url = `${api.ApiRootUrl_Shopping}CustomActivity/GetWishConfigsNew`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d) {
            let result = res.d
            this.setData({
              messageExchangeContentArr: result,
            })
          } else {
            common.showToast(res?.e || '请求失败，请稍后重试！')
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '请求失败，请稍后重试！')
        },
      })
    },
    findValue (key, name) {
      let a = this.data.fontSizeArr.find(item => {
        if (name == 'key') {
          return item['val'] == key
        } else {
          return item['key'] == key
        }
      })
      return a[name]
    },

    clearMessageValue () {
      this.setData({
        ['iptObj.value']: '',
        editfocus: true,
      })
    },
    fontSizeValueChange (e) {
      this.setData({
        fontSizeValue: e.detail.value,
      })
    },
    changeTitle (e) {
      if (e.currentTarget.dataset.status == 1 && this.data.editType == 2) {
        this.setData({
          titleStatus: e.currentTarget.dataset.status,
          editfocus: true,
        })
      } else {
        this.setData({
          titleStatus: e.currentTarget.dataset.status,
          editfocus: false,
        })
      }
    },
    selectFontSizeValue (e) {
      let val = e.currentTarget.dataset.value
      this.setData({
        fontSizeValue: val,
      })
    },
    changePopStatus () {
      // 如果是选择的酒标则不显示编辑姓名寄语弹框
      if (this.data.selectTabNum == 3) {
        return
      }
      this.setData({
        popStatus: !this.data.popStatus,
      })
    },
    closePop () {
      // 修正字体选择
      if (this.data.editType == 2 && this.data.messageObjFontSizeAndImg.img) {
        this.setData({
          fontSizeValue: this.data.messageObjFontSizeAndImg.fontSize,
        })
      }
      this.setData({
        editStatus: false,
      })
      this.changePopStatus()
    },
    // 编辑标题
    editTitle ({
      currentTarget: {
        dataset: { type },
      },
    }) {
      // 点击修改寄语弹框默认寄语展示逻辑
      if (type === '2') {
        if (common.isNullOrEmpty(this.data.h5choosedata)) {
          // 正常下单流程，寄语默认显示寄语库第一个数据
          if (!common.isNullOrEmpty(this.data.messageObj.value)) {
            // 更新了模板或酒标背景
            if ((this.data.rechoosetab || this.data.rechoosebg) && this.data.IsWordHand) {
              // 手动输入的则始终显示自己输入的
              this.data.messageObj.value = this.data.messageObj.value
            }
          } else {
            this.data.messageObj.value = this.data.messageExchangeContentArr[0].Content
          }
        } else {
          // 如果从预览页过来修改
          if (this.data.rechoosetab || this.data.rechoosebg) {
            // 更新了模板或酒标背景
            if (this.data.h5choosedata.IsWordHand) {
              // 手动输入的则始终显示自己输入的
              this.data.messageObj.value = this.data.h5choosedata.WishContent
            } else {
              this.data.messageObj.value = this.data.messageExchangeContentArr[0].Content
            }
          }
        }
      }
      this.setData({
        popStatus: !this.data.popStatus,
        editType: type,
        editStatus: true,
        iptObj: type === '1' ? { ...this.data.titleObj } : { ...this.data.messageObj },
        conentIsBr: type === '2' ? /\n/.test(this.data.messageObj.value) : false,
        titleObjLen: this.countTitleLength(this.data.titleObj.value),
      })
    },
    // 计算主标题的长度
    countTitleLength (val) {
      let reg = /[\u4e00-\u9fa5]/g
      let zArr = val.match(reg) || []
      return val.length + zArr.length
    },

    // 编辑字体弹框换一换
    changeMessageValue () {
      this.setData({
        exchangeIndex: this.data.exchangeIndex + 1 < this.data.messageExchangeContentArr.length ? this.data.exchangeIndex + 1 : 0,
      })
      this.textInput({
        detail: {
          value: this.data.messageExchangeContentArr[this.data.exchangeIndex].Content,
        },
      })
    },

    // 编辑字体弹框输入
    textInput (e) {
      var reg2 = /\p{Emoji_Modifier_Base}\p{Emoji_Modifier}?|\p{Emoji_Presentation}|\p{Emoji}\uFE0F/gu
      let len = this.data.editType == 1 ? this.countTitleLength(e.detail.value) : e.detail.value.length

      if (reg2.test(e.detail.value)) {
        this.setData({
          ['iptObj.value']: this.data.iptObj.value.replace(reg2, ''),
          conentIsBr: /\n/.test(e.detail.value),
        })
      } else {
        this.setData({
          ['iptObj.value']: e.detail.value.replace(reg2, ''),
          conentIsBr: /\n/.test(e.detail.value),
          titleObjLen: len,
        })
      }
    },

    // 本地词库检测
    checkWords (val) {
      let str = val.replace(/\s+/g, '')
      let status = false
      let arr = [
        '茅台',
        '飞天',
        '茅台飞天',
        '内参',
        '内参大师版',
        '五粮液',
        '天之蓝',
        '海之蓝',
        '江小白',
        '口子窖酒',
        '古井贡酒',
        '迎驾酒',
        '皖酒',
        '文王贡酒',
        '金种子酒',
        '宋河酒',
        '张弓酒',
        '杜康酒',
        '宝丰酒',
        '长城葡萄酒',
        '衡水老白干',
        '青岛啤酒',
        '张裕葡萄酒',
        '泰山特曲',
        '孔府家酒',
        '景阳冈酒',
        '王朝葡萄酒',
        '金星玫瑰露酒',
        '津酒',
        '金花五加皮酒',
        '习酒',
        '青酒',
        '珍酒',
        '董酒',
        '怀酒',
        '贵州醇',
        '鸭溪',
        '北京醇',
        '二锅头',
        '雪花啤酒',
        '三沟酒',
        '老龙口酒',
        '道光廿五',
        '凌塔',
        '通化葡萄酒',
        '金士百啤酒',
        '顺牌啤酒',
        '华丹啤酒',
        '银瀑啤酒',
        '冰川啤酒',
        '榆树钱白酒',
        '龙泉春白酒',
        '洮儿河白酒',
        '洮南香白酒',
        '哈尔滨啤酒',
        '黑土地酒',
        '红棉酒',
        '北大仓酒',
        '龙滨酒',
        '河套老窖',
        '蒙古王',
        '宁城老窖',
        '枸杞酒',
        '老银川',
        '西夏',
        '黄河啤酒',
        '九粮液',
        '滨河粮液',
        '西凤酒',
        '白水杜康酒',
        '太白酒',
        '西安黄桂稠酒',
        '青稞酒',
        '青稞藏酒',
        '伊力老窖',
        '剑南春',
        '郎酒',
        '沱牌曲酒',
        '杨林肥酒',
        '玉林泉酒',
        '云南红葡萄酒',
        '三花酒',
        '梅鹿液',
        '飞霞液',
        '凤城液',
        '梦龙春酒',
        '白沙液',
        '德山大曲',
        '土家蜜酒',
        '浏阳河酒',
        '白云边酒',
        '枝江大曲',
        '劲酒',
        '黄鹤楼酒',
        '绍兴女儿红',
        '古越龙山绍兴酒',
        '塔牌绍兴酒',
        '花雕酒',
        '元红酒',
        '香雪酒',
        '宁波老酒',
        '四特酒',
        '李渡',
        '章贡王',
        '清华婺酒',
        '堆花酒',
      ]
      for (let i = 0; i < arr.length; i++) {
        if (str.indexOf(arr[i]) > -1) {
          status = true
          break
        }
      }
      return status
    },

    // 接口校验敏感词
    checkValue (val) {
      // a/liteapp/api/
      var that = this
      // let url = `/CustomConfig/GetPrePhoto`
      var postData = {
        MallID: getApp().globalData.mallId,
        MsgContent: val,
      }
      return new Promise((resolve, reject) => {
        if (this.checkWords(val)) {
          common.showToast('当前内容包含敏感词汇')
          resolve(false)
          return
        }
        common.invokeAPI(`${api.ApiRootUrl_LiteApp}SecCheck/MsgSecCheck`, postData, {
          successCallback: function (res) {
            if (res != null && res.m == 1) {
              resolve(true)
            }
          },
          errorCallback: function (res) {
            resolve(false)
            common.showToast(res.e)
          },
        })
      })
    },

    // 点击下一步编辑寄语
    async nextTap () {
      if (this.data.iptObj.value.length > 20) {
        common.showToast('不能超过20个字')
        return
      } else if (this.data.iptObj.value.length == 0 || this.data.iptObj.value.replace(/\s+/g, '').length == 0) {
        common.showToast('私定人姓名不能为空')
        return
      }
      let d = await this.checkValue(this.data.iptObj.value)
      if (!d) return
      wx.showLoading({
        title: '定制生成中',
        mask: true,
      })
      var that = this
      this.cacheData = { ...this.data.iptObj }
      this.getImg(2)
        .then(res => {
          this.data.iptObj.img = res
          this.setData({
            titleObj: { ...this.data.iptObj },
          })
          that.changePopStatus()
          wx.hideLoading()
        })
        .catch(() => {
          wx.hideLoading()
        })
    },

    // 保存编辑的标题
    async saveInput () {
      var that = this
      if (this.data.iptObj.value.length > 60) {
        common.showToast('不能超过60个字')
        return
      } else if (this.data.iptObj.value.length == 0 || this.data.iptObj.value.replace(/\s+/g, '').length == 0) {
        common.showToast('寄语不能为空')
        return
      }

      // 保存寄语时判断寄语是否手动输入
      that.judeIsWish(this.data.iptObj.value)

      let d = await this.checkValue(this.data.iptObj.value)
      if (!d) return
      wx.showLoading({
        title: '定制生成中',
        mask: true,
      })
      this.setData({
        editStatus: false,
      })
      wx.showLoading({
        title: '定制生成中',
        mask: true,
      })
      this.getImg(3)
        .then(res => {
          that.data.iptObj.img = res
          that.setData({
            messageObj: { ...that.data.iptObj },
            messageObjImgDisPic: `${that.data.iptObj.img.split('.png')[0]}_253x468_0_0_80.png`,
          })
          that.changePopStatus()
          wx.hideLoading()
          // 记录字体大小和图片对应
          that.data.messageObjFontSizeAndImg = {
            img: res,
            fontSize: that.data.fontSizeValue,
          }
        })
        .catch(() => {
          wx.hideLoading()
        })
    },

    // 判断寄语是否是手动输入或公共库中的数据
    judeIsWish (data, callback) {
      // 如果寄语时用户手动输入的 || 用的默认寄语库则不用变更寄语
      // 判断输入的寄语是否是寄语库中的
      let jydata = []
      let result = this.data.messageExchangeContentArr
      result.map(item => {
        jydata.push(item.Content)
      })

      // 判断输入的寄语是否是公共寄语库中的
      let publicword = ''
      publicword = result.findIndex(item => {
        return item.Content == data && item.IsPublic
      })
      if (jydata.indexOf(data) < 0 || publicword != -1) {
        this.setData({
          IsWordHand: true,
        })
      }
      callback && callback()
    },

    // h5生成预览图
    getImg (type) {
      return new Promise((resolve, reject) => {
        wx.request({
          url: `${this.domain}api/dawn/puppeteer/h5screenshot`,
          data: {
            url: `${this.domain}a/view/shopping/showImg?data=${encodeURIComponent(
              JSON.stringify({
                type: type,
                text: encodeURIComponent(
                  // eslint-disable-next-line prettier/prettier, max-len
                  type === 2
                    ? this.cacheData.value
                      .replace(/\r/g, '')
                      .replace(/\n/g, '<br/>')
                      .replace(/%/g, '%25')
                    : this.data.iptObj.value
                      .replace(/\r/g, '')
                      .replace(/\n/g, '<br/>')
                      .replace(/%/g, '%25')
                ),
                year: this.data.selectData.Year,
                fontType: type === 2 ? this.cacheData.fontType : this.data.iptObj.fontType,
                fontSize: type === 2 ? null : this.data.fontSizeValue,
                WCTextAlign: this.data.WCTextAlign,
                WCVerticalAlign: this.data.WCVerticalAlign,
              })
            )}`,
            className: `part${type}`,
          },
          method: 'post',
          success (res) {
            if (res.data.m == 1) {
              resolve(res.data.d)
            } else {
              common.showToast(res.data.e)
            }
          },
          fail (err) {
            reject()
            common.showToast('生成失败请重试')
          },
        })
      })
    },

    // 选中文字
    selectFont (e) {
      this.setData({
        ['iptObj.fontType']: e.currentTarget.dataset.type,
      })
    },

    // 预览寄语生成后的图
    glasstap (e) {
      const url = e.currentTarget.dataset.url
      const type = e.currentTarget.dataset.type
      this.setData({
        reviewpics: url,
        isShowPreview: true,
        reviewtype: type,
      })
    },

    // 选择具体主题
    ztclicksec (e) {
      const idx = e.currentTarget.dataset.index
      let curid = this.data.themelistfir[idx].ID
      let themedata = this.data.themedata
      let rechoosetab = this.data.rechoosetab
      let h5choosedata = this.data.h5choosedata

      if (
        (!common.isNullOrEmpty(h5choosedata) && curid != h5choosedata.TitleID) ||
        (common.isNullOrEmpty(h5choosedata) && themedata.TitleID && curid != themedata.TitleID)
      ) {
        // 重新选择了主题则将之前选择的模板和酒标都必须重新选择
        rechoosetab = true
        themedata.TemplateID = 0
      }

      themedata.TitleID = curid

      // 对于单模板的主题，如果重新修改了主题则要重置酒标和酒标背景
      if (rechoosetab && this.data.themelistfir[idx].OnlyOneTemplate) {
        this.setData({
          currentLogo: '',
          currentBg: '',
        })
      }

      // 点击主题列表如果该主题只有1个模板，则跳过展示模板列表直接显示模板详情页
      if (this.data.themelistfir[idx].OnlyOneTemplate) {
        let curtid = this.data.themelistfir[idx].TemplateID
        themedata.TemplateID_n = curtid
        this.setData({
          ShowthemelistFir: false,
          ShowthemelistSec: false,
          ShowthemeDetail: true,
          themedata,
          pageIndex: 1,
          rechoosetab,
          themelistsec: {},
          showfixbtn: true,
          onetemplatetab: true,
        })
        this.handlethemeDetail(curtid)
        this.handleThemeList(curid)
        return
      }

      // 获取对应系列主题列表
      this.setData({
        ShowthemelistFir: false,
        ShowthemelistSec: true,
        themedata,
        pageIndex: 1,
        rechoosetab,
        themelistsec: {},
        onetemplatetab: false,
      })
      this.handleThemeList(curid)
    },

    // 子主题返回上一页选择系列
    rechoseclick1 () {
      // 从预览页回来点击主题tab先展示主题列表
      this.setData({
        ShowthemelistFir: true,
        ShowthemelistSec: false,
        pageIndex: 1,
        themelistfir: null,
        ShowthemeDetail: false,
        showfixbtn: false,
      })
      this.getdata()
    },
    rechoseclick2 () {
      if (this.data.onetemplatetab) {
        // 针对单个模板的数据，模板详情重新选择直接会主题列表
        this.setData({
          ShowthemeDetail: false,
          ShowthemelistFir: true,
          ShowthemelistSec: false,
          pageIndex: 1,
          showfixbtn: false,
        })
        return
      }
      this.setData({
        ShowthemeDetail: false,
        ShowthemelistSec: true,
        pageIndex: 1,
        showfixbtn: false,
        ['themelistsec.TitleTemplates']: null,
      })
      this.handleThemeList(this.data.themedata.TitleID)
    },

    // 预览主题详情
    showztDetail (e) {
      const idx = e.currentTarget.dataset.index
      let curid = this.data.themelistsec.TitleTemplates[idx].ID
      let themedata = this.data.themedata
      if (!common.isNullOrEmpty(themedata.TemplateID) && curid != themedata.TemplateID) {
        // 说明修改了模板
        this.setData({
          currentLogo: '',
          currentBg: '',
          rechoosetab: true,
        })
      }

      themedata.TemplateID_n = curid
      this.handlethemeDetail(curid)
      this.setData({
        ShowthemeDetail: true,
        showfixbtn: true,
        ShowthemelistSec: false,
        themedata,
        pageIndex: 1,
      })
    },

    // 点击logo
    selectImg (e) {
      const idx = e.currentTarget.dataset.index
      this.setData({
        currentImg: idx,
      })
    },

    // 立即定制跳到酒标tab
    gonextstep (e) {
      let idx = e.currentTarget.dataset.index
      let themelistsec = this.data.themelistsec
      let h5choosedata = this.data.h5choosedata
      if (!common.isNullOrEmpty(h5choosedata) && themelistsec.TitleTemplates[idx].ID != h5choosedata.TitleTemplateID) {
        this.setData({
          rechoosetab: true,
        })
      }

      if (themelistsec.TitleTemplates[idx].ID != this.data.themedata.TemplateID) {
        // 说明修改了模板
        this.setData({
          currentLogo: '',
          currentBg: '',
          rechoosetab: true,
        })
      }

      this.setData({
        selectTabNum: 1,
        showfixbtn: true,
        ['themedata.TemplateID']: themelistsec.TitleTemplates[idx].ID,
        ShowthemelistSec: false,
      })
      this.getdata()
    },

    // 选择寄语水平居中方式
    selectTextCenter (e) {
      let textType = e.currentTarget.dataset.type
      this.setData({
        WCTextAlign: textType,
        titleStatus: 2,
      })
    },

    // 选择寄语水平垂直方式
    selectTextAlignCenter (e) {
      let textType = e.currentTarget.dataset.type
      this.setData({
        WCVerticalAlign: textType,
        titleStatus: 2,
      })
    },

    // 选择字体大小
    addTextSize (e) {
      let textType = e.currentTarget.dataset.type
      let fontSize = this.data.fontSizeValue
      if (textType == 'add') {
        fontSize = fontSize + 33 >= 100 ? 99 : fontSize + 33
      } else {
        fontSize = fontSize - 33 <= 0 ? 0 : fontSize - 33
      }
      this.setData({
        fontSizeValue: fontSize,
        titleStatus: 2,
      })
    },

    // 选择寄语字体类型
    selectTextType () {
      this.setData({
        titleStatus: this.data.titleStatus == 1 ? 2 : 1,
      })
    },
    closeFontTypeStatus () {
      this.setData({
        titleStatus: 2,
      })
    },

    // 点击头部返回上一个tab页
    onmytabEvent (e) {
      let selectTabNum = e.detail
      this.setData({
        selectTabNum,
      })

      // 如果从其它tab回到主题页希望展示模板列表,重置数据
      if (selectTabNum == 0) {
        if (this.data.onetemplatetab) {
          this.setData({
            pageIndex: 1,
            ShowthemelistFir: true,
            ShowthemelistSec: false,
            ShowthemeDetail: false,
            showfixbtn: false,
            themelistfir: [],
          })
          this.getdata()
        } else {
          this.setData({
            pageIndex: 1,
            ShowthemelistFir: false,
            ShowthemelistSec: true,
            ShowthemeDetail: false,
            themelistsec: {},
            showfixbtn: false,
          })

          this.handleThemeList(this.data.themedata.TitleID)
        }
        return
      }

      // 如果从酒体或风格回到文字页,避免在用户未更改主题或酒标背景时保留原来数据
      if (selectTabNum == 2) {
        this.setData({
          rechoosebg: false,
          rechoosetab: false,
        })
      }

      this.getdata()
    },

    // 校验主题是否仅有一个模板
    getIsOneTemplate () {
      let postData = {
        MallID: getApp().globalData.mallId,
        TitleID: this.data.h5choosedata?.TitleID,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}CustomTitle/CheckTitleTemplate`, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            this.setData({
              onetemplateData: result,
              onetemplatetab: result.OnlyOneTemplate,
            })
          }
        },
        errorCallback: err => {
          common.showToast(err?.e)
        },
      })
    },
    // ai寄语生成
    changeContentType (e) {
      let data = e.currentTarget.dataset
      this.setData({
        [`aiContentType${data.type}`]: data.index,
      })
    },
    changeAiStatus () {
      this.setData({
        aiStatus: this.data.aiStatus - 1 <= 0 ? 0 : this.data.aiStatus - 1,
        aiLoading: false,
        aiFail: false,
        textInProgress: {
          text: '',
          finish: false,
        },
      })
      this.data.answerLoading = false
      this.requestTask.abort()
      clearInterval(this.timer)
    },
    aiProduct () {
      if (this.data.aiLoading) {
        return
      }
      let postData = {
        Literrary: this.data.aiContentTypeA - 1,
        Style: this.data.aiContentTypeB - 1,
        Content: this.data.aiContent,
        MallID: getApp().globalData.mallId,
        Header: {
          Token: common.getCookie(siteCommon.Cookie_TokenName),
        },
      }
      this.setData({
        aiLoading: true,
        aiStatus: 2,
        aiProductContent: '',
        aiFail: false,
      })
      this.requestTask = wx.request({
        url: `https://aigcstream${this.domain.indexOf('-t') > -1 ? '-t' : ''}.mallcoo.cn/shopping/custom/chat/getwishs`,
        method: 'POST',
        timeout: 150000,
        enableChunked: true,
        data: postData,
        fail: err => {
          console.log(err)
          clearInterval(this.timer)
          this.setData({
            aiLoading: false,
            aiFail: true,
          })
          this.data.answerLoading = false
        },
      })
      this.requestTask.onChunkReceived(res => {
        var resString = decodeURIComponent(String.fromCharCode.apply(null, new Uint8Array(res.data)))
        var resList = resString.split(/\r\n/g)
        console.log(resList)
        try {
          resList.map(item => {
            if (!item) return
            let taskData = JSON.parse(item)
            if (taskData.code === 1) {
              let obj = taskData.data
              this.data.textInProgress = {
                text: this.data.textInProgress.text.replace(/\+/g, '') + (obj.Choices[0].Text ? obj.Choices[0].Text : ' '),
                finish: obj.Finish,
              }
            } else {
              throw '出错了'
            }
          })
          this.outputText()
        } catch (error) {
          clearInterval(this.timer)
          this.setData({
            aiLoading: false,
            aiFail: true,
          })
          this.data.textInProgress = {
            text: '',
            finish: false,
          }
          this.data.answerLoading = false
        }
      })
    },
    outputText () {
      if (this.data.answerLoading) return
      this.data.answerLoading = true
      let i = 0
      clearInterval(this.timer)
      this.timer = setInterval(() => {
        let text = this.data.textInProgress.text
        this.setData({
          aiProductContent: this.data.aiProductContent + ([...text][i] ? [...text][i] : ""),
        })
        if (i >= text.length) {
          i = i
        } else {
          i = i + 1
        }
        if (this.data.textInProgress.finish && i >= this.data.textInProgress.text.length) {
          clearInterval(this.timer)
          this.setData({
            aiLoading: false,
            aiFail: false,
          })
          this.data.textInProgress = {
            text: '',
            finish: false,
          }
          this.data.answerLoading = false
        }
      }, 100)
    },
    confirmAiContent () {
      if (this.data.aiLoading) {
        return
      }
      this.setData({
        aiStatus: 0,
      })
      this.textInput({
        detail: {
          value: this.data.aiProductContent,
        },
      })
    },
    aiInput (e) {
      if (60 - e.detail.value.length >= 0) {
        this.setData({
          aiContent: e.detail.value.trim(),
          aiNum: 60 - e.detail.value.length < 0 ? 0 : 60 - e.detail.value.length,
        })
      } else {
        this.setData({
          aiContent: this.data.aiContent,
        })
      }
    },
    showAiPop () {
      this.setData(
        {
          editfocus: false,
        },
        () => {
          this.setData({
            aiStatus: 1,
          })
        }
      )
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {
      const promise = new Promise(resolve => {
        getFocusPhotos({
          Code: 'JGJHomeShareImage',
        }).then(res => {
          if (!res.d) {
            resolve({})
            return
          }
          const item = res.d[0] || {}
          resolve({
            path: common.getShareUrl(decodeURIComponent(this.pageUrl)),
            imageUrl: dealWidthImage(item.Photo),
          })
        })
      })
      return {
        path: common.getShareUrl(decodeURIComponent(this.pageUrl)),
        promise,
      }
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.data.loading) return
      if (this.data.loading) {
        if (this.data.ShowthemelistFir) {
          this.getdata()
        } else if (this.data.ShowthemelistSec) {
          this.handleThemeList(this.data.themedata.TitleID)
        }
      }
    },
  })
)
