import { msgSecCheck } from '../../../extra/apis/common'

const master = require('../../../utils/app/master.js')
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import common from '../../../utils/common'
import { getCreatedCircle, publishArticle, getChannel, getTopicList, getArticle, getDraftArticle } from '../../../extra/apis/sns'
import { setUrl } from '../components/config'
import { dealWidthVideoSrc, dealWidthImage } from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      showConfirm: false,
      modal: {
        title: '该帖含富文本格式，手机端发布将清除所有格式，建议采用PC端编辑',
        confirmText: '继续发布',
        cancelText: '取消发布',
      },
      selectedTopic: [],
      addTopicName: '',
      showTopicPanel: false,
      showChannelPanel: true,
      photoList: [],
      pageSize: 20,
      pageIndex: 1,
      form: { selectedTopic: [] },
      url: {
        ...setUrl(),
      },
      articleDetail: {},
      linkList: [],
      initImgs: [],
      btnStatus: false,
      isLoading: false,
      topicTab: [{ label: '选择话题' }, { label: '创建话题' }],
      topicTabIndex: 0,
    },
    changeTab(e) {
      this.setData({
        topicTabIndex: e.detail,
      })
    },
    /* 展示话题弹窗 */
    showTopicPanelHandler() {
      this.setData({
        showTopicPanel: true,
        selectedTopic: this.data.form.selectedTopic?.map(n => n),
      })
      this.setShowList()
    },
    /* 话题 */
    confirmSelectedTopic() {
      this.setData({
        showTopicPanel: false,
      })
      this.setData({
        ['form.selectedTopic']: this.data.selectedTopic?.map(n => n),
      })
    },
    /* 删除选中话题 */
    removeSelectedTopic(e) {
      const { index } = e.currentTarget.dataset
      const { selectedTopic } = this.data
      selectedTopic.splice(index, 1)
      this.setData({
        selectedTopic,
      })
      this.setShowList()
    },
    /* 选择话题 */
    selectTopic(e) {
      const { selectedTopic, showList } = this.data
      const { index } = e.currentTarget.dataset
      selectedTopic.push({
        ...showList[index],
      })
      this.setData({
        selectedTopic,
      })
      this.setShowList()
    },
    /* 创建话题 */
    createTopic() {
      const { addTopicName, selectedTopic } = this.data
      if (!addTopicName) {
        common.showToast('话题不能为空')
        return
      }
      selectedTopic.push({
        Name: addTopicName,
      })
      this.setData({
        selectedTopic,
        addTopicName: '',
      })
    },
    setShowList() {
      const { selectedTopic, list } = this.data
      const showList = list?.filter(n => {
        const fundItem = selectedTopic?.find(m => m.Id === n.Id)
        return !fundItem
      })
      this.setData({ showList })
    },
    onLoad() {
      this.setData({
        isIos: wx.getSystemInfoSync()?.system?.includes('iOS'),
      })
      const { id, circleId } = this.options
      if (circleId) {
        this.setData({
          [`articleDetail.CircleId`]: circleId,
        })
      }
      /* 分页获取话题 */
      Promise.all([this.getCreatedCircle(), this.getChannel(), this.getArticleDetail(), this.getList(), this.getDraftArticle()]).then(() => {
        const {
          articleDetail: { Content: content, Title: title, CircleId, ChannelId, ExternalLinks, Pictures, Topics },
          circleList,
          channelList,
        } = this.data
        const circleIndex = circleList?.findIndex(n => +n.Id === +CircleId)
        const channelIndex = ChannelId ? channelList?.findIndex(n => +n.Id === +ChannelId) : ''
        const imgReg = /(\.png|\.jpg|\.jpeg)$/
        this.setShowList()
        this.setData({
          hasRichText: /<[^>]+>/.test(content),
          /* 是否编辑 */
          isEdit: !!id,
          selectedTopic: Topics,
          form: {
            content: content || '',
            title: title || '',
            circleIndex: circleIndex === 0 ? 0 : circleIndex || '',
            channelIndex: channelIndex === 0 ? 0 : channelIndex || '',
            selectedTopic: Topics || [],
          },
          linkList: ExternalLinks || [],
          photoList: Pictures || [],
          initImgs:
            Pictures?.map(n => {
              const type = !imgReg.test(n) ? 'video' : 'image'
              return {
                type,
                path: type === 'video' ? dealWidthVideoSrc(n) : dealWidthImage(n),
                filePath: n.replace('sp_mall/', ''),
              }
            }) || [],
        })
        this.setBtnStatus()
      })
    },
    async getDraftArticle() {
      if (this.options.hasDraft !== '1') {
        return
      }
      return await getDraftArticle().then(res => {
        if (!res.d.data) {
          return
        }
        this.data.articleDetail = res.d.data
      })
    },
    async getArticleDetail() {
      if (!this.options.id) {
        return true
      }
      return await getArticle({
        Id: this.options.id,
      }).then(res => {
        if (!res.d.data) {
          return
        }
        this.data.articleDetail = res.d.data
      })
    },
    searchHandler() {
      this.data.pageIndex = 1
      this.getList(true).then(() => {
        this.setShowList()
      })
    },
    async getChannel() {
      return await getChannel({
        pageIndex: 1,
        pageSize: 999,
      }).then(res => {
        if (res?.d?.data) {
          this.setData({
            channelList: res.d.data,
          })
        }
      })
    },
    async getListApi(params) {
      const { topicName } = this.data
      const res = await getTopicList({
        Name: topicName,
        ...params,
      })
      return res?.d?.data || []
    },
    gotoLink() {
      const {
        linkList,
        url: { selectLink },
        circleList,
        form: { circleIndex },
      } = this.data
      const circleItem = circleList[circleIndex]
      const list = linkList?.map(m => ({
        Id: m.Id,
        typeId: m.Type,
        Type: m.Type,
        Title: m.Title || m.Name,
        Photo: m.Photo,
      }))
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${selectLink}?list=${JSON.stringify(list)}&id=${circleItem.Id}&shopId=${circleItem.ShopId || ''}`,
          },
        },
      })
    },
    /* 获取创建塘 */
    async getCreatedCircle() {
      return await getCreatedCircle({
        pageSize: 999,
        pageIndex: 1,
      }).then(res => {
        if (res?.d?.data) {
          const circleList = res.d.data?.filter(n => n.AuditStatus === 1)
          const circleIndex = circleList?.findIndex(n => +n.Id === +this.options.id)
          this.setData({
            circleList,
            ['form.circleIndex']: circleIndex,
          })
        }
      })
    },
    validateForm(showToast) {
      const {
        form: { circleIndex, title, channelIndex },
      } = this.data
      if (circleIndex < 0 || circleIndex === '') {
        showToast && common.showToast('请选择塘')
        return
      }
      if (channelIndex < 0 || channelIndex === '') {
        showToast && common.showToast('请选择频道')
        return
      }
      // if (photoList.length === 0) {
      //   showToast && common.showToast('请上传图片')
      //   return
      // }
      if (!title) {
        showToast && common.showToast('请填写帖子标题')
        return
      }
      // if (!content) {
      //   showToast && common.showToast('请填写帖子内容')
      //   return
      // }
      return true
    },
    beforeSubmit() {
      if (!this.validateForm(true)) {
        return
      }
      const { photoList } = this.data
      const fundItemIndex = photoList.findIndex(n => !n)
      if (fundItemIndex !== -1 && photoList.length) {
        common.showToast(`第${fundItemIndex + 1}张图片上传失败，请重新上传`)
        return
      }
      this.publishArticle(false)
    },
    beforeSave() {
      const {
        form: { content, title, channelIndex, selectedTopic },
        photoList,
        linkList,
      } = this.data

      if (content || title || (channelIndex >= 0 && channelIndex !== '') || photoList?.length > 0 || selectedTopic?.length > 0 || linkList?.length > 0) {
        this.publishArticle(true)
      } else {
        common.showToast('请至少填写一项')
      }
    },
    confirmPublish() {
      return new Promise((resolve, reject) => {
        if (!this.data.hasRichText) {
          resolve()
          return
        }
        this.setData({
          showConfirm: true,
        })
        this.data.showConfirmPromiseResolve = resolve
        this.data.showConfirmPromiseReject = reject
      })
    },
    async publishArticle(IsDraft = true) {
      try {
        await this.confirmPublish()
      } catch (e) {
        return
      }

      this.setData({
        isLoading: true,
      })
      const {
        form: { content: Content, title: Title, channelIndex, selectedTopic, circleIndex },
        photoList: Pictures,
        channelList,
        circleList,
        // url: { articleDetail },
      } = this.data

      msgSecCheck({
        MsgContent: Content + Title,
      })
      const Topics = selectedTopic?.map(n => ({
        Name: n.Name,
        Id: n.Id,
      }))
      publishArticle({
        Id: this.options.id,
        IsDraft,
        CircleId: circleList[circleIndex]?.Id,
        Content,
        Title,
        Pictures,
        Topics,
        ChannelId: channelList[channelIndex]?.Id,
        ExternalLinks: this.data.linkList,
      })
        .then(res => {
          if (res?.d?.bizCode) {
            common.showToast(IsDraft ? '保存成功' : '发布成功')
            setTimeout(() => {
              this.setData({
                isLoading: false,
              })
              // if (res.d.data?.Id) {
              //   common.goRoutePage(`${articleDetail}${res.d.data?.Id}`)
              // } else {
              //   wx.navigateBack({ delta: 2 })
              // }
              /* 设置返回原 */
              const pageList = getCurrentPages()
              const currentPage = pageList[pageList.length - 1]
              if (currentPage?.data) {
                currentPage.data.isFormPublish = true
              }
              wx.navigateBack({
                delta: this.options.hasDraft === '1' ? 1 : 2,
                success() {
                  /* 刷下数据 */
                  const pageList = getCurrentPages()
                  const currentPage = pageList[pageList.length - 1]
                  currentPage.selectComponent('#contentCategory')?.getList(true)
                  wx.pageScrollTo({ scrollTop: 0, duration: 0 })
                },
              })
            }, 1500)
          } else {
            this.setData({
              isLoading: false,
            })
          }
        })
        .catch(() => {
          this.setData({
            isLoading: false,
          })
        })
    },
    uploadStatus(e) {
      const value = e.detail.folderFilePaths
      this.setData({
        photoList: value,
      })
    },
    /* 关闭话题弹窗 */
    closePanel() {
      this.setData({
        showTopicPanel: false,
        showChannelPanel: false,
      })
    },
    formChange(e) {
      const {
        detail: { value },
        currentTarget: {
          dataset: { key, max },
        },
      } = e
      if (key === 'circleIndex') {
        const {
          form: { circleIndex },
        } = this.data
        if (circleIndex !== value) {
          this.setData({
            linkList: [],
          })
        }
      }
      if (max < value.length) {
        this.setData({
          [key]: value?.substring(0, max),
        })
        return
      }
      this.setData({
        [key]: value,
      })
      this.setBtnStatus()
    },
    setBtnStatus() {
      this.setData({
        btnStatus: this.validateForm() || false,
      })
    },
    cancelHandler() {
      this.setData({
        showConfirm: false,
      })
      if (this.data?.showConfirmPromiseReject) {
        this.data.showConfirmPromiseReject('cancel')
        this.data.showConfirmPromiseReject = null
      }
    },
    confirmHandler() {
      this.setData({
        showConfirm: false,
      })
      if (this.data?.showConfirmPromiseResolve) {
        this.data.showConfirmPromiseResolve('confirm')
        this.data.showConfirmPromiseResolve = null
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
