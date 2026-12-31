<template>
  <RouterView v-if="loadLayout" />
</template>

<script setup lang="ts">
import { ref, reactive, watch, computed, onMounted } from 'vue'
import _ from 'lodash'
import { useRouter, useRoute } from 'vue-router'
import { get, set, del } from 'idb-keyval'
import { getProjectMalls, getdashboardmaintInfo, getHomeInfo } from '@/api/baseapi'
import commonJs from '@/script/common'
import BI_config from '@/utils/config'
import watermark from '@/plugin/watermark.js'
import {
  getMetadataVersion,
  getBehaviorMetadata,
  getAttributeMetadata,
  getSegmentMetadata,
  getTempBehaviorMetadata,
  getScatterMetadata,
  getGrouppreset,
  getFilterOperator,
  getMetadataEnums,
  getTemplate,
} from '@/api/biapi'
import storGlobal from '@/stores/global'
const globalStore = storGlobal()
const route = useRoute()
const router = useRouter()
const defaultMenus = computed(() => globalStore.defaultMenus)
const basicInfo = computed(() => globalStore.basicInfo)

const system = ref('bi')
const loadLayout = ref(false)
const menus = ref({})
const info = ref(null)

// 获取项目ID
const getProjectID = async () => {
  // if (['me', 'sale'].includes(system.value)) {
  //   //根据mallID 获取项目ID
  //   let mallID = route.query.mallID
  //   let res = await getOrCreateProject(mallID)
  //   return res.data && res.data.id
  // }
  return route.query.projectID
}

const initStart = async () => {
  let systems = ['bi', 'sale', 'me', 'crm']
  if (systems.includes(route.meta.system)) {
    system.value = route.meta.system
  }
  globalStore.setSystem(system.value)

  let projectID = await getProjectID()
  globalStore.setProjectID(projectID)
}
const init = async () => {
  if (!globalStore.projectID) {
    loadLayout.value = true
  } else {
    //获取天和节假日
    // this.getWeatherAndFestivalData()
    if (system.value === 'bi') {
      await commonJs._salejudge(route)
      // setTimeout(() => {
      menus.value['dashboards'] = defaultMenus.value && defaultMenus.value.dashboards
      menus.value['customMenus'] = defaultMenus.value && defaultMenus.value.customMenus
      menus.value['defaultMenus'] = defaultMenus.value && defaultMenus.value.defaultMenus
      if (menus.value.dashboards && menus.value.defaultMenus) {
        globalStore.setMenus(menus.value)
      }
      if (menus.value.defaultMenus && menus.value.defaultMenus.length === 0) {
        //权限 没菜单权限跳转404
        router.push({ path: `${BI_config.dashboardProxy}/404` })
      }
      isloadOK()
      // }, 10)
    }
    getProjectMalls().then((v) => {
      globalStore.setProjectMalls(v.data)
    })
    if (system.value == 'bi') {
      getdashboardmaintInfo().then((v) => {
        globalStore.setMaintInfo(v.data)
      })
    }

    getHomeInfo().then((v) => {
      info.value = v.data
      const projectinfo = (v.data && v.data.project) || ''
      if (!projectinfo) return
      let radioUnit = projectinfo.axisUnit
      globalStore.setBasicInfo(v.data)
      globalStore.setPageunit(radioUnit)

      // this.$pageunit = radioUnit

      let themeColor = projectinfo.theme > 0 ? 'dark' : 'light'
      let mainColor = 'lan'
      switch (projectinfo.mainColor) {
        case 0:
          mainColor = 'lan'
          break
        case 1:
          mainColor = 'cheng'
          break
        case 2:
          mainColor = 'qing'
          break
        case 3:
          mainColor = 'hong'
          break
        case 4:
          mainColor = 'zi'
          break
      }
      // window.document.documentElement.setAttribute('data-theme', themeColor)
      // window.document.documentElement.setAttribute('data-high', mainColor)
      document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-theme', themeColor)
      // document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-theme', 'light')
      document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-high', mainColor)

      // 默认 开启水印
      if (v && !projectinfo.disableWatermark) {
        watermark.set(v.data.user.name, 12, v.data.project.theme)
      }

      isloadOK()
    })
  }
}
const isloadOK = () => {
  if (['crm', 'me', 'sale'].includes(system.value)) {
    loadLayout.value = true
  } else {
    if (menus.value && menus.value.dashboards && menus.value.defaultMenus && info.value) {
      let defaultMenus = menus.value.defaultMenus
      //如果没有数据模板的访问权限，跳转到分析模型
      const dashboard = defaultMenus.find((x) => {
        return x.code == 'dashboard' && x.maintValidate.m == 1
      })
      if (!dashboard) {
        const analysis = defaultMenus.find((x) => {
          return x.code == 'analysis' && x.maintValidate.m == 1
        })
        if (analysis && analysis.children && analysis.children.length > 0) {
          window.location.href = analysis.href
        } else {
          const system = defaultMenus.find((x) => {
            return x.code == 'system' && x.maintValidate.m == 1
          })
          if (system && system.children && system.children.length > 0) {
            window.location.href = system.href
          }
        }
        const ppt = defaultMenus.find((x) => {
          return x.code == 'ppt' && x.maintValidate.m == 1
        })
        if (!analysis && ppt) {
          window.location.href = ppt.href
        }
        return
      }
      if (!route.hash) {
        // const hash = dashboard.href ? dashboard.href.split('#/')[1] : ''
        const dashboardID = route.query.dashboardID || (dashboard.href ? dashboard.href.split('#/')[1] : '')
        router.replace({ path: route.path, query: { dashboardID, ...route.query } })
      }
      loadLayout.value = true
    }
  }
}
const grouppreset = () => {
  getGrouppreset().then((v) => {
    globalStore.setGrouppreset(v.data)
  })
}
const initMetadata = async () => {
  // 使用 localStorage 缓存元数据版本 版本修改会更新 IndexedDB 中的数据
  const metaVersionData: any = await getMetadataVersion()
  const metaVersion = metaVersionData.data
  const sameMetaVersion = localStorage.hasOwnProperty('metaVersion') && localStorage.metaVersion && localStorage.metaVersion === metaVersion
  if (!sameMetaVersion) {
    localStorage.setItem('metaVersion', metaVersion)
    del('behaviorMeta')
    del('attributeMeta')
    del('segmentMeta')
    del('tempBehaviorMeta')
    del('scatterMeta')
  }
  //元数据
  const behaviorMeta = await get('behaviorMeta')
  if (sameMetaVersion && behaviorMeta) {
    globalStore.setBehaviorMeta(behaviorMeta)
  }
  const attributeMeta = await get('attributeMeta')
  if (sameMetaVersion && attributeMeta) {
    globalStore.setAttributeMeta(attributeMeta)
  }
  const segmentMeta = await get('segmentMeta')
  if (sameMetaVersion && segmentMeta) {
    globalStore.setSegmentMeta(segmentMeta)
  }
  const tempBehaviorMeta = await get('tempBehaviorMeta')
  if (sameMetaVersion && tempBehaviorMeta) {
    globalStore.setTempBehaviorMeta(tempBehaviorMeta)
  }
  const scatterMeta = await get('scatterMeta')
  if (sameMetaVersion && scatterMeta) {
    globalStore.setScatterMeta(scatterMeta)
  }

  if (!sameMetaVersion || !behaviorMeta || !attributeMeta || !segmentMeta || !tempBehaviorMeta || !scatterMeta) {
    await Promise.all([getBehaviorMetadata(), getAttributeMetadata(), getSegmentMetadata(), getTempBehaviorMetadata(), getScatterMetadata()]).then(
      (values: any) => {
        const newbehaviorMeta = values[0].data.map((x) => {
          return {
            groupName: x.groupName,
            events: x.events.map((y) => {
              return {
                name: y.name,
                id: y.id,
                code: y.code,
                actors: y.actors,
                detailEventIDs: y.detailEventIDs,
                isRealtime: y.isRealtime,
              }
            }),
          }
        })
        globalStore.setBehaviorMeta(newbehaviorMeta)
        set('behaviorMeta', newbehaviorMeta)
        const newattributeMeta = values[1].data.map((x) => {
          return {
            name: x.name,
            code: x.code,
          }
        })
        set('attributeMeta', newattributeMeta)
        globalStore.setAttributeMeta(newattributeMeta)
        values[2].data.categories = values[2].data.categories.map((x) => {
          return {
            code: x.code,
            name: x.name,
          }
        })
        values[2].data.eventGroups = values[2].data.eventGroups.map((x) => {
          return {
            groupName: x.groupName,
            events: x.events.map((c) => {
              return {
                id: c.id,
                code: c.code,
                name: c.name,
                projectIDs: c.projectIDs,
                isRealtime: c.isRealtime,
              }
            }),
          }
        })
        set('segmentMeta', values[2].data)
        globalStore.setSegmentMeta(values[2].data)
        values[3].data = values[3].data.map((x) => {
          return {
            groupName: x.groupName,
            events: x.events.map((y) => {
              return {
                name: y.name,
                id: y.id,
                code: y.code,
                detailEventIDs: y.detailEventIDs,
                isRealtime: y.isRealtime,
                actors: y.actors,
              }
            }),
          }
        })
        set('tempBehaviorMeta', values[3].data)
        globalStore.setTempBehaviorMeta(values[3].data)
        values[4].data = values[4].data.map((x) => {
          return {
            groupName: x.groupName,
            events: x.events.map((y) => {
              return {
                name: y.name,
                id: y.id,
                code: y.code,
                isRealtime: y.isRealtime,
              }
            }),
          }
        })
        set('scatterMeta', values[4].data)
        globalStore.setScatterMeta(values[4].data)
      },
    )
  }

  Promise.all([getFilterOperator(), getMetadataEnums()]).then((values) => {
    globalStore.setOperators(values[0].data)
    globalStore.setMetaEnums(values[1].data)
  })

  // 实体中文字典
  const entityCategorys = globalStore.attributeMeta.map((x) => {
    return {
      code: x.code,
      name: x.name,
    }
  })
  globalStore.setEntityCategorys(entityCategorys)

  if (globalStore.templateList && !globalStore.templateList.length) {
    getTemplate().then((v) => {
      globalStore.setTemplateList(v.data)
    })
  }
}

onMounted(async () => {
  await initStart()
  await grouppreset()
  await initMetadata()
  await init()

  window.addEventListener(
    'resize',
    () => {
      debounce()
    },
    false,
  )
  const debounce = _.debounce(
    () => {
      if (!basicInfo.value.project.disableWatermark) {
        watermark.set(basicInfo.value.user.name, 12, basicInfo.value.project.theme)
      }
    },
    300,
    {
      trailing: true,
    },
  )
})
</script>
