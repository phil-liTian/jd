import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {modifyPassword} from '../../../extra/apis/user'

Page(master.build({
  inputHandler ({detail: {value}, currentTarget: {dataset: {name}}}) {
    this.setData({
      [name]: value,
    })
  },
  confirmHandler () {
    const {new1, new2, old} = this.data
    if(new1 !== new2) {
      common.showToast('两次输入的密码不一致')
      return
    }
    modifyPassword({
      OldPassword: old,
      NewPassword: new1,
    }).then(() => {
      common.showToast('修改成功')
    })

  },
}))
