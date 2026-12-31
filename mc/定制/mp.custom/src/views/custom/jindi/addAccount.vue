<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div style="width: 50%; margin-left: 20px">
        <el-form ref="ruleForm" :rules="rules" :model="accountForm" label-width="100px">
          <div class="mg-tit-bar-inner">
            <h3>账号基础信息</h3>
          </div>
          <el-form-item label="账号名称" prop="AccountName">
            <el-input v-model="accountForm.AccountName"></el-input>
          </el-form-item>
          <el-form-item label="真实姓名" prop="RealName">
            <el-input v-model="accountForm.RealName"></el-input>
          </el-form-item>
          <el-form-item label="手机号码" prop="Mobile">
            <el-input v-model="accountForm.Mobile"></el-input>
          </el-form-item>
          <el-form-item label="联登项目" prop="PrjID">
            <el-select style="width: 100%" v-model="accountForm.PrjID" clearable placeholder="请选择联登项目"
              @change="changePrj">
              <el-option v-for="item in prjList" :key="item.PrjID" :value="item.PrjID" :label="item.PrjName">
              </el-option>
            </el-select>
          </el-form-item>
          <div v-if="accountForm.PrjID > 0">
            <el-form-item label="账号类型" prop="AccountType">
              <el-radio-group v-model="accountForm.AccountType" @change="changeRadio">
                <el-radio label="1" v-if="isGroupAccount">集团账号</el-radio>
                <el-radio label="2">单商场账号</el-radio>
                <el-radio label="4" v-if="!isGroupAccount">多商场账号</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item label="所属商场" prop="MallList">
              <el-select style="width: 100%" :multiple="isMuti" v-if="isShow" v-model="accountForm.MallList" clearable
                placeholder="请选择商场" @change="selectMalls">
                <el-option v-for="item in mallList" :key="item.MallID" :value="item.MallID" :label="item.MallName">
                </el-option>
              </el-select>
            </el-form-item>
            <div class="mg-tit-bar-inner">
              <h3>权限配置</h3>
            </div>
            <div>
              <el-card class="permission_card" style="margin-top: 10px"
                v-if="isGroupAccount && accountForm.AccountType == 1">
                <div slot="header" class="clearfix">
                  <strong>集团角色</strong>
                  <el-checkbox style="float: right; margin-left: 20px" v-model="groupAllSelect"
                    @change="groupRoleSelectAll">全选</el-checkbox>
                </div>
                <div>
                  <el-row class="permissions_body">
                    <el-checkbox-group size="mini" v-model="accountForm.GroupRoles" @change="selectCKChange">
                      <el-checkbox class="roleBtn" v-for="item in groupRoleList" :key="item.RoleID" :label="item.RoleID"
                        :title="item.Desc" border>{{ item.RoleName }}</el-checkbox>
                    </el-checkbox-group>
                  </el-row>
                </div>
              </el-card>
              <el-card class="permission_card" style="margin-top: 10px"
                v-if="selectMall != null && accountForm.AccountType == 2">
                <div slot="header" class="clearfix">
                  <strong>商场角色：[{{ selectMall.MallID }}]{{ selectMall.MallName }}</strong>
                  <el-checkbox style="float: right; margin-left: 20px" v-model="mallAllSelect"
                    @change="mallRoleSelectAll">全选</el-checkbox>
                </div>
                <div>
                  <el-row class="permissions_body">
                    <el-checkbox-group size="mini" v-model="accountForm.MallRoles">
                      <el-checkbox class="roleBtn" v-for="item in mallRoleList" :key="item.RoleID" :label="item.RoleID"
                        :title="item.Desc" border>{{ item.RoleName }}</el-checkbox>
                    </el-checkbox-group>
                  </el-row>
                </div>
              </el-card>

              <el-card class="permission_card" style="margin-top: 10px"
                v-if="mutiMallRoleList.length > 0 && accountForm.AccountType == 4"
                v-for="mutiMallRole in mutiMallRoleList" :key="mutiMallRole.MallID">
                <div slot="header" class="clearfix">
                  <strong>商场角色：[{{ mutiMallRole.selectMall.MallID }}]{{ mutiMallRole.selectMall.MallName }}</strong>
                  <el-checkbox style="float: right; margin-left: 20px" v-model="mutiMallRole.mallAllSelect"
                    @change="mallRoleSelectAll($event, mutiMallRole.selectMall.MallID)">全选</el-checkbox>
                </div>
                <div>
                  <el-row class="permissions_body">
                    <el-checkbox-group size="mini" v-model="mutiMallRole.selectMallRoles"
                      @change="selectMTCKChange($event, mutiMallRole.selectMall.MallID)">
                      <el-checkbox class="roleBtn" v-for="mallRole in mutiMallRole.mallRoles" :key="mallRole.RoleID"
                        :label="mallRole.RoleID" :title="mallRole.Desc" border>{{ mallRole.RoleName }}</el-checkbox>
                    </el-checkbox-group>
                  </el-row>
                </div>
              </el-card>
            </div>
          </div>
          <el-form-item style="margin-top: 20px">
            <el-button type="primary" @click="submitForm()">保存</el-button>
            <el-button @click="$router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script>
import { GetMallListByCurrentUser } from "@/api/mall-api";
import { AddOrEditAccount, AccountDetail } from "@/api/custom";
export default {
  data() {
    var checkMalls = (rule, value, callback) => {
      if (!value && (this.accountForm.MallList == null || this.accountForm.MallList.length == 0)) {
        return callback(new Error("所属商场不能为空"));
      }
      setTimeout(() => {
        console.log(this.accountForm.MallList)
        if (this.accountForm.MallList == null || this.accountForm.MallList.length == 0) {
          callback(new Error("所属商场不能为空"));
        } else {
          callback();
        }
      }, 500);
    };
    return {
      accountForm: {
        ID: 0,
        AccountType: "2",
        GroupRoles: [],
        MallRoles: [],
        MallList: null,
        PrjID: null
      },
      mallList: [],
      isGroupAccount: false,
      isMuti: false,
      isShow: false,
      rules: {
        AccountName: [{ required: true, message: "请输入账号名称", trigger: "blur" }],
        MallList: [{ validator: checkMalls, trigger: "blur" }],
        RealName: [{ required: true, message: "请输入真实名称", trigger: "blur" }],
        Mobile: [{ required: true, message: "请输入手机号", trigger: "blur" }],
        AccountType: [{ required: true, message: "请选择账号类型", trigger: "blur" }],
        PrjID: [{ required: true, message: "请选择联登项目", trigger: "blur" }]
      },
      groupRoleList: [],
      allMallRoleList: [],
      mallRoleList: [],
      selectMall: null,
      groupAllSelect: false,
      mallAllSelect: false,
      loading: true,
      prjList: [],
      selectPrj: {},
      mutiMallRoleList: []
    };
  },
  mounted() { },
  async created() {
    var currentID = this.$route.query.id || "0";

    GetMallListByCurrentUser({}).then(res => {
      console.log(res)
      if (res.m == 1) {
        this.prjList = res.d
      }
      if (currentID > 0) {
        AccountDetail({ ID: currentID }).then(res => {
          if (res.m == 1) {
            this.accountForm = res.d;
            this.accountForm.PrjID = res.d.PrjID;
            this.accountForm.MallList = res.d.MallList
            console.log(1, this.accountForm)
            this.changePrj(-1)
            console.log(3, this.accountForm)
            if (this.accountForm.AccountType == 2) {
              this.isMuti = false;
              console.log(this.accountForm)
              this.accountForm.MallList = this.accountForm.MallList[0]
              this.selectMalls(this.accountForm.MallList);

              var mallRoleList = this.allMallRoleList[this.accountForm.MallList]

              if (typeof (mallRoleList) != 'undefined') {
                this.mallRoleList = mallRoleList
                this.mallAllSelect = this.mallRoleList.length == this.accountForm.MallRoles.length;
              }
            }
            else if (this.accountForm.AccountType == 4) {
              this.isMuti = true
              var selmrls = []
              this.accountForm.MallList.forEach(item => {
                var mallRoleList = this.allMallRoleList[item];
                var selectMallRoles = []
                console.log(this.accountForm)

                mallRoleList.forEach(rl => {
                  if (this.accountForm.MallRoles.indexOf(rl.RoleID) != -1) { selectMallRoles.push(rl.RoleID); selmrls.push(rl) }
                })
                var selectMall = this.mallList.find(x => x.MallID == item);
                this.mutiMallRoleList.push({
                  MallID: item, selectMall: selectMall, mallRoles: mallRoleList,
                  selectMallRoles: selectMallRoles, mallAllSelect: mallRoleList.length == selectMallRoles.length
                });
                console.log(this.mutiMallRoleList)
              })
              this.accountForm.MallRoles = selmrls
            }
            this.groupAllSelect = this.groupRoleList.length == this.accountForm.GroupRoles.length;
          } else {
            this.$message.error(response.e);
          }
          this.loading = false;
        });
      } else this.loading = false;
    });
    setTimeout(() => {
      this.loading = false;
    }, 5000);
  },
  methods: {
    changePrj(noModi) {
      console.log('11111', !noModi)
      var prj = this.prjList.find(e => e.PrjID == this.accountForm.PrjID)
      this.selectPrj = prj
      // 切换项目已经选择清空
      if (!noModi || noModi > 0) {
        this.accountForm.MallList = null
        this.groupAllSelect = false,
          this.mallAllSelect = false
        this.mallRoleList = null
        this.selectMall = null
      }
      this.isGroupAccount = prj.MallList.IsGroupAccount;
      this.isShow = true;
      this.isMuti = this.isGroupAccount || this.accountForm.AccountType == "4";
      this.mallList = prj.MallList.MallList;

      if (this.isGroupAccount && noModi > 0) {
        this.accountForm.AccountType = "1";
      }

      this.groupRoleList = prj.MallList.GroupRoleList;
      this.allMallRoleList = prj.MallList.MallRoleList;
      
    },
    changeRadio(e) {
      this.isMuti = e == 1 || e == 4;
      this.accountForm.MallList = null;
      this.accountForm.MallRoles = [];
      this.selectMall = null;
      this.mutiMallRoleList = []
      console.log(this.isMuti)
    },
    selectMalls(e) {
      console.log(this.accountForm.MallList);
      var mallRoleList = [];
      this.selectMall = null;
      
      if (this.accountForm.AccountType == 2 && e) {
        this.selectMall = this.mallList.find(x => x.MallID == e);
        mallRoleList = this.allMallRoleList[e];
      }
      else if (this.accountForm.AccountType == 4 && this.accountForm.MallList != null && this.accountForm.MallList.length > 0) {
        // 多选
        // 删除
        this.mutiMallRoleList = this.mutiMallRoleList.filter(item => this.accountForm.MallList.indexOf(item.MallID) >= 0)
        this.accountForm.MallList.forEach(item => {
          if (this.mutiMallRoleList.find(x => x.MallID == item) == null) {
            var selectMall = this.mallList.find(x => x.MallID == item);
            var mallRoleList = this.allMallRoleList[item];
            this.mutiMallRoleList.push({ MallID: item, selectMall: selectMall, mallRoles: mallRoleList, selectMallRoles: [] });
          }
          console.log(this.mutiMallRoleList)
        })
      }
      this.mallRoleList = mallRoleList;
    },
    groupRoleSelectAll(e) {
      console.log(e);
      if (!e) {
        this.accountForm.GroupRoles = [];
      } else {
        var GroupRoles = [];
        this.groupRoleList.forEach(e => GroupRoles.push(e.RoleID));
        this.accountForm.GroupRoles = GroupRoles;
      }
    },
    mallRoleSelectAll(e, mid) {
      console.log(mid);
      if (typeof (mid) != 'undefined'  && this.accountForm.AccountType == 4) {
        var selectMallRoles = []
        var mutiMallRole = this.mutiMallRoleList.find(x => x.MallID == mid);
        if (!e) {
          selectMallRoles = []
          this.mutiMallRoleList.find(x => x.MallID == mid).selectMallRoles = selectMallRoles
          mutiMallRole.mallAllSelect = false
        } else {
          mutiMallRole.selectMallRoles = []
          mutiMallRole.mallRoles.forEach(e => {
            mutiMallRole.selectMallRoles.push(e.RoleID)
            selectMallRoles.push(e)
          })
          mutiMallRole.mallAllSelect = true
        }
        this.accountForm.MallRoles = this.accountForm.MallRoles.filter(e => e.MallID != mid)
        this.accountForm.MallRoles=this.accountForm.MallRoles.concat(selectMallRoles)
        console.log(this.accountForm.MallRoles)
        return;
      }
      if (!e) {
        this.accountForm.MallRoles = [];
      } else {
        var mallRoles = [];
        this.mallRoleList.forEach(e => mallRoles.push(e.RoleID));
        this.accountForm.MallRoles = mallRoles;
      }
    },
    selectMTCKChange(e, mid) {
      var curr = this.mutiMallRoleList.find(x => x.MallID == mid);
      this.accountForm.MallRoles = this.accountForm.MallRoles.filter(e => e.MallID != mid)
      curr.selectMallRoles = []
      e.forEach(y => {
        var mallRole = curr.mallRoles.find(x => x.RoleID == y)
        curr.selectMallRoles.push(y)
        this.accountForm.MallRoles.push(mallRole)
      })
      curr.mallAllSelect = e.length == curr.mallRoles.length
      console.log(e)
    },
    submitForm() {
      this.$refs["ruleForm"].validate(valid => {
        if (valid) {
          if (this.accountForm.GroupRoles.length == 0 && this.accountForm.MallRoles.length == 0) {
            this.$message.error("请选择角色");
            return;
          }
          // 封装参数
          var sumbitParam = this.accountForm;
          var param = {
            ID: sumbitParam.ID,
            AccountName: sumbitParam.AccountName,
            RealName: sumbitParam.RealName,
            PrjID: sumbitParam.PrjID,
            GroupID: this.selectPrj.GroupID,
            Mobile: sumbitParam.Mobile,
            AccountType: sumbitParam.AccountType
          };
          if (sumbitParam.AccountType == 1 || sumbitParam.AccountType == 4) {
            // 集团账户
            param.MallList = this.mallList.filter(
              x => sumbitParam.MallList.indexOf(x.MallID) != -1
            );
          } else {
            param.MallList = [this.mallList.find(x => x.MallID == sumbitParam.MallList)];
          }
          console.log(sumbitParam);
          param.RoleList = [];
          if (sumbitParam.GroupRoles.length > 0) {
            param.RoleList = this.groupRoleList.filter(
              x => sumbitParam.GroupRoles.indexOf(x.RoleID) != -1
            );
          }
          if (sumbitParam.AccountType != 4 && sumbitParam.MallRoles.length > 0) {
            param.RoleList = param.RoleList.concat(
              this.mallRoleList.filter(x => sumbitParam.MallRoles.indexOf(x.RoleID) != -1)
            );
          }
          if (sumbitParam.AccountType == 4 && sumbitParam.MallRoles.length > 0) {
            param.RoleList = sumbitParam.MallRoles
          }
          // 提交请求 AddOrEditAccount
          AddOrEditAccount(param).then(response => {
            if (response.m == 1) {
              this.$message.success("操作成功");
              setTimeout(() => {
                this.$router.back(-1);
              }, 2000);
            } else {
              this.$message.error(response.e);
            }
          });
        } else {
          console.log("error submit!!");
          return false;
        }
      });
    },
    selectCKChange(w) {
      this.mallAllSelect = this.mallRoleList.length == this.accountForm.MallRoles.length;
      this.groupAllSelect = this.groupRoleList.length == this.accountForm.GroupRoles.length;
    }
  },
  watch: {
    isMuti() {
      //单个监控
      this.isShow = false;
      setTimeout(() => {
        this.isShow = true;
      }, 50);
    }
  }
};
</script>

<style scoped>
.mg-tit-bar-inner {
  margin: 30px 10px;
}

.permission_card /deep/ .el-card__header {
  background-color: rgba(242, 242, 242, 0.47451);
  padding: 12px 20px;
  font-size: 16px;
  border-bottom: 1px solid rgba(215, 215, 215, 1);
}

.permission_card {
  border: 1px solid rgba(215, 215, 215, 1);
}

.permission_card .roleBtn {
  margin: 6px 0px 6px 20px;
}

.permission_card .permissions_body:not(:last-child) .roleBtn {
  border-bottom: 1px solid #eee;
}

.line {
  text-align: center;
}
</style>