import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { enCrypto } from './utils/util'
import { getUserAndMallCard } from '../../../extra/apis/common'
import { getBindList } from '../../../extra/apis/authenticate'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import md5 from './utils/md5.min.js'

Page(master.build({
  data: {
    ...getPageUrl([{
      next: 'authenticate',
      pre: 'custom',
      name: 'auth',
    }]),
  },
  async onLoad () {

    if(!common.isLogin()) {
      common.goAuthPage(this.getCurrentPageUrl(), '', '', 'redirectTo')
      return
    }
    const authListRes = await getBindList()
    const authList = authListRes.d.data
    const authItem = authList?.find(n => n.tagId === 23987)
    if(!authItem?.authenticate) {
      common.goRoutePage(`${this.data.authUrl}?callbackUrl=${encodeURIComponent(this.getCurrentPageUrl())}`, 'redirectTo', false)
      return
    }
    const timestamp = parseInt(Date.now() / 1000)
    const photoNumber = await this.getUserPhotoNumber()
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', photoNumber)
    const sign = md5(`mobile=${enCrypto(photoNumber)}&timestamp=${timestamp}&key=61968BA758B3D758`).toUpperCase()

    common.goRoutePage(`${decodeURIComponent(this.options.callbackUrl)}${encodeURIComponent(enCrypto(photoNumber))}&timestamp=${timestamp}&sign=${sign}`,'redirectTo', false)
  },
  async getUserPhotoNumber () {
    if(!common.isLogin()) {
      return 0
    }
    const { photoNumber, getUserAndMallCardPromise } = this.data
    if (photoNumber) {
      return photoNumber
    }
    if (!getUserAndMallCardPromise) {
      this.data.getUserAndMallCardPromise = getUserAndMallCard
    }
    const res = await this.data.getUserAndMallCardPromise()
    return res.d.Mobile
  },
  getCurrentPageUrl () {
    const {domain, mallId} = getApp().globalData
    return this.pageUrl || `${domain}a/custom/${mallId}/setMobileRedirect?${common.objToQueryString(this.options)}`
  },
}))
