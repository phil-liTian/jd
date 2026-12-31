<template>
    <div class="app-container">
      <div class="mg-box">
        <div class="mg-tit-bar">
          <h1>{{ this.$route.meta.title }}</h1>
        </div>
        <div class="mg-con-box">
          <div class="mg-edit-box">
            <el-form
              style="width: 1200px; margin: 0 auto"
              ref="form"
              :model="form"
              :rules="rules"
              label-width="170px"
              size="large"
            >
              <el-form-item>
                请填写通知订阅信息，此信息需要你拥有自己的服务器资源。填写的URL需要正确响应我方验证URL的请求。具体说明请阅读说明文档。
                重试机制：我方在五秒内收不到响应会断掉连接，并且重新发起请求，总共重试三次；当接收成功后，http头部返回xx表示接收ok，其他错误码我方后台会一律当做失败并发起重试。
              </el-form-item>
              <el-form-item label="">
                <el-button
                  type="primary"
                  size="small"
                  @click="showAppNotifyDialog('add')"
                  v-if="checkPermission('AddAppNotify')"
                  >添加订阅通知</el-button
                >
              </el-form-item>
              <el-form-item label="">
                <el-table :data="form.notifyList">
                  <el-table-column prop="id" label="序号" width="80"> </el-table-column>
                  <el-table-column prop="notifyId" label="通知id" width="80"> </el-table-column>
                  <el-table-column prop="notifyCode" label="通知Code" width="120"> </el-table-column>
                  <el-table-column prop="notifyName" label="通知名称" width="120"> </el-table-column>
                  <el-table-column prop="bizId" label="业务类别" width="100">
                    <template slot-scope="scope">
                      <p>{{ getBizName(scope.row.bizId) }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column prop="notifyUrl" label="URL" width="200" show-overflow-tooltip>
                  </el-table-column>
                  <el-table-column prop="status" label="订阅状态" width="150">
                    <template slot-scope="scope">
                      <p>{{ scope.row.status == 1 ? "开启" : "关闭" }}</p>
                    </template>
                  </el-table-column>
                  <el-table-column label="操作" fixed="right" width="200"
                    ><template slot-scope="scope">
                      <el-button
                        type="text"
                        size="small"
                        @click="updateNotifyStatus(scope.row, 1)"
                        v-if="scope.row.status == 0 && checkPermission('EnableAppNotify')"
                        >开启</el-button
                      ><el-button
                        type="text"
                        size="small"
                        @click="updateNotifyStatus(scope.row, 0)"
                        v-if="scope.row.status == 1 && checkPermission('DisableAppNotify')"
                        >关闭</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        v-if="scope.row.status == 0 && checkPermission('EditAppNotify')"
                        @click="showAppNotifyDialog('edit', scope.row, scope.$index)"
                        >编辑</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        @click="deleteNotify(scope.row.id, scope.$index)"
                        v-if="scope.row.status == 0 && checkPermission('DeleteAppNotify')"
                        >删除</el-button
                      >
                      <el-button
                        type="text"
                        size="small"
                        v-if="scope.row.docId != null"
                        @click="previewDoc(scope.row)"
                        >说明文档</el-button
                      >
                    </template></el-table-column
                  >
                </el-table>
              </el-form-item>
            </el-form>
          </div>
        </div>
  
        <!-- 新增通知业务弹窗 -->
        <el-dialog
          :title="isEditNotifyFlag ? '编辑通知业务' : '新增通知业务'"
          :visible.sync="appNotifyDialogVisible"
          width="50%"
          @close="cancelAppNotifyForm()"
        >
          <div class="mg-con-box">
            <div class="mg-edit-box">
              <el-form
                :model="appNotifyForm"
                ref="appNotifyForm"
                :rules="appNotifyFormRules"
                label-width="150px"
              >
                <el-form-item prop="notifyId" label="通知名称">
                  <el-select
                    v-model="appNotifyForm.notifyId"
                    placeholder="请选择"
                    :disabled="isEditNotifyFlag"
                    @change="selectApiNotify"
                  >
                    <el-option
                      v-for="item in apiNotifyList"
                      :key="item.id"
                      :label="item.name"
                      :value="item.id"
                    />
                  </el-select>
                </el-form-item>
                <el-form-item label="通知业务文档">
                  <el-button type="primary" @click="previewDocV2">点击查看</el-button>
                </el-form-item>
                <el-form-item prop="notifyUrl" label="URL">
                  <el-input
                    v-model="appNotifyForm.notifyUrl"
                    class="wd-400"
                    placeholder="请输入"
                    clearable
                  ></el-input>
                  <p>注：填写的URL需要正确响应我方验证URL的请求。</p>
                </el-form-item>
                <el-form-item>
                  <el-button type="primary" @click="saveAppNotifyForm()">保存</el-button>
                  <el-button type="primary" @click="checkNotifyUrl()">验证</el-button>
                </el-form-item>
              </el-form>
            </div>
          </div>
        </el-dialog>
      </div>
    </div>
  </template>
  <script>
  import config from '@/utils/config'
  import Over from "@/components/Over";
  import {
    addAppNotify,
    updateAppNotify,
    updateAppNotifyStatus,
    deleteAppNotify,
    checkUrl,
    getNotifyList
  } from "@/api/app";
  import { getApiNotifyDownList } from "@/api/apiNotify";
  import { getBizList } from "@/api/basic";
  export default {
    components: {
      Over
    },
    data() {
      return {
        appId: "",
        form: {
          notifyList: []
        },
        rules: {},
        bizList: [],
        apiNotifyList: [],
        appNotifyForm: {
          appId: "",
          notifyId: "",
          notifyCode: "",
          notifyName: "",
          bizId: "",
          notifyUrl: "",
          status: 0
        },
        appNotifyFormRules: {
          notifyId: [{ required: true, message: "请选择通知名称", trigger: "change" }],
          notifyUrl: [{ required: true, message: "请输入URL", trigger: "blur" }]
        },
        appNotifyDialogVisible: false,
        isEditNotifyFlag: false,
        editIndex: 0,
        previewDocId: 0
      };
    },
    created() {
      this.appId = this.$route.query.appId;
    },
    mounted() {
      this.getDetail();
      this.getBizList();
      this.getApiNotifyDownList();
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
      async getApiNotifyDownList() {
        let req = { status: 3 };
        await getApiNotifyDownList(req).then(res => {
          let { bizCode, msg, data } = res.d || {};
          if (bizCode == 1) {
            this.apiNotifyList = data;
          } else {
            this.$message.error(msg);
          }
        });
      },
      async getDetail() {
        let res = await getNotifyList({ appId: this.appId });
        this.form.notifyList = res.d.data;
      },
      // 添加订阅dialog显示
      showAppNotifyDialog(type, row, index) {
        this.appNotifyDialogVisible = true;
        this.isEditNotifyFlag = false;
        if (type == "edit") {
          this.appNotifyForm = { ...row };
          this.editIndex = index;
          this.isEditNotifyFlag = true;
          this.previewDocId = row.docId;
        } else {
          this.previewDocId = 0;
        }
      },
      cancelAppNotifyForm() {
        this.appNotifyDialogVisible = false;
        this.appNotifyForm = this.$options.data().appNotifyForm;
        this.previewDocId = 0;
      },
      async saveAppNotifyForm() {
        this.$refs.appNotifyForm.validate(async valid => {
          if (!valid) {
            return;
          }
  
          let checkResult = await this.checkNotifyUrl();
          if (!checkResult) {
            return;
          }
  
          let res;
          if (this.appNotifyForm.id > 0) {
            res = await updateAppNotify(this.appNotifyForm);
          } else {
            this.appNotifyForm.appId = this.appId;
            res = await addAppNotify(this.appNotifyForm);
          }
  
          let { bizCode, msg, data } = res.d || {};
          if (bizCode == 1) {
            this.appNotifyDialogVisible = false;
            if (this.appNotifyForm.id > 0) {
              var row = this.form.notifyList[this.editIndex];
              row.notifyUrl = this.appNotifyForm.notifyUrl;
            } else {
              this.appNotifyForm.id = data.id;
              this.appNotifyForm.status = data.status;
              this.form.notifyList.push(this.appNotifyForm);
            }
            this.$message.success("保存成功");
            this.appNotifyForm = this.$options.data().appNotifyForm;
          } else {
            this.$message.error(msg);
          }
        });
      },
      updateNotifyStatus(row, state) {
        if (state == 0) {
          this.$confirm("关闭后将不再接收该通知，是否确认关闭", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              this.doUpdateNotifyStatus(row, state);
              row.status = state;
            })
            .catch(() => {});
        } else {
          this.doUpdateNotifyStatus(row, state);
          row.status = state;
        }
      },
      doUpdateNotifyStatus(row, state) {
        if (row.id) {
          let req = { id: row.id, status: state };
          updateAppNotifyStatus(req).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              row.status = state;
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        }
      },
      async deleteNotify(id, index) {
        let req = { id: id };
        this.$confirm("是否确认删除", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            deleteAppNotify(req).then(res => {
              let { bizCode, msg } = res.d || {};
              if (bizCode == 1) {
                this.$message.success("删除成功");
                this.form.notifyList.splice(index, 1);
              } else {
                this.$message.error(msg);
              }
            });
          })
          .catch(() => {});
      },
      selectApiNotify(notifyId) {
        let apiNotify = this.apiNotifyList.find(item => item.id == notifyId);
        this.appNotifyForm.notifyCode = apiNotify.code;
        this.appNotifyForm.notifyName = apiNotify.name;
        this.appNotifyForm.bizId = apiNotify.bizId;
        this.previewDocId = apiNotify.docId;
      },
      getBizName(bizId) {
        let bizItem = this.bizList.find(item => item.id == bizId);
        if (bizItem) {
          return bizItem.name;
        }
      },
      async checkNotifyUrl() {
        let req = { url: this.appNotifyForm.notifyUrl };
        let correct = true;
        let res = await checkUrl(req);
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          if (data) {
            this.$message.success("url验证成功");
          } else {
            this.$message.error("url验证失败");
            correct = false;
          }
        } else {
          this.$message.error(msg);
          correct = false;
        }
        return correct;
      },
      previewDoc(row) {
        let url = `${config.docPreviewUrl}` + row.docId;
        window.open(url, "_blank");
      },
      previewDocV2() {
        if (this.previewDocId < 1) {
          this.$message.error("请先选择通知");
          return;
        }
        let url = `${config.docPreviewUrl}` + this.previewDocId;
        window.open(url, "_blank");
      }
    }
  };
  </script>
  <style lang="scss" scoped>
  ::v-deep .avatar-uploader .el-upload {
    border: 1px dashed #d9d9d9;
    border-radius: 6px;
    cursor: pointer;
    position: relative;
    overflow: hidden;
  }
  .avatar-uploader .el-upload:hover {
    border-color: #409eff;
  }
  .avatar-uploader-icon {
    font-size: 28px;
    color: #8c939d;
    width: 200px;
    height: 200px;
    line-height: 200px;
    text-align: center;
  }
  .avatar {
    width: 200px;
    height: 200px;
    display: block;
  }
  </style>