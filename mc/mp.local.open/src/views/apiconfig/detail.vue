<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-form ref="form" :model="formData" label-width="230px" size="mini">
          <div class="mg-tit-bar">
            <h1>基础配置</h1>
          </div>
          <div class="mg-edit-box wd-1000">
            <el-form-item prop="bizId" label="接口业务类别：">
              <span>{{ formData.bizName }}</span>
            </el-form-item>
            <el-form-item prop="useType" label="使用属性：">
              <span>{{ useTypeEnum[formData.useType] }}</span>
            </el-form-item>
            <el-form-item prop="apiName" label="接口名称：">
              <span>{{ formData.apiName }}</span>
            </el-form-item>
            <el-form-item prop="desc" label="接口描述：">
              <span>{{ formData.desc }}</span>
            </el-form-item>
            <el-form-item prop="innerApiUrl" label="内部请求地址：">
              <span>{{ formData.innerApiUrl }}</span>
            </el-form-item>
            <el-form-item prop="innerApiVersion" label="当前版本：">
              <span>{{ formData.innerApiVersion }}</span>
            </el-form-item>
            <el-form-item prop="readTimeout" label="超时时间（秒）：">
              <span>{{ formData.readTimeout }}</span>
            </el-form-item>
            <el-form-item prop="apiUrl" label="外部请求地址：">
              <span>{{ formData.apiUrl }}</span>
            </el-form-item>
            <el-form-item prop="requestType" label="请求类型：">
              <span>{{ requestTypeEnum[formData.requestType] }}</span>
            </el-form-item>
            <el-form-item prop="paramType" label="数据格式：">
              <span>{{ paramTypeEnum[formData.paramType] }}</span>
            </el-form-item>
            <el-form-item prop="contentType" label="参数类型：">
              <span>{{ formData.contentType }}</span>
            </el-form-item>
            <el-form-item prop="isNeedCallback" label="是否存在回调：">
              <span>{{ formData.isNeedCallback ? "是" : "否" }}</span>
            </el-form-item>
          </div>

          <div class="mg-tit-bar">
            <h1>参数配置</h1>
          </div>
          <div class="mg-edit-box">
            <el-form-item label="请求入参："> </el-form-item>
            <el-form-item label="">
              <el-table
                :data="formData.requestParamsList"
                row-key="id"
                border
                default-expand-all
                :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
                style="width: 100%"
              >
                <el-table-column prop="innerName" label="内部参数" width="230">
                  <template slot-scope="scope">
                    <p>{{ scope.row.isCallbackParam ? "-" : scope.row.innerName }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="name" label="开放平台参数" width="200"> </el-table-column>
                <el-table-column prop="dataType" label="数据类型" width="100"> </el-table-column>
                <el-table-column prop="isRequire" label="是否必填" width="100">
                  <template slot-scope="scope">
                    <p>{{ optionEnum[scope.row.isRequire] }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="defaultVal" label="默认值" width="80"> </el-table-column>
                <el-table-column prop="needUrlDecoder" label="是否要urldecoder解码" width="80">
                  <template slot-scope="scope">
                    <p>{{ scope.row.needUrlDecoder ? "是" : "否" }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="desc" label="参数说明"> </el-table-column>
              </el-table>
            </el-form-item>
            <el-form-item label="返回参数："> </el-form-item>
            <el-form-item label="">
              <el-table
                :data="formData.responseParamsList"
                row-key="id"
                border
                default-expand-all
                :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
              >
                <el-table-column prop="innerName" label="内部参数" width="230"> </el-table-column>
                <el-table-column prop="name" label="开放平台参数" width="200"> </el-table-column>
                <el-table-column prop="dataType" label="数据类型" width="100"> </el-table-column>
                <el-table-column prop="isRequire" label="是否必填" width="100">
                  <template slot-scope="scope">
                    <p>{{ optionEnum[scope.row.isRequire] }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="isSensitive" label="是否敏感字段" width="120">
                  <template slot-scope="scope">
                    <p>{{ sensitiveEnum[scope.row.isSensitive] }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="needConvertImgPath" label="是否需转换图片路径" width="150">
                  <template slot-scope="scope">
                    <p>{{ scope.row.needConvertImgPath ? "是" : "否" }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="desc" label="参数说明"> </el-table-column>
              </el-table>
            </el-form-item>
          </div>

          <div class="mg-tit-bar">
            <h1>其他配置</h1>
          </div>
          <div class="mg-edit-box">
            <el-form-item label="请求入参枚举："> </el-form-item>
            <div v-for="actualEnumDataItem in requestEnumDataTables" :key="actualEnumDataItem.id">
              <el-form-item label=""> 所属参数 ：{{ actualEnumDataItem.name }} </el-form-item>
              <el-form-item label=""> 参数说明 ：{{ actualEnumDataItem.desc }} </el-form-item>
              <el-form-item label="">
                <el-table :data="actualEnumDataItem.enumData" border>
                  <el-table-column prop="name" label="枚举名" width="200"> </el-table-column>
                  <el-table-column prop="value" label="枚举值" width="200"> </el-table-column>
                  <el-table-column prop="desc" label="描述"> </el-table-column>
                </el-table>
              </el-form-item>
            </div>
            <el-form-item label="返回参数枚举："> </el-form-item>
            <div
              v-for="actualEnumDataItem in responseEnumDataTables"
              :key="actualEnumDataItem.name"
            >
              <el-form-item label=""> 所属参数 ：{{ actualEnumDataItem.name }} </el-form-item>
              <el-form-item label=""> 参数说明 ：{{ actualEnumDataItem.desc }} </el-form-item>
              <el-form-item label="">
                <el-table :data="actualEnumDataItem.enumData" border>
                  <el-table-column prop="name" label="枚举名" width="200"> </el-table-column>
                  <el-table-column prop="value" label="枚举值" width="200"> </el-table-column>
                  <el-table-column prop="desc" label="描述"> </el-table-column>
                </el-table>
              </el-form-item>
            </div>
            <el-form-item prop="returnCode" label="返回码："> </el-form-item>
            <el-form-item label="">
              <el-table :data="formData.returnCodeList" border>
                <el-table-column prop="code" label="返回码" width="200"> </el-table-column>
                <el-table-column prop="isPublic" label="是否公共" width="100">
                  <template slot-scope="scope">
                    <p>{{ publicEnum[scope.row.isPublic] }}</p>
                  </template>
                </el-table-column>
                <el-table-column prop="innerCode" width="200" label="内部返回码"> </el-table-column>
                <el-table-column prop="desc" label="说明"> </el-table-column>
              </el-table>
            </el-form-item>
          </div>

          <div class="mg-edit-box">
            <div class="mg-tit-bar">
              <h1>示例参数</h1>
            </div>
            <div class="mg-edit-box">
              <el-form-item prop="requestStr" label="请求示例：">
                <div class="json-scorll">
                  <json-viewer
                    :value="requestJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer>
                </div>
              </el-form-item>
              <el-form-item prop="returnStr" label="返回示例：">
                <div class="json-scorll">
                  <json-viewer
                    :value="responseJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer>
                </div>
              </el-form-item>
              <el-form-item prop="exceptionStr" label="异常示例：">
                <div class="json-scorll">
                  <json-viewer
                    :value="exceptionJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer>
                </div>
              </el-form-item>
            </div>

            <div class="mg-tit-bar">
              <h1>注意事项</h1>
            </div>
            <div class="mg-edit-box wd-1000">
              <el-form-item prop="remark" label="注意事项：">
                <span>{{ formData.remark }}</span>
              </el-form-item>
            </div>

            <div class="mg-tit-bar" v-if="formData.isNeedCallback">
              <h1>回调说明</h1>
            </div>
            <div class="mg-edit-box wd-1000" v-if="formData.isNeedCallback">
              <el-form-item prop="callbackDesc" label="回调场景">
                <div style="margin-top: -13px" v-html="formData.callbackDesc"></div>
              </el-form-item>
              <el-form-item label="回调规则"
                >我方在五秒内收不到响应会断掉连接，并且重新发起请求，总共重试三次；当接收成功后，http头部返回200表示接收ok，其他错误码我方后台会一律当做失败并发起重试。
              </el-form-item>
              <el-form-item label="通知报文"
                >通知是以POST方法访问开发者传输的CallbackUrl，通知的数据以JSON格式通过请求主体（BODY）传输。通知的数据包括了加密的消息体详情。
              </el-form-item>
              <el-form-item label="参数解密"
                >消息体采用AEAD_AES_256_GCM加密方式。下面详细描述对通知数据进行解密的流程：
                <p style="margin: 0px">1.用应用对应的消息体密钥，记为key。</p>
                <p style="margin: 0px">2.取得消息体参数nonce。</p>
                <p style="margin: 0px">
                  3.使用key和nonce，对数据密文ciphertext进行解密，得到JSON形式的资源对象。
                </p>
              </el-form-item>
              <el-form-item label="通知签名"
                >加密不能保证通知请求来自我方。我方会对发送给开发者的通知进行签名，并将签名值放在通知的HTTP头部。开发者应当验证签名，以确认请求来自我方，而不是其他的第三方。
              </el-form-item>
              <el-form-item label="通知参数">
                <el-table :data="callbackParamTable" style="width: 100%">
                  <el-table-column prop="name" label="参数名" width="180"> </el-table-column>
                  <el-table-column prop="type" label="类型"> </el-table-column>
                  <el-table-column prop="isRequire" label="必填"> </el-table-column>
                  <el-table-column prop="desc" label="描述"> </el-table-column>
                </el-table>
              </el-form-item>
              <el-form-item label="回调示例">
                <div class="json-scorll">
                  <json-viewer
                    :value="notifyDemoJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer>
                </div>
              </el-form-item>
              <el-form-item label="消息体解密后示例">
                <div class="json-scorll">
                  <json-viewer
                    :value="callbackJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer>
                </div>
              </el-form-item>
              <el-form-item label="消息体成功通知参数">
                <el-table
                  :data="formData.callbackParamList"
                  row-key="id"
                  border
                  default-expand-all
                  :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
                  style="width: 100%"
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
              <el-form-item label="回调应答">
                http应答码为200且返回状态码为1才会当做接收成功，否则会重试。
                <el-table :data="callbackResponseTable" style="width: 100%">
                  <el-table-column prop="name" label="参数名" width="180"> </el-table-column>
                  <el-table-column prop="type" label="类型"> </el-table-column>
                  <el-table-column prop="isRequire" label="必填"> </el-table-column>
                  <el-table-column prop="desc" label="描述"> </el-table-column>
                </el-table>
                <div style="margin-top: 15px; margin-bottom: 15px">示例值</div>
                <div class="json-scorll">
                  <json-viewer
                    :value="responseDemoJson"
                    :expand-depth="6"
                    :copyable="customCopy"
                  ></json-viewer></div
              ></el-form-item>
            </div>

            <el-form-item>
              <el-button size="medium" type="primary" @click="$router.go(-1)">返回</el-button>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { getApiConfig } from "@/api/apiconfig";
import JsonViewer from "vue-json-viewer";
export default {
  name: "apiConfigDetail",
  components: { JsonViewer },
  data() {
    return {
      customCopy: { copyText: "复制", copiedText: "已复制", timeout: 2000 },
      id: null,
      useTypeEnum: {
        1: "标准",
        2: "定制"
      },
      requestTypeEnum: {
        1: "POST"
      },
      paramTypeEnum: {
        1: "JSON"
      },
      optionEnum: {
        false: "否",
        true: "是"
      },
      publicEnum: {
        false: "否",
        true: "是"
      },
      sensitiveEnum: {
        false: "否",
        true: "是"
      },
      formData: {},
      requestEnumDataTables: [],
      responseEnumDataTables: [],
      requestJson: {},
      responseJson: {},
      exceptionJson: {},
      callbackJson: {},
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
    this.getApiConfig();
  },
  methods: {
    async getApiConfig() {
      var req = { id: this.id };
      await getApiConfig(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.formData = data;
          this.requestJson = JSON.parse(this.formData.requestStr);
          this.responseJson = JSON.parse(this.formData.returnStr);
          this.exceptionJson = JSON.parse(this.formData.exceptionStr);
          this.callbackJson = JSON.parse(this.formData.decryptDesc);
        } else {
          this.$message.error(msg);
        }
      });
      this.handelRequestEnums(this.formData.requestParamsList);
      this.handelResponseEnums(this.formData.responseParamsList);
    },
    handelRequestEnums(paramsList) {
      for (let param of paramsList) {
        if (param && param.enumData && param.enumData.length > 0) {
          this.requestEnumDataTables.push(param);
        }
        if (param && param.children && param.children.length > 0) {
          this.handelRequestEnums(param.children);
        }
      }
    },
    handelResponseEnums(paramsList) {
      for (let param of paramsList) {
        if (param && param.enumData && param.enumData.length > 0) {
          this.responseEnumDataTables.push(param);
        }
        if (param && param.children && param.children.length > 0) {
          this.handelResponseEnums(param.children);
        }
      }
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
.json-scorll {
  overflow-y: auto;
  border: 1px solid #ebeef5;
}
</style>
