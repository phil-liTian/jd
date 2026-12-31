import master from '../../../utils/app/master'
import {queryCardBalance} from '../../../extra/apis/user'
Page(master.build({
  inputHandler ({detail: {value}, currentTarget: {dataset: {name}}}) {
    this.setData({
      [name]: value,
    })
  },
  confirmHandler () {
    const {cardNo} = this.data
    queryCardBalance({
      CardCode: cardNo,
    }).then(res => {
      this.setData({
        amount: res.d.data,
      })
    })
  },
}))
