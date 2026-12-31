import md5 from '@/libs/utils/extra_library/md5.min.js'

const myMixin = {
  data() {
    return {
      invoiceData: {
        mallids_SLT: [],
        url_SLT: '',
        mallids_TAYG: [],
        url_TAYG: '',
        mallids_HJ: [],
        url_HJ: '',
        mallids_DNYYGC: [],
        url_DNYYGC: '',
        mallids_SHHL: [],
        url_SHHL: '',
        mallids_LH: [],
        url_LH: '',
        IsSupportInvioce: false,
        InvioceUrl: '',
      },
    }
  },
  computed: {
    canOpenInvoice() {
      return this.orderInfo && +this.orderInfo.OrderPrice > 0 && this.orderInfo.ParkOrderStatus == 3 && ['线上缴费', '无感停车'].includes(this.orderInfo.PayChannel)
    },
  },
  methods: {
    openInvoice() {
      if (this.canOpenInvoice) {
        if (this.invoiceData.mallids_SHHL.indexOf(+this.mid) > -1) {
          this.shhlInit()
        } else if (this.invoiceData.mallids_TAYG.indexOf(+this.mid) > -1) {
          this.taygInit()
        } else if (this.invoiceData.mallids_SLT.indexOf(+this.mid) > -1) {
          this.sltInit()
        } else if (this.invoiceData.mallids_HJ.indexOf(+this.mid) > -1) {
          this.hjInit()
        } else if (this.invoiceData.mallids_LH.indexOf(+this.mid) > -1) {
          this.lhInit()
        } else if (this.invoiceData.IsSupportInvioce && this.invoiceData.InvioceUrl !== '') {
          this.$common.goRoutePage({ url: this.invoiceData.InvioceUrl })
        } else {
          this.gotoInvoiceCenter()
        }
      } else {
        this.$common.showToast('暂不支持开票')
      }
    },
    async getInvoiceSetting() {
      const invoiceData = {}

      if (this.domain.indexOf('m-t') === -1) {
        // 正式环境
        // #ifdef H5
        invoiceData.mallids_HJ = [10228, 10229]
        invoiceData.mallids_LH = [10534, 10548]
        invoiceData.mallids_DNYYGC = [10045, 10046]
        invoiceData.mallids_SHHL = [10208]
        // #endif
        invoiceData.mallids_SLT = [11124, 11125]
        invoiceData.mallids_TAYG = [11108]
      } else {
        // 测试环境
        // #ifdef H5
        invoiceData.mallids_HJ = [10296]
        invoiceData.mallids_LH = [10008]
        invoiceData.mallids_DNYYGC = [10307]
        invoiceData.mallids_SHHL = [10069]
        // #endif
        invoiceData.mallids_SLT = [10276]
        invoiceData.mallids_TAYG = [10010]
      }

      // #ifdef H5
      invoiceData.url_HJ = `http://einvwx.livat.cn:21433/Invoice_Request.aspx`
      invoiceData.url_LH = this.domain.indexOf('m-t') > -1 ? 'https://evaluationtest.longfor.com/h5.html' : 'https://c2evaluation.longfor.com/h5.html'
      invoiceData.url_DNYYGC = `a/parking/${this.mid}/Invoice/GetKPUrl`
      invoiceData.url_SHHL = `${this.domain}a/parking/${this.mid}`
      // #endif
      invoiceData.url_SLT = this.platform === 'h5' ? `https://yun.cstparking.com/tgls/Home/WOA` : `https://yun-cstparking-com.mallcoo.co/tgls/Home/WOA`
      invoiceData.url_TAYG = `${this.domain}a/custom/${this.mid}/InvoiceOver/Invoice/`

      // 获取定制发票配置
      if (this.canOpenInvoice) {
        if (
          invoiceData.mallids_SLT.indexOf(+this.mid) > -1 ||
          invoiceData.mallids_TAYG.indexOf(+this.mid) > -1 ||
          invoiceData.mallids_HJ.indexOf(+this.mid) > -1 ||
          invoiceData.mallids_SHHL.indexOf(+this.mid) > -1 ||
          invoiceData.mallids_LH.indexOf(+this.mid) > -1
        ) {
          this.invoiceShow = true
          this.invoiceData = { ...this.invoiceData, ...invoiceData }
        } else if (invoiceData.mallids_DNYYGC.indexOf(+this.mid) > -1) {
          if (!this.dnyygcCanOpen()) return
          // url 地址 | bm 编码 | t 税号 | bpc 开票点 | s 3dec机密秘钥 | cc 商品编码
          const dnyygcSign = {
            url: encodeURIComponent('http://fw1.shdzfp.com:9010/pdf/proUrl'),
            bm: 'Wn8cN0',
            t: '91310106053035506Y',
            bpc: 'kpdl',
            s: 'Kq6bW45KGvPTc4NEcC5o77L3',
            cc: '30405020202',
          }
          const query = this.$common.objToQueryString(
            {
              ...dnyygcSign,
              m: this.$common.signFigures(parseFloat(+this.orderInfo.OrderPrice) * 100.0),
              p: encodeURI(this.orderInfo.PlateNo),
              oid: this.orderInfo.ID,
              et: this.orderInfo.EntryTime,
            },
            false
          )
          const res = await this.$axios({
            url: `${invoiceData.url_DNYYGC}?${query}`,
            method: 'GET',
          })
          if (res.m === 1 && res.d) {
            this.invoiceShow = true
            this.invoiceData.IsSupportInvioce = true
            this.invoiceData.InvioceUrl = res.d
          }
        } else {
          const res = await this.$axios({
            url: 'api/park/Invoice/InvoiceSetDZ',
            data: {
              MallID: this.mid,
              OrderTradeNo: this.orderInfo.OrderTradeNo,
            },
          })

          if (res.m === 1 && res.d?.IsSupportInvioce) {
            this.invoiceShow = true
            this.invoiceData.IsSupportInvioce = true
            this.invoiceData.InvioceUrl = res.d.InvioceUrl
          }
        }
      }
    },
    dnyygcCanOpen() {
      const createDate = new Date(this.orderInfo.CreateTime.replace(/\-/g, '/'))
      const nowDate = new Date()
      nowDate.setDate(nowDate.getDate() - 30)
      if (createDate >= nowDate) return true // 30天之内的可以申请
      return false
    },
    // 三里屯
    sltInit() {
      if (this.orderInfo.ThirdParkCode == '100111252') {
        this.orderInfo.ThirdParkCode = 'eb9b6c3dd6984643a9fe97c0be4de4c1'
      } else if (this.orderInfo.ThirdParkCode == '100111251') {
        this.orderInfo.ThirdParkCode = 'ac798f5f2de945949c318ccf95eb1d0b'
      }
      this.$common.goRoutePage({
        url: this.invoiceData.url_SLT,
        query: {
          invoiceChannel: 'taiguli',
          parkCode: this.orderInfo.ThirdParkCode || '',
          orderId: this.orderInfo.FeeAttachID || '',
        },
      })
    },
    // 天安云谷
    taygInit() {
      this.$common.goRoutePage({
        url: this.invoiceData.url_TAYG,
        query: {
          shopcode: '0000',
          ordernumber: this.orderInfo.OrderTradeNo,
          amount: parseFloat(this.orderInfo.OrderPrice).toFixed(2),
          tickettime: this.orderInfo.CreateTime.split(' ')[0].replace(/-/g, ''),
        },
      })
    },
    // 荟聚
    hjInit() {
      const ddh = this.orderInfo.FeeID
      const cph = encodeURI(this.orderInfo.PlateNo)
      const je = parseFloat(this.orderInfo.OrderPrice).toFixed(2)
      this.$common.goRoutePage({
        url: this.invoiceData.url_HJ,
        query: {
          ddh,
          cph,
          je,
          sign: md5(ddh + cph + je),
        },
      })
    },
    // 上海恒隆
    shhlInit() {
      this.$common.goRoutePage({
        url: this.invoiceData.url_SHHL,
      })
    },
    // 龙湖
    lhInit() {
      const appId = '5cbfcd1cb4ddf01d24faaea9'
      const bizId = this.orderInfo.ID
      const classifyId = '1'
      const userId = this.uid
      const time = new Date().getTime()
      let projectId = ''
      if (this.domain.indexOf('m-t') === -1) {
        if (this.mid == '10534') {
          projectId = '35AF4498-B2C2-E211-B6D5-005056AD02C3'
        } else if (this.mid == '10548') {
          projectId = 'BB48FBA4-295C-E311-8D79-0050568001F7'
        }
      } else {
        if (this.mid == '10008') {
          projectId = '35AF4498-B2C2-E211-B6D5-005056AD02C3'
        } else if (this.mid == '10070') {
          projectId = 'BB48FBA4-295C-E311-8D79-0050568001F7'
        }
      }
      this.$common.goRoutePage({
        url: this.invoiceData.url_LH,
        query: {
          appId,
          bizId,
          classifyId,
          projectId,
          userId,
          sign: md5(appId + bizId + classifyId + projectId + time) + time,
        },
      })
    },
  },
}

export default myMixin
