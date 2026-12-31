<template>
  <div class="manage-main">
    <p>
      用户增加积分时，如果触发异常积分规则，积分申请会进入异常积分审核列表。
    </p>
    <el-row style="margin: 20px 0">
      <el-col>
        <el-button
          round
          type="primary"
          size="small"
          @click="goAdd()"
          v-if="checkPermission('RiskBonusRuleEdit')"
          >新 增</el-button
        >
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
          <el-table-column prop="id" label="规则ID" min-width="120">
            <template slot-scope="{ row }">
              <span class="under-line">{{ row.id }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="cardNo" label="规则层级" min-width="140">
            <template slot-scope="{ row }">
              <span>{{
                row.groupId
                  ? row.projectId
                    ? `项目层-${row.projectName}`
                    : `集团层`
                  : ""
              }}</span>
            </template>
          </el-table-column>
          <el-table-column
            prop="ruleName"
            label="规则名称"
            min-width="120"
          ></el-table-column>
          <el-table-column prop="ruleType" label="规则类别" min-width="120">
            <template slot-scope="{ row }">
              <span>{{
                row.ruleType
                  ? { 1: "单笔消费金额", 2: "单笔积分", 3: "疑似重复积分" }[
                      row.ruleType
                    ]
                  : ""
              }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="shopList" label="适用范围" min-width="120">
            <template slot-scope="{ row }">
              <span>{{
                row.isAllShop == 2
                  ? "全部商户"
                  : row.shopList.length
                  ? filterShopList(row.shopNameList || [])
                  : filterCategoryList(row.categoryNameList || [])
              }}</span>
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
          <el-table-column
            prop="updateTime"
            label="最后修改时间"
            min-width="260"
          >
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
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    @click="goEdit(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    @click="deleteHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleDelete')"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    @click="forbidHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >下线</el-button
                  >
                </div>
                <div v-else-if="row.bizStatus == 2">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    @click="goEdit(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    @click="deleteHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleDelete')"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    @click="activeHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >启用</el-button
                  >
                </div>
                <div v-else-if="row.bizStatus == 3">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                </div>
                <div v-else>
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                </div>
              </div>
              <div v-else>
                <div v-if="!checkIsGroup(row.projectId)">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                </div>
                <div v-else-if="row.bizStatus == 1">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    @click="goEdit(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    @click="deleteHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleDelete')"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    @click="forbidHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >下线</el-button
                  >
                </div>
                <div v-else-if="row.bizStatus == 2">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    @click="goEdit(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    @click="deleteHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleDelete')"
                    >删除</el-button
                  >
                  <el-button
                    type="text"
                    @click="activeHandle(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >启用</el-button
                  >
                </div>
                <div v-else-if="row.bizStatus == 3">
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
                </div>
                <div v-else>
                  <el-button
                    type="text"
                    @click="goCheck(row.id)"
                    v-if="checkPermission('RiskBonusRuleEdit')"
                    >查看</el-button
                  >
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
  getRiskPointList,
  deleteRiskPoint,
  enableRiskPoint,
  diableRiskPoint,
} from "@/api/rules";
import Pagination from "@/components/Pagination";
export default {
  name: "abnormal-point",
  props: ["type"],
  components: {
    Pagination,
  },
  data() {
    return {
      table: {
        data: [],
        loading: false,
        total: 0,
      },
      pageIndex: 1,
      pageSize: 10,
    };
  },
  created() {
    this.getList();
  },
  methods: {
    goAdd() {
      console.log('tab2',this.type)
      if (this.type === "group") {
        this.$router.push(
          "/groupriskcontrol/addrules?orgId=" + this.$store.getters.groupId
        );
      } else if (this.type === "project") {
        this.$router.push(
          "/projectriskcontrol/addrules?orgId=" +
            this.$store.getters.groupId +
            "&projectId=" +
            this.$store.getters.projectId
        );
      }
    },
    getList() {
      this.table.loading = true;
      let _data = {
        groupId: this.$store.getters.groupId,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
      };
      if (this.type === "project") {
        _data.projectId = this.$store.getters.projectId;
      }
      getRiskPointList(_data)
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
      this.$confirm("是否删此除异常积分规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          deleteRiskPoint({ id: id })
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
      this.$confirm("是否启用除异常积分规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          enableRiskPoint({ id: id })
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
      this.$confirm("是否下线除异常积分规则?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          diableRiskPoint({ id: id })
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
          `/groupriskcontrol/addrules?orgId=${this.$store.getters.groupId}&id=${id}`
        );
      } else if (this.type === "project") {
        this.$router.push(
          `/projectriskcontrol/addrules?orgId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&id=${id}`
        );
      }
    },
    goCheck(id) {
      if (this.type === "group") {
        this.$router.push(
          `/groupriskcontrol/checkrules?orgId=${this.$store.getters.groupId}&id=${id}`
        );
      } else if (this.type === "project") {
        this.$router.push(
          `/projectriskcontrol/checkrules?orgId=${this.$store.getters.groupId}&projectId=${this.$store.getters.projectId}&id=${id}`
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
        2: "冻结",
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