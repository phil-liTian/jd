import instance from '../instance'
import {ApiFunction} from '../../../../../@types/api'
export const getMallCard: ApiFunction<{ISRealBonus?: boolean}, {
  Bonus: number,
}> = (data) => instance('api/user/user/GetMallCard',data)
