import { defineStore } from 'pinia'
import { getBaseInfo, getUserInfo } from '@/api/base'

const BaseMode = import.meta.env.VITE_BASE_MODE

const globalStore = defineStore('global', {
    state: () => ({
        isCollapse: false, // 是否开启伸缩
        noticeInfo: '', // 公告数据
        baseInfo: '' as any, // 基础信息
        permissions: [], //权限点
        userInfos: null
    }),
    getters: {},
    actions: {
        async fetchBaseInfo() {
            const infos: any = await getBaseInfo()
            if (infos.user) {
                this.baseInfo = infos
            }
        },
        handlePermission(list: any) {
            if(!list?.length) return
            this.permissions = list.filter(f => f.SiteID === 118)
        },
        checkPermission(val: string) {
            if(BaseMode === 'develop') return true
            return this.permissions.some(s => s.Name === val)
        },
        async getUserInfo() {
            const infos: any = await getUserInfo()
            this.userInfos = infos
        },
    },
})

export default globalStore
