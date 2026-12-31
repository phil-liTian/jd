import _ from 'lodash'
// 表单校验规则
const formRule = {
  asd(){},
  empty(rule: any, value: any, callback: any)  {
  if (value === '') {
    callback(new Error('不能为空'))
  } else {
    // if (ruleForm.checkPass !== '') {
    //   if (!ruleFormRef.value) return
    //   ruleFormRef.value.validateField('checkPass', () => null)
    // }
    callback()
  }
}
}

export default formRule
