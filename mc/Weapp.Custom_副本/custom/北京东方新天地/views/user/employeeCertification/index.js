import master from '../../../utils/app/master'
import common from '../../../utils/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import { postAudit,  getUserAuditInfo } from '../../../extra/apis/employeeCertification'
import { getUserAndMallCard, getMallExtentionConfig } from '../../../extra/apis/common'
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
        loading: 2,
        canSubmit: false,
        /* 0input 1  */
        configs: [
          {
            label: '企业名称',
            key: 'company',
            type: 1,
          },
          {
            label: '企业邮箱',
            key: 'email',
            isRequire: true,
            type: 0,
            check (value) {
              return !!value && common.isEmail(value) && value.endsWith(this.data?.currentCompany?.emailSuffix)
            },
          },
        ],
        form: {
          office: 'a',
        },
      }
    }()),
  },
  getStatus () {
    getUserAuditInfo().then(res => {
      if (!res.d) {
        this.setData({
          loading: 1,
          canSubmit: true,
        })
        return
      }
      const { auditStatus } = res.d
      const { company: companyId, mobile, email } = res.d
      this.setData({
        detail: res.d,
        loading: !auditStatus && auditStatus !== 0 ? 1 : 2,
        form: {
          company: companyId || '',
          mobile: mobile || '',
          email: email || '',
        },
      })
    })
  },
  onLoad () {
    this.getConfig()
    this.getStatus()
    this.getMallExtentionConfig()
  },
  getMallExtentionConfig () {
    getMallExtentionConfig({
      ConfigKey: 'employeeCertificationProtocol',
    }).then(res => {
      if(res.m === 1) {
        this.setData({
          protocolSrc: res.d.ConfigValue,
        })
      }
    })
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
    getDataByTemplate('employeeCertification', 'agreementConfig', []).then(res => {
      this.setData({
        agreementConfigs: res?.list?.[0],
      })
    })
    getDataByTemplate('employeeCertification', 'baseConfig', ['bg']).then(res => {
      this.setData({
        bg: common.formatImgUrl(res.list?.[0]?.bg, null, null, 1, 100, '_raw'),
      })
    })
  },

  inputHandler ({ detail: { value }, currentTarget: { dataset: { name } } }) {
    if(name === 'company') {
      this.data.currentCompany = value
    }
    this.setData({
      [`form.${name}`]: value,
    })
  },
  agreementChange () {
    this.setData({
      isChecked: !this.data.isChecked,
    })
  },
  beforeSubmit () {
    const { configs, form, isChecked} = this.data
    if(!isChecked) {
      common.showToast(`请先阅读并同意《${this.data.agreementConfigs?.name}》`)
      return
    }
    return configs.every(n => {
      const placeholder = n.placeholder || `请${n.type === 0 ? '输入' : '选择'}您的${n.label}`
      if (n.isRequire && !form[n.key]) {
        common.showToast(placeholder)
        return false
      }
      if (n.check && !n.check.call(this, form[n.key])) {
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
    const {form: {  email, company }, mobile} = this.data
    postAudit({
      Mobile: mobile,
      CompanyId: company.id,
      Email: email,
    }).then(res => {
      if (res.m !== 1) {
        return
      }
      this.setData({
        loading: 2,
        detail: {
          auditStatus: 0,
          ...(res.d || {}),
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
