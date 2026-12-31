<!--
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2023-03-30 15:44:07
 * @LastEditors: yangbinbin
 * @LastEditTime: 2023-04-14 16:53:14
-->
<template>
  <div>
    <el-dialog
      :title="type == 4 ? '客户联系人列表' : '客户列表'"
      :visible="true"
      width="934px"
      @close="close"
    >
      <div v-loading="loading">
        <iframe
          id="iframeID"
          style="width: 100%; min-height: 500px; border: 0 none; overflow-y: auto"
          :src="$data['iframeUrl' + type]"
          @error="iframeLoad"
          @load="iframeLoad"
        ></iframe>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="close">取 消</el-button>
        <el-button type="primary" @click="handleConfirm">确 认</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
let qyIframe = null;
export default {
  props: {
    weComData: Object,
    weComType2Data: Object,
    type: Number
  },
  data() {
    return {
      isShow: true,
      qyIframe: null,
      loading: true,
      handler: null,
      businessCode: "messageCenter", // 业务代码
      businessName: "消息中心", // 业务名称
      id: 0, // 配置ID
      loading: true,
      iframeUrl4: `${process.env.VUE_APP_local}a/commpage/wecom/selectcontact?mallID=`, // 测试环境内嵌url
      iframeUrl5: `${process.env.VUE_APP_local}a/commpage/wecom/selectcustomer?mallID=`
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  beforeDestroy() {
    document.removeEventListener("message", this.handler);
  },
  mounted() {
    this.iframeUrl4 += this.mallId;
    this.iframeUrl5 += this.mallId;
    this.handleShow();
  },
  methods: {
    close() {
      this.$emit("close");
    },
    handleSubmit() {},
    handleShow() {
      this.handler = e => {
        let { type, data } = e.data;
        if (type == `mp-wecom-${this.type == 4 ? 3 : 1}-close-message`) {
          this.$emit("getWecomData", data);
        }
      };
    },
    handleConfirm() {
      qyIframe.postMessage(
        {
          type: `mp-wecom-${this.type == 4 ? 3 : 1}-confirm-message`
        },
        "*"
      );
    },
    getCodeData() {
      qyIframe.postMessage(
        {
          type: `mp-wecom-${this.type == 4 ? 3 : 1}-open-message`,
          data: {
            id: this.type == 4 ? this.weComData.id : this.weComType2Data.id,
            businessCode: this.businessCode,
            businessName: this.businessName
          }
        },
        "*"
      );
    },
    iframeLoad() {
      qyIframe = document.getElementById("iframeID").contentWindow;
      window.addEventListener("message", this.handler);
      this.getCodeData();
      this.loading = false;
    }
  }
};
</script>
