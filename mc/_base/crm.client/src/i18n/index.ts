import { createI18n } from 'vue-i18n'
import { useStore } from 'vuex'
import enUS from './locales/en-US.json'
import zhCN from './locales/zh-CN.json'
import zhHK from './locales/zh-HK.json'

// element-plus语言包
import enLocale from 'element-plus/es/locale/lang/en'
import zhLocale from 'element-plus/es/locale/lang/zh-cn'
import zhhkLocale from 'element-plus/es/locale/lang/zh-hk'

// import { UpdatemultiLangType } from '@/api/general'

// 支持的语言列表
export const SUPPORTED_LOCALES = ['en-US', 'zh-CN', 'zh-HK']

// 默认语言和回退语言
export const DEFAULT_LOCALE = 'zh-CN'
export const FALLBACK_LOCALE = 'zh-CN'

// 动态导入 temp 目录下的所有 JSON 文件
const tempModules = import.meta.glob('./temp/**/*.json', { eager: true })

// 合并所有临时翻译
const tempTranslations = Object.entries(tempModules).reduce(
  (acc, [_, module]) => {
    if (module.en) acc.en = { ...acc.en, ...module.en }
    if (module.zh) acc.zh = { ...acc.zh, ...module.zh }
    if (module.zh_hk) acc.zh_hk = { ...acc.zh_hk, ...module.zh_hk }
    return acc
  },
  { en: {}, zh: {}, zh_hk: {} }
)

// 站点多语言
const messages = {
  'en-US': { ...enUS, ...tempTranslations.en },
  'zh-CN': { ...zhCN, ...tempTranslations.zh },
  'zh-HK': { ...zhHK, ...tempTranslations.zh_hk },
}

// element-plus多语言
const element_plus_messages = {
  'en-US': enLocale,
  'zh-CN': zhLocale,
  'zh-HK': zhhkLocale,
}

// 验证语言
export const validLocales = (lang: any) => {
  return lang && SUPPORTED_LOCALES.includes(lang)
}

// 获取语言
export const getLocales = () => {
  const storedLang: string | null = localStorage.getItem('language')
  
  // 如果存储的语言是繁体中文，自动更新为简体中文
  if (storedLang === 'zh-HK') {
    localStorage.setItem('language', 'zh-CN')
    return 'zh-CN'
  }
  
  // 如果存储的语言存在且是支持的语言，则返回该语言，否则返回默认语言
  const resultLang = storedLang && validLocales(storedLang) ? storedLang : DEFAULT_LOCALE
  return resultLang
}

export const getLocalesKey = () => {
  const obj: Record<string, string> = {
    'en-US': 'en_US',
    'zh-CN': 'zh_CN',
    'zh-HK': 'zh_HK',
  }
  const currentLocale = getLocales()
  return obj[currentLocale] || obj[DEFAULT_LOCALE]
}

// 创建 VueI18n 实例
const i18n = createI18n({
  legacy: false,
  locale: getLocales(),
  fallbackLocale: FALLBACK_LOCALE,
  messages,
})

// 设置语言
export const $t = i18n.global.t
const multiLangTypeKeys: any = {
  en_US: 'en-US',
  zh_CN: 'zh-CN',
  zh_HK: 'zh-HK',
}
export const setLocales = (lang?: any) => {
  // 如果设置的语言与当前语言不同，则更新服务端语言
  if (getLocales() != lang || !lang) {
    const store = useStore()
    const checkUserID = async () => {
      const userID = store?.state?.user?.userInfo?.ID
      console.log('🌍 [i18n] setLocales - 检查用户ID:', userID)
      if (userID) {
        // 如果没有 cookie 以用户信息里的 MultiLangType 字段为准
        const MultiLangType = store.state.user.userInfo.MultiLangType
        console.log('🌍 [i18n] setLocales - 用户的MultiLangType:', MultiLangType)
        console.log('🌍 [i18n] setLocales - localStorage语言:', localStorage.getItem('language'))
        console.log('🌍 [i18n] setLocales - 传入的lang参数:', lang)
        
        let newLang = lang
        if (!localStorage.getItem('language') && MultiLangType && !lang) {
          // 如果用户的 MultiLangType 是 zh_HK，自动转换为 zh-CN
          const userLang = MultiLangType === 'zh_HK' ? 'zh-CN' : multiLangTypeKeys[MultiLangType]
          console.log('🌍 [i18n] setLocales - 根据用户MultiLangType设置语言:', userLang, '(原值:', MultiLangType, ')')
          newLang = userLang
          // 更新 URL 中的 lang 参数 刷新
          const url = new URL(window.location.href)
          url.searchParams.set('lang', newLang)
          window.history.replaceState({}, '', url.toString())
          location.reload()
        } else if (lang) {
          // 如果指定了语言，更新URL参数
          const url = new URL(window.location.href)
          url.searchParams.set('lang', lang)
          window.history.replaceState({}, '', url.toString())
        } else {
          console.log('🌍 [i18n] setLocales - 使用默认语言或现有语言:', DEFAULT_LOCALE)
          newLang = newLang || DEFAULT_LOCALE
        }
        
        console.log('🌍 [i18n] setLocales - 最终设置的语言:', newLang)
        i18n.global.locale.value = newLang
        localStorage.setItem('language', newLang)
        console.log('🌍 [i18n] setLocales - 已更新i18n和localStorage')
        // await UpdatemultiLangType({ multiLangType: getLocalesKey() })
      } else {
        setTimeout(checkUserID, 500)
      }
    }
    checkUserID()
  }
}

// 获取翻译名称
export const $getI18n = (target: any) => {
  return (target && target[getLocalesKey()]) || ''
}

export const elementI18n = element_plus_messages

export default i18n