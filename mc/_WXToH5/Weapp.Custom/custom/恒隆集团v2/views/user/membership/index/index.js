const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common')
const { getUserInfo } = require('../../../../extra/apis/user.js')
const api = require('../../../../utils/config/api')
Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      btnName: '确认调整',
      currentData: {
        name: '',
      },
      mallList: [],
      currentMallName: '',
      sourceMallId: '',
    },
    async onLoad () {
      this.computedBottom()
      await this.getMallList()
      this.init()
    },
    async init () {
      try {
        await common.invokeAPI(
          `${getApp().globalData.domain}api/user/user/GetMallCard`,
          { MallID: getApp().globalData.mallId,ISRealBonus: true }
        )
        const res = await common.invokeAPI(
          `${getApp().globalData.domain}api/user/user/getuserinfo`,
          {
            MallID: getApp().globalData.mallId,
          })

        if (res.m === 1) {
          const { Remark20 } = res.d
          if (Remark20) {
            const currentMallName =
              this.data.mallList?.find(i => i.mallID == Remark20)
                ?.mallName || ''
            const sourceMallId = Remark20
            this.setData({ currentMallName, sourceMallId,mallList:this.data.mallList.filter(i=>i.mallID != sourceMallId) })
          }
        }
      } catch (e) {
        common.showToast(e)
      }
    },
    computedBottom () {
      const systemInfo = wx.getSystemInfoSync()
      const safeArea = systemInfo.safeArea
      const screenHeight = systemInfo.screenHeight
      const bottomSafeArea = screenHeight - safeArea.bottom
      this.setData({
        safeAreaBottom: bottomSafeArea,
      })
    },
    toHistory () {
      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/user/${mallId}/historyUpdate`
      common.goRoutePage(url)
    },
    // computedStatus(status) {
    //   // 0 未更改  1 审批中 2已驳回 3已完成
    //   let str = ""
    //   if (status === 0) {
    //     str = "未更改"
    //   } else if (status === 1) {
    //     str = "审批中"
    //   } else if (status === 2) {
    //     str = "已驳回"
    //   }
    //   this.setData({
    //     btnName: str,
    //   })
    // },
    pickerChange (e) {
      const { value } = e.detail
      const currentData = this.data.mallList[value]
      this.setData({
        currentData,
      })
    },
    //查询会籍下拉
    async getMallList () {
      const { domain, mallId } = getApp().globalData
      const { m, d } = await common.invokeAPI(
        `${domain}api/customv3/HL/GetMallList`,
        {
          MallID: mallId,
        }
      )
      if (m === 1) {
        let { data } = d
        this.setData({
          mallList: data,
        })
      }
    },
    //提交
    onSubmit () {
      const { mallID, mallCode, mallName } = this.data.currentData
      if (!mallName) {
        return
      }
      if (this.data.currentMallName === mallName)
        return common.showToast('修改会籍与当前会籍重复')
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/HL/ApplyMembershipChange  `,
        {
          targetMallId: mallID,
          targetMallCode: mallCode,
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d.bizCode === 1) {
              const { domain, mallId } = getApp().globalData
              const url = `${domain}a/user/${mallId}/historyUpdate`
              getApp().globalData.mainMall = {}
              common.goRoutePage(url, 'redirectTo')
            } else {
              common.showToast(res.d.msg)
            }
          },
          errorCallback: res => {
            common.showToast(res.e)
          },
        }
      )
    },
  })
)
