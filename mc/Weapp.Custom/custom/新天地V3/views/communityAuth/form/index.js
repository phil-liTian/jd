import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common.js'
import { goRoutePage } from '../../../utils/route/route.js'
import { goBack } from '../../../extra/extraUtils/extraUtils'
import { authTypes, AUTH_STATUS } from '../auth.config'
import { submitAuth, getDetail } from '../api'
import { compressAndUpload } from '../../../extra/extraUtils/uploadTask'

Page(
  build({
    data: {
      navbarHeight: 0,
      authType: '',
      authTitle: '',
      // 表单数据
      formData: {
        building: '',
        company: '',
      },
      // 上传图片
      uploadedPic: '',
      uploadedFilePath: '',
      // 提交成功弹窗
      showResult: false,
      // 是否显示表单（false=引导页，true=表单页）
      showForm: true,
      // 提交中
      submitting: false,
      // 只读模式（审核中/已认证，禁止编辑和重复提交）
      isReadonly: false,
      // 只读模式下按钮文案
      readonlyBtnText: '',
    },

    onLoad (options) {
      const statusBarHeight = getApp().globalData.statusBarHeight || 0
      const navbarHeight = statusBarHeight + 44
      const { type } = options
      const authInfo = authTypes.find(t => t.type === type) || authTypes[0]
      this.setData({
        navbarHeight,
        authType: type || authInfo.type,
        authTitle: authInfo.title,
      })
      this.fetchDetail()
    },

    // 拉取认证详情：审核中/已认证则回填表单并置只读
    async fetchDetail () {
      try {
        const res = await getDetail(this.data.authType)
        const detail = (res && res.d && res.d.data) || {}
        const { REVIEWING, APPROVED } = AUTH_STATUS
        if (detail.status !== REVIEWING && detail.status !== APPROVED) return
        const cardImage = detail.cardImage || detail.CardImage || ''
        const btnTextMap = {
          [REVIEWING]: '审核中',
          [APPROVED]: '已认证',
        }
        this.setData({
          isReadonly: true,
          readonlyBtnText: btnTextMap[detail.status],
          formData: {
            building: detail.officeBuilding || detail.OfficeBuilding || '',
            company: detail.companyName || detail.CompanyName || '',
          },
          uploadedPic: cardImage
            ? (cardImage.startsWith('http') ? cardImage : common.formatImgUrl(cardImage))
            : '',
          uploadedFilePath: cardImage,
        })
      } catch (e) {
        // 未提交过或接口异常，保持空表单
      }
    },

    onStartAuth () {
      this.setData({ showForm: true })
    },

    onInputTap (e) {
      const { field } = e.currentTarget.dataset
      const { value } = e.detail
      this.setData({
        [`formData.${field}`]: value,
      })
    },

    onBuildingTap () {
      if (this.data.isReadonly) return
      const { mallId, domain } = getApp().globalData
      const { authType } = this.data
      const url = `${domain}a/custom/${mallId}/communityAuth/building?type=${authType}`
      goRoutePage(url)
    },

    // 选择图片
    onSelectImg () {
      if (this.data.isReadonly || this.data.uploadedPic) return
      wx.chooseMedia({
        count: 1,
        sizeType: ['compressed'],
        sourceType: ['album', 'camera'],
        mediaType: ['image'],
        success: (res) => {
          this.uploadImg(res.tempFiles[0])
        },
      })
    },

    // 上传图片（压缩 + UploadTask 直传，不走 base64，避免 readFile 路径问题）
    async uploadImg (file) {
      wx.showLoading({ title: '上传中', mask: true })
      try {
        const uploadTask = await compressAndUpload(file, { folder: common.img_folder })
        uploadTask.task?.onProgressUpdate((res) => {
          wx.showLoading({ title: `上传中${res.progress}%`, mask: true })
        })
        const result = await uploadTask.promise
        if (result.err || !result.filePath) {
          wx.showToast({ title: result.err || '上传失败', icon: 'none' })
          return
        }
        this.setData({
          uploadedPic: result.fullPath,
          uploadedFilePath: `${common.img_folder}/${result.filePath}`,
        })
      } catch (e) {
        wx.showToast({ title: '上传失败', icon: 'none' })
      }
      wx.hideLoading()
    },

    // 预览图片
    onPreviewImg () {
      common.imgPreview({
        currentTarget: {
          dataset: { index: 0, pickey: 'path', picdata: [{ path: this.data.uploadedPic }] },
        },
      })
    },

    // 删除图片
    onDeleteImg () {
      if (this.data.isReadonly) return
      this.setData({
        uploadedPic: '',
        uploadedFilePath: '',
      })
    },

    async onSubmitTap () {
      if (this.data.submitting || this.data.isReadonly) return
      const { formData, uploadedPic, uploadedFilePath, authType } = this.data
      if (!formData.building) {
        wx.showToast({ title: '请选择所在楼宇', icon: 'none' })
        return
      }
      if (!formData.company) {
        wx.showToast({ title: '请输入公司名称', icon: 'none' })
        return
      }
      if (!uploadedPic) {
        wx.showToast({ title: '请上传名片', icon: 'none' })
        return
      }
      // action 埋点：提交认证
      common.saAddEventArg({
        eventarg: 'b9dae7',
        refid: '',
        reftit: formData.building,
      })

      this.setData({ submitting: true })

      try {
        await submitAuth({
          AuthType: authType,
          OfficeBuilding: formData.building,
          CompanyName: formData.company,
          CardImage: uploadedFilePath || '',
        })
        this.setData({ showResult: true, submitting: false })
      } catch (e) {
        this.setData({ submitting: false })
        // instance 已处理错误提示
      }
    },

    onResultClose () {
      this.setData({ showResult: false })
    },

    onResultConfirm () {
      this.setData({ showResult: false })
      goBack()
    },
  })
)
