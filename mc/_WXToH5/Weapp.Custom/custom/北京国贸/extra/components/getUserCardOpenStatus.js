import {getMallCard, getUserInfo, getMemberByCardNo2} from '../apis/user'
import {thousandSeparator} from '../extraUtils/extraUtils'
export default function getUserAndMallCard () {
  Promise.all([getMallCard({
    ISRealBonus: true,
  }),getUserInfo(), getMemberByCardNo2()]).then(([res1,res3, res4]) => {
    if ( res1.d && res3.d) {
      const {Bonus,UserName, ...rest} = res1.d
      const {Gender, ...rest3} = res3.d
      const {RewardBonus,SaleBonus} = res4.d.data
      this.setData({
        errorMsg: res1.e,
        getUserInfoStatus: true,
        userInfo: {
          ...rest3,
          ...rest,
          RewardBonus: thousandSeparator(RewardBonus),
          SaleBonus: thousandSeparator(SaleBonus),
          Bonus: thousandSeparator(Bonus),
          UserName,
          GenderName: Gender === 1 ? '先生' : Gender === 2 ? '女士' : '',
        },
      })
    }
  }).catch(res => {
    console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
  })
}
