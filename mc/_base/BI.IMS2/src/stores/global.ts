import { defineStore } from 'pinia'
import { getBaseInfo, getNewNotice } from '@/api/base'
import Cookies from 'js-cookie'
import commonJS from '@/scripts/common'
import photoDefault from '@/assets/images/photo-default.png'

const globalStore = defineStore('global', {
  state: () => ({
    isCollapse: Cookies.get('sidebar-iscollapse') === 'true' || false, // 是否开启伸缩
    firstInShowGuide: commonJS.getLocalData('firstin_show_guide') ? true : false, // 是否显示指引
    noticeInfo: null, // 公告数据
    baseInfo: null, // 基础信息
    permissions: {},
    photoDefault,
    maintDict: null, // 销控 - 仅针对项目类型账号
  }),
  getters: {
    // 是否是集团版
    isGroupProject: (state) => {
      if (state.baseInfo?.groupModel) return true
      return false
    },
    // 集团项目列表
    subProject: (state) => {
      if (state.baseInfo?.groupModel) {
        return state.baseInfo?.groupModel.subProjs || []
      } else {
        return []
      }
    },
    // 当前项目mallID,集团版为0
    mallID: (state) => {
      if (state.baseInfo?.groupModel) {
        return 0
      } else {
        return state.baseInfo?.project?.mallID || 0
      }
    },
  },
  actions: {
    async fetchBaseInfo(params: any) {
      const res: any = await getBaseInfo(params)
      if (res.bizCode === 1 && res.data) {
        res.data.user.avatar = res.data.user.avatar ? commonJS.formatImgUrl(res.data.user.avatar, 80, 80, 3, 1, '_raw') : this.photoDefault
        this.baseInfo = {
          user: res.data.user,
          project: res.data.project,
          authInfo: res.data.authInfo,
          groupModel: res.data.groupModel,
        }
        this.permissions = {
          globalAdmin: res.data.authInfo.globalAdmin,
          permissions: res.data.authInfo.points || [],
        }
        if ([2, 4, 8].includes(res.data.user.userType) && res.data.maintDict) {
          this.maintDict = res.data.maintDict
        } else {
          this.maintDict = null
        }
      }
    },
    async fetchNoticeInfo() {
      const res: any = await getNewNotice()
      if (res.bizCode === 1 && res.data?.id > 0) {
        this.noticeInfo = { ...res.data, isShow: Cookies.get('ims_notice_id') !== `${res.data.id}` }
      } else {
        this.noticeInfo = null
      }
    },
  },
})

export default globalStore
