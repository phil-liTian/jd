import instance from './instance'
import { ApiFunction } from '../../../../@types/api'
import { customV3BaseUrl,customV3Options }  from './apiConfig'

type UserAndMallCard = {
  Avatar: string
  BarCode: string
  Bonus: number
  CardDegreedeBonus: number
  CardNo: string
  CardPhoto: string
  CardTitle: string
  CardTitleUP: string
  CardUseDesc: string
  IsBindCard: boolean
  IsCardAutoUpgrade: boolean
  IsChangeMallCard: boolean
  IsHasPwd: boolean
  IsNeedChooseCard: boolean
  IsNotFillFieldForReCreateMallCard: boolean
  IsOpenCard: boolean
  IsThirdCRM: boolean
  IsUnbindMallCard: boolean
  Mobile: string
  NickName: string
  QrCode: string
  SyncErrCode: number
  SyncMsg?: string
  SyncState: number
  TotalBonus: number
  TotalConsume: number
  UpdateBonus: number
}

type ModulsData = {
  moduleId: string
  name: string
  elementLis: {
    name: string
    weight: number
    show: boolean
    property: {
      [K: string]: {
        name: string
        type: number
        value: string | number
        expand: []
        linkConfig?: {
          url: string
          miniprogram?: {
            appID: string
            extraData: string
            path: string
          }
        }
      }
    }
  }[]
}

type FocusPhotosData = {
  ID: number
  MallID: number
  Rank: number
  Status: number
  Title: string
  Photo: string
  Url: string
  Remark: string
  FuncCode: string
  FuncName: string
  IsDel: boolean
}[]

const uris = {
  getMallExtentionConfig: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
  getUserAndMallCard: 'api/user/user/GetUserAndMallCard',
  getFocusPhotos: 'api/custom/YDYun/GetFocusPhotos',
  getModulsByName: 'api/customv3/CustomPage/getModulsByName',
}

/**
 * @describe: 通过后台配置的key获取配置 http://custom.mp-t.mallcoo.cn/MallExtentionConfig/Edit?mallID=10653
 * @user: holmes
 * @date: 2021/9/18
 * @params:
 * @return:
 */

export const getMallExtentionConfig: ApiFunction<{ ConfigKey: string }, { ConfigValue: string }> = data => {
  return instance(uris.getMallExtentionConfig, data, true)
}

/**
 * @describe: 获取user信息
 * @user: holmes
 * @date: 2021/12/7
 * @params:
 * @return:
 */
export const getUserAndMallCard: ApiFunction<never, UserAndMallCard> = data => instance(uris.getUserAndMallCard, data)
/**
 * @describe: 获取定制功能轮播图管理
 * @user: holmes
 * @date: 2022/6/8
 * @params:
 * @return:
 */
export const getFocusPhotos: ApiFunction<
  {
    Code: string
  },
  FocusPhotosData
> = function (data) {
  return instance(uris.getFocusPhotos, data, true, { mallIdKey: 'MallID' })
}
/**
 * @describe:
 * @user: holmes 自定义素材
 * @date: 2022/11/14
 * @return:
 * @param { Object } data
 */
export const getModulesByName = (data) => instance(uris.getModulsByName, data, true, { mallIdKey: 'MallID', isSavePromise: true, apiName: `getModulesByName_${data.templateName}_${data.configNo}` })

type MallConfig = {
  Location: {
    longitude: number
    latitude: number
  }
}

export const getCustomConfig = (data, config = {}) => instance(`${customV3BaseUrl}/CustomPage/getConfig`, data, true, {
  ...customV3Options,
  isSavePromise: true,
  apiName: `getModulesByName_${data.key}`,
  ...config,
})

export const getMall: ApiFunction<{}, MallConfig> = data => instance('/api/home/Mall/Get', data, false, { mallIdKey: 'ID' })
