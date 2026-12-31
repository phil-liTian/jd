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
                <el-table-column prop="innerName" label="内部参数" width="230"> </el-table-column>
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
        1: "POST",
        2: "GET"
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
      exceptionJson: {}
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
