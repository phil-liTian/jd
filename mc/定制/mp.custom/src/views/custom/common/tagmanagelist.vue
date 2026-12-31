<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="标签名称">
                  <el-input placeholder="请输入" v-model="searchData.TagName" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.Status"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="启用"></el-option>
                    <el-option :value="0" label="冻结"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button plain size="small" @click="addTag" type="primary">配置标签</el-button>
          <el-button plain size="small" @click="addTagConfig" type="primary"
            >标签展示配置</el-button
          >
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="MallName" label="商场"></el-table-column>
            <el-table-column prop="TagName" label="标签名称" width="220"></el-table-column>
            <el-table-column prop="Icon" label="图标" width="140">
              <template slot-scope="{ row }">
                <el-image style="width: 120px; height: 32px" :src="row.Icon"></el-image>
              </template>
            </el-table-column>
            <el-table-column prop="StatusStr" label="状态" width="80">
              <template slot-scope="{ row }">
                <el-tag v-if="row.Status == 1" type="dark">
                  {{ row.StatusStr }}
                </el-tag>
                <el-tag v-else type="warning">
                  {{ row.StatusStr }}
                </el-tag>
              </template>
            </el-table-column>
            <el-table-column prop="Rank" label="权重" width="50"></el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间"></el-table-column>
            <el-table-column prop="Updator" label="更新人"></el-table-column>
            <el-table-column fixed="right" label="操作">
              <template slot-scope="{ row }">
                <el-button @click="editTag(row.ID)" type="text" size="small">编辑</el-button>
                <el-button
                  v-if="row.Status == 1"
                  @click="changeStatus(row.ID, 0)"
                  type="text"
                  size="small"
                  >冻结</el-button
                >
                <el-button
                  v-if="row.Status == 0"
                  @click="changeStatus(row.ID, 1)"
                  type="text"
                  size="small"
                  >启用</el-button
                >
                <el-button
                  v-if="row.Status == 0"
                  @click="changeStatus(row.ID, -1)"
                  type="text"
                  size="small"
                  >删除</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="paginationFunc"
          />
        </div>

        <el-dialog title="标签展示配置" :visible.sync="dialogTagShowVisible" width="30%">
          <el-form :model="TagShowform">
            <el-form-item label="标签展示数量上限" prop="ShowCount">
              <el-input-number v-model="TagShowform.ShowCount" :min="0" :max="10"></el-input-number>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogTagShowVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveTagShow">确 定</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  TagManageList,
  TagChangeStatus,
  TagShowConfigSaveOrEdit,
  ShowConfigDetail
} from "@/api/common";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      dialogTagShowVisible: false,
      TagShowform: { ShowCount: 0 }
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    reset() {
      this.searchData = {
        accountName: null,
        accountType: null,
        accountStatus: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    async getList(c) {
      let then = this;
      if (c) {
        this.searchData.pageInfo = {
          PageIndex: 1,
          PageSize: 10
        };
      }
      TagManageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    editTag(id) {
      this.$router.push({
        path: "/a/custom/common/tagedit",
        query: { id: id, mallid: this.mallId }
      });
    },
    changeStatus(id, status) {
      this.$confirm(
        "此操作将会" + (status == 1 ? "启用" : status == 0 ? "冻结" : "删除") + "该用户, 是否确认?",
        "提示",
        {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }
      )
        .then(() => {
          TagChangeStatus({ id: id, Status: status }).then(response => {
            if (response.m == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList(1);
            } else {
              this.$message({
                type: "fail",
                message: response.e
              });
            }
          });
        })
        .catch(() => {});
    },
    addTag() {
      this.$router.push({ path: "/a/custom/common/tagedit", query: { mallid: this.mallId } });
    },
    addTagConfig(e) {
      ShowConfigDetail({}).then(response => {
        if (response.m == 1) {
          this.TagShowform.ShowCount = response.d;
        }
        this.dialogTagShowVisible = true;
      });
    },
    saveTagShow() {
      // TagShowform: {ShowCount:0}
      if (!this.TagShowform.ShowCount) {
        this.$message({
          type: "fail",
          message: "请输入上限值"
        });
        return;
      }
      TagShowConfigSaveOrEdit(this.TagShowform).then(response => {
        this.$message({
          type: "success",
          message: "保存成功!"
        });
        this.dialogTagShowVisible = false;
      });
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
</style>
