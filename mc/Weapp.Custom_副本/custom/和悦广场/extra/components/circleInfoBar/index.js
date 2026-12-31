import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { joinCircle } from '../../../extra/apis/sns'

Component({
  behaviors: [commonBehavior],
  properties: {
    item: {
      type: Object,
      observer (value) {
        this.setData({
          hasJoin: value.HasJoin,
        })
      },
    },
    type: {
      type: 'detail',
    },
  },
  options: {
    addGlobalClass: true,
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      circleDetailUrl: `${domain}a/custom/${mallId}/sns/circleDetail?id=`,
      userUrl: `${domain}a/custom/${mallId}/sns/user?userId=`,
    })
  },
  data: {
    hasJoin: false,
    showConfirm: false,
    modalType: 'cancelRead',
    modal: {
      title: '是否取消关注', // 是否跳过关注
      cancelText: '是',
      confirmText: '否', // 继续查看
    },
    isComfirm: false,
  },
  methods: {
    readItem () {
      const { Id } = this.data.item
      const HasJoin = this.data.hasJoin
      if (HasJoin && !this.data.isComfirm) {
        this.setData({
          showConfirm: true,
          modalType: 'cancelRead',
          modal: {
            title: '是否取消关注', // 是否跳过关注
            cancelText: '否',
            confirmText: '是', // 继续查看
          },
        })
        return
      }

      joinCircle({ Type: HasJoin ? 2 : 1, CircleId: Id }).then(res => {
        if (res.d?.bizCode) {
          wx.hideLoading()
          setTimeout(() => {
            common.showToast(!HasJoin ? '关注成功' : '取消成功')
          }, 200)
          this.setData({
            hasJoin: !HasJoin,
            isComfirm: false,
          })
        }
      })
    },
    removeArticleSubmit () {
    //   const { item, index } = this.data.removeArticleInfo
    //   updateArticleStatus({
    //     Type: 2,
    //     ArticleId: item.Id,
    //   }).then(res => {
    //     if (res.d.bizCode) {
    //       common.showToast('删除成功')
    //       this.data.list.splice(index, 1)
    //       this.setData({
    //         list: this.data.list,
    //       })
    //     }
    //   })
    },
    confirmHandler () {
      this.setData({
        isComfirm: true,
      })
      this.readItem()
    },
    cancelHandler () {
      this.setData({
        showConfirm: false,
      })
    },
  },
})
