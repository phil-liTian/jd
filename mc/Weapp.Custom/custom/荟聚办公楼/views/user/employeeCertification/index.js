import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { applyHJEmployee, hJOfficeConfigList, applyHJEmployeeResult } from '../../../extra/apis/employeeCertification'
import { getUserAndMallCard } from '../../../extra/apis/common'
import { getPageUrl, goBack } from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([{
      pre: 'custom',
      next: 'certificationResult',
      name: 'certificationResult',
    }]),
    ...(function () {
      return {
        subscribeMessageConfig: [
          {
            msgkey: 10009,
            template: null,
          },
        ],
        loading: 0,
        canSubmit: false,
        /* 0input 1  */
        configs: [
          {
            label: '办公楼名称',
            key: 'office',
            isRequire: true,
            placeholder: '请选择您所在的办公楼名称',
            subTitle: '选择您所在的办公楼',
            type: 1,
          },
          {
            label: '公司名称',
            isRequire: true,
            key: 'company',
            type: 0,
          },
          {
            label: '姓名',
            key: 'userName',
            isRequire: true,
            type: 0,
          },
          {
            label: '性别',
            key: 'gender',
            isRequire: true,
            placeholder: '请选择您的性别',
            type: 1,
            options: [
              {label: '男', value: '男'},
              {label: '女', value: '女'},
            ],
          },

          {
            label: '企业邮箱',
            key: 'email',
            type: 0,
            check (value) {
              return !value || common.isEmail(value || '')
            },
          },
        ],
        form: {
          office: '',
        },
      }
    }()),
  },
  getStatus () {
    applyHJEmployeeResult().then(res => {
      if (res.bizCode !== 1 || !res?.data?.id) {
        this.setData({
          loading: 1,
          canSubmit: true,
        })
        return
      }
      const { status } = res.data
      this.setData({
        detail: res.data,
      })
      const { company, office, email, userName,gender } = res.data
      this.setData({
        loading: !status && status !== 0 ? 1 : 2,
        form: {
          company: company || '',
          office: office || '',
          email: email || '',
          userName: userName || '',
          gender: gender || '',
        },
      })
    })
  },
  onLoad () {
    this.getConfig()
    this.getStatus()
  },
  autologinCallback () {
    if (!common.isLogin()) {
      return
    }
    getUserAndMallCard().then((res) => {
      if (!res) {
        return
      }
      this.setData({
        mobile: res.d.Mobile,
      })
    })
  },

  getConfig () {
    return hJOfficeConfigList().then(res => {
      if (res.bizCode !== 1) {
        return
      }
      const index = this.data.configs.findIndex(n => n.key === 'office')
      this.setData({
        [`configs[${index}].options`]: res.data?.map(n => ({
          label: n,
          value: n,
        })),
      })
    })
  },
  inputHandler ({ detail: { value }, currentTarget: { dataset: { name } } }) {
    this.setData({
      [`form.${name}`]: value,
    })
  },
  beforeSubmit () {
    const { configs, form } = this.data
    return configs.every(n => {
      const placeholder = n.placeholder || `请${n.type === 0 ? '输入' : '选择'}您的${n.label}`
      if (n.isRequire && !form[n.key]) {
        common.showToast(placeholder)
        return false
      }
      if (n.check && !n.check(form[n.key])) {
        common.showToast(`请${n.type === 0 ? '输入' : '选择'}正确的${n.label}`)
        return false
      }
      return true
    })

  },
  submit () {
    if (!this.beforeSubmit()) {
      return
    }
    this.requestSubscribeMessageByMsgkey(10009)
    const { form, mobile } = this.data
    applyHJEmployee({
      ...form,
      mobile: mobile,
    }).then(res => {
      if (res.bizCode !== 1) {
        return
      }
      this.setData({
        loading: 2,
        detail: {
          status: 0,
        },
      })
    })
  },
  goBack () {
    goBack()
  },
  reCertification () {
    this.setData({
      loading: 1,
      canSubmit: true,
    })
  },
}))
