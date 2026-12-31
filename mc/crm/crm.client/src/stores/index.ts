import { defineStore } from 'pinia'
import { getLocalesKey } from '@/i18n'
import { postLoyaltyProgramValueAccountTree, postClyMateSubjectProperty, postGetTriggerInfoByAccount, postLoyaltyProgramProgramPool } from '@/api/operation/account'
import { tierSettingTree, queryTierLevelList } from '@/api/operation/level'
let propertyLoadParam = ''
let tierLevelLoadParam = ''
let programPoolParam = ''
const useGlobal = defineStore('global', {
  state: () => {
    return {
      loyaltyProgramValueAccountTree: {}, //可选数值账户树
      subjectTriggerProperty: {}, //计划时机
      subjectPropertyObj: {}, // 计划时机对象
      loyaltyProgramTierSettingTree: {}, //可选层级体系树
      triggerInfoByAccountObj: {}, //帐户时机列表
      queryTierLevelObj: {}, // 升降级等级对象
      programPoolObj: {} // 业务池对象
    }
  },
  actions: {
    async setLoyaltyProgramValueAccountTree() {
      if (this.loyaltyProgramValueAccountTree && this.loyaltyProgramValueAccountTree.length) {
        return this.loyaltyProgramValueAccountTree
      } else {
        const resdata = await postLoyaltyProgramValueAccountTree({
          langCode: getLocalesKey()
        })
        this.loyaltyProgramValueAccountTree = resdata.data.filter((x) => x.children.length) || []
      }
    },

    async setLoyaltyProgramTierSettingTree() {
      if (this.loyaltyProgramTierSettingTree && this.loyaltyProgramTierSettingTree.length) {
        return this.loyaltyProgramTierSettingTree
      } else {
        const resdata = await tierSettingTree({
          langCode: getLocalesKey()
        })
        this.loyaltyProgramTierSettingTree = resdata.data.filter((x) => x.children.length) || []
      }
    },
    async getTriggerInfoByAccountList(param) {
      const queryCode = `${param.progId}${param.accountId}${param.accountType}${param.bizRuleCode}`
      if (this.triggerInfoByAccountObj[queryCode]) {
        return this.triggerInfoByAccountObj[queryCode]
      } else {
        const resdata = await postGetTriggerInfoByAccount(param)
        // 空结果不缓存：先开规则页查为空、再去计划侧配好时机后回到本页，
        // 空数组为真值会一直命中旧缓存，页面持续误报「暂未配置可用的触发时机」（2026-10-13 基准版实测踩坑）
        if (Array.isArray(resdata.data) && resdata.data.length) {
          this.triggerInfoByAccountObj[queryCode] = resdata.data
        }
        return resdata.data
      }
    },
    async getSubjectProperty({ progId = 0, triggerId = 0, triggerTypeList = [], accountId, accountType }) {
      const queryCode = `${progId}${triggerId}${triggerTypeList[0] || 0}${triggerTypeList[1] || 0}${triggerTypeList[2] || 0}${accountId[1] || 0}${accountType[1] || 0}`
      if (propertyLoadParam == queryCode) return
      if (this.subjectPropertyObj[queryCode]) {
        this.subjectTriggerProperty = this.subjectPropertyObj[queryCode]
      } else {
        propertyLoadParam = queryCode
        let param = {}
        if (progId) param.progId = progId
        if (triggerId) param.triggerId = triggerId
        if (triggerTypeList) param.triggerTypeList = triggerTypeList
        if (accountId) param.accountId = accountId
        if (accountType) param.accountType = accountType
        const resdata = await postClyMateSubjectProperty(param)
        propertyLoadParam = ''
        this.subjectPropertyObj[queryCode] = resdata.data
        this.subjectTriggerProperty = this.subjectPropertyObj[queryCode]
      }
    },
    async getQueryTierLevelList(param) {
      const queryCode = `${param.progId || 0}${param.tierSettingId || 0}${param.bizStatus || 0}${param.pageIndex || 0}${param.pageSize || 0}`

      // 如果有缓存数据，直接返回
      if (this.queryTierLevelObj[queryCode]) {
        return this.queryTierLevelObj[queryCode]
      }

      // 如果当前正在加载相同参数的数据，循环检查最多4次（每次500ms）
      if (tierLevelLoadParam == queryCode) {
        for (let i = 0; i < 4; i++) {
          await new Promise((resolve) => setTimeout(resolve, 500))
          if (this.queryTierLevelObj[queryCode]) {
            return this.queryTierLevelObj[queryCode]
          }
        }
      }

      // 如果仍然没有缓存数据，则执行查询
      tierLevelLoadParam = queryCode
      const resdata = await queryTierLevelList(param)
      tierLevelLoadParam = ''
      if (resdata.data.data) {
        resdata.data.data = resdata.data.data.filter((x) => x.bizStatus == 1)
      }
      this.queryTierLevelObj[queryCode] = resdata.data
      return this.queryTierLevelObj[queryCode]
    },
    async getProgramPool(param) {
      const queryCode = `${param.progId} || 0}`
      if (programPoolParam == queryCode) return
      if (this.programPoolObj[queryCode]) {
        return this.programPoolObj[queryCode].poolId
      } else {
        programPoolParam = queryCode
        const resdata = await postLoyaltyProgramProgramPool(param)
        programPoolParam = ''
        this.programPoolObj[queryCode] = resdata.data
        return this.programPoolObj[queryCode].poolId
      }
    }
  }
})
export default useGlobal
