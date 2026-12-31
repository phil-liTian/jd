const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const { getUserAndMallCard } = require('../../extra/apis/common.js')

/**
 * 外部 App 中转页（蔚来 / 乐道）
 *
 * 入口约定：
 *   - 蔚来：/newPackage/weilai/index            （无参数，已联调，保持向后兼容）
 *   - 乐道：/newPackage/weilai/index?brand=ledao （带 brand=ledao 区分）
 *
 * 配置模板：
 *   - 蔚来：templateName = '蔚来app中转'
 *   - 乐道：templateName = '乐道app中转'
 *
 * 模板数据结构（线上真实返回）：
 *   data[0] = {
 *     name: '模块1',
 *     elementList: [{
 *       name: '12799',                  // 元素名 = MallID，用于按商场过滤
 *       property: {
 *         module1ele1: { name: '会员',   type: 1, value: '2' },
 *         module1ele0: { name: '非会员', type: 1, value: 'https://...' }
 *       }
 *     }]
 *   }
 */

// 品牌 -> 模板名 映射
const BRAND_TEMPLATE_MAP = {
  weilai: '蔚来app中转',
  ledao: '乐道app中转',
}

// 默认品牌（无参数时保持蔚来，保证已联调的蔚来入口不受影响）
const DEFAULT_BRAND = 'weilai'

Page(
  master.build({
    data: {
      mallId: getApp().globalData.mallId,
    },

    onLoad: function (options = {}) {
      // brand 缺省 = 蔚来；brand=ledao = 乐道
      const brand = (options.brand || DEFAULT_BRAND).toLowerCase()
      this._brand = BRAND_TEMPLATE_MAP[brand] ? brand : DEFAULT_BRAND
      this._redirect()
    },

    /**
     * 中转主流程
     * 1. 判断当前用户是否为会员
     * 2. 拉取对应品牌的模板配置，并按当前 mallId 过滤元素
     * 3. 根据会员判断结果跳转到对应链接
     */
    async _redirect () {
      const isMember = await this._isMember()
      const link = await this._getJumpLink(isMember)
      if (link) {
        common.goRoutePage(link, 'redirectTo')
      } else {
        wx.showToast({
          title: '跳转链接配置异常',
          icon: 'none',
          duration: 2000,
        })
      }
    },

    /**
     * 判断当前用户是否为会员
     * 参考活动模块「参加活动」的会员依赖接口：GetUserAndMallCard
     * SyncState == 2 表示已是会员（已开卡同步成功），其余状态视为非会员
     * @returns {Promise<boolean>} true 表示已是会员
     */
    async _isMember () {
      if (!common.isLogin()) {
        return false
      }
      try {
        const res = await getUserAndMallCard({ MallId: getApp().globalData.mallId })
        return !!(res.d && res.d.SyncState === 2)
      } catch (e) {
        console.error('获取会员信息失败', e)
        return false
      }
    },

    /**
     * 拉取品牌对应模板配置
     * API 请求 MallID 固定写死为 12799（服务端只返 12799 的模板数据）
     * 内部 elementList 仍按当前小程序的 mallId 精确匹配取链接
     * @param {boolean} isMember 是否会员
     * @returns {Promise<string>} 跳转链接
     */
    _getJumpLink (isMember) {
      const templateName = BRAND_TEMPLATE_MAP[this._brand]
      const targetName = isMember ? '会员' : '非会员'
      const currentMallId = String(getApp().globalData.mallId || '')
      const domain = getApp().globalData.domain

      return new Promise(resolve => {
        common.invokeAPI(
          `${domain}api/customv3/CustomPage/getModulsByName`,
          {
            // MallID 写死为 12799，服务端会返回该模板下所有商场的配置
            MallID: 12799,
            templateName,
          },
          {
            successCallback: res => {
              try {
                const dataList = (res && res.d && res.d.data) || []
                let link = ''

                dataList.forEach(module => {
                  if (link) {
                    return
                  }
                  const elementList = module.elementList || []
                  // 使用当前小程序的 mallId 来匹配对应商场的配置
                  const matched = elementList.find(
                    ele => String(ele && ele.name) === currentMallId,
                  )
                  if (matched) {
                    link = this._extractLink(matched.property, targetName)
                  }
                })

                resolve(link)
              } catch (e) {
                console.error('解析模板配置失败', e)
                resolve('')
              }
            },
            errorCallback: err => {
              console.error('拉取模板配置失败', err)
              resolve('')
            },
          },
        )
      })
    },

    /**
     * 从 property 对象中按 name 匹配提取跳转链接 value
     * property 结构形如 { module1ele1: { name: '会员', type, value } }，key 名不固定
     * @param {object} property elementList 元素的 property
     * @param {string} targetName '会员' 或 '非会员'
     */
    _extractLink (property, targetName) {
      if (!property) {
        return ''
      }
      const keys = Object.keys(property)
      for (const key of keys) {
        const item = property[key]
        if (item && typeof item === 'object' && item.name === targetName && item.value) {
          return item.value
        }
      }
      return ''
    },
  }),
)