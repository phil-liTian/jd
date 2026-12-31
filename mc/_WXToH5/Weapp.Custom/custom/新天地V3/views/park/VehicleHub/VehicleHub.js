const master = require('../../../utils/app/master.js')

Page(
  master.build({
    data: {
      tabs: [
        { code: 'manage', name: '车辆管理' },
        { code: 'record', name: '缴费记录' },
      ],
      activeTab: 'manage',
      pid: 0,
      config: {
        pid: 0,
        mCOpendID: '',
        mFWS: '',
        mFwsName: '',
        mFwsExp: '',
      },
      tabNavStyle: '',
      currentPageLoad: false,
      headTitle: '车辆管理',
    },
    onLoad (options) {
      this.setData(
        {
          pid: options.pid ? +options.pid : 0,
          activeTab: options.tab || 'manage',
          tabNavStyle: `top: ${getApp().globalData.statusBarHeight + 44}px;`,
          config: {
            pid: options.pid ? +options.pid : 0,
            mCOpendID: options.mCOpendID || '',
            mDomain: this.data.mDomain,
            mFWS: this.data.mFWS || '',
            mFwsName: this.data.mFwsName || '',
            mFwsExp: this.data.mFwsExp || '',
            env: this.data.env,
          },
        },
        () => {
          this.setData({
            currentPageLoad: true,
          })
        }
      )
    },
    onTabChange (e) {
      const { code, name } = e.currentTarget.dataset
      this.setData({ activeTab: code, headTitle: name })
    },
  })
)
