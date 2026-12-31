import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import commonBehavior from '../config/commonBehavior'
import {getMall} from '../../../extra/apis/home'
import {publishContent, getCommunityContent, getCommunityContentByEdit} from '../apis/index'
Page(master.build({
  behaviors: [commonBehavior],
  data: {
    initImgs: [],
    topicList: [],
    showTopicSelect: false,
    form: {
      photoList: [],
      title: '',
      content: '',
      selectedTopic: [],
      selectedShop: {},
    },
    ...getPageUrl([{
      pre: 'custom',
      next: 'sns/link',
      name: 'link',
    }]),
  },
  onLoad () {
    this.setData({
      isIos: wx.getSystemInfoSync()?.system?.includes('iOS'),
    })
    this.getTopList()
    this.getDetail()
    this.setBg()
    this.getMall()
  },
  getMall () {
    getMall().then(res => {
      this.setData({
        mallName: res.d.Name,
      })
    })
  },
  getDetail () {
    if(!this.options.id) {
      return
    }
    const api = this.options.IsDraft === '1' ? getCommunityContentByEdit : getCommunityContent
    api({
      ID: this.options.id,
    }).then(res => {
      if(res.m !== 1){
        return
      }
      const {Topics,ShopAddress, ShopName,ShopID,ShopPhoto, Pictures, Title:title, Content:content} = res.d
      this.setData({
        initImgs: Pictures?.map(n => ({
          filePath: n,
          path: common.formatImgUrl(n),
        })),
        form: {
          title,
          content,
          photoList: Pictures,
          selectedShop: {
            doorNo:ShopAddress,
            id: ShopID,
            logo: ShopPhoto,
            name: ShopName,
          },
          selectedTopic:  Topics,
        },
      })
      this.setBtnStatus()
    })
  },
  uploadStatus (e) {
    const value = e.detail.folderFilePaths
    this.setData({
      ['form.photoList']: value?.filter(n => n) || [],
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
        [key]: value?.substring(0, max),
      })
      return
    }
    this.setData({
      [key]: value,
    })
    this.setBtnStatus()
  },
  setBtnStatus () {
    this.setData({
      btnStatus: this.validateForm() || false,
    })
  },
  submit ({currentTarget: {dataset: {type}}}) {
    if(this.data.isSubmit) {
      return
    }
    this.data.isSubmit = true
    if(!this.validateForm(true) && type === 'publish') {
      return
    }
    const {form: {selectedTopic, content, title, photoList, selectedShop}} = this.data
    publishContent({
      ID: this.options.id,
      ShopID: selectedShop?.id,
      TopicIDs: selectedTopic?.map(n => n.ID) || [],
      Content: content,
      Title: title,
      Pictures: photoList,
      IsDraft: type === 'save',
    }).then(res => {
      this.data.isSubmit = false
      if(res.m === 1){
        common.showToast(`${type === 'save' ?'保存': '发布'}成功`)
        setTimeout(() => {
          wx.navigateBack()
        }, 2000)
      }
    }).catch(() => {
      this.data.isSubmit = false
    })
  },
  validateForm (showToast) {
    const {
      photoList,
      title,
      content,
      selectedTopic,
    } = this.data.form
    if (photoList.length === 0) {
      showToast && common.showToast('请上传图片')
      return
    }
    if (!title) {
      showToast && common.showToast('请填写帖子标题')
      return
    }
    // if (!content) {
    //   showToast && common.showToast('请填写帖子内容')
    //   return
    // }
    if (!selectedTopic?.length) {
      showToast && common.showToast('请选择关联话题')
      return
    }
    return true
  },
  showTopicPanelHandler () {
    const {form: {selectedTopic}, topicList} = this.data
    this.setData({
      topicList: topicList.map(n => ({
        ...n,
        isSelected: selectedTopic?.some(m => n.ID === m.ID),
      })),
      showTopicSelect: true,
    })
  },
  selectedTopicHandler ({currentTarget:{dataset: {index}}}) {
    this.setData({
      [`topicList[${index}].isSelected`]: !this.data.topicList[index].isSelected,
    })
  },
  closeHandler () {
    this.setData({
      showTopicSelect: false,
      ['form.selectedTopic']: this.data.topicList.filter(n => n.isSelected),
    })
    this.setBtnStatus()
  },
  topicConfirm () {
    this.closeHandler()
  },
  removeHandler () {
    this.setData({
      ['form.selectedShop']: {},
    })
  },
}))
