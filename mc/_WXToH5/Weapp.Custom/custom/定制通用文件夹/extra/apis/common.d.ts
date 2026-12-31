import { ApiFunction } from '../../../../@types/api'

/**
 * 用户和商场卡片信息类型
 */
export interface UserAndMallCard {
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
  IsHasSpecialField: boolean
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

/**
 * 模块数据类型
 */
export interface ModulsData {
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

/**
 * 焦点图片数据类型
 */
export type FocusPhotosData = {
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

/**
 * 获取商场扩展配置
 */
export declare const getMallExtentionConfig: ApiFunction<{ ConfigKey: string }, { ConfigValue: string }>

/**
 * 获取用户和商场卡片信息
 */
export declare const getUserAndMallCard: ApiFunction<{ noShowLoading?: boolean }, UserAndMallCard>

/**
 * 获取用户和商场卡片信息 (版本2)
 */
export declare const getUserAndMallCard2: ApiFunction<{ noShowLoading?: boolean }, UserAndMallCard>

/**
 * 获取焦点图片
 */
export declare const getFocusPhotos: ApiFunction<{ Code: string }, FocusPhotosData>

/**
 * 根据名称获取模块
 */
export declare const getModulesByName: ApiFunction<{ templateName?: string; configNo?: string }, ModulsData>