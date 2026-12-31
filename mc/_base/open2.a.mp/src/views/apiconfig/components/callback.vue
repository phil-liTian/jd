<template>
  <div>
    <div class="mg-tit-bar">
      <h1>回调说明</h1>
    </div>
    <div class="mg-edit-box">
      <el-form ref="form" :model="form" :rules="rules" label-width="170px" size="large">
        <el-form-item prop="callbackDesc" label="回调场景">
          <Editor v-model="form.callbackDesc" class="ht-250 wd-800"></Editor
        ></el-form-item>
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
        <el-form-item label="回调示例">
          <div class="json-scorll">
            <json-viewer
              :value="notifyDemoJson"
              :expand-depth="6"
              :copyable="customCopy"
            ></json-viewer>
          </div>
        </el-form-item>
        <el-form-item prop="decryptDesc" label="消息体解密后示例">
          <el-input
            v-model="form.decryptDesc"
            type="textarea"
            :autosize="{ minRows: 2, maxRows: 10 }"
            class="wd-400"
            clearable
          ></el-input>
        </el-form-item>
        <el-form-item label="消息体成功通知参数" prop="callbackParamList">
          <el-button type="primary" size="small" @click="showParamForm()">添加参数</el-button>
          仅用于生成说明文档
        </el-form-item>
        <el-form-item label="">
          <el-table
            :data="form.callbackParamList"
            row-key="indexNum"
            border
            default-expand-all
            :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
            style="width: 80%"
          >
            <el-table-column prop="indexNum" label="序号"> </el-table-column>
            <el-table-column prop="name" label="参数名称" width="150"> </el-table-column>
            <el-table-column prop="dataType" label="数据类型" width="100"> </el-table-column>
            <el-table-column prop="isRequire" label="是否必填" width="100">
              <template slot-scope="scope">
                <p>{{ scope.row.isRequire ? "是" : "否" }}</p>
              </template>
            </el-table-column>
            <el-table-column prop="desc" label="参数说明" width="200"> </el-table-column>
            <el-table-column label="操作">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="showParamRow(scope.row)"
                  v-if="opt != 'limitEdit' || scope.row.hotEditFlag"
                  >编辑</el-button
                >
                <el-button type="text" size="small" @click="addChildParam(scope.row)"
                  >添加子结构</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="deleteParam(scope.row)"
                  v-if="opt != 'limitEdit' || scope.row.hotEditFlag"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </el-form-item>
        <el-form-item label="回调应答">
          http应答码为200且返回状态码为1才会当做接收成功，否则会重试。
          <el-table :data="callbackResponseTable" style="width: 80%">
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
            ></json-viewer>
          </div>
        </el-form-item>
      </el-form>
    </div>

    <!-- 请求入参弹窗 -->
    <el-dialog
      title="请求入参"
      :visible.sync="paramDialogVisible"
      width="50%"
      @close="cancelParamForm()"
    >
      <div class="mg-con-box">
        <div class="mg-edit-box">
          <el-form :model="paramForm" ref="paramForm" :rules="paramFormRules" label-width="150px">
            <el-form-item prop="name" label="参数名称">
              <el-input
                v-model="paramForm.name"
                class="wd-400"
                placeholder="请输入参数名称"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item prop="dataType" label="数据类型">
              <el-select v-model="paramForm.dataType" placeholder="请选择">
                <el-option value="String" key="String"></el-option>
                <el-option value="Long" key="Long"></el-option>
                <el-option value="Json" key="Json"></el-option>
                <el-option value="Integer" key="Integer"></el-option>
                <el-option value="Double" key="Double"></el-option>
                <el-option value="DateTime" key="DateTime"></el-option>
                <el-option value="Boolean" key="Boolean"></el-option>
                <el-option value="List" key="List"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="isRequire" label="是否必填">
              <el-select v-model="paramForm.isRequire" placeholder="请选择">
                <el-option label="是" :value="true" key="1"></el-option>
                <el-option label="否" :value="false" key="0"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="desc" label="参数说明">
              <el-input
                v-model="paramForm.desc"
                class="wd-400"
                placeholder="请输入参数说明"
                clearable
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 5 }"
              ></el-input>
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="cancelParamForm()">取消</el-button>
              <el-button type="primary" @click="saveParamForm()">保存</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Editor from "@/components/Editor";
import JsonViewer from "vue-json-viewer";
export default {
  components: { Editor, JsonViewer },
  props: {
    opt: {
      type: String | Number,
      default: ""
    },
    callbackDesc: {
      type: String | Number,
      default: ""
    },
    decryptDesc: {
      type: String | Number,
      default: ""
    },
    paramList: {
      type: Array,
      default: function () {
        return [];
      }
    }
  },
  data() {
    return {
      form: {
        callbackDesc: "",
        decryptDesc: "",
        callbackParamList: []
      },
      rules: {
        callbackDesc: [{ required: true, message: "请输入通知场景", trigger: "blur" }],
        decryptDesc: [{ required: true, message: "请输入消息体解密后示例", trigger: "blur" }],
        callbackParamList: [{ required: true, message: "请添加通知参数", trigger: "blur" }]
      },
      indexNum: 1,
      paramFormRules: {
        name: [{ required: true, message: "请输入参数名称", trigger: "blur" }],
        dataType: [{ required: true, message: "请选择数据类型", trigger: "blur" }],
        desc: [{ required: true, message: "请输入参数说明", trigger: "blur" }],
        isRequire: [{ required: true, message: "请选择是否必填", trigger: "blur" }]
      },
      paramForm: {
        name: "",
        dataType: "",
        isRequire: false,
        desc: "",
        indexNum: ""
      },
      editParamRow: {
        name: "",
        dataType: "",
        isRequire: false,
        desc: "",
        indexNum: ""
      },
      parentParamRow: {},
      paramDialogVisible: false,
      addChildParamFlag: false,
      isEditParamFlag: false,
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
  mounted() {
    if (this.paramList.length > 0) {
      this.onOpen(this.callbackDesc, this.decryptDesc, this.paramList);
    }
  },
  methods: {
    onOpen(callbackDesc, decryptDesc, paramList) {
      this.form.callbackParamList = paramList;
      this.form.callbackDesc = callbackDesc;
      this.form.decryptDesc = decryptDesc;
      this.handelCallbackParamList(this.form.callbackParamList);
    },
    handelCallbackParamList(callbackParamList) {
      if (callbackParamList == null) {
        this.form.callbackParamList = [];
        return;
      }
      for (let callbackParam of callbackParamList) {
        if (callbackParam) {
          this.$set(callbackParam, "indexNum", callbackParam.sortNum);
          if (callbackParam.indexNum >= this.indexNum) {
            this.indexNum = callbackParam.sortNum + 1;
          }
        }
        if (callbackParam && callbackParam.children && callbackParam.children.length > 0) {
          this.handelCallbackParamList(callbackParam.children);
        }
      }
    }, // 添加参数dialog显示
    showParamForm() {
      this.paramDialogVisible = true;
      this.addChildParamFlag = false;
      this.isEditParamFlag = false;
    },
    // 关闭弹窗
    cancelParamForm() {
      this.paramDialogVisible = false;
      this.addChildParamFlag = false;
      this.isEditParamFlag = false;
      // 还原默认值
      this.paramForm = this.$options.data().paramForm;
    },
    validateForm() {
      let result = true;
      this.$refs.form.validate(async valid => {
        if (!valid) {
          result = false;
          return;
        }
      });
      return result;
    },
    // 保存参数
    saveParamForm() {
      this.$refs.paramForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.addChildParamFlag) {
          // 添加子节点
          if (this.parentParamRow.hasOwnProperty("children") && this.parentParamRow.children) {
            if (this.opt == "limitEdit") {
              this.paramForm.hotEditFlag = true;
            }
            let target = JSON.parse(JSON.stringify(this.paramForm));
            this.$set(target, "sortNum", this.indexNum);
            this.$set(target, "indexNum", this.indexNum++);
            this.parentParamRow.children.push(target);
          } else {
            let children = [];
            if (this.opt == "limitEdit") {
              this.paramForm.hotEditFlag = true;
            }
            let target = JSON.parse(JSON.stringify(this.paramForm));
            this.$set(target, "sortNum", this.indexNum);
            this.$set(target, "indexNum", this.indexNum++);
            children.push(target);
            this.$set(this.parentParamRow, "children", children);
          }
        } else {
          if (this.isEditParamFlag) {
            // 编辑参数
            this.$set(this.editParamRow, "name", this.paramForm.name);
            this.$set(this.editParamRow, "dataType", this.paramForm.dataType);
            this.$set(this.editParamRow, "isRequire", this.paramForm.isRequire);
            this.$set(this.editParamRow, "desc", this.paramForm.desc);
            if (this.opt == "limitEdit") {
              this.$set(this.editParamRow, "hotEditFlag", this.paramForm.hotEditFlag);
            }
          } else {
            // 新增参数
            if (this.opt == "limitEdit") {
              this.paramForm.hotEditFlag = true;
            }
            let target = JSON.parse(JSON.stringify(this.paramForm));
            this.$set(target, "sortNum", this.indexNum);
            this.$set(target, "indexNum", this.indexNum++);
            this.form.callbackParamList.push(target);
          }
        }
        // 还原默认值
        this.paramForm = this.$options.data().paramForm;
        this.paramDialogVisible = false;
      });
    },
    // 打开编辑窗口
    showParamRow(row) {
      this.paramForm = { ...row };
      this.isEditParamFlag = true;
      this.paramDialogVisible = true;
      // 找到真实的编辑的那一行
      this.editParamRow = this.findActualEditRow(row.indexNum, this.form.callbackParamList);
    },
    findActualEditRow(indexNum, paramsList) {
      let index = paramsList.findIndex(function (item) {
        return item.indexNum == indexNum;
      });

      if (index == -1) {
        for (let param of paramsList) {
          if (param && param.children && param.children.length > 0) {
            let obj = this.findActualEditRow(indexNum, param.children);
            if (obj) {
              return obj;
            }
          }
        }
      } else {
        return paramsList[index];
      }

      return;
    },
    // 添加子结构前置准备复制工作
    addChildParam(row) {
      this.parentParamRow = row;
      this.addChildParamFlag = true;
      this.paramDialogVisible = true;
    },
    // 删除参数
    deleteParam(row) {
      let indexNum = row.indexNum;
      // 根据indexNum找到真正的行索引
      this.findActualRowAndDelete(indexNum, this.form.callbackParamList);
    },
    // 删除参数
    findActualRowAndDelete(indexNum, paramsList) {
      let index = paramsList.findIndex(function (item) {
        return item.indexNum == indexNum;
      });

      if (index == -1) {
        for (let param of paramsList) {
          if (param && param.children && param.children.length > 0) {
            this.findActualRowAndDelete(indexNum, param.children);
          }
        }
      } else {
        paramsList.splice(index, 1);
        return;
      }

      return;
    }
  }
};
</script>
<style lang="scss" scoped>
.json-scorll {
  overflow-y: auto;
  border: 1px solid #ebeef5;
  width: 80%;
}
</style>