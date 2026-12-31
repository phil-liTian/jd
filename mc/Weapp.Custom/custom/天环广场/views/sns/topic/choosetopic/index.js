const app = getApp()
const common = require('../../../../utils/common.js')
const master = require('../../../../utils/app/master.js')
let { domain, statusBarHeight, windowHeight } = app.globalData
import { getConfig } from '../../../../extra/apis/community/index'
import { dealWidthImage } from '../../../../extra/extraUtils/extraUtils'
import { getMallExtentionConfig } from '../../../../extra/apis/common'

Page(
  master.build({
    data: {
      homeUrl: getApp().globalData.homePageUrl,
      IsNeedAuditContent: '',
      windowHeight: 0,
      statusBarHeight: 0,
      isShowBackTip: false,
      ahaImgSrc: '',
      textContent: '',
      chooseList: [
        {
          name: '发布到话题',
          icon: 'icon-quanzi1',
          image: 'https://i1.mallcoo.cn/sp_mall/719bo61d-9daa-484a-ad1e-152fb00bea53.png',
          route: '',
          relation: 'circle',
        },
        // {
        //   name: '发布到话题',
        //   icon: 'icon-fabu',
        //   route: '',
        //   relation: 'topic',
        // },
        {
          name: '打开的商户',
          // icon: 'icon-shanghu',
          image: 'https://i1.mallcoo.cn/sp_mall/729eoced-68d0-4bbb-99ee-ca1b04405ebb.png',
          route: '',
          relation: 'shop',
        },
      ],
      isShowNoUser: false,
      isSubmiting: false,
      relationData: {
        circle: { id: '', name: '' },
        shop: { id: '', name: '' },
        topic: { id: '', name: '' },
      },
      isIos: wx.getSystemInfoSync()?.system?.includes('iOS'),
    },
    onLoad: function(options) {
      wx.getSystemInfo({
        success: res => {
          let bool = /iPhone 1\d+|iPhone X/.test(res.model)
          this.setData({
            isIphone11: bool,
          })
        },
      })
      this.handleImgList(options)

      getConfig().then(res => {
        if (res.d) {
          this.setData({
            IsNeedAuditContent: res.d.IsNeedAuditContent,
          })
        }
      })
    },
    onReady: function() {
      this.getStatusBarHeight()
      getMallExtentionConfig({
        ConfigKey: 'THGC_PublicSuccessImage',
      }).then(res => {
        if (res.d) {
          this.setData({
            successImage: res.d.ConfigValue,
          })
        }
      })
    },
    onShow: function() {},
    //获取选择的图片并上传
    handleImgList: function(options) {
      let { img: imgList = [], relation, Content, Title } = options
      const { domain_dynamicImagePath } = getApp().globalData

      //回显对应relation参数
      if (relation) {
        relation = JSON.parse(relation)
        for (let key in relation) {
          if (relation[key]?.id) {
            this.setData({
              [`relationData.${key}`]: relation[key],
            })
          }
        }
      }
      if (Title) {
        this.setData({
          title: Title,
        })
      }
      if (Content) {
        this.setData({
          textContent: Content,
        })
      }

      imgList = imgList.length > 0 && JSON.parse(decodeURIComponent(imgList))
      const imagePathReg = new RegExp(domain_dynamicImagePath)
      this.setData({
        imgList: imgList?.map(m => ({
          show: /^(https?|wxfile:\/\/)/.test(m) ? m : dealWidthImage(m),
          uploadAgain: !imagePathReg.test(dealWidthImage(m)),
          originPath: /^(https?|wxfile:\/\/)/.test(m) ? '' : m,
          path: m,
        })),
      })

      imgList.forEach((item, index) => {
        const params = {
          ahaImgSrc: item,
          index,
        }
        this.upLoadImg(params)
      })
    },

    //上传图片
    upLoadImg: function({ ahaImgSrc, index }) {
      return new Promise(resolve => {
        wx.getFileSystemManager().readFile({
          filePath: ahaImgSrc, //选择图片返回的相对路径
          encoding: 'base64', //编码格式
          success: res => {
            let base64 = res.data
            common.uploadBase64(null, 'sp_mall', 'data:image/jpg;base64,' + base64, {
              successCallback: res => {
                let ahaSubmitSrc = res.filePath ? 'sp_mall/' + res.filePath : ''
                if (!ahaSubmitSrc) {
                  this.setData({
                    [`imgList[${index}].uploadAgain`]: true,
                  })
                  resolve()

                  return
                }

                let ahaImgUrl = common.formatImgUrl(ahaSubmitSrc, 140, 140, 1, 100, '_raw')
                const { imgList } = this.data
                this.setData({
                  [`imgList[${index}].path`]: ahaImgUrl,
                  [`imgList[${index}].originPath`]: ahaSubmitSrc,
                })
                this.ALiImageScan({ ImageUrl: ahaSubmitSrc, index })
                resolve()
              },
              errorCallback: function(res) {
                console.log(res)
              },
            })
          },
        })
      })
    },
    //重新上传
    uploadAgain: function(e) {
      const index = e.currentTarget.dataset.index
      const params = {
        ahaImgSrc: this.data.imgList[index].path,
        index,
      }
      this.upLoadImg(params)
    },
    //阿里图片检测
    ALiImageScan: function({ index }) {
      // let data = { MallID: getApp().globalData.mallId, ImageUrl }
      this.setData({
        [`imgList[${index}].uploadAgain`]: false,
      })
      // common.invokeAPI(domain + 'api/custom/Community/ALiGreenImageScan', data, {
      //   successCallback: res => {
      //     let bool = res && res.m === 1
      //     this.setData({
      //       [`imgList[${index}].uploadAgain`]: bool ? false : true,
      //     })
      //   },
      //   errorCallback: res => {
      //     this.setData({
      //       [`imgList[${index}].uploadAgain`]: false,
      //     })
      //     wx.showToast({
      //       title: res.e || res.errMsg,
      //       icon: 'none',
      //     })
      //   },
      // })
    },
    //填写正文
    textareaInput: function(e) {
      let textContent = e.detail.value
      this.setData({
        textContent,
      })
    },
    titleInput(e) {
      const {
        detail: { value },
        currentTarget: {
          dataset: { max },
        },
      } = e

      if (max < value.length) {
        this.setData({
          title: value?.substring(0, max),
        })
        return
      }
      this.setData({
        title: value,
      })
    },
    //获取头部状态高度
    getStatusBarHeight: function() {
      this.setData({
        statusBarHeight,
        windowHeight,
      })
    },
    //话题返回
    topicBack: function() {
      this.setData({
        isShowBackTip: true,
      })
    },
    //话题返回弹框里的'下次再说'
    nextSay: function() {
      this.setData(
        {
          isShowBackTip: false,
        },
        function() {
          //内部强制规定，如果是当前页面是第一页，回退功能将不会回到上一页，将会重置到首页
          if (getCurrentPages().length === 1) {
            common.goRoutePage(this.data.homeUrl, 'reLaunch')
          } else {
            wx.navigateBack({
              delta: 1,
            })
          }
        },
      )
    },
    //继续发布
    goOnRelease: function() {
      this.setData({
        isShowBackTip: false,
      })
    },
    //违规弹框'确认'
    cancelIsUser: function() {
      this.setData({
        isShowNoUser: false,
      })
    },
    //去反馈
    gotoFeedback: function() {
      this.setData({
        isShowNoUser: false,
      })
      let mallid = getApp().globalData.mallId
      let url = getApp().globalData.domain + 'a/home/' + mallid + '/Feedback/List'
      common.goRoutePage(url)
    },
    //取消选择话题
    cancelSelectCircle: function() {
      this.setData({
        isShowSelectCircle: false,
      })
    },
    //跳转
    goChoosePage: function(e) {
      const relation = e.currentTarget.dataset.relation
      const url = `${domain}a/custom/${getApp().globalData.mallId}/topic/relation/index?relation=${relation}`
      common.goRoutePage(url, '', false, true)
      if (relation === 'circle') {
        this.cancelSelectCircle()
      }
    },
    checkUser: function() {
      return new Promise((resolve, rejected) => {
        let postData = {
          Mallid: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/custom/Community/CheckUser', postData, {
          successCallback: function(res) {
            if (res.d) {
              let IsUser = res.d.IsUser
              resolve({ IsUser })
            }
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            rejected(res)
          },
        })
      })
    },
    //查看图片是否都上传成功
    checkIsAllUploaded: function() {
      return this.data.imgList.every(item => item.uploadAgain === false && item.originPath)
    },
    goRelease: function() {
      const { title, textContent, relationData, isSubmiting, imgList } = this.data

      if (isSubmiting) {
        return
      }

      if (!this.checkIsAllUploaded()) {
        wx.showToast({
          title: '有图片未上传成功，请重新上传～',
          icon: 'none',
        })
        return
      }

      if (!title) {
        wx.showToast({
          title: '填写标题才能发布哦～',
          icon: 'none',
        })
        return
      }
      if (textContent.length < 30) {
        wx.showToast({
          title: '发布内容至少需要30个字符',
          icon: 'none',
        })
        return
      }

      if (imgList.length < 2) {
        wx.showToast({
          title: '图片最少上传2张哦～',
          icon: 'none',
        })
        return
      }
      if (relationData.circle && !relationData.circle.id) {
        this.setData({
          isShowSelectCircle: true,
        })
        return
      }

      let _this = this
      this.checkUser().then(
        res => {
          let isUser = res.IsUser
          if (!isUser) {
            _this.setData({
              isShowNoUser: true,
            })
          } else {
            this.setData({
              isSubmiting: true,
            })

            let { relationData, textContent: Content, imgList, title } = this.data,
              data = {
                ID: this.options.id,
                MallID: getApp().globalData.mallId,
                ShopID: relationData.shop.id,
                CircleID: relationData.circle.id,
                TopicID: relationData.topic.id,
                Content,
                Title: title,
                Pictures: imgList.map(item => {
                  return item.originPath
                }),
              }

            common.invokeAPI(domain + 'api/custom/Community/PublishContent', data, {
              successCallback: res => {
                if (res && res.m == 1) {
                  this.setData({
                    isShowReleaseSuccess: true,
                    ContentID: res.d,
                  })
                }
              },
              errorCallback: res => {
                this.setData({
                  isSubmiting: false,
                })
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: res.e ? res.e : res.errMsg,
                })
              },
            })
          }
        },
        err => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: err.e ? err.e : err.errMsg,
          })
        },
      )
    },
    //查看发布
    viewReleaseHandle: function() {
      let { ContentID } = this.data
      common.goRoutePage(domain + 'a/custom/' + getApp().globalData.mallId + '/topic/aha?ID=' + ContentID + '&fromRelease=true', 'redirectTo')
    },
    uploadStatus(e) {
      const {
        detail: { pics },
      } = e
      const { imgList } = this.data
      const promiseList = []
      const list = pics?.map((n, i) => {
        const fundItem = imgList.find(m => n.originPath && m.originPath && m.originPath === n.originPath)
        if (fundItem?.originPath) {
          return fundItem
        }
        wx.showLoading({
          title: '图片上传中...',
          mask: true,
        })
        promiseList.push(
          this.upLoadImg({
            ahaImgSrc: n.path,
            index: i,
          }),
        )
        return n
      })
      Promise.all(promiseList)
        .then(wx.hideLoading)
        .catch(wx.hideLoading)
      if (promiseList.length === 0) {
        wx.hideLoading()
      }
      this.setData({
        imgList: list,
      })
    },
    //返回首页
    backHomeHandle: function() {
      common.goRoutePage(domain + 'a/custom/' + getApp().globalData.mallId + '/circle/index?from=1', 'reLaunch')
    },
    gotoLogin() {
      common.goAuthPage(this.options.pageUrl)
    },
  }),
)
