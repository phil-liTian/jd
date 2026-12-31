import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getUserAndMallCard2, getModulesByName } from '../../../extra/apis/common'
import { getPageUrl } from '../../../extra/extraUtils/extraUtils'
import { getBindList, removeTag, bindAddTag } from '../../apis/authenticate'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(master.build({
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'changemobile',
        name: 'changemobile',
      },
      {
        pre: 'custom',
        next: 'authenticateResult',
        name: 'authenticateResult',
      },
    ]),
    ...(function () {
      return {
        popupType: '',
        isShowPopup: false,
        typesList: [

        ],
      }
    }()),
  },
  onShow () {
    this.getBindList()
  },
  async getPros (name, index) {
    let list = []
    if (this.data[`pros${index}`]) {
      list = this.data[`pros${index}`]
    } else {
      const res = await getModulesByName({
        configNo: 'authenticate',
      })
      if (res.d.bizCode !== 1) {
        return
      }
      list = res.d.data.find(n => n.name === `${name}-协议`)?.elementList?.map(n => parseTemplate(n, []))
      this.data[`pros${index}`] = list
    }

    this.setData({
      pros: list?.slice(0, list.length - 1),
      lastPro: list[list.length - 1],
    })
  },
  getBindList () {
    getBindList().then(res => {
      if (res.d.bizCode !== 1) {
        return
      }
      this.setData({
        typesList: res.d.data,
      })
    })
  },
  agreeProtocol () {
    this.setData({
      isAgree: !this.data.isAgree,
    })
  },
  autologinCallback () {
    if (common.isLogin()) {
      getUserAndMallCard2().then(res => {
        if (res.d) {
          this.setData({
            mobile: res.d.Mobile,
          })
        }
      })
    }
  },
  closeHandler () {
    this.setData({
      isShowPopup: false,
    })
  },

  unbindItem ({ currentTarget: { dataset: { item } } }) {
    this.setData({
      isShowPopup: true,
      nextUnbindItem: item,
      popupType: 'unbind',
    })
  },
  bindHandler ({ currentTarget: { dataset: { type } } }) {
    if (!this.data.isAgree && this.data.popupType === 'authenticate') {
      common.showToast('请先阅读并同意平台协议')
      return
    }
    const { nextUnbindItem, authenticateResultUrl } = this.data
    const api = type === 'bind' ? bindAddTag : removeTag
    api({
      tagId: nextUnbindItem.tagId,
    }).then((res) => {
      this.closeHandler()
      common.goRoutePage(`${authenticateResultUrl}?result=${res.d.bizCode === 1 ? 'success' : 'fail'}&type=${type}`)
    }).catch(() => {
      this.closeHandler()
      common.goRoutePage(`${authenticateResultUrl}?result=fail&type=${type}`)
    })
  },
  goAuthenticate ({ currentTarget: { dataset: { item, index } } }) {
    this.getPros(item.name, index)
    this.setData({
      isShowPopup: true,
      popupType: 'authenticate',
      nextUnbindItem: item,
    })
  },
}))
