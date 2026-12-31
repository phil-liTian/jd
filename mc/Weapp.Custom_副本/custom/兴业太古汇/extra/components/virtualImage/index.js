import { getArticleContent, getMallExtentionConfig } from '../../apis/common'
import { getPolyImageURL } from '../../apis/user'
const api = require('../../../utils/config/api.js')
const common = require('../../../utils/common.js')
import commonBehaviorm from '../commonBehavior'
Component({
  behaviors: [commonBehaviorm],
  /**
   * 组件的属性列表
   */
  properties: {
    userInfo: {
      type: Object,
      value: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    status: false,
    contentHeight: 0,
    virtualImage: '',
    content: '',
  },

  ready() {
    this.getPolyImageURL()
    getMallExtentionConfig({
      ConfigKey: 'virtualImageArticleId',
    }).then(res => {
      if (res.d) {
        this.getContent(res.d?.ConfigValue)
      }
    })
    this.getUser()
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getUser() {
      common.invokeAPI(
        api.UserGetMallMemberCardSetting,
        {
          MallID: getApp().globalData.mallId,
          SNSType: 0, //应用平台类型（微信、支付宝、Web、Android、IOS）3 微信 6 支付宝 其他0
        },
        {
          successCallback: res => {
            const requiredFieldsList = res.d.RequiredFieldsList
            const item = requiredFieldsList?.find(n => n.Name === 'Gender')
            const gender = item?.OptionsRelationsCModel?.find(n => n.ID === item.Value)?.Name
            this.setData({
              gender,
            })
          },
        },
      )
    },
    changeStatus() {
      const nextStatus = !this.data.status
      if (!nextStatus) {
        this.setData({
          contentHeight: 0,
        })
      } else {
        wx.createSelectorQuery()
          .in(this)
          .select('.content')
          .boundingClientRect(rect => {
            this.setData({
              contentHeight: rect.height,
            })
          })
          .exec()
      }
      this.setData({
        status: nextStatus,
      })
    },
    /**
     * @describe: 获取虚拟形象图片
     * @user: holmes
     * @date: 2022/7/21
     * @params:
     * @return:
     */
    getPolyImageURL() {
      getPolyImageURL().then(res => {
        if (res.d) {
          this.setData({
            virtualImage: res.d,
          })
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
        }
      })
    },
    getContent(id) {
      getArticleContent({
        id,
      }).then(res => {
        if (res.d) {
          this.setData({
            content: res.d,
          })
        }
      })
    },
  },
})
