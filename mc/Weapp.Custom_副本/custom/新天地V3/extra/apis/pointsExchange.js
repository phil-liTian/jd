import instance from './instance'

const baseUrl = 'api/customv3/XTD/'
const baseOptions = [false, 'MallID']

/**
 * 住宅积分转化-积分兑换规则查询
 * https://yapi.mallcoo.cn/project/411/interface/api/120520
 * 入参: { MallID }
 * 返回: res.d.data: { destPoints, destType, exchangeRules, maxPointsPre, minExUnit, minPointsPre, originPoints, originType, remainPoint }
 */
export const getExchangeRule = data => instance(`${baseUrl}exChangeRule`, data, ...baseOptions)

/**
 * 住宅积分转化-积分兑换
 * https://yapi.mallcoo.cn/project/411/interface/api/120511
 * 入参: { MallID, bonus }
 * 返回: res.d.data: boolean
 */
export const doExchange = data => instance(`${baseUrl}doExChange`, data, ...baseOptions)

/**
 * 住宅积分转化-当前用户兑换记录分页查询
 * https://yapi.mallcoo.cn/project/411/interface/api/120529
 * 入参: { MallID, pageIndex, pageSize, prePageIndex, lastId }
 * 返回: res.d.data: { data: [...], pageIndex, pageSize, totalCount }
 */
export const getExchangeRecordList = data => instance(`${baseUrl}exchangeRecordList`, data, ...baseOptions)
