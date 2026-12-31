<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <customTable ref="customTab" v-model="searchData" :SearchFun="qryUserManagerPage">
        <template #SearchContent>
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="账号">
                  <el-input @keyup.native="UpNumber" @keydown.native="UpNumber" v-model="searchData.userId" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="姓名">
                  <el-input v-model="searchData.userName" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="所属商家">
                  <el-input v-model="searchData.storeName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="所属角色">
                  <el-select v-model="searchData.roleType" clearable style="width:100%">
                    <el-option
                        v-for="item in userTypeAll"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>

        <template #ActionBtn>
          <el-button size="small" @click="Export()" type="primary">导出</el-button>
        </template>

        <template #TableContent>
          <el-table-column prop="idStr" label="编号"></el-table-column>
          <el-table-column prop="userId" label="账号"></el-table-column>
          <el-table-column prop="userName" width="150" label="姓名"></el-table-column>
          <el-table-column prop="storeName" width="200" label="所属商家"></el-table-column>
          <el-table-column prop="roleTypeStr" width="110" label="所属角色"></el-table-column>
          <el-table-column prop="phone" width="150" label="联系方式"></el-table-column>
          <el-table-column prop="createTimeStr" width="190" label="创建时间"></el-table-column>
          <el-table-column prop="lastLoginTime" width="190" label="上次登录时间" :formatter='dateFormat'></el-table-column>
          <el-table-column prop="userStatus" width="80" label="状态">
            <template slot-scope="scope">
              <span v-if="scope.row.userStatus === 0" style="color: #63a35c">
              正常
              </span>
              <span v-if="scope.row.userStatus === 1" style="color: #ee9900">
              冻结
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="180">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="updateUserStatus(row)" v-if="row.userStatus === 0">冻结
              </el-button>
              <el-button type="text" size="small" @click="updateUserStatus(row)" v-if="row.userStatus === 1">恢复
              </el-button>
              <el-button type="text" size="small" @click="delUser(row)">删除</el-button>
              <el-button type="text" size="small" @click="qryDetail(row)" v-if="row.userStatus === 1">编辑
              </el-button>
            </template>
          </el-table-column>
        </template>
      </customTable>

      <el-dialog title="账号信息" :visible.sync="dialogFormVisible" center width="50%">
        <el-form :model="updateUserForm" ref="updateUserForm" label-width="80px" size="large">
          <el-row>
            <el-col :span="11">
              <el-form-item label="账号">
                <el-input v-model="updateUserForm.userId" disabled="disabled"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="2">
              <el-form-item>
              </el-form-item>
            </el-col>
            <el-col :span="11">
              <el-form-item label="真实姓名">
                <el-input v-model="updateUserForm.userName" disabled="disabled"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="11">
              <el-form-item label="所属商家">
                <el-input v-model="updateUserForm.storeName" disabled="disabled"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="2">
              <el-form-item>
              </el-form-item>
            </el-col>
            <el-col :span="11">
              <el-form-item label="所属标签" :rules="[{ required: true, message: '所属标签不能为空'}]" prop="roleType">
                <el-select v-model="updateUserForm.roleType" clearable style="width:100%">
                  <el-option
                      v-for="item in userTypeAll"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                  >
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="11">
              <el-form-item label="手机号" :rules="[{ required: true, message: '手机号不能为空'}]" prop="phone">
                <el-input v-model="updateUserForm.phone"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
        </el-form>
        <div slot="footer" class="dialog-footer">
          <el-button type="primary" @click="updateUser()">保 存</el-button>
          <el-button @click="reset()">重 置</el-button>
        </div>
      </el-dialog>
    </div>
  </div>
</template>

<script>
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
  qryUserManagerPage,
  updateUserManager,
  qryUserManagerDetail
} from "@/api/shjl-api";

import {mapGetters} from "vuex";
import moment from "moment";

export default {
  components: {
    customTable,
    customDateTime
  },
  data() {
    return {
      dialogFormVisible: false,
      searchData: {
        userId: null,
        userName: "",
        storeName: "",
        roleType: null
      },
      updateData: {
        updateType: null,
        id: null
      },
      updateUserForm: {
        updateType: null,
        id: null,
        userId: null,
        userName: "",
        storeName: "",
        roleType: "",
        phone: ""
      },
      userTypeAll: [
        {
          value: 1,
          label: '店员',
        },
        {
          value: 2,
          label: '店长',
        },
        {
          value: 3,
          label: '分销员',
        }
      ],
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    UpNumber(e){
      this.searchData.userId = e.target.value.replace(/[^\d]/g, '')
    },
    dateFormat(row, column) {
      if (row[column.property] !== null) {
        return moment(row[column.property]).format('YYYY-MM-DD HH:mm:ss')
      } else {
        return null
      }
    },
    updateUserStatus(row) {
      var message = null;
      if (row.userStatus === 0) {
        this.updateData.updateType = 2;
        message = "冻结";
      } else if (row.userStatus === 1) {
        this.updateData.updateType = 1;
        message = "恢复";
      }
      this.$confirm("此操作将会" + message + "此用户, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateData.id = row.id;
        updateUserManager(this.updateData).then(res => {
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
        })
      }).catch(() => {
      });
    },
    delUser(row) {
      this.updateData.updateType = 4;
      this.$confirm("此操作将会删除此用户, 是否确认?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      }).then(() => {
        this.updateData.id = row.id;
        updateUserManager(this.updateData).then(res => {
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
        })
      }).catch(() => {
      });
    },
    qryDetail(row) {
      this.updateData.id = row.id
      qryUserManagerDetail(this.updateData).then(res => {
        if (res.m === 1) {
          if (res.d.bizCode === 1) {
            this.dialogFormVisible = true;
            this.updateUserForm = res.d.data
          } else {
            this.$message.error(res.d.msg);
          }
        } else {
          this.$message.error(res.e);
        }
      })
    },
    updateUser() {
      this.$refs["updateUserForm"].validate(valid => {
        if (valid) {
          this.updateUserForm.updateType = 3
          updateUserManager(this.updateUserForm).then(res => {
            if (res.m === 1) {
              if (res.d.bizCode === 1) {
                this.$message.success("操作成功");
                this.dialogFormVisible = false;
                this.$refs.customTab.getList();
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          })
        } else {
          return false;
        }
      });
    },
    reset(){
      this.updateUserForm.roleType = null
      this.updateUserForm.phone = ""
    },
    Export() {
      let data = {...this.searchData}
      let dataList = Object.entries(data)
      let _resResult = dataList.map((item) => {
        if (item[1] || item[1] === 0) {
          return item[0] + '=' + item[1]
        } else {
          return ''
        }
      })
      _resResult = _resResult.filter((item) => item)
      let parm = _resResult.join('&')
      window.location.href = `${process.env.VUE_APP_LOCAL}api/customv3/SHJLMp/downloadUserManager?${parm}`
    },
    qryUserManagerPage: qryUserManagerPage
  }
};
</script>
<style scoped>
</style>
