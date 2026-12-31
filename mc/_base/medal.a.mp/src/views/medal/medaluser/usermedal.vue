 <template>
  <div>
    <el-table v-loading="table.listLoading" :data="this.table.pageData" ref="multipleTable" stripe>
      <el-table-column prop="medalID" label="勋章ID" width="90"></el-table-column>
      <el-table-column
        prop="medalName"
        label="勋章名称"
        width="200"
        :show-overflow-tooltip="true"
      ></el-table-column>
      <el-table-column prop="createTime" label="获取时间" width="190"></el-table-column>
      <el-table-column label="获得来源" width="130">
        <template slot-scope="scope">
          {{ convertSource(scope.row.source) }}
        </template>
      </el-table-column>
      <el-table-column label="勋章状态" width="100">
        <template slot-scope="scope">
          {{ convertStatus(scope.row.status) }}
        </template>
      </el-table-column>
      <el-table-column prop="expireDateTime" label="过期时间" width="190"></el-table-column>
      <el-table-column fixed="right" min-width="100" label="操作">
        <template slot-scope="scope">
          <el-button
            v-if="scope.row.status == 1"
            @click="RemoveUserMedal(scope.row.id)"
            type="text"
            size="small"
            >【移除】</el-button
          >
        </template>
      </el-table-column>
    </el-table>
    <pagination
      v-show="table.totalCount > 0"
      :total="table.totalCount"
      :page.sync="table.pageIndex"
      :limit.sync="table.pageSize"
      @pagination="pagination"
    />
  </div>
</template>
<script>
import Pagination from "@/components/Pagination";
import { getUserMedalList, deleteUserMedal } from "@/api/medaluser";
export default {
  components: { Pagination },
  data() {
    return {
      table: {
        pageIndex: 1,
        pageSize: 5,
        totalCount: 0,
        pageData: [],
        listLoading: true
      }
    };
  },
  watch: {
    userID(val) {
      this.getList();
    }
  },
  props: {
    userID: Number
  },
  created() {
    this.getList();
  },
  methods: {
    convertSource(source) {
      if (source == 1) {
        return "任务获得";
      } else if (source == 2) {
        return "补发勋章";
      } else if (source == 4) {
        return "IMS发放";
      } else if (source == 5) {
        return "IMS主动营销";
      } else if (source == 6) {
        return "IMS自动定时营销";
      } else if (source == 7) {
        return "IMS自动实时营销";
      } else {
        return "其它";
      }
    },
    convertStatus(status) {
      if (status == 1) {
        return "有效";
      } else if (status == 2) {
        return "过期";
      } else if (status == 0) {
        return "移除";
      }
    },
    RemoveUserMedal(id) {
      this.$confirm("您确定要移除用户的该勋章吗, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.deleteUserMedal(id);
          this.getList();
        })
        .catch(() => {});
    },
    async deleteUserMedal(id) {
      let res = await deleteUserMedal({ id: id });
      if (res.m == 1) {
        if (res.d) {
          this.$message.success("勋章移除成功");
          this.getList();
        } else {
          this.$message.error("勋章移除失败");
        }
      }
    },
    async getList() {
      this.table.listLoading = true;
      getUserMedalList({
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        userID: this.userID
      })
        .then(res => {
          this.table.listLoading = false;
          if (res.m == 1) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>