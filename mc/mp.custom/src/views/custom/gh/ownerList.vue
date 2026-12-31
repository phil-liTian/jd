<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="getOwnerList" :ResetFun="resetFun">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="业主手机号">
                  <el-input v-model="searchData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="会员手机号">
                  <el-input v-model="searchData.CardMobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button plain size="small" @click="exportdata" type="primary">导出</el-button>

          <el-upload class="upload-demo" :action="uploadUrl" :on-success="uploadFile" :show-file-list="false"
            style="margin-left: 20px;">
            <el-button plain size="small" type="primary">导入</el-button>
          </el-upload>
          <el-button plain size="small" @click="addData" type="primary" style="margin-left: 20px;">新增</el-button>
          <el-button plain size="small" @click="updateConfig()" style="margin-left: 10px"
            type="primary">设置业主认证范围</el-button>
          <el-button plain size="small" @click="goInviteRecord()" style="margin-left: 10px"
            type="primary">业主邀请记录</el-button>
          <el-button size="small" @click="downloadTemp()" style="margin-left: 10px"><i
              class="el-icon-download"></i>下载批量导入模板</el-button>
        </template>

        <template #TableContent>
          <el-table-column label="业主信息" align="center">
            <el-table-column prop="Mobile" label="手机号"></el-table-column>
            <el-table-column prop="UserName" label="姓名"></el-table-column>
            <el-table-column prop="Address" label="地址" show-overflow-tooltip></el-table-column>
          </el-table-column>
          <el-table-column label="会员信息" align="center">
            <el-table-column prop="Mobile" label="手机号">
              <template slot-scope="{ row }">
                <template v-if="row.UserId">
                  {{ row.CardMobile || row.Mobile }}
                </template>
              </template>
            </el-table-column>
            <el-table-column prop="CardNo" label="会员卡号"></el-table-column>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间"></el-table-column>
          <el-table-column prop="createTime" label="认证时间">
            <template slot-scope="{ row }">
              <template v-if="row.UserId">
                {{ row.AuthTime || row.updateTime }}
              </template>
            </template>
          </el-table-column>
          <el-table-column prop="Source" label="来源">
            <template slot-scope="{ row }">
              {{ row.SourceName }}
            </template>
          </el-table-column>
          <el-table-column prop="StatusName" label="状态"></el-table-column>
          <el-table-column prop="operation" label="操作">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateStatus(row, 2)" v-if="row.Status == 1">禁用
              </el-button>
              <el-button type="text" size="small" @click="updateStatus(row, 1)" v-if="row.Status == 2">启用
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog title="业主新增" :visible.sync="dialogFormVisible" width="30%" v-if="dialogFormVisible">
        <el-form label-width="90px" :model="saveForm" ref="saveForm" label-position="right">
          <el-form-item label="手机号：" :rules="[{ required: true, message: '手机号不能为空' }]" prop="Mobile">
            <el-input v-model="saveForm.Mobile" placeholder="请输入手机号" style="width: 80%"></el-input>
          </el-form-item>
          <el-form-item label="姓名：" prop="UserName">
            <el-input v-model="saveForm.UserName" style="width: 80%"></el-input>
          </el-form-item>
          <el-form-item label="地址：" prop="Address">
            <el-input v-model="saveForm.Address" style="width: 80%"></el-input>
          </el-form-item>
        </el-form>

        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogFormVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveData">确 定</el-button>
        </div>
      </el-dialog>

      <el-dialog title="选择卡等级" :visible.sync="dialogChangeCardFormVisible" width="30%"
        v-if="dialogChangeCardFormVisible">
        <el-form label-width="90px" :model="changeCardTypeForm" ref="changeCardTypeFormRef" label-position="right">
          <el-form-item label="卡等级：" prop="CardTypeId" :rules="[{ required: true, message: '请选择需要调整到的卡等级' }]">
            <el-select v-model="changeCardTypeForm.CardTypeId" placeholder="请选择">
              <el-option v-for="item in memberCard" :key="item.ID" :label="item.Title" :value="item.ID">
              </el-option>
            </el-select>
          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogChangeCardFormVisible = false">取 消</el-button>
          <el-button type="primary" @click="saveChangeCardData">确 定</el-button>
        </div>
      </el-dialog>

      <el-dialog title="设置业主认证范围" :visible.sync="dialogConfigFormVisible" width="30%" v-if="dialogConfigFormVisible">
        <el-form label-width="0px" :model="updateConfigData" ref="updateConfigDataRef" label-position="right">
          <el-link type="danger" style="margin-top: -26px;">此项目认证的业主城市范围，用于匹配第三方返回的buname，ALL表示全部城市</el-link>
          <el-form-item prop="configValueList">
            <el-tag :key="tag" v-for="tag in updateConfigData.configValueList" closable :disable-transitions="false"
              @close="handleClose(tag)">
              {{ tag }}
            </el-tag>
            <el-input class="input-new-tag" v-if="inputVisible" v-model="inputValue" ref="saveTagInput" size="small"
              @keyup.enter.native="handleInputConfirm" @blur="handleInputConfirm">
            </el-input>
            <el-button v-else class="button-new-tag" size="small" @click="showInput">+ 城市</el-button>

          </el-form-item>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button @click="dialogConfigFormVisible = false">取 消</el-button>
          <el-button type="primary" @click="doUpdateConfig">确 定</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import { getOwnerList, updateOwnerStatus, updateOwner, exportOwner } from "@/api/gh-api";
import { getMallExtentionConfig,addMallExtentionConfig } from '@/api/common';
import { getMemberCardConfig } from "@/api/common";

import { mapGetters } from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      dialogChangeCardFormVisible: false,
      dialogConfigFormVisible:false,
      searchData: {
        Mobile: "",
        CardMobile:''
      },
      saveForm: {
        Mobile: "",
        UserName: "",
        Address: ""
      },
      memberCard: [],
      changeCardTypeForm: {
        Id: 0,
        CardTypeId: "",
        CardTypeTitle: ""
      },
      updateConfigData:{
        mallID:this.mallId,
        description:"此项目认证的业主城市范围，支持部分城市或全部城市，ALL表示全部城市",
        configKey:"GH_Owner_Config",
        configValue:"",
        configValueList:[]
      },
      inputVisible: false,
        inputValue: ''
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    uploadUrl() {
      return process.env.VUE_APP_CustomV3 + "/GH/importOwner?mallId=" + this.mallId;
    }
  },
  mounted() {
    getMemberCardConfig({ MallID: this.mallId }).then(res => {
      if (res.d && res.d.data) {
        this.memberCard = res.d.data || [];
      }
    });
  },
  methods: {
    handleClose(tag) {
        this.updateConfigData.configValueList.splice(this.updateConfigData.configValueList.indexOf(tag), 1);
      },

      showInput() {
        this.inputVisible = true;
        this.$nextTick(_ => {
          this.$refs.saveTagInput.$refs.input.focus();
        });
      },

      handleInputConfirm() {
        let inputValue = this.inputValue;
        if (inputValue) {
          this.updateConfigData.configValueList.push(inputValue);
        }
        this.inputVisible = false;
        this.inputValue = '';
      },
    updateConfig(){
       getMallExtentionConfig({ConfigKey:"GH_Owner_Config",MallID:this.mallId}).then(res=>{
          if(res.d&&res.d.d){
              this.updateConfigData={
                mallID:this.mallId,
                description:"此项目认证的业主城市范围，支持部分城市或全部城市",
                configKey:"GH_Owner_Config",
                configValue:res.d.d.configValue,
                configValueList:res.d.d.configValue.split('<>')
              }
          }else{
            this.updateConfigData={
                mallID:this.mallId,
                description:"此项目认证的业主城市范围，支持部分城市或全部城市",
                configKey:"GH_Owner_Config",
                configValue:"",
                configValueList:[]
              }
          }
       })
       this.dialogConfigFormVisible=true
    },
    doUpdateConfig(){
      if(this.updateConfigData.configValueList){
        this.updateConfigData.configValue=this.updateConfigData.configValueList.join('<>')
      }
      addMallExtentionConfig({...this.updateConfigData}).then(res=>{
         if(res.m!=1||res.d.m!=1){
           this.$message.error(res.e || res.d.e || "操作失败，请稍后重试");
         }else{
           this.$message.success("设置成功");
           this.dialogConfigFormVisible=false
         }
      })
    },
    exportdata() {
      exportOwner(this.searchData).then(res => {
        if (res.d && res.d.bizCode == 1) {
          this.$confirm("导出成功是否到下载中心下载?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "warning"
          })
            .then(() => {
              let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
              console.log(gourl);
              window.open(gourl);
            })
            .catch(() => {});
        } else {
          this.$message.error(res.e || res.d.msg || "操作失败，请稍后重试");
        }
      });
    },
    addData() {
      this.dialogFormVisible = true;
      this.saveForm = {
        Mobile: "",
        UserName: "",
        Address: ""
      };
    },
    saveData() {
      this.$refs["saveForm"].validate(valid => {
        if (valid) {
          updateOwner(this.saveForm).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("添加成功");
                this.dialogFormVisible = false;
                this.$refs.customTab.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    saveChangeCardData() {
      this.$refs["changeCardTypeFormRef"].validate(valid => {
        if (valid) {
          var param = { ...this.changeCardTypeForm };
          param.CardTypeTitle = this.memberCard.find(
            element => element.ID == param.CardTypeId
          ).Title;
          updateOwnerStatus(param).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("操作成功");
                this.dialogChangeCardFormVisible = false;
                this.$refs.customTab.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        } else {
          return false;
        }
      });
    },
    updateStatus(row, status) {
      if (status == 1 || !row.CardNo) {
        this.$confirm(`确认要${status == 1 ? "启用" : "禁用"}该业主吗?`, "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            updateOwnerStatus({ Id: row.id, Status: status }).then(res => {
              if (res.m === 1) {
                if (res.d.bizCode === 1) {
                  this.$message.success("操作成功");
                  this.$refs.customTab.getList();
                } else {
                  this.$message.error(res.d.msg);
                }
              } else {
                this.$message.error(res.m);
              }
            });
          })
          .catch(() => {});
      } else if (status == 2) {
        this.changeCardTypeForm = {
          Id: row.id,
          CardTypeId: "",
          Status: 2
        };
        this.dialogChangeCardFormVisible = true;
      }
    },
    getOwnerList: getOwnerList,
    uploadFile(res, file, fileList) {
      if (res.d && res.d.bizCode == 1) {
        this.$confirm("导入成功，是否到下载中心下载结果?", "提示", {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        })
          .then(() => {
            let gourl = `${process.env.VUE_APP_DownloadCenter}?mallID=${this.mallId}`;
            window.open(gourl);
          })
          .catch(() => {
            this.$refs.customTab.getList();
          });
      } else {
        this.$message.warning(res.e || res.d.msg || "操作失败，请稍后重试");
      }
    },
    resetFun() {
      this.searchData.Mobile = "";
      this.$refs.customTab.getList();
    },
    goInviteRecord(){
        window.open(
        `${process.env.VUE_APP_LOCAL}a/custom/gh/ownerInviteRecord??mallId=${this.mallId}`
      );
    },
    downloadTemp() {
      window.open(
        `https://oss.mallcoo.cn/public/7dq792f8-03bd-4973-ae67-77fc4918a98d.xlsx?alias=%e4%b8%9a%e4%b8%bb%e5%af%bc%e5%85%a5%e6%a8%a1%e6%9d%bf.xlsx`
      );
    }
  }
};
</script>
<style scoped>
.el-tag+.el-tag {
  margin-left: 10px;
}

.button-new-tag {
  margin-left: 10px;
  height: 32px;
  line-height: 30px;
  padding-top: 0;
  padding-bottom: 0;
}

.input-new-tag {
  width: 90px;
  margin-left: 10px;
  vertical-align: bottom;
}
</style>
