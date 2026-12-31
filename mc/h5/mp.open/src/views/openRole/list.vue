<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form
            ref="form"
            label-width="130px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="角色名称" prop="roleName">
                  <el-input
                    v-model="searchData.roleName"
                    style="width: 100%"
                    clearable
                    placeholder=""
                    filterable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="searchHandle"
                v-if="checkPermission('QueryRole')"
              >
                查询
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            type="primary"
            @click="add()"
            v-if="checkPermission('AddRole')"
          >
            新增
          </el-button>
        </div>
        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              ref="multipleTable"
              v-if="table.pageData.length"
              :data="table.pageData"
              stripe
            >
              <el-table-column label="编号" prop="id" width="80" />
              <el-table-column label="角色名称" prop="roleName" width="200" />
              <el-table-column label="描述" prop="roleDesc" width="200" />
              <el-table-column label="创建人" prop="creator" width="150" />
              <el-table-column label="创建时间" prop="createTime" width="150" />
              <el-table-column label="最后修改人" prop="updator" width="150" />
              <el-table-column label="最后修改时间" prop="updateTime" width="150" />
              <el-table-column label="状态" prop="state">
                <template slot-scope="scope">
                  {{ scope.row.state == 1 ? "启用" : "禁用" }}
                </template>
              </el-table-column>
              <el-table-column label="权重" prop="rank" />
              <el-table-column label="操作" fixed="right" width="180"
                ><template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    @click="detail(scope.row)"
                    v-if="checkPermission('QueryRole')"
                    >查看</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.state == 1 && checkPermission('EditRole')"
                    @click="edit(scope.row)"
                    >编辑</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.state == 1 && checkPermission('EditRoleRank')"
                    @click="showRankDialog(scope.row)"
                    >修改权重</el-button
                  >
                  <el-button
                    type="text"
                    size="small"
                    @click="updateStatus(scope.row, 1)"
                    v-if="scope.row.state == 0 && checkPermission('EnableRole')"
                    >启用</el-button
                  ><el-button
                    type="text"
                    size="small"
                    @click="updateStatus(scope.row, 0)"
                    v-if="scope.row.state == 1 && checkPermission('DisableRole')"
                    >禁用</el-button
                  >
                </template></el-table-column
              >
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
        <div class="mg-pagination-box">
          <Pagination
            v-show="table.total > 0"
            :total="table.total"
            :autoScroll="false"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>

        <el-dialog
          title="修改权重"
          :visible.sync="rankDialogVisible"
          @close="rankDialogVisible = false"
          width="40%"
        >
          <el-form ref="rankForm" :model="rankForm" label-width="150px" :rules="rankRules">
            <el-form-item prop="rank" label="排序权重">
              <el-input v-model="rankForm.rank" class="wd-400" placeholder="请输入排序权重" />
            </el-form-item>
          </el-form>
          <span slot="footer" class="dialog-footer">
            <el-button size="small" @click="rankDialogVisible = false">取 消</el-button>
            <el-button type="primary" size="small" @click="updateRank">确 定</el-button>
          </span>
        </el-dialog>
      </div>
    </div>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getOpenRolePageList, updateOpenRoleRank, updateOpenRoleState } from "@/api/openRole";
import EmptyArea from "@/components/MP/empty";
export default {
  name: "openRoleList",
  components: {
    Pagination,
    EmptyArea
  },
  data() {
    return {
      form: {},
      rules: {},
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      rankDialogVisible: false,
      rankForm: {
        rank: 0,
        id: ""
      },
      rankRules: {
        rank: [
          { required: true, message: "请输入排序权重", trigger: "blur" },
          {
            pattern: /^[0-9]{1,}$/,
            message: "请输入数字"
          }
        ]
      }
    };
  },
  mounted() {
    this.searchHandle();
  },
  methods: {
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    // 调用后台列表查询接口
    async getList() {
      let submitdata = {};
      submitdata = { ...this.searchData, ...this.table };

      let res = await getOpenRolePageList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    // 分页函数
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    add() {
      this.$router.push({
        name: "openRoleEdit"
      });
    },
    edit(row) {
      this.$router.push({
        name: "openRoleEdit",
        query: { id: row.id }
      });
    },
    detail(row) {
      this.$router.push({
        name: "openRoleDetail",
        query: { id: row.id }
      });
    },
    async updateStatus(row, state) {
      let req = { id: row.id, state: state };
      let info = state == 0 ? "确定要禁用该角色吗" : "确定要启用该角色吗";

      this.$confirm(info, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateOpenRoleState(req).then(res => {
            let { bizCode, msg } = res.d || {};
            if (bizCode == 1) {
              this.getList();
              this.$message.success("保存成功");
            } else {
              this.$message.error(msg);
            }
          });
        })
        .catch(() => {});
    },
    async updateRank() {
      this.$refs.rankForm.validate(val => {
        if (!val) {
          return;
        }

        updateOpenRoleRank(this.rankForm).then(res => {
          let { bizCode, msg } = res.d || {};
          if (bizCode == 1) {
            this.$message.success("保存成功");
            this.getList();
            this.rankDialogVisible = false;
          } else {
            this.$message.error(msg);
          }
        });
      });
    },
    showRankDialog(row) {
      this.rankForm = { ...row };
      this.rankDialogVisible = true;
    }
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.mg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}
.wd-158 {
  width: 158px;
}
</style>
