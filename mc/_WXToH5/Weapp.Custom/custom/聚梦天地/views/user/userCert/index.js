// views/userCert/hotel/index.js
const master = require('../../../utils/app/master.js')
import {
  getCertStatus,
  hotelApply,
  officeApply
} from '../../../extra/apis/certification'
import common from '../../../utils/common.js'
import { goBack } from '../../../extra/extraUtils/extraUtils'
import { getUserAndMallCard2 } from '../../../extra/apis/common'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      // 是否正在提交
      submitting: false,
      // loading状态：0-初始加载，1-显示申请表单，2-显示结果页
      loading: 0,
      // 认证详情
      detail: null,
      // 认证类型：1-写字楼，2-酒店
      certType: 2,
      // 页面标题
      pageTitle: '酒店认证申请',
      // 页面描述
      pageDesc: '认证后可享受专属酒店公寓权益',
      // 认证失败信息
      certFailedMsg: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      const certType = parseInt(options.type) || 2
      this.setData({
        certType,
        pageTitle: certType === 1 ? '写字楼业主申请认证' : '酒店公寓申请认证',
        pageDesc:
          certType === 1
            ? '认证后可享受专属业主权益'
            : '认证后可享受专属酒店公寓权益',
      })
      this.getCertStatus()
      this.getUserAndMallCard2()
    },
    getUserAndMallCard2 () {
      getUserAndMallCard2().then(res => {
        this.setData({
          userInfo: {
            ...res.d,
            Avatar: common.formatImgUrl(res.d.Avatar),
          },
        })
      })
    },
    /**
     * 获取认证状态
     */
    getCertStatus () {
      getCertStatus({
        type: this.data.certType,
      }).then(res => {
        if (!res?.d.data?.certId) {
          this.setData({
            loading: 1,
          })
          return
        }
        const { certStatus } = res.d.data
        this.setData({
          detail: res.d.data,
          loading:
            (certStatus || certStatus === 0) && certStatus !== -1 ? 2 : 1,
        })
      })
    },

    /**
     * 提交申请
     */
    submitApplication () {
      if (this.data.submitting) return

      this.setData({
        submitting: true,
      })

      const applyApi = this.data.certType === 1 ? officeApply : hotelApply

      applyApi({})
        .then(res => {
          if (res.d.bizCode === 1) {
            this.setData({
              submitting: false,
            })
            common.showToast('申请提交成功')
            this.setData({
              isSubmitSuccess: this.data.certType === 1,
            })
            // 刷新认证状态
            this.getCertStatus()
          } else {
            this.setData({
              loading: 2,
              submitting: false,
              certFailedMsg: res.d.msg || '申请提交失败',
            })
          }
        })
        .catch(err => {
          this.setData({
            loading: 2,
            submitting: false,
            certFailedMsg: err.msg || '申请提交失败',
          })
        })
    },

    /**
     * 返回
     */
    goBack () {
      goBack()
    },

    /**
     * 重新认证
     */
    reCertification () {
      this.setData({
        loading: 1,
        certFailedMsg: '',
      })
    },
  })
)
