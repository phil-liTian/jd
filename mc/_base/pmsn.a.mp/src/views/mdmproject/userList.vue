<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box mt20">
        <div class="mg-search-box">
          <el-form
            ref="form"
            :model="searchData"
            label-width="170px"
            size="large"
            class="search-form"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="账号状态：">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择账号状态"
                    filterable
                  >
                    <el-option label="全部" :value="null" />
                    <el-option label="正常" :value="1" />
                    <el-option label="停用" :value="2" />
                    <el-option label=" 待激活" :value="3" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="类型：">
                  <el-select
                    v-model="searchData.userType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择账户类型"
                    filterable
                  >
                    <el-option
                      v-for="item in accountTypeObj"
                      :key="item.type"
                      :label="item.name"
                      :value="item.type"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="12">
                <el-form-item label="">
                  <el-input v-model="searchData.keywordProject" placeholder="请输入所属项目，所属店铺" clearable />
                </el-form-item>
              </el-col> -->
              <el-col :span="8">
                <el-form-item label="" prop="">
                  <el-input
                    v-model="searchData.keyword"
                    placeholder="请输入账号"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item label="手机号码：">
                  <el-input
                    v-model="searchData.mobile"
                    placeholder="请输入手机号码"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="searchFuc"
                >查询</el-button
              >
              <el-button type="small" round @click="clearSearchFuc"
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box hasloading ">
          <div class="mb10">
            <el-button
              v-if="[1, 6].includes(utype)"
              type="primary"
              @click="btnsHandler('add', null)"
              plain
              >新增成员</el-button
            >
          </div>
          <LoadingArea v-show="table.listLoading" />
          <transition name="fade">
            <el-table
              v-if="table.pageData && table.pageData.length"
              ref="multipleTable"
              :data="table.pageData"
              stripe
            >
              <el-table-column prop="sn" label="ID">
                <template slot-scope="scope">
                  {{ scope.row.sn ? scope.row.sn : scope.row.id }}
                </template>
              </el-table-column>
              <el-table-column prop="name" label="账号" width="180" />
              <el-table-column prop="realName" label="姓名" width="180" />
              <el-table-column prop="userTypeDesc" label="账号类型" />
              <el-table-column prop="sex" label="性别" />
              <el-table-column prop="mobile" label="手机号码" />
              <el-table-column
                prop="email"
                label="邮箱"
                width="180"
              ></el-table-column>
              <el-table-column
                prop="roleName"
                width="180"
                show-overflow-tooltip
                label="角色"
              />
              <el-table-column
                prop="createTypeDesc"
                width="180"
                label="账号创建类型"
              />
              <el-table-column prop="quitTypeDesc" label="是否在职" />
              <el-table-column prop="statusDesc" label="账号状态 ">
                <template slot-scope="scope">
                  <el-tag type="info" v-if="scope.row.status === 0"
                    >删除</el-tag
                  >
                  <el-tag type="warning" v-if="scope.row.status === 3"
                    >待激活</el-tag
                  >
                  <el-tag type="success" v-if="scope.row.status === 1"
                    >正常</el-tag
                  >
                  <el-tag type="danger" v-if="scope.row.status === 2"
                    >停用</el-tag
                  >
                </template>
              </el-table-column>
              <el-table-column
                prop="operation"
                label="操作"
                fixed="right"
                min-width="150"
              >
                <template slot-scope="scope">
                  <template v-if="scope.row.status != 0">
                    <el-button
                      v-if="scope.row.status == 3 && utype === 6"
                      type="text"
                      size="small"
                      @click="btnsHandler('active', scope.row)"
                      >激活账号</el-button
                    >
                    <el-button
                      v-if="scope.row.status != 3 && utype === 6"
                      type="text"
                      size="small"
                      @click="btnsHandler('edit', scope.row)"
                      >编辑</el-button
                    >
                    <el-button
                      v-if="scope.row.status == 1"
                      type="text"
                      size="small"
                      @click="btnsHandler('stop', scope.row)"
                      >停用账号</el-button
                    >
                    <el-button
                      v-if="scope.row.status == 2"
                      type="text"
                      size="small"
                      @click="btnsHandler('reset', scope.row)"
                      >恢复账号</el-button
                    >
                    <el-button
                      v-if="scope.row.status == 1 && scope.row.createType != 1"
                      type="text"
                      size="small"
                      @click="btnsHandler('delete', scope.row)"
                      >删除</el-button
                    >
                  </template>
                </template>
              </el-table-column>
            </el-table>
          </transition>
          <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
        </div>
        <div class="mg-pagination-box">
          <el-pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            layout="total, prev, pager, next,jumper"
            :limit.sync="table.pageSize"
            :current-page.sync="table.pageIndex"
            @current-change="paginationFunc"
          />
        </div>
      </div>
    </div>
    <!-- 新增成员弹窗 -->
    <el-dialog
      :title="dialogObj.type === 'add' ? '新增成员' : '编辑成员'"
      :visible.sync="dialogObj.show"
      width="70%"
    >
      <el-form :model="formData" ref="form" label-position="top" :rules="rules">
        <div class="pop_title"><strong>基础信息</strong></div>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="账号名称" prop="name">
              <el-input
                :disabled="dialogObj.disabled"
                v-model="formData.name"
                placeholder="请输入"
              />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="姓名" prop="realName">
              <el-input
                :disabled="dialogObj.disabled"
                v-model="formData.realName"
                placeholder="请输入"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="手机号码" prop="mobile">
              <el-input v-model="formData.mobile" placeholder="请输入" />
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="邮箱地址" prop="email">
              <el-input v-model="formData.email" placeholder="请输入" />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="性别" prop="sex">
              <el-radio-group
                :disabled="dialogObj.disabled"
                v-model="formData.sex"
              >
                <el-radio label="男">男</el-radio>
                <el-radio label="女">女</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>
        </el-row>
        <div class="pop_title"><strong>账号信息</strong></div>
        <el-row :gutter="24">
          <el-col :span="12">
            <el-form-item label="账号类型">
              <el-radio-group
                v-model="formData.userType"
                @change="accountTypeChange"
              >
                <el-radio :label="6">总部账号</el-radio>
                <el-radio :label="8">区域账号</el-radio>
                <el-radio :label="2">项目账号</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-col>
          <el-col :span="12">
            <el-form-item label="用户角色" prop="roleIdList">
              <el-select
                v-model="formData.roleIdList"
                style="width: 100%"
                clearable
                placeholder="请选择账户类型"
                filterable
                multiple
              >
                <el-option
                  v-for="item in roleList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="12" v-if="formData.userType == 2">
            <el-form-item label="可管理项目" props="mallIdList">
              <el-select
                v-model="formData.mallIdList[0]"
                style="width: 100%"
                clearable
                placeholder="请选择项目"
                filterable
                @change="changeSelect"
              >
                <el-option
                  v-for="item in projectList"
                  :key="item.code"
                  :label="item.nameDesc"
                  :value="item.code"
                />
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="12" v-if="formData.userType != 2">
            <el-form-item label="区域选择">
              <projectTree
                ref="projectTree"
                :org-id-list="formData.orgIdList"
                :mall-id-list="formData.mallIdList"
                :user-type="formData.userType"
                @saveOrgSelect="saveOrgSelect"
                @update-mallIdList="updateMallIdList"
              ></projectTree>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :span="24">
          <el-form-item label="数据权限">
            <el-switch v-model="authSwitch"></el-switch>
            <bi
              v-show="dialogObj.show && authSwitch"
              :key="dialogObj.show && formData.id"
              ref="biref"
              :authSwitch="authSwitch"
              :userData="formData"
              @user-detail-change="userDetailChange"
            />
          </el-form-item>
        </el-row>
      </el-form>
      <!-- <div>
        <el-button type="text" @click="handlergourl">前往配置数据权限{{ formData.projectValue }}</el-button>
      </div> -->
      <div slot="footer" class="dialog-footer">
        <el-button @click="resetForm">取 消</el-button>
        <el-button type="primary" @click="save">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import {
  getMdmOrganizationList, // 列表接口
  getInnerUserList,
  getlistCurrentRolesAPI,
  updateInnerStatusApi,
  updateApi,
  addApi,
  getUserApi,
} from "@/api/mdmproject/index";
import { getGroupTypeList } from "@/api/organization/organization";
import bi from "./bi.vue";
import { MessageBox } from "element-ui";
import projectTree from "./components/projectTree.vue";
export default {
  components: { projectTree, bi },

  data() {
    return {
      rules: {
        name: [{ required: true, message: "请输入账号名称", trigger: "blur" }],
        realName: [
          { required: true, message: "请输入姓名", trigger: "blur" },
          { min: 1, max: 10, message: "不超过10个字符", trigger: "blur" },
        ],
        // email: [{ type: 'email', message: '请输入正确的邮箱地址', trigger: ['blur', 'change'] }],
        mobile: [
          { required: true, message: "请输入手机号码", trigger: "blur" },
        ],
      },
      searchData: {
        keywordProject: "",
        keyword: "",
        userType: null,
        status: null,
        mobile: "",
      },
      formData: {
        name: "",
        realName: "",
        mobile: "",
        email: "",
        sex: "男",
        userType: 6,
        roleIdList: [],
        mallIdList: [],
        groupIdList: [17],
        orgIdList: [],
        organizeIds: [],
        orgName: "",
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        pageData: [],
        listLoading: false,
      },
      treeData: [],
      list1: [],
      list2: [],
      list3: [],
      accountTypeObj: [
        { name: "全部", type: null },
        { name: "项目账号", type: 2 },
        { name: "区域账号", type: 8 },
        { name: "总部账号", type: 6 },
      ],
      roleList: [],
      projectList: [], //项目列表
      groupList: [],
      defaultProps: {
        children: "child",
        label: "name",
        value: "ids",
      },
      selectedNames: "",
      dialogObj: {
        show: false,
        type: "add", //'edit'
        id: "",
        name: "",
        disabled: false,
      },
      utype: 0,
      accountList: {
        2: [{ name: "项目账号", type: 2 }],
        8: [
          { name: "项目账号", type: 2 },
          { name: "区域账号", type: 8 },
        ],
        6: [
          { name: "项目账号", type: 2 },
          { name: "区域账号", type: 8 },
          { name: "总部账号", type: 6 },
        ],
      },
      authSwitch: false,
    };
  },

  created() {
    this.utype = this.$store.getters.userType;
    this.getPageList();
    // this.getInnerGroupProjectListFun()
    this.getProjectByCityFun();
    this.getgetlistCurrentRoles();
  },
  methods: {
    saveOrgSelect(result) {
      console.log(result, "resultddddddd");
      this.formData.orgIdList = result.orgIds;
      this.formData.mallIdList = result.mallIds;
      this.formData.organizeIds = [...result.orgIds, ...result.mallIds]; //...mallIds
      this.formData.orgName = result.orgName;
      this.selectedNames = result.organizeNames;
    },
    updateMallIdList(item) {
      this.formData.mallIdList = item.mallIds;
    },
    changeSelect(item) {
      if (this.$refs["biref"]) {
        this.$refs["biref"].clearList();
      }
    },
    userDetailChange(item) {
      this.authSwitch = item && item.projects.length > 0;
    },

    // 加载编辑用户
    async loadEditUser() {
      if (this.formData.id > 0) {
        var user = {};
        var req = {
          userId: this.dialogObj.id,
          userName: this.dialogObj.name,
          isActivation: this.dialogObj.type === "active",
        };
        await getUserApi(req).then((res) => {
          if (res.d) {
            user = res.d;
          } else {
            return;
          }
        });

        this.formData.name = user.name || "";
        this.formData.realName = user.realName || "";
        this.formData.mobile = user.mobile || "";
        this.formData.email = user.email || "";
        this.formData.userType = user.userType;
        this.formData.id = user.id || "";
        this.formData.roleIdList = user.roleIdList || [];
        this.formData.groupIdList = user.groupIdList || [21];
        this.formData.orgIdList = user.orgIdList || [];
        this.formData.mallIdList = user.mallIdList || [];
        this.formData.organizeIds = [
          ...this.formData.orgIdList,
          ...this.formData.mallIdList,
        ];
        this.formData.orgName = user.orgName || "";
        this.dialogObj.show = true;
        this.$nextTick(() => {
          this.$refs?.projectTree?.initComHandler();
        });
      }
    },
    async getProjectByCityFun() {
      getGroupTypeList().then((res) => {
        if (res?.m == 1 && res?.d) {
          const usermallIdlist = this.$store.getters.userInfo.MallIDList;
          if (usermallIdlist?.length) {
            res.d = res.d.filter((f) => usermallIdlist?.includes(f.code));
          }
          this.projectList = res.d?.map((item) => {
            return {
              ...item,
              nameDesc: `${item.name}[${item.code}]`,
            };
          });
        }
      });
    },
    async getgetlistCurrentRoles() {
      getlistCurrentRolesAPI().then((res) => {
        if (res?.m == 1 && res?.d) {
          this.roleList = res.d;
        }
      });
    },
    handlergourl() {
      this.$router.push({
        path: "xxxxx",
        query: { mallID: this.$route.query.mallID },
      });
    },
    accountTypeChange(type) {
      this.clearTree();
      // this.formData.mallIdList = []
      // this.formData.orgIdList = []
      // this.selectedNames = ''
      // this.treeData = this['list' + type]
    },
    filterNode(value, data) {
      if (!value) return true;
      return data.label.indexOf(value) !== -1;
    },
    async save() {
      await this.$refs?.projectTree?.submitHandle();
      this.$refs["form"].validate((valid) => {
        if (valid) {
          this.handleSave();
        } else {
          console.log("error submit!!");
          this.$message.error("字段填写错误，请检查后重试");
          return false;
        }
      });
    },
    async handleSave() {
      if (this.formData.roleIdList?.length < 1) {
        this.$message.error("请选择角色");
        return;
      }
      if (this.formData.userType == 2) {
        if (this.formData.mallIdList?.length < 1) {
          this.$message.error("请选择项目");
          return;
        }
      }
      // else {
      //   if (this.formData.groupIdList?.length < 1) {
      //     this.$message.error('请选择组织')
      //     return
      //   }
      // }

      // BI
      if (this.$refs["biref"]) {
        await this.$refs["biref"].save();
      }
      this.formData.groupIdList = [17];
      console.log("this.formdata", this.formData);
      let res = null;
      if (["edit", "active"].includes(this.dialogObj.type)) {
        res = await updateApi(this.formData);
      } else {
        res = await addApi(this.formData);
      }
      if (res?.d) {
        this.$message.success("操作成功");
        this.dialogObj.show = false;
        this.getPageList();
      } else {
        this.$message.error(res?.e || "操作失败");
      }
    },
    resetForm() {
      this.dialogObj.show = false;
      this.$refs["form"].resetFields();
    },
    clearTree() {
      this.formData.roleIdList = [];
      this.formData.mallIdList = [];
      this.formData.orgIdList = [];
      this.formData.organizeIds = [];
      this.formData.orgName = "";
      this.$nextTick(() => {
        this.$refs?.projectTree?.initComHandler();
      });
    },
    btnsHandler(type, item) {
      this.dialogObj.type = type;
      if (type === "add") {
        this.$refs["form"].resetFields();
        this.formData.name = "";
        this.formData.realName = "";
        this.formData.mobile = "";
        this.formData.email = "";
        this.formData.sex = "男";
        this.formData.userType = 0;
        this.dialogObj.disabled = false;
        this.dialogObj.show = true;
        this.clearTree();
      } else if (type === "edit") {
        this.dialogObj.id = item.id;
        this.formData.id = item.id;
        this.formData.name = item.name;
        this.dialogObj.name = item.name;
        this.dialogObj.disabled = item.createType === 1;
        this.loadEditUser();
      } else if (type === "active") {
        //激活账号
        if (item.quitType == 0) {
          //已离职
          this.$message.error(
            "已离职员工不支持账号登录，请确认该账号是否在职。"
          );
          return;
        }
        this.dialogObj.disabled = item.createType === 1;
        this.dialogObj.id = item.id;
        this.formData.id = item.id;
        this.formData.name = item.name;
        this.dialogObj.name = item.name;
        this.loadEditUser();
      } else if (type === "delete") {
        //删除
        this.$confirm("确定删除账号？", "确认", {
          confirmButtonText: "确认",
          cancelButtonText: "取消",
          type: "warning",
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 0 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success("操作成功");
              this.getPageList();
            }
          });
        });
      } else if (type === "reset") {
        //恢复账号
        if (item.quitType == 0) {
          //已离职
          this.$message.error(
            "已离职员工不支持账号登录，请确认该账号是否在职。"
          );
          return;
        }
        this.$confirm("确定恢复账号？", "确认", {
          confirmButtonText: "确认",
          cancelButtonText: "取消",
          type: "warning",
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 1 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success("操作成功");
              this.getPageList();
            }
          });
        });
      } else if (type === "stop") {
        //停用账号
        this.$confirm("确定停用账号？", "确认", {
          confirmButtonText: "确认",
          cancelButtonText: "取消",
          type: "warning",
        }).then(async () => {
          updateInnerStatusApi({ userId: item.id, status: 2 }).then((res) => {
            if (res?.m === 1 && res?.d) {
              this.$message.success("操作成功");
              this.getPageList();
            }
          });
        });
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getPageList();
    },
    clearSearchFuc() {
      this.searchData = {
        name: "",
        status: "",
        mobile: "",
      };
    },
    async updateActiveStatusFn(row) {
      window.location.href = `/a/pms/mall/mallmanage/malladd?name=${row.name}&code=${row.code}&sn=${row.sn}&actId=${row.id}`;
    },
    async getPageList() {
      const data = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        keywordProject: this.searchData.keywordProject,
        keyword: this.searchData.keyword,
        userType: this.searchData.userType,
        status: this.searchData.status,
        mobile: this.searchData.mobile,
      };
      this.LoadingArea = true;
      try {
        let res = await getInnerUserList(data);
        if (res.d && res.d?.data) {
          res.d.data.forEach((item) => {
            item.createTypeDesc =
              item?.createType == 0 || item?.createType == 1
                ? { 0: "后台创建", 1: "MDM数据同步创建" }[item.createType]
                : "";
            item.quitTypeDesc = item.createType
              ? { 1: "在职", 0: "离职" }[item.quitType]
              : "";
          });
          this.table.pageData = res.d.data;
          this.table.total = res.d.totalCount;
        } else {
          this.tableClearFun();
        }
      } catch (e) {
        this.tableClearFun();
        this.$message.error("获取列表失败");
      }
    },
    tableClearFun() {
      this.table = {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
      };
    },
    paginationFunc(page) {
      this.table.pageIndex = page;
      this.getPageList();
    },
  },
};
</script>
<style lang="scss">
.mt20 {
  margin-top: 20px;
}

.mb10 {
  margin-bottom: 20px;
}

.avatar-uploader .el-upload {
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
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.pop_title {
  font-size: 14px;
  color: #000;
  margin-top: 10px;
  margin-bottom: 20px;
}

.project_main {
  min-height: 32px;
  line-height: 32px;
  border-radius: 4px;
  border: 1px solid #dcdfe6;
  box-sizing: border-box;
  color: #606266;
  outline: 0;
  padding: 0 15px;
  position: relative;

  .project_list {
    display: flex;
    padding: 5px;
  }

  &.active {
    border-color: #409eff;
  }

  ul {
    padding: 0;
    margin: 0;
    list-style: none;
  }

  .project_main_ipt {
    width: 100%;
    border: none;
    outline: none;
  }
}

.tree_main {
  position: absolute;
  top: calc(100% + 2px);
  width: 100%;
  left: 0;
  height: 250px;
  overflow: auto;
  background: #fff;
  border: 1px solid #e4e7ed;
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

// .g-box {
//   position: relative;
//   padding: 10px;
//   border: 1px solid #dcdfe6;
//   border-top: 0;
//   border-bottom-left-radius: 4px;
//   border-bottom-right-radius: 4px;
//   margin-top: -2px;
//   height: 200px;
//   overflow-y: scroll;
// }
</style>
