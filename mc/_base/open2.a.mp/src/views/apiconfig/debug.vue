<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form
          ref="formData"
          :model="formData"
          :rules="formRules"
          size="large"
          label-width="160px"
        >
          <div class="mg-edit-box wd-1000">
            <el-form-item prop="apiUrl" label="接口完整地址">
              <el-input
                v-model="formData.apiUrl"
                size="medium"
                clearable
                placeholder="请输入接口完整地址"
              />
            </el-form-item>
            <el-form-item prop="appID" label="AppID" >
              <el-input
                v-model="formData.appID"
                size="medium"
                clearable
                placeholder="请输入AppID"
              />
            </el-form-item>          
            <el-form-item prop="publicKey" label="PublicKey" v-if="formData.source==0">
              <el-input
                v-model="formData.publicKey"
                size="medium"
                clearable
                placeholder="请输入公钥"
              />
            </el-form-item>
            <el-form-item prop="method" label="Method" v-else>
              <el-input
                v-model="formData.method"
                size="medium"
                clearable
                placeholder="请输入方法名"
              />
            </el-form-item>
            <el-form-item prop="privateKey" label="PrivateKey" v-if="formData.source==0">
              <el-input
                v-model="formData.privateKey"
                size="medium"
                clearable
                placeholder="请输入私钥"
              />
            </el-form-item>
            <el-form-item prop="timeStamp" label="当前时间戳">
              <el-input v-model="formData.timeStamp" size="medium" disabled />
            </el-form-item>
            <el-form-item prop="requestJsonStr" label="请求参数">
              <el-input
                type="textarea"
                :autosize="{ minRows: 2 }"
                v-model="formData.requestJsonStr"
                size="medium"
                clearable
                placeholder=""
              />
            </el-form-item>
            <el-form-item prop="requestHeader" label="请求头">
              <el-card shadow="never" class="box-card-request-header">
                <div v-if="resultSign">
                  <div class="text-request-header item-request-header">
                    AppID：{{ formData.appID }}
                  </div>
                  <div class="text-request-header item-request-header">
                    PublicKey：{{ formData.publicKey }}
                  </div>
                  <div class="text-request-header item-request-header">
                    TimeStamp：{{ resultTimeStamp }}
                  </div>
                  <div class="text-request-header item-request-header">Sign：{{ resultSign }}</div>
                </div>
              </el-card>
            </el-form-item>
            <el-form-item prop="result" label="返回结果">
              <div class="json-scorll">
                <json-viewer
                  v-if="result"
                  :value="result"
                  :expand-depth="6"
                  :copyable="customCopy"
                ></json-viewer>
              </div>
            </el-form-item>
            <el-form-item>
              <el-button plain size="small" @click="$router.go(-1)">返回</el-button>
              <el-button size="small" type="primary" @click="debugApiConfig()">开始调试</el-button>
              <el-button size="small" type="primary" @click="clearResult()">清除结果</el-button>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { debugApiConfig, getApiConfig } from "@/api/apiconfig";
import JsonViewer from "vue-json-viewer";
export default {
  name: "debugApiConfig",
  components: { JsonViewer },
  data() {
    return {
      id: null,
      result: null,
      resultSign: "",
      resultTimeStamp: "",
      requestParamsList: "",
      requestParam: {},
      customCopy: { copyText: "复制", copiedText: "已复制", timeout: 2000 },
      formData: {
        timeStamp: "",
        requestJsonStr: "{}",
        apiUrl: "",
        source:0,
        method:"",
        publicKey: `${process.env.VUE_APP_OPEN_PUBKEY}`,
        privateKey: `${process.env.VUE_APP_OPEN_PRIKEY}`,
        appID: `${process.env.VUE_APP_OPEN_APPID}`
      },
      formRules: {
        apiUrl: [
          { required: true, message: "请输入接口完整地址", trigger: "blur" },
          {
            pattern:
              /^((http|https):\/\/[\w\-_]+(\.[\w\-_]+)*([\w\-\.,@?^=%&:/~\+#]*[\w\-\@?^=%&/~\+#])?)$/,
            message: "请输入正确的接口完整地址"
          }
        ],
        publicKey: [{ required: true, message: "请输入PublicKey", trigger: "blur" }],
        method: [{ required: true, message: "请输入Method", trigger: "blur" }],
        outerAppID: [{ required: true, message: "请输入outerAppID", trigger: "blur" }],     
        privateKey: [{ required: true, message: "请输入PrivateKey", trigger: "blur" }],
        appID: [{ required: true, message: "请输入AppID", trigger: "blur" }],
        requestJsonStr: [{ required: true, message: "请输入请求参数", trigger: "blur" }]
      }
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getApiConfig();
    this.currentTime();
    let url = this.$route.query.apiUrl;
    if (url) {
      this.formData.apiUrl = url;
    }
  },
  // 销毁定时器
  beforeDestroy() {
    if (this.formatDate) {
      clearInterval(this.formatDate); // 在Vue实例销毁前，清除时间定时器
    }
  },
  methods: {
    async getApiConfig() {
      var req = { id: this.id };
      await getApiConfig(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.formData.requestJsonStr = data.requestStr;
          this.formData.source = data.source;
          this.formData.method = data.method;
        } else {
          this.$message.error(msg);
        }
      });
    },
    handelRequestStr(params) {
      let obj = {};
      for (let param of params) {
        let key = param.name;
        let dataType = param.dataType;
        let value = null;
        if ("Integer" == dataType || "Long" == dataType || "Double" == dataType) {
          value = 0;
        }
        if (key.indexOf("BasicInfo_") >= 0) {
          continue;
        } else if (key.indexOf("Common_") >= 0) {
          if (key == "Common_ShopID") {
            this.$set(obj, "McShopID", 0);
            this.$set(obj, "CrmShopID", null);
            this.$set(obj, "DevShopID", null);
            continue;
          } else {
            key = key.substring(7);
          }
        } else if (param.children && param.children.length > 0) {
          let childObj = this.handelRequestStr(param.children);
          value = childObj;
        }
        this.$set(obj, key, value);
      }
      return obj;
    },
    currentTime() {
      setInterval(this.formatDate, 1000);
    },
    formatDate() {
      let date = new Date();
      let year = date.getFullYear(); // 年
      let month = date.getMonth() + 1; // 月
      let day = date.getDate(); // 日
      let hour = date.getHours(); // 时
      hour = hour < 10 ? "0" + hour : hour; // 如果只有一位，则前面补零
      let minute = date.getMinutes(); // 分
      minute = minute < 10 ? "0" + minute : minute; // 如果只有一位，则前面补零
      let second = date.getSeconds(); // 秒
      second = second < 10 ? "0" + second : second; // 如果只有一位，则前面补零
      this.formData.timeStamp = `${year}${month}${day}${hour}${minute}${second}`;
    },
    clearResult() {
      this.result = null;
      this.resultSign = "";
      this.resultTimeStamp = "";
    },
    debugApiConfig() {
      this.clearResult();
      this.$refs.formData.validate(async valid => {
        if (!valid) {
          return;
        }
        let formatRequest = JSON.stringify(JSON.parse(this.formData.requestJsonStr));
        let debugRequest = { ...this.formData };
        debugRequest.requestJsonStr = formatRequest;
        await debugApiConfig(debugRequest).then(res => {
          let { bizCode, data, msg } = res.d || {};
          if (bizCode == 1) {
            this.result = { ...data.result };
            this.resultSign = data.sign;
            this.resultTimeStamp = data.timeStamp;
          } else {
            this.$message.error(msg);
          }
        });
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
.success-over {
  font-size: 18px;
  text-align: center;
  color: #67c23a;
}
.text-request-header {
  font-size: 14px;
}
.item-request-header {
  padding: 1px 0;
}
.box-card-request-header {
  width: 100%;
  height: 200px;
}
.json-scorll {
  height: 300px;
  overflow-y: auto;
  border: 1px solid #ebeef5;
}
</style>
