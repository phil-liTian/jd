const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const { getApplianceBrandDetail, getApplianceDetail } = require('../../../../extra/apis/appliance')

function openPdf (filePath) {
  return new Promise((resolve, reject) => wx.openDocument({
    filePath,
    fileType: 'pdf',
    showMenu: true,
    success: resolve,
    fail: reject,
  }))
}

Page(master.build({
  data: {
    appliances: [],
    loading: false,
    message: '',
    canRetry: false,
    openingId: '',
  },

  onLoad (options = {}) {
    this._brandId = options.apartmentBrandId || ''
    this.loadAppliances()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
    if (this._downloadTask) this._downloadTask.abort()
    if (this._previewRequestTask) this._previewRequestTask.abort()
    if (this._opening) wx.hideLoading()
    this.clearPreviewFile()
  },

  clearPreviewFile () {
    if (!this._previewFilePath) return
    wx.getFileSystemManager().unlink({ filePath: this._previewFilePath, fail: () => {} })
    this._previewFilePath = ''
  },

  async loadPdfPreviewFile (url) {
    const result = await new Promise((resolve, reject) => {
      this._previewRequestTask = wx.request({
        url,
        method: 'GET',
        responseType: 'arraybuffer',
        success: resolve,
        fail: () => {
          reject(new Error('说明文件加载失败，请检查网络或 request 合法域名配置'))
        },
      })
    })
    if (this._disposed) return ''
    if (result.statusCode !== 200) {
      throw new Error(`说明文件加载失败（HTTP ${result.statusCode}）`)
    }
    const bytes = new Uint8Array(result.data)
    const prefix = String.fromCharCode(...bytes.subarray(0, 1024))
    if (!prefix.includes('%PDF-')) {
      throw new Error('说明链接未返回有效 PDF 文件，请检查文件地址及访问权限')
    }
    const filePath = `${wx.env.USER_DATA_PATH}/appliance-preview-${Date.now()}-${Math.random().toString(36).slice(2)}.pdf`
    const fs = wx.getFileSystemManager()
    await new Promise((resolve, reject) => fs.writeFile({
      filePath,
      data: result.data,
      success: () => {
        if (this._disposed) fs.unlink({ filePath, fail: () => {} })
        else this._previewFilePath = filePath
        resolve()
      },
      fail: () => {
        fs.unlink({ filePath, fail: () => {} })
        reject(new Error('无法创建说明预览文件，请在真机重试'))
      },
    }))
    return filePath
  },

  onPullDownRefresh () {
    return this.loadAppliances().then(() => wx.stopPullDownRefresh())
  },

  async loadAppliances () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    this.setData({ appliances: [], loading: false, message: '', canRetry: false })
    if (!/^[1-9]\d*$/.test(this._brandId)) {
      this.setData({ message: '请从电器说明页面选择公寓' })
      return
    }
    this.setData({ loading: true })
    try {
      const res = await getApplianceBrandDetail(this._brandId)
      if (this._disposed || requestId !== this._requestId) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        throw new Error((detail && detail.msg) || (res && res.e) || '电器列表加载失败，请重试')
      }
      const list = detail.data.applianceList
      this.setData({ appliances: list, message: list.length ? '' : '该公寓暂无电器说明' })
    } catch (error) {
      if (this._disposed || requestId !== this._requestId) return
      this.setData({
        message: error.message || (error.d && error.d.msg) || error.e || '电器列表加载失败，请重试',
        canRetry: true,
      })
    } finally {
      if (!this._disposed && requestId === this._requestId) this.setData({ loading: false })
    }
  },

  async openManual (event) {
    const item = this.data.appliances[event.currentTarget.dataset.index]
    if (!item || this._opening) return
    this._opening = true
    this.clearPreviewFile()
    this.setData({ openingId: item.applianceId })
    wx.showLoading({ title: '正在打开说明', mask: true })
    let errorMessage = ''
    try {
      const res = await getApplianceDetail(item.applianceId)
      if (this._disposed) return
      const detail = res && res.d
      if (!res || res.m !== 1 || !detail || detail.bizCode !== 1) {
        throw new Error((detail && detail.msg) || (res && res.e) || '说明加载失败，请重试')
      }
      const pdfUrl = detail.data && detail.data.pdfUrl
      if (!pdfUrl) throw new Error('暂未配置可预览的说明文件')
      if (typeof pdfUrl !== 'string' || !/^https?:\/\//i.test(pdfUrl)) {
        throw new Error('说明文件地址无效，请联系管理员')
      }
      const filePath = await new Promise((resolve, reject) => {
        this._downloadTask = wx.downloadFile({
          url: pdfUrl,
          success: result => {
            if (result.statusCode !== 200) {
              reject(new Error(`说明文件加载失败（HTTP ${result.statusCode}）`))
            } else {
              const headers = result.header || {}
              const contentTypeKey = Object.keys(headers).find(key => key.toLowerCase() === 'content-type')
              const contentType = String(headers[contentTypeKey] || '')
              if (/json|text\/html/i.test(contentType)) {
                reject(new Error('说明链接未返回 PDF 文件，请联系管理员检查文件地址及访问权限'))
                return
              }
              resolve(result.tempFilePath)
            }
          },
          fail: () => {
            reject(new Error('说明文件加载失败，请检查网络或下载域名配置'))
          },
        })
      })
      if (this._disposed) return
      try {
        await openPdf(filePath)
      } catch (error) {
        if (this._disposed) return
        if (!/no such file or directory|file.*not.*exist|ENOENT/i.test(error.errMsg || '')) {
          throw new Error('无法预览，请确认说明文件为有效 PDF')
        }
        const previewFilePath = await this.loadPdfPreviewFile(pdfUrl)
        if (this._disposed) return
        await openPdf(previewFilePath).catch(() => {
          throw new Error('说明文件已加载，但无法打开预览，请在真机重试')
        })
      }
    } catch (error) {
      this.clearPreviewFile()
      if (!this._disposed && !/cancel/.test(error.errMsg || '')) {
        errorMessage = error.message || (error.d && error.d.msg) || error.e || '说明打开失败，请重试'
      }
    } finally {
      this._downloadTask = null
      this._previewRequestTask = null
      this._opening = false
      if (!this._disposed) {
        wx.hideLoading()
        this.setData({ openingId: '' })
        if (errorMessage) common.showToast(errorMessage, 'none', 1500)
      }
    }
  },
}))
