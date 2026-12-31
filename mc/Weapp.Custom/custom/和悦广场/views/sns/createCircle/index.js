const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import common from '../../../utils/common'
import { msgSecCheck } from '../../../extra/apis/common'
import { createCircle, getCircleOrDraftCircle, cancelDraftCircle } from '../../../extra/apis/sns'
import { setUrl } from '../components/config'

Page(
  master.build({
    behaviors: [commonBehavior],
    data: {
      btnDisabled: true,
      showConfirmModal: false,
      tagList: [],
      // key: 1, 2, 3
      typeList: ['玩家塘', '店铺塘', '店铺分塘'],
      isShowSHopDetailList: ['是', '否'],
      form: {
        type: '',
        name: '',
        desc: '',
        bgImage: [],
        shopImage: '',
        isShowShopDetail: '',
      },
      bgImageList: [],
      qwImageList: [],
      url: {
        ...setUrl(),
      },
    },
    onLoad () {
      // this.getCommunityTags()
      if (this.options.id) {

        this.setData({
          isEdit: true,
        })
        this.getCircle()
      } else {
        this.setData({
          typeCanChange: true,
        })
      }
    },
    getCircle () {
      const { id, status: AuditStatus } = this.options
      getCircleOrDraftCircle({ Id: id, AuditStatus }).then(res => {
        if (res?.d?.data) {
          const { Background: bgImage, Type, Name: name, BriefIntro: desc, HasShowShopInfo, ShopData, AuditStatus, AuditRemarks, CustomerServiceQR } = res.d.data
          const originType = String(+Type - 1)
          this.setData({
            AuditStatus,
            AuditRemarks,
            originType,
            bgImageList: [{ path: common.formatImgUrl(bgImage) }],
            shopImageList: ShopData ? [{ path: common.formatImgUrl(ShopData) }] : [],
            qwImageList: CustomerServiceQR ? [{ path: common.formatImgUrl(CustomerServiceQR) }] : [],
            typeCanChange: Type === 1 || AuditStatus !== 1,
            form: {
              type: originType,
              bgImage,
              name,
              desc,
              shopImage: ShopData,
              isShowShopDetail: HasShowShopInfo ? 1 : 0,
              qwImage: CustomerServiceQR,
            },
          })
          this.setBtnDisabled()
        }
      })
    },
    formChange (e) {
      const {
        detail: { value },
        currentTarget: {
          dataset: { key, max },
        },
      } = e

      if (max < value.length) {
        this.setData({
          [`form.${key}`]: value?.substring(0, max),
        })
        return
      }
      this.setData({
        [`form.${key}`]: value,
      })
      this.setBtnDisabled()
    },
    setBtnDisabled () {
      const { type, name, desc, bgImage, shopImage, isShowShopDetail } = this.data.form
      let disabled = false
      if (!type) {
        disabled = true
      }
      if (!name) {
        disabled = true
      }
      if (!desc) {
        disabled = true
      }
      if (!bgImage) {
        disabled = true
      }
      if (+type !== 0) {
        if (!shopImage) {
          disabled = true
        }
        if (isShowShopDetail === '' && +type === 2 ) {
          disabled = true
        }
      }
      return this.setData({
        btnDisabled: disabled,
      })
    },
    /* 选择标签 */
    selectTag (e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        ['form.tag']: this.data.tagList[index]?.Id,
      })
    },
    uploadStatus (e) {
      const { key } = e.currentTarget.dataset
      const value = e.detail.baseFilePaths[0]
      this.setData({
        [`form.${key}`]: !value ? '' : `sp_mall/${value}`,
      })
      this.setBtnDisabled()
    },
    /* 创建塘 */
    validateForm () {
      const { type, name, desc, bgImage, shopImage, isShowShopDetail } = this.data.form
      if (!type) {
        return common.showToast('请选择塘分类')
      }
      if (!name) {
        return common.showToast('请输入塘名称')
      }
      if (!desc) {
        return common.showToast('请输入塘简介')
      }
      if (!bgImage) {
        return common.showToast('请上传背景图')
      }
      if (+type !== 0) {
        if (!shopImage) {
          return common.showToast('请上传店铺塘认证')
        }
        if (isShowShopDetail === '' && +type === 2) {
          return common.showToast('请选择显示店铺信息')
        }
      }
      // if (!tag) {
      //   return common.showToast('请选择塘标签')
      // }
      return true
    },
    async submit () {
      const { id, status } = this.options
      const {
        originType,
        form: { type, name, desc, bgImage, shopImage, isShowShopDetail, tag,qwImage },
      } = this.data
      await createCircle({
        Background: bgImage,
        BriefIntro: desc,
        Id: id,
        AuditStatus: status,
        Name: name,
        Type: +type + 1,
        TagId: tag,
        ShopData: shopImage,
        CustomerServiceQR: qwImage,
        HasShowShopInfo: +isShowShopDetail === 0,
      }).then(res => {
        if (res.d.bizCode) {
          if (!id || (id && originType !== type)) {
            common.goRoutePage(`${this.data.url.resultUrl}${+type === 0 ? 'success' : ''}&id=${res.d.data.Id}`, 'redirectTo')
          } else {
            common.showToast('修改成功')

            wx.navigateBack({
              delta: 1,
            })
          }
        }
      })
      msgSecCheck({
        MsgContent: name + desc,
      })
    },
    async createCircle () {
      if (!this.validateForm()) {
        return
      }
      const {
        form: { type },
        originType,
      } = this.data
      /* 玩家塘-个人塘 */
      if (originType === 1 && type !== 1) {
        this.setData({
          showConfirmModal: true,
        })
        return
      }
      this.submit()
    },
    confirmHandler () {
      this.submit()
    },
    cancelHandler () {
      this.setData({
        showConfirmModal: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {},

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
    onPullDownRefresh () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
    cancelAudit () {
      const { id } = this.options
      cancelDraftCircle({
        Id: id,
      }).then(() => {
        this.goBack()
      })
    },
  })
)
