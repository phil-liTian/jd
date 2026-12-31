<template>
  <view>
    <mc-head title="申请开票"></mc-head>
    <view class="wrap ei-pb-60 pagebottom230" :style="wrapStyle">
      <view class="ei-item-hd">
        <view class="ei-item-menu">
          <view class="ei-item">
            <view class="ei-item-inner dis_flex">
              <view class="f_color999">开票金额</view>
              <view class="fc_default box_flex taR">¥{{ detailData.InvoiceAmount_S }}</view>
            </view>
          </view>
          <view :class="'ei-item' + (!hiddenDetail ? ' is-open' : '')">
            <view class="ei-item-inner dis_flex" @click="toggleDetail">
              <view class="box_flex f_color999">开票详情</view>
              <view class="ei-arrow font14 f_color444">{{ !hiddenDetail ? ' 收起' : '展开' }}</view>
            </view>
            <view class="ei-dropdown-content">
              <view class="ei-item-ul">
                <view class="ei-item-li">
                  <view class="dis_flex">
                    <view class="box_flex ellipsis">开票业务</view>
                    <view>{{ detailData.BusinessType_S }}</view>
                  </view>
                </view>
                <view class="ei-item-li" v-if="detailData.OrderNum > 1">
                  <view class="dis_flex font14">
                    <view class="box_flex ellipsis">合并开票订单数</view>
                    <view>{{ detailData.OrderNum }}笔订单</view>
                  </view>
                </view>
                <view class="ei-item-li" v-if="detailData.ProjectList.length > 0">
                  <view class="dis_flex">
                    <view class="box_flex ellipsis">开票项目</view>
                    <view v-if="detailData.ProjectList.length == 1">{{ detailData.ProjectList[0].spmc }}</view>
                  </view>
                  <view class="ei-item-li-ul" v-if="detailData.ProjectList.length > 1">
                    <view v-for="(item, index) in detailData.ProjectList" :key="index" class="ei-item-li-ul-li">
                      <view class="dis_flex">
                        <view class="box_flex ellipsis">{{ item.spmc }} x{{ item.sl }}</view>
                        <view>¥{{ item.je.toFixed(2) }}</view>
                      </view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="ei-item-title">开票信息</view>
      <view class="ei-item ei-item--border">
        <view class="ei-item-inner ei-item-inner--mini2 dis_flex">
          <view class="ei-item-name">开票类型</view>
          <view class="box_flex">
            <text @click="selectType" data-type="1" :class="'ei-item-btn' + (!hiddenCMenu ? ' cur' : '') + ' marr10'">企业</text>
            <text @click="selectType" data-type="2" :class="'ei-item-btn' + (!hiddenPMenu ? ' cur' : '')">个人</text>
          </view>
        </view>
      </view>

      <!-- 列表切换 -->
      <view class="ei-switch-menu">
        <!-- 企业 -->
        <view class="ei-item-menu" :hidden="hiddenCMenu">
          <view class="ei-item">
            <view class="ei-item-inner ei-item-inner--mini dis_flex">
              <view class="ei-item-name">抬头名称</view>
              <view class="ei-input-seach">
                <mc-delinput class="box_flex" :value="txt_companyName" @clear="inputCallBackSearch($event, 'txt_companyName')">
                  <input
                    type="text"
                    style="width: 100%"
                    class="font16"
                    :value="txt_companyName"
                    @input="inputCallBackSearch($event, 'txt_companyName')"
                    inputName="txt_companyName"
                    placeholder="请输入公司名称"
                    placeholder-class="place-holder"
                  />
                </mc-delinput>
              </view>
              <!-- #ifdef MP-WEIXIN || MP-ALIPAY -->
              <text class="ei-item-btn ei-item-btn--select" @click="selectRise">选择抬头</text>
              <!--  #endif -->
            </view>

            <!-- 搜索列表 -->
            <view class="ei-result-dropdown" :hidden="hiddenSearch">
              <view class="ei-result-list">
                <view v-for="(item, index) in searchData" :key="index" class="ei-result-item" @click="selectResultItem" :data-name="item.Name" :data-code="item.CreditCode" :data-address="item.Address" :data-phone="item.ContactNumber">
                  <view class="title" v-if="item.Name">{{ item.Name }}</view>
                  <view class="code-no" v-if="item.CreditCode">{{ item.CreditCode }}</view>
                </view>
              </view>
              <view class="dropdown-close-btn clearfix">
                <button hover-class="none" @click="closeSearchResult">关闭</button>
              </view>
            </view>
          </view>

          <view class="ei-item">
            <view class="ei-item-inner ei-item-inner--mini dis_flex">
              <view class="ei-item-name">税号</view>
              <mc-delinput class="box_flex" :value="txt_taxID" @clear="inputCallBackSearch($event, 'txt_taxID')">
                <input type="text" style="width: 100%" class="font16" maxlength="20" :value="txt_taxID" @input="inputCallBackSearch($event, 'txt_taxID')" placeholder="请输入15-20位税号" placeholder-class="place-holder" />
              </mc-delinput>
            </view>
          </view>

          <view class="ei-item" @click="showMoreMsg">
            <view class="ei-item-inner dis_flex">
              <view class="ei-item-name">更多信息</view>
              <view :class="'box_flex ' + (isFillMore ? 'taR' : 'place-holder')">{{ isFillMore ? '已填写' : '电话、地址等（选填）' }}</view>
              <text class="ei-arrow ei-arrow--right"></text>
            </view>
          </view>
        </view>

        <!-- 个人 -->
        <view class="ei-item-menu" :hidden="hiddenPMenu">
          <view class="ei-item">
            <view class="ei-item-inner ei-item-inner--mini dis_flex">
              <view class="ei-item-name">抬头名称</view>
              <view class="ei-input-seach">
                <mc-delinput class="box_flex" :value="txt_name" @clear="inputCallBackSearch($event, 'txt_name')">
                  <input type="text" style="width: 100%" class="font16" :value="txt_name" @input="inputCallBackSearch($event, 'txt_name')" placeholder="开票人姓名" placeholder-class="place-holder" />
                </mc-delinput>
              </view>
              <!-- <text class="ei-item-btn ei-item-btn--select" @click="selectRise">选择抬头</text> -->
            </view>
          </view>
          <view class="ei-item">
            <view class="ei-item-inner dis_flex" @click="showMoreMsg">
              <view class="ei-item-name">更多信息</view>
              <view :class="'box_flex ' + (isFillMore ? 'taR' : 'place-holder')">{{ isFillMore ? '已填写' : '电话、地址等（选填）' }}</view>
              <text class="ei-arrow ei-arrow--right"></text>
            </view>
          </view>
        </view>
      </view>
      <!-- 接收方式 -->
      <view class="ei-item-title" v-if="acceptInvoiceData.showItem">接收方式</view>
      <view class="ei-item-menu">
        <view class="ei-item" v-if="acceptInvoiceData.SMS">
          <view class="ei-item-inner ei-item-inner--mini dis_flex">
            <view class="ei-item-name">手机号码</view>
            <input class="box_flex textpositon" :value="txt_acceptPhone" @input="inputCallBack($event, 'txt_acceptPhone')" placeholder="请填写手机号" placeholder-class="place-holder" />
          </view>
        </view>
        <view class="ei-item" v-if="acceptInvoiceData.Email">
          <view class="ei-item-inner ei-item-inner--mini dis_flex">
            <view class="ei-item-name">电子邮箱</view>
            <input class="box_flex textpositon" :value="txt_emailAddress" @input="inputCallBack($event, 'txt_emailAddress')" placeholder="请填写邮箱地址(选填)" placeholder-class="place-holder" />
          </view>
        </view>
        <!-- #ifdef  MP-WEIXIN-->
        <view class="ei-item" @click="addToWxCardBg" v-if="acceptInvoiceData.WeChat && !wxDisabled">
          <view class="ei-item-inner ei-item-inner--mini dis_space">
            <view class="dis_flex">
              <view class="weixin_icon"></view>
              <view class="ei-item-name">微信</view>
            </view>
            <view class="box_flex taR"
              >{{ wxAuth ? '已授权' : '去授权' }}
              <text class="ei-arrow ei-arrow--right"></text>
            </view>
          </view>
        </view>
        <!-- #endif -->
        <!-- #ifdef  MP-ALIPAY -->
        <view class="ei-item" v-if="acceptInvoiceData.Alipay">
          <view class="ei-item-inner ei-item-inner--mini dis_space">
            <view class="dis_flex">
              <view class="ali_icon"></view>
              <view class="ei-item-name">支付宝</view>
            </view>
            <view class="box_flex taR"
              >已授权
              <text class="ei-arrow ei-arrow--right"></text>
            </view>
          </view>
        </view>
        <!-- #endif -->
      </view>

      <!-- 开票申请提示 -->
      <cover-view class="applay-tips" :hidden="hiddenApplayTip" :style="applyTipBottom ? 'bottom:' + applyTipBottom + 'px' : ''">请在{{ detailData.ExpiredHour }}:{{ detailData.ExpiredMin }}分前提交开票申请</cover-view>
      <view class="fixb_btn" id="fixBtn" @click="submitData">
        <button type="button" :class="isDisabled ? 'dis_center disabled' : 'dis_center btn2'" :disabled="isDisabled ? 'disabled' : ''">提交</button>
      </view>
    </view>

    <!-- 蒙层 -->
    <view v-if="!hiddenPop" class="mask dis_block" @click="closePop" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <!-- 弹窗 -->
    <view :class="'ei-moredetail-pop' + (!hiddenPop ? ' in' : '')" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="ei-moredetail-header">
        <view class="ei-pop-title">更多信息</view>
      </view>
      <view class="ei-moredetail-body">
        <view class="ei-moredetail-list">
          <view class="ei-moredetail-item">
            <view class="ei-label">地址信息</view>
            <view class="box_flex">
              <mc-delinput class="box_flex" :value="txt_address" @clear="inputCallBack($event, 'txt_address')">
                <input type="text" style="width: 100%" class="font16" :enableNative="false" :value="txt_address" @input="inputCallBack($event, 'txt_address')" placeholder="地址信息（选填）" placeholder-class="place-holder" />
              </mc-delinput>
            </view>
          </view>
          <view class="ei-moredetail-item">
            <view class="ei-label">电话号码</view>
            <view class="box_flex">
              <mc-delinput class="box_flex" :value="txt_phone" @clear="inputCallBack($event, 'txt_phone')">
                <input type="number" style="width: 100%" class="font16" :enableNative="false" :value="txt_phone" @input="inputCallBack($event, 'txt_phone')" placeholder="电话号码（选填）" placeholder-class="place-holder" />
              </mc-delinput>
            </view>
          </view>
          <view class="ei-moredetail-item">
            <view class="ei-label">开户银行</view>
            <view class="box_flex">
              <mc-delinput class="box_flex" :value="txt_bankName" @clear="inputCallBack($event, 'txt_bankName')">
                <input type="text" style="width: 100%" class="font16" :enableNative="false" :value="txt_bankName" @input="inputCallBack($event, 'txt_bankName')" placeholder="开户银行名称（选填）" placeholder-class="place-holder" />
              </mc-delinput>
            </view>
          </view>
          <view class="ei-moredetail-item">
            <view class="ei-label">银行账号</view>
            <view class="box_flex">
              <mc-delinput class="box_flex" :value="txt_bankNo" @clear="inputCallBack($event, 'txt_bankNo')">
                <input type="number" style="width: 100%" class="font16" :nableNative="false" :value="txt_bankNo" @input="inputCallBack($event, 'txt_bankNo')" placeholder="银行账号（选填）" placeholder-class="place-holder" />
              </mc-delinput>
            </view>
          </view>
          <view class="ei-moredetail-item align-items_start">
            <view class="ei-label">备注说明</view>
            <view class="box_flex">
              <view class="ei-input-inner">
                <textarea maxlength="50" :auto-height="true" :value="txt_remark" :enableNative="false" :disable-default-padding="true" placeholder-class="place-holder" placeholder="备注说明"></textarea>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="ei-moredetail-footer">
        <button type="button" @click="closePop">确认</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        orderNo: '',
        //订单编号
        hiddenDetail: true,
        hiddenCMenu: false,
        hiddenPMenu: true,
        hiddenSearch: true,
        hiddenPop: true,
        hiddenApplayTip: false,
        textareaFocus: false,
        scrollTopStart: 0,
        applyTipBottom: 0,
        hasSelectRist: false,
        isFillMore: false,
        detailData: {
          InvoiceAmount_S: '',
          BusinessType_S: '',
          OrderNum: '',
          ProjectList: '',
          ExpiredMin: '',
          ExpiredHour: '',
        },
        //详情数据
        searchData: [],
        //搜索列表数据
        isDisabled: true,
        //提交按钮不可点击
        callbackurl: '',
        //回调地址
        user_fill: 1,
        //默认选择类型
        taxTitle: '',
        //名称
        txt_companyName: '',
        //公司抬头
        txt_taxID: '',
        //税号
        txt_name: '',
        //开票人姓名
        txt_address: '',
        //地址信息
        txt_phone: '',
        //电话号码
        txt_bankName: '',
        //开户银行
        txt_bankNo: '',
        //银行账号
        txt_remark: '',
        //备注
        acceptInvoiceData: {}, //开票配置发票接收方式
        userInvoiceList: [], //用户所有的有效抬头列表
        appid: '',
        authurl: '',
        wxDisabled: true, //微信是否授权
        txt_emailAddress: '', //接收邮箱
        txt_acceptPhone: '', //接收手机号
        wxAuth: false, //微信插卡
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.options = this.$Route.query
      this.txt_acceptPhone = this.$store.getters.mobile //默认用户注册的手机号
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      uni
        .createSelectorQuery()
        .select('#fixBtn')
        .boundingClientRect((res) => {
          if (res && res.height) {
            this.applyTipBottom = res.height
          }
        })
        .exec()
      this.orderNo = this.options?.orderno
      this.getWxInvoiceData()
      this.getDetail()
    },
    methods: {
      // 发送到邮箱
      async sendEmail() {
        if (this.emailDisabled) return
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/SendInvoiceEmail`,
          data: {
            MallID: this.$store.getters.mid,
            InvoiceOrderNo: this.orderNo,
            Email: this.txt_emailAddress,
            Mobile: this.txt_acceptPhone,
          },
        })
        if (res) {
          if (res.m === 1) {
            this.submitNew()
          } else {
            this.$common(res?.e)
          }
        } else {
          this.$common(res?.e)
        }
      },
      //微信插卡
      addToWxCardBg() {
        if (this.wxDisabled) return
        uni.navigateToMiniProgram({
          appId: this.appid,
          path: this.authurl.replace('undefined', ''),
          success: (res) => {
            this.wxAuth = true
          },
          fail() {
            this.wxAuth = false
          },
        })
      },
      // 微信获取发票授权
      async getWxInvoiceData(detailData) {
        const res = await this.$axios({
          url: `api/invoicecenter/Weixin/GetWxAuthUrl`,
          data: {
            MallID: this.$store.getters.mid,
            ReturnUrl: decodeURIComponent(this.callbackurl),
            InvoiceOrderNo: this.orderNo,
            Source: 'wxa',
          },
        })
        if (res == null || res.d == null) return
        if (res.m === 1) {
          const parametsArr = res.d.split('@')
          this.appid = parametsArr[0]
          this.authurl = parametsArr[1]
          this.wxDisabled = false
        }
      },
      //简单模式发票回传接口 阿里插卡接口
      async InvoiceSync(invoiceid) {
        const detailData = this.detailData
        const res = await this.$axios({
          url: `api/invoicecenter/AliPay/InvoiceSync`,
          data: {
            MallID: this.$store.getters.mid,
            UserID: this.$store.getters.miniOpenId,
            InvoiceOrderNo: detailData.InvoiceOrderNo,
            InvoiceID: invoiceid,
            Busnumber: detailData.Busnumber || '',
            BusinessType: detailData.BusinessType,
            BusinessOrderNo: detailData.BusinessOrderNo,
          },
        })
        if (res) {
          // console.log('')
        }
      },
      //获取接收方式后台配置
      async acceptInvoiceDataF(detailData) {
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/QueryInvoiceConfig`,
          data: {
            MallID: this.$store.getters.mid,
            Busnumber: detailData.Busnumber,
            BusinessType: detailData.BusinessType,
          },
        })
        if (res.m === 1) {
          const result = res.d
          result.showItem = false
          if (result.Email || result.SMS || result.WeChat || result.Alipay) {
            result.showItem = true
          }
          this.acceptInvoiceData = result
        }
      },
      //获取阿里发票抬头数据
      async getAliInvoiceData(dynamic) {
        const res = await this.$axios({
          url: `api/invoicecenter/AliPay/QueryInvoiceTitle`,
          data: {
            MallID: this.$store.getters.mid,
            AppID: this.$store.getters.appId,
            Dynamic: dynamic,
          },
        })
        if (res.m === 1) {
          this.selectAliInvoiceTitle(res.d)
        } else {
          this.$common.showToast('获取发票抬头失败，请重试')
        }
      },

      //禁止页面滑动
      stopPageScroll() {
        return
      },
      //toggle显示详情
      toggleDetail() {
        this.hiddenDetail = !this.hiddenDetail
      },
      //获取开票详情
      async getDetail() {
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/QueryInvoiceOrder`,
          data: {
            MallID: this.$store.getters.mid,
            InvoiceOrderNo: this.orderNo,
          },
        })
        if (res == null || res.d == null) return
        if (res.m === 1) {
          const data = res.d
          this.callbackurl = encodeURIComponent(data.ReturnUrl)
          switch (data.InvoiceStatus) {
            case 1:
              if (data.ProjectList != null) {
                data.ExpiredHour = Number(data.ExpiredHour) > 9 ? data.ExpiredHour : '0' + data.ExpiredHour
                data.ExpiredMin = Number(data.ExpiredMin) > 9 ? data.ExpiredMin : '0' + data.ExpiredMin

                this.detailData = data
                this.hiddenApplayTip = false
                //获取后接受方式配置
                this.acceptInvoiceDataF(data)
              }
              break
            case 2:
            case 3:
              break
            case -3:
              //跳转详情
              this.$common.goRoutePage({
                url: `/v/invoicecenter/detail?orderno=${this.orderNo}`,
              })
              break
            //跳转错误页
            default:
              const title = encodeURIComponent('无法完成开票申请，请返回后重新发起')
              const msg = encodeURIComponent(`如有问题请咨询客服台(${data.InvoiceStatus_S})`)
              this.$common.goRoutePage({
                url: `/v/invoicecenter/applyerror?title=${title}&msg=${msg}&callbackurl=${this.callbackurl}`,
                routeType: 'replace',
              })
          }
        } else {
          const title = encodeURIComponent('无法完成开票申请，请返回后重新发起')
          const msg = encodeURIComponent(`如有问题请咨询客服台(${res?.m || ''})`)
          this.$common.goRoutePage({
            url: `/v/invoicecenter/applyerror?title=${title}&msg=${msg}&callbackurl=${this.callbackurl}`,
            routeType: 'replace',
          })
        }
      },
      //是否填写更多文案提示已填写
      isFillMoreF() {
        let tag = false
        if (
          !this.$common.isNullOrEmpty(this.txt_address) ||
          !this.$common.isNullOrEmpty(this.txt_phone) ||
          !this.$common.isNullOrEmpty(this.txt_bankName) ||
          !this.$common.isNullOrEmpty(this.txt_bankNo) ||
          !this.$common.isNullOrEmpty(this.txt_remark)
        ) {
          tag = true
        }
        this.isFillMore = tag
      },
      //输入搜索防抖
      debounce(fn, delay) {
        let timer = null
        return function () {
          clearTimeout(timer)
          timer = setTimeout(function () {
            fn.apply(this)
          }, delay)
        }
      },
      //下拉搜索列表
      async queryTaxList() {
        this.hiddenSearch = true
        this.searchData = []
        const res = await this.$axios({
          url: `api/invoicecenter/TaxCompany/QueryTaxCompanyList`,
          data: {
            TName: this.taxTitle,
          },
        })
        if (res == null || this.$common.isNullOrEmpty(res.d)) return
        if (res.m === 1) {
          this.searchData = res.d
          this.hiddenSearch = false
        }
      },
      //选择开票类型
      selectType(e) {
        const type = e.currentTarget.dataset.type
        this.switchTaxUserFill(type)
      },
      //切换开票类型状态
      switchTaxUserFill(userfill) {
        if (userfill == this.user_fill) return //重置数据

        this.txt_companyName = ''
        this.txt_taxID = ''
        this.txt_name = ''
        this.txt_address = ''
        this.txt_phone = ''
        this.txt_bankName = ''
        this.txt_bankNo = ''
        this.txt_remark = ''
        this.isDisabled = true
        if (userfill == 1) {
          this.user_fill = userfill
          this.hiddenCMenu = false
          this.hiddenSearch = true
          this.hiddenPMenu = true
        } else if (userfill == 2) {
          this.user_fill = userfill
          this.hiddenCMenu = true
          this.hiddenSearch = true
          this.hiddenPMenu = false
          this.txt_name = '个人'
        }

        this.validData()
      },
      //选择阿里抬头
      selectAliInvoiceTitle(itemData) {
        const invoiceType = itemData.TitleType === 'PERSONAL' ? 1 : 0 //0 企业 ，1 个人
        this.switchTaxUserFill(invoiceType + 1)
        if (invoiceType === 0) {
          this.txt_companyName = itemData.TitleName
          this.txt_taxID = itemData.TaxRegisterNo || ''
          this.txt_address = itemData.UserAddress || ''
          this.txt_phone = itemData.UserMobile || ''
          this.txt_bankName = itemData.OpenBankName || ''
          this.txt_bankNo = itemData.OpenBankAccount || ''
        } else {
          this.txt_name = itemData.TitleName
        }
        this.validData()
      },
      // 选择抬头
      selectRise() {
        // #ifdef MP-WEIXIN
        if (this.hasSelectRist) return
        uni.chooseInvoiceTitle({
          success: (res) => {
            const invoiceType = Number(res.type) //0 企业 ，1 个人
            this.switchTaxUserFill(invoiceType + 1)
            if (invoiceType === 0) {
              this.txt_companyName = res.title
              this.txt_taxID = res.taxNumber
              this.txt_address = res.companyAddress
              this.txt_phone = res.telephone
              this.txt_bankName = res.bankName
              this.txt_bankNo = res.bankAccount
            } else {
              this.txt_name = res.title
            }

            this.validData()
          },
          fail: (res) => {},
        })
        // #endif
        // #ifdef  MP-ALIPAY
        my.chooseInvoiceTitle({
          success: (res) => {
            this.getAliInvoiceData(res.result.dynamicCode)
          },
          fail: (res) => {
            this.$common.showToast('获取抬头失败请重试')
          },
        })
        // #endif
      },
      // 校验数据
      validData() {
        if (this.user_fill == 1) {
          this.taxTitle = this.txt_companyName //名称和税号是否存在
          if (!this.$common.isNullOrEmpty(this.taxTitle) && !this.$common.isNullOrEmpty(this.txt_taxID)) {
            var reg = /^[A-Z0-9]{15}$|^[A-Z0-9]{17}$|^[A-Z0-9]{18}$|^[A-Z0-9]{20}$/

            if (reg.test(this.txt_taxID)) {
              this.isDisabled = false
            } else {
              this.isDisabled = true
            }
          } else {
            this.isDisabled = true
          }
        } else if (this.user_fill == 2) {
          this.taxTitle = this.txt_name
          if (!this.$common.isNullOrEmpty(this.taxTitle)) {
            this.isDisabled = false
          } else {
            this.isDisabled = true
          }
        }
        this.isFillMoreF()
      },
      // 提交数据
      submitData() {
        if (this.isDisabled) {
          if (this.$common.isNullOrEmpty(this.taxTitle)) {
            this.$common.showToast('抬头名称不能为空')
            return
          }
          if (this.user_fill == 1 && this.$common.isNullOrEmpty(this.txt_taxID)) {
            this.$common.showToast('税号不能为空')
            return
          }
          return
        }
        // if (!this.$common.isNullOrEmpty(this.txt_acceptPhone) && this.$common.isMobile(this.txt_acceptPhone)) {
        //   this.$common.showToast('请输入正确的手机号')
        //   return
        // }
        if (!this.$common.isNullOrEmpty(this.txt_emailAddress) && !this.$common.isEmail(this.txt_emailAddress)) {
          this.$common.showToast('请输入正确的邮箱')
          return
        }
        this.sendEmail()
      },
      async submitNew() {
        const postdata = {
          MallID: this.$store.getters.mid,
          InvoiceOrderNo: this.orderNo,
          invoiceType: this.user_fill,
          Purchaser: {
            InvoiceTitle: this.taxTitle,
            Address: this.txt_address,
            Phone: this.txt_phone,
            DepositBank: this.txt_bankName,
            BankAccount: this.txt_bankNo,
            Remark: this.txt_remark,
          },
        }
        if (this.user_fill == 1) {
          postdata.Purchaser.TaxPayerNo = this.txt_taxID
        }
        const res = await this.$axios({
          url: `api/invoicecenter/InvoiceOrder/OpenInvoice`,
          data: postdata,
        })
        if (res?.m === 1) {
          const fucArrC = []
          // #ifdef  MP-ALIPAY
          fucArrC.push(this.InvoiceSync(res.d.InvoiceID))
          // #endif
          // #ifdef  MP-WEIXIN
          fucArrC.push(this.addToWxCardBg())
          // #endif
          Promise.all(fucArrC).then(() => {
            const url1 = `/v/invoicecenter/applysuccess?orderno=${this.orderNo}&callbackurl=${this.callbackurl}`
            this.$common.goRoutePage({
              url: url1,
            })
          })
        } else {
          if (res?.m === -2) {
            // 超时
            this.$common.goRoutePage({
              url: `/v/invoicecenter/applyerror?title=如有问题请咨询客服台（猫酷1010)&callbackurl=${this.callbackurl}`,
              routeType: 'replace',
            })
          } else if (res?.m === -1) {
            this.$common.goRoutePage({
              url: `/v/invoicecenter/applyerror?title=提交开票申请失败&msg=如有问题请咨询客服台（猫酷1)&callbackurl=${this.callbackurl}`,
              routeType: 'replace',
            })
          } else if (res?.m === -3) {
            this.$common.goRoutePage({
              url: `/v/invoicecenter/applyerror?title=提交超时，请重新申请开票&callbackurl=${this.callbackurl}`,
              routeType: 'replace',
            })
          } else {
            this.$common.goRoutePage({
              url: `/v/invoicecenter/applyerror?title=提交开票申请失败&msg=如有问题请咨询客服台(${res.e})&callbackurl=${this.callbackurl}`,
              routeType: 'replace',
            })
          }
        }
      },
      //显示弹出层
      showMoreMsg() {
        this.hiddenPop = false
      },
      //关闭弹出层
      closePop() {
        this.hiddenPop = true
        this.scrollTopStart = 0
        this.isFillMoreF()
      },
      textareaFocusF() {
        this.textareaFocus = true
      },
      textareaBlur(e) {
        this.textareaFocus = false
        this.txt_remark = e.detail.value
      },
      // 关闭搜索结果
      closeSearchResult() {
        this.hiddenSearch = true
        this.searchData = []
      },
      // 选择搜索项
      selectResultItem(e) {
        const d = e.currentTarget.dataset
        if (this.user_fill == 1) {
          this.txt_companyName = d.name
        } else if (this.user_fill == 2) {
          this.txt_name = d.name
        }
        this.txt_taxID = d.code
        this.txt_address = d.address
        this.txt_phone = d.phone
        this.hiddenSearch = true
        this.searchData = []
        this.validData()
      },
      // 输入回调
      inputCallBack(e, inputName) {
        this[inputName] = e.detail.value
      },
      // 输入回调（下拉搜索）
      inputCallBackSearch(e, inputName) {
        this[inputName] = e.detail.value.replace(/\s+/g, '')
        this.validData()
        if (this.user_fill == 1) {
          if (inputName != 'txt_taxID') {
            this.debounce(this.queryTaxList(), 200)
          }
        }
      },
    },
  }
</script>
<style lang="scss">
  @import './assets/common';
  .applay-tips {
    position: fixed;
    left: 0;
    right: 0;
    bottom: 0;
    padding: 20rpx 0;
    text-align: center;
    color: #c8924b;
    font-size: $h5-font-size;
    background-color: #fff7d6;
    z-index: 3;
  }

  // .ei-switch-menu {
  //   // padding-bottom: 64rpx;
  // }

  .ei-item-title {
    padding: 20rpx $padlr_normal;
    font-size: $h4-font-size;
    color: $gray-300;
  }

  .ei-item-btn {
    display: inline-block;
    padding: 8rpx 17rpx;
    font-size: $h5-font-size;
    border-radius: 200rpx;
    border: 1rpx solid #eee;
    min-width: 100rpx;
    text-align: center;
    &.cur {
      color: #fff;
      border-color: currentColor;
      background-color: $theme-color;
    }
    &.ei-item-btn--select {
      border-color: $theme-color;
      color: $theme-color;
    }
  }

  .ei-item-name {
    width: 150rpx;
    @extend %ellipsis;
  }

  .ei-input-seach {
    position: relative;
    flex: 1;
  }

  .ei-result-dropdown {
    position: absolute;
    left: 0;
    top: 100%;
    width: 100%;
    background: $block-bg-white;
    padding-left: $padlr_normal;
    box-shadow: 0 20px 20px 0 rgba(0, 0, 0, 0.1);
    z-index: 3;
    .ei-result-list {
      padding-left: 170rpx;
      max-height: 350rpx;
      overflow-y: auto;
      -webkit-overflow-scrolling: touch;
    }
    .ei-result-item {
      padding: 28rpx $padlr_normal 28rpx 0;
      &:not(:first-child) {
        border-top: 1rpx solid $border-gray-color;
      }
      .title {
        font-size: $h4-font-size;
        @extend %ellipsis;
      }
      .code-no {
        font-size: $font-size-base;
        color: $gray-300;
        margin-top: 6rpx;
      }
    }
    .dropdown-close-btn {
      padding: 0 0 18rpx;
      button {
        float: right;
        padding: 24rpx $padlr_normal;
        font-size: $h3-font-size;
        color: $theme-color;
      }
    }
  }

  .ei-item-input {
    width: 100%;
    font-size: $h3-font-size;
    color: $gray-300;
    border: 0;
    background-color: transparent;
  }
  .weixin_icon {
    background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACgAAAAoCAYAAACM/rhtAAAAAXNSR0IArs4c6QAABaZJREFUWAnNWH1sU1UUv+e913Ybk5EtZPRjYyTjywa/YhC3wR8EksWxsY7gR0QTg4kGRRPiH6ISF+OMKImakIyNaIhRDMK6AQEVJfiVGT9B4nCYubmt7baIFGbYuq59199t9pqu2+t7naPw/rlf5/7O75577jmnZewm/2gm/DbzzXJ7a/tKYrxSZWwFQBYwzgs5Y4VEpHDOh9FeBvZFxqmDJPqGFbIvfWW+0XT1pUWwqM2+WlVpO5SsB4l56SgjRiHG+Aku0z7/Rv9pHADnMf5MEXS0OdaxKN8FuDXGkMYSIHuWJOlJn8f3g5F0SoKuT135/Jp6gDNebQQ0g3UVV7/Plpv1Qvf67qt6+3UJFnsdFVHGDuIqi/Q2z9L8IKy5xe/xn54Ob1qCTq/zUc7V97BBnm7TbM8J/5SJ1fTVBT5Pxp5CEP5WzVTuZZwpycLXc6xHchLB2CuN0in4XNb1JKOLTWwoJ2vOiq77uv7WZCSt4z7jzlWj9NENIUd0iUh6KeuW7KWJ5AS3+DVeDQZfBjmnRjgTLa7Vj9i4Z4GFNf9c7R/RdLqOukp9G31dYhy74uJjxe5IZPxcpvwOQfpPxOk38pbkH+hwd4TjxBDW1BF1N7LSY4psua2vtu9C7IrVSGRHhsh1SMS2lHnKl/o8A82J5JytzkfUa9FOkHschOVINPJizILuDrf1ysXgULqpSzu1mZaI/SgRvdZX6z+anOIQ0pbgmhuhf20ilnjV2dk5hUqwM1gJgdR5lZDsOb8TALmJIEZ9EPtKEOv3BE4JWSiNbyk9WWoLjY7shN8/D3K2+MJERzzW0FioRkFFUmWUtQHssVjZ/HCYH8F+dzJY8hg0TqIoaPDXBtqT18QYVls7GhppBIklcC3dj/NoucSJSnQlJhYA9OBf1YFOu5VWwiof6MirWDvCFLrLv2mgKjANOVhtvrPF/j6y1GlYDVeb+uOc3U0Or/0CTrE8pSix3wN1A7dqMs4W5xOM+DuxqyEWgYU/tFjY6+IQmkxiCzkq8jq3wli7cdj8xLVUffjrADla7P9CyNi3ZFoPq3yhAS46sWhhJDxWplht7T1VPb3afHIbC2HjkSb4eXnymtEYBMfgg6iAUzmChqKyp9GNE5wgpUvM1e7K5gN8V3Q88hzIWTSYtFrOQhLIXTG1ifMNwmpmZF1eV6U6EO3gTBWvdGbkhCLi/Yib1G1GKWTksdDYtlSyC1sW2p1exyGVRz+B3KJUsibX+iUmsXMmhRle6daSMyVTKp16Xi85vI6nxinciQdxv1k8IzlhPEkifsxIUFuH8oJwMPyQNhYtUtQd+1ubvkMg3wtXnpu49n/7qsTaSJx+f2tzL5S7TAEi5Eg5ckWeLS98JXj5FcSqZ7Bv9itv1IblngonCVJOr/1VKIolZ5Mkh4mTFQ9gynWb2m9KiPYGNgW2x6oZRbG+K2KOqX1CCFd5XckRjdiybHuEqhjB3preHpiyXkzcDB9x3qAF/xhBQepeT/mbeDXf32iCuMk/5i3Lj1lPcIn5oEaq5LhjGSqWnzCeo81lsgW5oMTkNf11/b9peuMWFBMi2StElaA9rAlkrIXfcYltSCQndE8iKCbw4/lbmSvrxGnEOEPfNWSMTdOVaJOuOJEMisrbkUu/nu3gm6hD9OH351EMP6BXqk2xoAbgr/P/CvYHtfGstyjlQa7Rkm+9R4+c0Bn/XTw9AXKIoDfLH/6TokOKpDSIn5VG2LoWFCkQm1cnA8A3/0HVcCl53nhMnSg23pKs8nJkiIfNkBOY+j6IIoCr6tkExYOyRDtW1ZZ/fJgOR13HXYt5BFUyV1cBRuTxAhi7AIjImmwIwIPoDKEYOW+10Gfd1YG+BCzTXV2Crlb7s6rK3gaSCl9pss3N2pnqj0bTGtMUTOGDZIM1fpEkaZuv1nfDM0ya58qc+H808hm1R0PTZAAAAABJRU5ErkJggg==')
      no-repeat 0 0;
    width: 40rpx;
    height: 40rpx;
    display: inline-block;
    background-size: 40rpx;
    margin-right: 10rpx;
  }
  .ali_icon {
    background: url('data:image/png;base64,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')
      no-repeat 0 0;
    width: 40rpx;
    height: 40rpx;
    display: inline-block;
    background-size: 40rpx;
    margin-right: 10rpx;
  }
  .dis_space {
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .textpositon {
    text-align: right;
    height: 64rpx;
  }
  .closebtn {
    display: block;
    position: absolute;
    top: 16rpx;
    right: 28rpx;
    width: 50rpx;
    line-height: 50rpx;
    text-align: center;
    z-index: 101;
    transform: rotate(45deg);
    &:before {
      content: '';
      display: inline-block;
      width: 40rpx;
      height: 2rpx;
      background: #333;
      vertical-align: middle;
      margin-left: -4rpx;
    }
    &:after {
      content: '';
      display: inline-block;
      width: 2rpx;
      height: 40rpx;
      background: #333;
      margin-left: -22rpx;
      vertical-align: middle;
    }
  }
  // 弹出框
  .ei-moredetail-pop {
    position: fixed;
    left: 0;
    bottom: 0;
    transform: translateY(100%);
    visibility: hidden;
    width: 100%;
    background-color: $block-bg-white;
    transition: all 0.3s ease-in;
    border-radius: 24rpx 24rpx 0 0;
    z-index: 200;
    &.in {
      transform: translateY(0);
      visibility: visible;
    }
    .ei-moredetail-header {
      position: relative;
      height: 96rpx;
      padding: 0 32rpx;
      line-height: 96rpx;
      text-align: center;
      border-bottom: 1rpx solid #edeff7;
      .ei-pop-title {
        font-size: $h3-font-size;
        color: $gray-500;
      }
      button {
        padding: 5px 10px;
        font-size: $h5-font-size;
        background: none;
        position: absolute;
        top: 50%;
        right: 0;
        transform: translateY(-50%);
        color: $gray-500;
      }
    }
    .ei-moredetail-footer {
      background-color: $block-bg-white;
      padding: 16rpx 32rpx calc(22rpx + var(--safe-bottom));
      button {
        width: 100%;
        height: 80rpx;
        line-height: 80rpx;
        text-align: center;
        font-size: 16px;
        border-radius: 44rpx;
        background-image: $btn-bg;
        color: $white;
      }
    }
    .ei-moredetail-list {
      // height: 580rpx;

      .ei-moredetail-item {
        display: flex;
        align-items: center;
        padding: 28rpx $padlr_normal;
        &.align-items_start {
          align-items: flex-start;
        }
        &:not(:first-child) {
          border-top: 1rpx solid #edeff7;
        }
        .ei-label {
          color: $gray-500;
          width: 160rpx;
          font-size: $h3-font-size;
          @extend %ellipsis;
        }
        .ei-labelali {
          color: $gray-500;
          width: 100%;
          font-size: $h3-font-size;
          @extend %ellipsis;
          margin-bottom: 10rpx;
        }
        .ei-labelali_sub {
          color: $gray-200;
          width: 100%;
          font-size: $h3-font-size;
          @extend %ellipsis;
        }
        input,
        textarea {
          width: 100%;
          font-size: $h3-font-size;
          color: $gray-300;
          border: 0;
        }
        textarea {
          word-break: break-all;
          height: auto;
          font-size: $h3-font-size;
          min-height: 100rpx;
          resize: none;
          margin-top: -8rpx;
          -webkit-overflow-scrolling: touch;
        }
      }
    }
  }
  .dis_column {
    display: flex;
    flex-direction: column;
  }
  .dis_center {
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .infor-item {
    border: 1rpx dashed $theme-color;
    color: $theme-color;
    background: #fff7d6;
    font-size: 28rpx;
  }
  .pagebottom230 {
    padding-bottom: calc(180rpx + var(--safe-bottom)) !important;
  }
</style>
