import { request } from '@/utils/request'

//规则引擎列表
export function GetRuleEngineList(data) {
  return request({
    url: '/Lottery/V1/RuleEngine/GetRuleEngineList',
    data,
  })
}







