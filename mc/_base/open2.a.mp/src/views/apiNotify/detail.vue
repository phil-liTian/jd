<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="form" :model="form" :rules="rules" label-width="230px" size="large">
          <div class="mg-tit-bar">
            <h1>基础信息</h1>
          </div>

          <div class="mg-edit-box">
            <el-form-item prop="bizName" label="业务类别">
              <span>{{ form.bizName }}</span>
            </el-form-item>
            <el-form-item prop="useType" label="使用属性">
              <span>{{ useTypeEnum[form.useType] }}</span>
            </el-form-item>
            <el-form-item prop="code" label="通知Code">
              <span>{{ form.code }}</span>
            </el-form-item>
            <el-form-item prop="name" label="通知名称">
              <span>{{ form.name }}</span>
            </el-form-item>
            <el-form-item prop="version" label="当前版本">
              <span>{{ form.version }}</span>
            </el-form-item>
            <el-form-item prop="source"  label="接口来源" v-if="displaySource">
                <!-- <span>{{ form.source==0?"内部":"魔方" }}</span> -->
                <span>{{ form.source==0?"内部":"" }}</span>
            </el-form-item>
          </div>

          <div class="mg-tit-bar">
            <h1>通知说明</h1>
          </div>

          <div class="mg-edit-box">
            <el-form-item prop="desc" label="通知场景">
              <p v-html="form.desc"></p>
            </el-form-item>
            <div v-if="form.source==0"> 
            <el-form-item label="通知规则"
              >我方在五秒内收不到响应会断掉连接，并且重新发起请求，总共重试三次；当接收成功后，http头部返回200表示接收ok，其他错误码我方后台会一律当做失败并发起重试。
            </el-form-item>
            <el-form-item label="通知报文"
              >通知是以POST方法访问开发者设置的通知url，通知的数据以JSON
              格式通过请求主体（BODY）传输。通知的数据包括了加密的消息体详情。
            </el-form-item>
            <el-form-item label="参数解密"
              >消息体采用AEAD_AES_256_GCM加密方式。下面详细描述对通知数据进行解密的流程：
              <p>1.用应用对应的消息体密钥，记为key。</p>
              <p>2.取得消息体参数nonce。</p>
              <p>3.使用key和nonce，对数据密文ciphertext进行解密，得到JSON形式的资源对象。</p>
            </el-form-item>
            <el-form-item label="通知签名"
              >加密不能保证通知请求来自我方。我方会对发送给开发者的通知进行签名，并将签名值放在通知的HTTP头部。开发者应当验证签名，以确认请求来自我方，而不是其他的第三方。签名验证的算法请参考xxx。
            </el-form-item>
            <el-form-item label="通知参数">
              <el-table :data="callbackParamTable" style="width: 80%">
                <el-table-column prop="name" label="参数名" width="180"> </el-table-column>
                <el-table-column prop="type" label="类型"> </el-table-column>
                <el-table-column prop="isRequire" label="必填"> </el-table-column>
                <el-table-column prop="desc" label="描述"> </el-table-column>
              </el-table>
            </el-form-item>

            <el-form-item label="通知示例">
              <div class="json-scorll">
                <json-viewer
                  :value="notifyDemoJson"
                  :expand-depth="6"
                  :copyable="customCopy"
                ></json-viewer></div
            ></el-form-item>
          </div>
            <el-form-item label="消息体解密后示例">
              <div class="json-scorll">
                <json-viewer
                  :value="requestJson"
                  :expand-depth="6"
                  :copyable="customCopy"
                ></json-viewer>
              </div>
            </el-form-item>
            <el-form-item label="消息体成功通知参数"> </el-form-item>
            <el-form-item label="">
              <el-table
                :data="form.notifyParamList"
                row-key="id"
                border
                default-expand-all
                :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
                style="width: 70%"
              >
                <el-table-column prop="name" label="参数名称" width="150"> </el-table-column>
                <el-table-column prop="dataType" label="数据类型" width="100"> </el-table-column>
                <el-table-column prop="isRequire" label="是否必填" width="100">
                  <template slot-scope="scope">
                    <p>{{ scope.row.isRequire ? "是" : "否" }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="desc" label="参数说明"> </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="通知应答">
              http应答码为200且返回状态码为1才会当做接收成功，否则会重试。
              <el-table :data="form.source==0?callbackResponseTable:callbackmallcubeResponseTable" style="width: 80%">
                <el-table-column prop="name" label="参数名" width="180"> </el-table-column>
                <el-table-column prop="type" label="类型"> </el-table-column>
                <el-table-column prop="isRequire" label="必填"> </el-table-column>
                <el-table-column prop="desc" label="描述"> </el-table-column>
              </el-table>
              示例值：
              <div class="json-scorll">
                <json-viewer
                  :value="form.source==0?responseDemoJson:responsemallcubeDemoJson"
                  :expand-depth="6"
                  :copyable="customCopy"
                ></json-viewer></div
            ></el-form-item>
          </div>

          <el-form-item>
            <el-button type="primary" @click="$router.go(-1)">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import Over from "@/components/Over";
import JsonViewer from "vue-json-viewer";
import { getApiNotifyDetail } from "@/api/apiNotify";
export default {
  components: {
    Over,
    JsonViewer
  },
  data() {
    return {
      customCopy: { copyText: "复制", copiedText: "已复制", timeout: 2000 },
      displaySource:process.env.VUE_APP_Open_Source,
      form: {},
      rules: {},
      useTypeEnum: {
        1: "标准",
        2: "定制"
      },
      requestJson: {},
      customCopy: { copyText: "复制", copiedText: "已复制", timeout: 2000 },
      notifyDemoJson: {
        id: "0e84e8fa-707a-4b32-b9a7-70ec20183d8c",
        requestTime: "2022-07-15 12:02:57.34",
        nonce: "/irWbD1dvu78+1Ro",
        ciphertext: "F9rCWUK1ePtvLdvCMWDtn/spa0M4YCTX+pTAeEDa2pf0a0c="
      },
      responseDemoJson: {
        code: 1,
        message: "SUCCESS"
      },
      callbackResponseTable: [
        {
          name: "code",
          type: "int",
          desc: "错误码，1为接收成功，其他错误码为失败",
          isRequire: "是"
        },
        {
          name: "message",
          type: "String",
          desc: "返回信息，如非空，为错误原因",
          isRequire: "否"
        }
      ],
      responsemallcubeDemoJson: {
        code: 0,
        result_code: 0
      },
      callbackmallcubeResponseTable: [
        {
          name: "code",
          type: "int",
          desc: "错误码，0为接收成功，其他错误码为失败",
          isRequire: "是"
        },
        {
          name: "result_code",
          type: "int",
          desc: "业务错误码，0为成功",
          isRequire: "否"
        },
        {
          name: "result_msg",
          type: "String",
          desc: "返回信息，如非空，为错误原因",
          isRequire: "否"
        }
      ],
      callbackParamTable: [
        {
          name: "id",
          type: "String",
          desc: "通知的唯一ID，示例值：0e84e8fa-707a-4b32-b9a7-70ec20183d8c",
          isRequire: "是"
        },
        {
          name: "requestTime",
          type: "String",
          desc: "通知创建时间，格式为yyyy-MM-dd HH:mm:ss.SS，示例值：2022-07-15 12:02:57.34",
          isRequire: "是"
        },
        {
          name: "nonce",
          type: "String",
          desc: "随机串，Base64编码后的加密使用的随机串，示例值：/irWbD1dvu78+1Ro",
          isRequire: "是"
        },
        {
          name: "ciphertext",
          type: "String",
          desc: "数据密文，Base64编码后的数据密文，示例值：F9rCWUK1ePtvLdvCMWDtn/spa0M4YCTX+pTAeEDa2pf0a0c=",
          isRequire: "是"
        }
      ]
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getDetail();
  },
  methods: {
    async getDetail() {
      var req = { id: this.id };
      await getApiNotifyDetail(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.form = data;
          this.requestJson = JSON.parse(this.form.decryptDesc);
        } else {
          this.$message.error(msg);
        }
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.json-scorll {
  overflow-y: auto;
  border: 1px solid #ebeef5;
}
</style>