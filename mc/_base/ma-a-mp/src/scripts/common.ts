import useGlobalStore from '@/stores/global'
import uuid from '@/utils/uuid'
import imgUtil from '@/utils/img'
import config from '@/utils/config'
import Cookies from 'js-cookie'
import checkPermissionXK from '@/utils/permission_xk'

// 全局方法
const commonJS = {
  // 尺寸转换
  getfilesize(size: number) {
    if (!size) return 0
    const num = 1024.0 //byte
    if (size < num) return size + ' B'
    if (size < Math.pow(num, 2)) return (size / num).toFixed(2) + ' KB'
    if (size < Math.pow(num, 3)) return (size / Math.pow(num, 2)).toFixed(2) + ' M'
    if (size < Math.pow(num, 4)) return (size / Math.pow(num, 3)).toFixed(2) + ' G'
    return (size / Math.pow(num, 4)).toFixed(2) + ' T'
  },
  // 区分设备类型
  isMobile() {
    const mediaQuery = window.matchMedia('(max-width: 768px)')
    return mediaQuery.matches
  },
  // 生成不重复的guid
  async getUuid(arr = [], length = 6) {
    const guid = uuid.getUuid(length)
    if (!arr.includes(guid)) {
      return guid
    } else {
      return commonJS.getUuid(arr, length)
    }
  },
  ...imgUtil,
  getDownLoadUrl(mgroupID = 0, mallId = 0) {
    const globalStore = useGlobalStore()
    const { isGroupProject, mallID, baseInfo } = globalStore
    if (isGroupProject || mgroupID) {
      return `${config.local}/a/home/export/list?mgroupID=${mgroupID || baseInfo?.project?.groupMallID}`
    } else {
      return `${config.local}/a/home/export/mlist?mallID=${mallId || mallID}&groupID=6`
    }
  },
  getPlanType(scene: any = '') {
    const defaultType = [
      {
        label: '事件触发',
        desc: '自动实时营销',
        value: 2,
      },
      {
        label: '单次执行',
        desc: '主动营销',
        value: 1,
      },
      {
        label: '周期执行',
        desc: '自动定时',
        value: 3,
      },
    ]

    // 如果来自插件，直接返回
    if (scene === 1) {
      return {
        defaultType,
        defaultType_xk: defaultType,
      }
    }

    let defaultType_xk: any = []

    if (
      checkPermissionXK('YYsjims_All') ||
      checkPermissionXK(['YYSJims_Automation', 'XTSJims']) ||
      checkPermissionXK(['YYSJims_Automation', 'YYSJims_Consumption', 'XTSJims'])
    ) {
      defaultType_xk = defaultType
    } else if (checkPermissionXK(['YYSJims_Consumption', 'XTSJims'])) {
      defaultType_xk = defaultType.filter((item) => item.value === 2 || item.value === 1)
    } else if (checkPermissionXK('YYSJims_Automation')) {
      defaultType_xk = defaultType.filter((item) => item.value === 2 || item.value === 3)
    } else if (checkPermissionXK('YYSJims_Consumption')) {
      defaultType_xk = defaultType.filter((item) => item.value === 2)
    } else if (checkPermissionXK('XTSJims')) {
      defaultType_xk = defaultType.filter((item) => item.value === 1)
    } else {
      defaultType_xk = []
    }

    return {
      defaultType,
      defaultType_xk,
    }
  },
  getLocalData(key) {
    if (window.localStorage) {
      return window.localStorage.getItem(key)
    } else {
      return Cookies.get(key)
    }
  },
  setLocalData(key, value) {
    if (window.localStorage) {
      window.localStorage.setItem(key, value)
    } else {
      Cookies.set(key, value, { expires: 365 * 100, domain: config.cookie }) // 浏览器实际只能存400天
    }
  },
  // 本地定制标签
  getCustomTag() {
    // 定制标签链接1
    function getCustomTagUrl1(projectId: any) {
      return config.bi_spl_analysis ? `${config.bi_spl_analysis}/tag/list/${projectId}/Custom` : ''
    }
    // 定制标签链接2
    function getCustomTagUrl2(projectId: any) {
      return config.bi_shshkpmall ? `${config.bi_shshkpmall}/v2/analysis/tag/list/${projectId}/Custom` : ''
    }
    // 定制标签链接3
    function getCustomTagUrl3(projectId: any) {
      return config.bi_parccentral ? `${config.bi_parccentral}/v2/analysis/tag/list/${projectId}/Custom` : ''
    }

    // 定制项目1
    const customProject1 = [
      {
        projectID: 310,
        url: getCustomTagUrl1(101),
      },
      {
        projectID: 1199,
        url: getCustomTagUrl1(106),
      },
      {
        projectID: 1259,
        url: getCustomTagUrl1(115),
      },
      {
        projectID: 1260,
        url: getCustomTagUrl1(117),
      },
    ]
    // 定制项目2
    const customProject2 = [
      {
        projectID: 68,
        url: getCustomTagUrl2(101),
      },
      {
        projectID: 821,
        url: getCustomTagUrl2(102),
      },
      {
        projectID: 234,
        url: getCustomTagUrl2(103),
      },
      {
        projectID: 1201,
        url: getCustomTagUrl2(104),
      },
      {
        projectID: 1187,
        url: getCustomTagUrl2(105),
      },
      {
        projectID: 2003,
        url: getCustomTagUrl2(107),
      },
    ]
    // 定制项目3
    const customProject3 = [
      {
        projectID: 1019,
        url: getCustomTagUrl3(101),
      },
      {
        projectID: 1028,
        url: getCustomTagUrl3(102),
      },
      {
        projectID: 1521,
        url: getCustomTagUrl3(105),
      },
    ]
    return [...customProject1, ...customProject2, ...customProject3]
  },
  getTagUrl(id: any) {
    // 标准标签链接
    function getStandardTagUrl(projectId: any) {
      return `${config.bi}/v2/analysis/tag/list/${projectId}/Custom`
    }
    const customProjects = commonJS.getCustomTag()
    const targetProject = customProjects.find((item) => item.projectID == id)
    if (targetProject?.url) {
      return targetProject.url
    } else {
      return getStandardTagUrl(id)
    }
  },
}

export default commonJS
