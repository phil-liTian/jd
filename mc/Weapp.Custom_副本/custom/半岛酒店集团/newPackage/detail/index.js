import master from '../../utils/app/master'
import common from '../../utils/common'
import getDataByTemplate from '../../extra/extraUtils/getDataByTemplate2'
import { getPageUrl } from '../../extra/extraUtils/extraUtils'
import { getUserAndMallCard2 as getUserAndMallCard } from '../../extra/apis/common'
Page(
  master.build({
    data: {
      ...getPageUrl([
        {
          pre: 'custom',
          name: 'detail',
          next: 'customDetail',
        },
        {
          pre: 'coupon',
          name: 'coupon',
          next: '',
        },
      ]),
      bannerList: [],
    },
    onLoad () {
      this.getData()
    },
    autologinCallback () {
      if (common.isLogin()) {
        getUserAndMallCard().then(res => {
          this.setData({
            hasCard: res.d.SyncState === 2,
          })
        })
      }
    },
    gotoPage (e) {
      const { url, routeType, routetype } = e.currentTarget.dataset
      if (!url) {
        return
      }
      if (!this.data.hasCard) {
        common.goAuthPage(this.getCurrentPageUrl(), null,null,'redirectTo')
        return
      }
      const handler = url.split('#')?.[1]
      if (handler && this[`${handler}Handler`]) {
        this[`${handler}Handler`](e)
        return
      }
      common.goRoutePage(url, routeType || routetype, false, this.needAuth)
    },
    copyHandler (e) {
      const { url } = e.currentTarget.dataset
      wx.setClipboardData({
        data: url.replace('#copy', ''),
        success: () => {
          common.showToast(`${this.data.config.button}成功`)
        },
      })
    },
    couponHandler (e) {
      const { routeType, routetype } = e.currentTarget.dataset
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.data.couponUrl,
            routeType,
            routetype,
          },
        },
      })
    },
    getCurrentPageUrl () {
      return (
        this.pageUrl ||
        `${this.data.detailUrl}?${common.objToQueryString(this.options)}`
      )
    },
    getData () {
      getDataByTemplate(this.options.id, 'banner', ['image']).then(res => {
        this.setData({
          bannerList: res.list,
        })
      })

      getDataByTemplate(this.options.id, 'config', [
        'title',
        'time',
        'button',
        'content',
        'address',
      ]).then(res => {
        const config = res.list?.[0]
        this.setData( {
          _sa: {
            ...this.data._sa,
            tit: config?.title || '定制详情页',
            id:  this.options.id,
          },
          config,
          isServiceBtn: config?.url?.includes('#service'),
        })
      })
    },
  })
)
