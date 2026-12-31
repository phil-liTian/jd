<template>
  <div class="memberpool-list-main pg-box">
    <div class="pg-search-box">
      <el-form
        ref="form"
        class="memberpool-search-form search-form"
        size="large"
        v-model="formData"
        :model="formData"
        label-width="170px"
      >
        <el-row>
          <el-col :span="8">
            <el-form-item label="规则名称" prop="ruleName">
              <el-input
                v-model="formData.ruleName"
                maxlength="30"
                placeholder="请输入"
                clearable
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="规则层级" prop="ruleType">
              <el-select
                v-model="formData.ruleType"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option :value="1" label="集团层">集团层</el-option>
                <el-option :value="2" label="项目层">项目层</el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="规则类别" prop="blackRuleList">
              <el-select
                v-model="formData.blackRuleList"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option :value="1" label="禁止开卡">禁止开卡</el-option>
                <el-option :value="2" label="禁止增加积分（消费）">禁止增加积分（消费）</el-option>
                <el-option :value="3" label="禁止增加积分（其他）">禁止增加积分（其他）</el-option>
                <el-option :value="4" label="禁止使用积分">禁止使用积分</el-option>
                <el-option :value="5" label="积分需要审核">积分需要审核</el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-col :span="8" v-if="type === 'group'">
            <el-form-item label="对应项目" prop="selectProjectId">
              <el-select
                v-model="formData.selectProjectId"
                placeholder="请选择项目"
                style="width: 100%"
                clearable
              >
                <el-option
                  v-for="item in options"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="创建方" prop="createrType">
              <el-select
                v-model="formData.createrType"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option :value="1" label="集团">集团</el-option>
                <el-option :value="2" label="项目">项目</el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="状态" prop="bizStatus">
              <el-select
                v-model="formData.bizStatus"
                placeholder="请选择"
                style="width: 100%"
                clearable
              >
                <el-option :value="1" label="正常">正常</el-option>
                <el-option :value="2" label="下线">下线</el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="small" round type="primary" @click="searchTable" :icon="Search">查询</el-button>
          <el-button size="small" round type="default" @click="resetForm(formDataRef)">重置</el-button>
        </el-form-item>
      </el-form>
    </div>
    <el-row style="margin: 20px 0">
      <el-col>
        <el-button
          round
          type="primary"
          size="small"
          @click="goAdd()"
          :disabled="iscanbtn"
          v-if="checkPermission('RiskBlacklistRuleEdit')"
        >新 增</el-button>
      </el-col>
    </el-row>
    <div class="pg-result-box hasloading">
      <LoadingArea v-show="table.loading" />
      <transition name="fade">
        <el-table
          v-if="table.data && table.data.length"
          :data="table.data"
          ref="multipleTable"
          stripe
        >
          <el-table-column prop="ruleId" label="规则ID" min-width="120">
            <template slot-scope="{ row }">
              <span class="under-line">{{ row.ruleId }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ruleType" label="规则层级" min-width="140">
            <template slot-scope="{ row }">
              <span>{{ row.groupId ? ( row.projectId ? `项目层-${row.projectName}` : `集团层` ) : '' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="projectName" label="对应项目" min-width="120"></el-table-column>
          <el-table-column prop="ruleName" label="规则名称" min-width="120"></el-table-column>
          <el-table-column prop="blackRuleList" label="规则类别" min-width="200">
            <template slot-scope="{ row }">
              <span>{{ row.blackRuleList ? {1: '禁止开卡', 2: '禁止增加积分（消费）',3:'禁止增加积分（其他）',4:'禁止使用积分',5:'积分需要审核'}[row.blackRuleList] : '' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createrType" label="创建方" min-width="120">
            <template slot-scope="{ row }">
              <span>{{ row.createrType ? {1: '集团', 2: '项目'}[row.createrType] : '' }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="startTime" label="生效时间" min-width="320">
            <template slot-scope="{ row }">
              <span>{{ `${row.startTime} 至 ${row.endTime}` }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="bizStatus" label="状态" min-width="120">
            <template slot-scope="{ row }">
              <span>{{ row.bizStatus | filterStatus }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="updateTime" label="最后修改时间" min-width="260">
            <template slot-scope="{ row }">
              <span>{{ `${row.updateTime}, ${row.updater}` }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="createTime" label="创建时间" min-width="260">
            <template slot-scope="{ row }">
              <span>{{ `${row.createTime}, ${row.creater}` }}</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" min-width="160" fixed="right">
            <template slot-scope="{ row }">
              <div v-if="type === 'group'">
                <div v-if="row.bizStatus == 1">
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                  <el-button
                    type="text"
                    @click="goEdit(row.ruleId)"
                    v-if="row.createrType == 1 && checkPermission('RiskBlacklistRuleEdit')"
                  >编辑</el-button>
                  <el-button
                    type="text"
                    @click="forbidHandle(row.ruleId)"
                    v-if="row.createrType == 1 && checkPermission('RiskBlacklistRuleEdit')"
                  >下线</el-button>
                </div>
                <div v-else-if="row.bizStatus == 2">
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                  <el-button
                    type="text"
                    @click="goEdit(row.ruleId)"
                    v-if="row.createrType == 1 && checkPermission('RiskBlacklistRuleEdit')"
                  >编辑</el-button>
                  <el-button
                    type="text"
                    @click="activeHandle(row.ruleId)"
                    v-if="row.createrType == 1 && checkPermission('RiskBlacklistRuleEdit')"
                  >上线</el-button>
                </div>
                <div v-else>
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                </div>
              </div>
              <div v-else-if="type === 'project'">
                <div v-if="row.bizStatus == 1">
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                  <el-button
                    type="text"
                    @click="goEdit(row.ruleId)"
                    v-if="row.createrType == 2 && checkPermission('RiskBlacklistRuleEdit')"
                  >编辑</el-button>
                  <el-button
                    type="text"
                    @click="forbidHandle(row.ruleId)"
                    v-if="row.createrType == 2 && checkPermission('RiskBlacklistRuleEdit')"
                  >下线</el-button>
                </div>
                <div v-else-if="row.bizStatus == 2">
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                  <el-button
                    type="text"
                    @click="goEdit(row.ruleId)"
                    v-if="row.createrType == 2 && checkPermission('RiskBlacklistRuleEdit')"
                  >编辑</el-button>
                  <el-button
                    type="text"
                    @click="activeHandle(row.ruleId)"
                    v-if="row.createrType == 2 && checkPermission('RiskBlacklistRuleEdit')"
                  >上线</el-button>
                </div>
                <div v-else>
                  <el-button
                    type="text"
                    @click="goCheck(row.ruleId)"
                  >查看</el-button>
                </div>
              </div>
            </template>
          </el-table-column>
        </el-table>
      </transition>
      <EmptyArea v-show="!table.loading && !table.data.length" />
    </div>
    <div class="pg-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="pageIndex"
        :limit.sync="pageSize"
        @pagination="pagination"
      />
    </div>
  </div>
</template>

<script>
import {
  deleteriskblack,
  disableriskblack,
  enableriskblack,
  getriskblackpage
} from "@/api/riskblack";
import {
  getProjects,getRiskSetting,
} from "@/api/rules";
import Pagination from "@/components/Pagination";
export default {
  name: "balckrule",
  props: ["type"],
  components: {
    Pagination,
  },
  data() {
    return {
      formData: {
        ruleName: "",
        projectId: "",
        ruleType:"",
        blackRuleList:"",
        createrType:"",
        bizStatus:"",
      },
      table: {
        data: [],
        loading: false,
        total: 0,
      },
      options: [],
      pageIndex: 1,
      pageSize: 10,
      projectSets:{},
      setting:{
        projectAddSubRules:0,
        parentProjectAddSubRules:0,
      },
      iscanbtn:false,
    };
  },
  created() {
    this.getList();
    this.getProjects();
    this.getMessage();
  },
  methods: {
    async getMessage() {
      try {
        await Promise.all([this.getsetting1(), this.getsetting2()]);
        console.log("setting",this.setting)
        this.canAddbtn();
      } catch (error) {
        console.error('Error in getMessage:', error);
      }
    },
    getsetting1() {
      return new Promise((resolve, reject) => {
        const { projectId } = this.$route.query;
        getRiskSetting({
          groupId: this.$store.getters.groupId,
          projectId,
        })
          .then((res) => {
            if (res.bizCode == 1) {
              let data = res.data || {};
              this.projectSets = data;
              this.setting.projectAddSubRules = data.projectAddSubRules;
              resolve();
            } else {
              reject(new Error('Failed to get setting 1'));
            }
          })
          .catch(reject);
      });
    },
    getsetting2() {
      return new Promise((resolve, reject) => {
        getRiskSetting({
          groupId: this.$store.getters.groupId,
          projectId: 0, // 获取集团层配置
        })
          .then((res) => {
            if (res.bizCode == 1) {
              let data = res.data || {};
              this.setting.parentProjectAddSubRules = data.projectAddSubRules;
              resolve();
            } else {
              reject(new Error('Failed to get setting 2'));
            }
          })
          .catch(reject);
      });
    },
    // 判断是否可新增
    canAddbtn() {
      if (this.type == 'group') {
        this.iscanbtn = false;
      } else if (this.type == 'project') {
        //如果集团层的parentProjectAddSubRules为0，则一定灰；只有集团层的parentProjectAddSubRules为1且项目层的projectAddSubRules为1才高亮
        if (this.setting.parentProjectAddSubRules == 1 && this.setting.projectAddSubRules == 1) {
          this.iscanbtn = false;
        } else {
          this.iscanbtn = true;
        }
      }
    },
    getProjects() {
      getProjects({
        groupId: this.$store.getters.groupId,
      })
        .then((res) => {
          if (res.bizCode == 1) {
            this.options = res.data.map((m) => {
              return {
                label: m.projectName,
                value: m.id,
              };
            });
          }
        })
        .catch((err) => {});
    },
    goAdd() {
      if (this.type === "group") {
        this.$router.push(
          "/groupriskcontrol/addblackrules?groupId=" + this.$store.getters.groupId
        );
      } else if (this.type === "project") {
        this.$router.push(
          "/projectriskcontrol/addblackrules?groupId=" +
            this.$store.getters.groupId +
            "&projectId=" +
            this.$store.getters.projectId
        );
      }
    },
    searchTable() {
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return;
        }
        this.table.data = [];
        this.pageIndex = 1;
        this.pageSize = 10;
        this.getList();
      });
    },
    //重置
    resetForm(){
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return;
        }
      });
      this.$refs.form.resetFields()
      this.getList()
    },
    
    getList() {
      this.table.loading = true;
      let { formData } = this;
      let _data = {
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        selectProjectId:this.formData.projectId,
        ...formData,
      };
      if (this.type === "project") {
        Object.assign(_data,{projectId:this.$store.getters.projectId})
      }
      getriskblackpage(_data)
        .then((res) => {
          this.table.loading = false;
          if (res.bizCode == 1) {
            this.table.data = res.data.list;
            this.table.total = res.data.totalCount;
          } else {
            this.table.data = [];
            this.table.total = 0;
          }
        })
        .catch((err) => {
          this.table.loading = false;
        });
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    deleteHandle(id) {
      this.$confirm("是否删除此黑名单子规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          deleteriskblack({ ruleId: id })
            .then((res) => {
              if (res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "删除成功",
                });
                this.getList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {});
        })
        .catch(() => {});
    },
    activeHandle(id) {
      this.$confirm("是否启用此黑名单子规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          enableriskblack({ ruleId: id })
            .then((res) => {
              if (res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "启用成功",
                });
                this.getList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {});
        })
        .catch(() => {});
    },
    forbidHandle(id) {
      this.$confirm("是否下线此黑名单子规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          disableriskblack({ ruleId: id })
            .then((res) => {
              if (res.bizCode == 1) {
                this.$message({
                  type: "success",
                  message: "下线成功",
                });
                this.getList();
              } else {
                this.$message.error(res.msg);
              }
            })
            .catch((err) => {});
        })
        .catch(() => {});
    },
    goEdit(id) {
      if (this.type === "group") {
        this.$router.push(
          `/groupriskcontrol/addblackrules?groupId=${this.$store.getters.groupId}&id=${id}`
        );
      } else if (this.type === "project") {
        this.$router.push(
          `/projectriskcontrol/addblackrules?groupId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&id=${id}`
        );
      }
    },
    goCheck(id) {
      if (this.type === "group") {
        this.$router.push(
          `/groupriskcontrol/checkblackrules?groupId=${this.$store.getters.groupId}&id=${id}`
        );
      } else if (this.type === "project") {
        this.$router.push(
          `/projectriskcontrol/checkblackrules?groupId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&id=${id}`
        );
      }
    },
    checkIsGroup(projectId) {
      if (projectId) {
        return true;
      }
      return false;
    },
    filterCategoryList(val) {
      if (val.length > 2) {
        let list = val.slice(0, 2);
        return `${list.join(", ")}等${val.length}个业态商户`;
      } else {
        return `${val.join(", ")}`;
      }
    },
    filterShopList(val) {
      if (val.length > 2) {
        let list = val.slice(0, 2);
        return `${list.join(", ")}等${val.length}个商户`;
      } else {
        return `${val.join(", ")}`;
      }
    },
  },
  filters: {
    filterStatus(val) {
      return {
        0: "未设置",
        1: "正常",
        2: "下线",
        3: "删除",
      }[val];
    },
  },
};
</script>

<style lang="scss" scoped>
.pg-result-box {
  padding: 0;
}
.under-line {
  color: #409eff;
}
</style>