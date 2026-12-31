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
            <el-form-item prop="bizId" label="业务类别">
              <el-select
                v-model="form.bizId"
                class="wd-400"
                clearable
                placeholder="请选择"
                @change="selectBizIdHadle"
                filterable
              >
                <el-option
                  v-for="item in bizList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item prop="useType" label="使用属性">
              <el-select v-model="form.useType" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="标准"></el-option>
                <el-option :value="2" label="定制"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="code" label="通知Code">
              <el-input
                v-model="form.code"
                class="wd-400"
                clearable
                placeholder="请输入"
                maxlength="32"
                show-word-limit
                :disabled="opt != 1"
              />
            </el-form-item>
            <el-form-item prop="name" label="通知名称">
              <el-input
                v-model="form.name"
                class="wd-400"
                clearable
                placeholder="请输入"
                maxlength="16"
                show-word-limit
              />
            </el-form-item>
            <el-form-item prop="version" label="当前版本">
              <el-select v-model="form.version" class="wd-400" clearable placeholder="请选择">
                <el-option value="V1" label="V1"></el-option>
                <el-option value="V2" label="V2"></el-option>
                <el-option value="V3" label="V3"></el-option>
                <el-option value="V4" label="V4"></el-option>
                <el-option value="V5" label="V5"></el-option>
                <el-option value="V6" label="V6"></el-option>
                <el-option value="V7" label="V7"></el-option>
                <el-option value="V8" label="V8"></el-option>
                <el-option value="V9" label="V9"></el-option>
                <el-option value="V10" label="V10"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="source"  label="接口来源"  v-if="displaySource">
              <el-radio-group v-model="form.source" :disabled="opt==4||opt==3" @change="sourceChage">
                <el-radio :label="0">内部接口</el-radio>
                <!-- <el-radio :label="1">魔方接口</el-radio> -->
              </el-radio-group>
            </el-form-item>
          </div>
          <div class="mg-tit-bar">
            <h1>通知说明</h1>
          </div>

          <div class="mg-edit-box">
            <el-form-item prop="desc" label="通知场景">
              <Editor v-model="form.desc" class="ht-250 wd-800"></Editor
            ></el-form-item>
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
                <el-table-column prop="desc" label="描述"> </el-table-column> </el-table
            ></el-form-item>
            <el-form-item label="通知示例"
              ><div class="json-scorll">
                <json-viewer
                  :value="notifyDemoJson"
                  :expand-depth="6"
                  :copyable="customCopy"
                ></json-viewer>
              </div>
            </el-form-item>
           </div>
            <el-form-item prop="decryptDesc" label="消息体解密后示例">
              <el-input
                v-model="form.decryptDesc"
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 10 }"
                class="wd-400"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="消息体成功通知参数" prop="notifyParamList">
              <el-button type="primary" size="small" @click="showParamForm()">添加参数</el-button>
              仅用于生成说明文档
            </el-form-item>
            <el-form-item label="">
              <el-table
                :data="form.notifyParamList"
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
                      v-if="opt < 3 || scope.row.hotEditFlag"
                      >编辑</el-button
                    >
                    <el-button type="text" size="small" @click="addChildParam(scope.row)"
                      >添加子结构</el-button
                    >
                    <el-button
                      type="text"
                      size="small"
                      @click="deleteParam(scope.row)"
                      v-if="opt < 3 || scope.row.hotEditFlag"
                      >删除</el-button
                    >
                  </template>
                </el-table-column>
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
            <el-button @click="$router.go(-1)">取消</el-button>
            <el-button type="primary" @click.prevent="onSubmit()">保存</el-button>
          </el-form-item>
        </el-form>
      </div>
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
import Over from "@/components/Over";
import Editor from "@/components/Editor";
import JsonViewer from "vue-json-viewer";
import { getApiNotifyDetail, addApiNotify, updateApiNotify } from "@/api/apiNotify";
import { getBizList } from "@/api/basic";
export default {
  components: {
    Over,
    Editor,
    JsonViewer
  },
  data() {
    return {
      opt: null,
      displaySource:process.env.VUE_APP_Open_Source,
      form: {
        bizId: "",
        useType: "",
        name: "",
        version: "",
        desc: "",
        decryptDesc: "",
        notifyParamList: [],
        source:0
      },
      rules: {
        bizId: [{ required: true, message: "请选择接口业务类别", trigger: "change" }],
        useType: [{ required: true, message: "请选择使用属性", trigger: "change" }],
        code: [
          { required: true, message: "请输入通知Code", trigger: "blur" }
        ],
        name: [{ required: true, message: "请输入通知名称", trigger: "blur" }],
        version: [{ required: true, message: "请选择当前版本", trigger: "change" }],
        desc: [{ required: true, message: "请输入通知场景", trigger: "blur" }],
        decryptDesc: [{ required: true, message: "请输入消息体解密后示例", trigger: "blur" }],
        notifyParamList: [{ required: true, message: "请添加通知参数", trigger: "blur" }]
      },
      bizList: [],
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
    this.form.id = this.$route.query.id;
    this.opt = this.$route.query.opt;
  },
  mounted() {
    this.getBizList();
    this.getDetail();
  },
  methods: {
    async getBizList() {
      await getBizList().then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.bizList = data;
        } else {
          this.$message.error(msg);
        }
      });
    },
    selectBizIdHadle(bizId) {
      let bizItem = this.bizList.find(item => item.id == bizId);
      this.form.bizName = bizItem.name;
    },
    async getDetail() {
      if (this.opt == 1) {
        return;
      }

      var req = { id: this.form.id };
      await getApiNotifyDetail(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.form = data;
          this.requestJson = JSON.parse(this.form.decryptDesc);
          this.handelNotifyParamList(this.form.notifyParamList);
          if (this.opt == 3) {
            let num = data.version.slice(1) * 1 + 1;
            this.form.version = "V" + num;
          }
        } else {
          this.$message.error(msg);
        }
      });
    },
    handelNotifyParamList(notifyParamList) {
      if (notifyParamList == null) {
        this.form.notifyParamList = [];
        return;
      }
      for (let notifyParam of notifyParamList) {
        if (notifyParam) {
          this.$set(notifyParam, "indexNum", notifyParam.sortNum);
          if (notifyParam.indexNum >= this.indexNum) {
            this.indexNum = notifyParam.sortNum + 1;
          }
        }
        if (notifyParam && notifyParam.children && notifyParam.children.length > 0) {
          this.handelNotifyParamList(notifyParam.children);
        }
      }
    },
    onSubmit() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        let req = this.form;
        if (this.opt == 3) {
          req.hotEditFlag = true;
          req.refNotifyId = this.form.id;
        } else if (this.opt == 4) {
          req.hotEditFlag = true;
        }

        let res;
        if (this.opt == 1 || this.opt == 3) {
          res = await addApiNotify(req);
        } else if (this.opt == 2 || this.opt == 4) {
          res = await updateApiNotify(req);
        }

        let { bizCode, msg } = res.d || {};
        if (bizCode == 1) {
          this.$message.success("保存成功");
          this.$router.go(-1);
        } else {
          this.$message.error(msg);
        }
      });
    },
    // 添加参数dialog显示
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
    // 保存参数
    saveParamForm() {
      this.$refs.paramForm.validate(async valid => {
        if (!valid) {
          return;
        }

        if (this.addChildParamFlag) {
          // 添加子节点
          if (this.parentParamRow.hasOwnProperty("children") && this.parentParamRow.children) {
            if (this.opt == 3 || this.opt == 4) {
              this.paramForm.hotEditFlag = true;
            }
            let target = JSON.parse(JSON.stringify(this.paramForm));
            this.$set(target, "sortNum", this.indexNum);
            this.$set(target, "indexNum", this.indexNum++);
            this.parentParamRow.children.push(target);
          } else {
            let children = [];
            if (this.opt == 3 || this.opt == 4) {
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
            if (this.opt == 3 || this.opt == 4) {
              this.$set(this.editParamRow, "hotEditFlag", this.paramForm.hotEditFlag);
            }
          } else {
            // 新增参数
            if (this.opt == 3 || this.opt == 4) {
              this.paramForm.hotEditFlag = true;
            }
            let target = JSON.parse(JSON.stringify(this.paramForm));
            this.$set(target, "sortNum", this.indexNum);
            this.$set(target, "indexNum", this.indexNum++);
            this.form.notifyParamList.push(target);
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
      this.editParamRow = this.findActualEditRow(row.indexNum, this.form.notifyParamList);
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
      this.findActualRowAndDelete(indexNum, this.form.notifyParamList);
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