<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-03-30 15:44:07
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-06-28 19:39:47
-->
<template>
  <div>
    <el-dialog :title="this.configObj[this.type].name" :visible="true" width="934px" @close="close">
      <div v-loading="loading">
        <iframe
          id="iframeID"
          style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto"
          :src="url"
          @error="iframeLoad"
          @load="iframeLoad"
        ></iframe>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button v-if="status == 0" @click="close">取 消</el-button>
        <el-button type="primary" v-if="status == 0" @click="handleConfirm">确 认</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from 'vuex'
let qyIframe = null
export default {
  props: {
    selectId: Number,
    type: String,
    status: Number,
    qrCodeType: Number,
  },
  data() {
    return {
      isShow: true,
      qyIframe: null,
      loading: true,
      handler: null,
      businessCode: 'fun', // 业务代码
      businessName: '营销中心', // 业务名称
      id: 0, // 配置ID
      loading: true,
      configObj: {
        type1: {
          url: `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/commpage/wecom/selectcontact?mallID=`,
          name: '客户联系人列表',
          num: '3',
          close: 'mp-wecom-3-close-message',
          confirm: 'mp-wecom-3-confirm-message',
          open: 'mp-wecom-3-open-message',
        },
        type2: {
          url: `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/commpage/wecom/selectcustomer?mallID=`,
          name: '客户列表',
          num: '1',
          close: 'mp-wecom-1-close-message',
          confirm: 'mp-wecom-1-confirm-message',
          open: 'mp-wecom-1-open-message',
        },
        type3: {
          url: `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/commpage/wecom/selectcorp?mallID=`,
          name: '客户群',
          num: '2',
          close: 'mp-wecom-2-close-message',
          confirm: 'mp-wecom-2-confirm-message',
          open: 'mp-wecom-2-open-message',
        },
        type4: {
          url: `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/commpage/wecom/selectcode?mallID=`,
          name: '企微二维码',
          num: '3',
          close: 'mp-wecom-close-message',
          confirm: 'mp-wecom-confirm-message',
          open: 'mp-wecom-open-message',
        },
        type5: {
          url: `https://${process.env.VUE_APP_COOKIE_DOMAIN}/a/commpage/wecom/selectcode?mallID=`,
          name: '企微群二维码',
          num: '3',
          close: 'mp-wecom-close-message',
          confirm: 'mp-wecom-confirm-message',
          open: 'mp-wecom-open-message',
        },
      },
      url: '',
      iframeUrl4: `${process.env.VUE_APP_LOCAL}a/commpage/wecom/selectcontact?mallID=`, // 测试环境内嵌url
      iframeUrl5: `${process.env.VUE_APP_LOCAL}a/commpage/wecom/selectcustomer?mallID=`,
    }
  },
  computed: {
    ...mapGetters(['mallId']),
  },
  beforeDestroy() {
    document.removeEventListener('message', this.handler)
  },
  mounted() {
    this.url = this.configObj[this.type].url + this.mallId
    this.handleShow()
  },
  methods: {
    close() {
      this.$emit('close')
      window.removeEventListener('message', this.handler)
    },
    handleSubmit() {},
    handleShow() {
      this.handler = e => {
        let { type, data } = e.data
        if (type == `${this.configObj[this.type].close}`) {
          this.$emit('getData', data)
        }
      }
    },
    handleConfirm() {
      qyIframe.postMessage(
        {
          type: `${this.configObj[this.type].confirm}`,
        },
        '*',
      )
    },
    getCodeData() {
      let data = {}
      if (this.type != 'type4' && this.type != 'type5') {
        data = {
          id: this.selectId,
          businessCode: this.businessCode,
          businessName: this.businessName,
        }
      } else if (this.type == 'type4') {
        data = {
          businessCode: this.businessCode,
          businessConfigId: this.selectId,
          openType: 1,
          filterUsed: true,
          filterByBusinessCode: true,
        }
        if (this.qrCodeType == 1) {
          data.qrCodeType = 1
        }
      } else {
        data = {
          businessCode: this.businessCode,
          businessConfigId: this.selectId,
          openType: 2,
          filterUsed: true,
          filterByBusinessCode: true,
        }
      }
      console.log(data, '--------------')
      qyIframe.postMessage(
        {
          type: `${this.configObj[this.type].open}`,
          data,
        },
        '*',
      )
    },
    iframeLoad() {
      qyIframe = document.getElementById('iframeID').contentWindow
      window.addEventListener('message', this.handler)
      this.getCodeData()
      this.loading = false
    },
  },
}
</script>
