<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title || "活动管理" }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px" size="large">
            <el-row>
              <el-col :span="8">
                <el-form-item label="活动名称">
                  <el-input placeholder="活动名称" v-model="searchData.Name" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="创建时间">
                  <custom-date-time
                    ref="custombeginEnd"
                    v-model="searchData"
                    beginKey="TimeStart"
                    endKey="TimeEnd"
                  ></custom-date-time>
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
          <el-button plain size="small" @click="add()" type="primary">新增活动</el-button>
          <el-button plain size="small" @click="manageRights()" type="primary">管理权益</el-button>
        </div>

        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="tableData"
            ref="multipleTable"
            stripe
            @sort-change="tabSort"
          >
            <el-table-column prop="Id" label="编号" width="50"></el-table-column>
            <el-table-column prop="Name" label="活动名称"></el-table-column>
            <el-table-column prop="ActivityTime" label="活动时间" width="320">
              <template slot-scope="{ row }"> {{ row.StartTime }} 至 {{ row.EndTime }} </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
            <el-table-column prop="StatusName" label="状态" width="100"></el-table-column>
            <el-table-column prop="Creator" label="创建人/创建时间" width="180">
              <template slot-scope="{ row }">
                {{ row.Creator }}<br/>
                {{ row.CreateTime }}
              </template>
            </el-table-column>
            <el-table-column prop="Updator" label="最后修改人/修改时间" width="180">
              <template slot-scope="{ row }">
                {{ row.Updator }}<br/>
                {{ row.UpdateTime }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="300" align="center">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="edit(row.Id)">编辑</el-button>
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 2)"
                  v-if="row.Status == 1"
                  >冻结</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.Id, 1)"
                  v-if="row.Status == 2"
                  >解冻</el-button
                >
                <el-button type="text" size="small" @click="clipboard(row, $event)"
                  >复制链接</el-button
                >
                <el-button type="text" size="small" @click="copyActivity(row.Id)">复制</el-button>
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
      </div>
    </div>
    <el-dialog
      title="活动编辑"
      :visible.sync="dialogUpdateVisible"
      width="30%"
      v-if="dialogUpdateVisible"
    >
      <el-form :model="updateFormData" ref="updateFormData">
        <el-form-item
          label="活动名称"
          prop="Name"
          :rules="[{ required: true, message: '请填写活动名称', trigger: 'blur' }]"
        >
          <el-input v-model="updateFormData.Name"></el-input>
        </el-form-item>
        <el-form-item label="活动时间" prop="ActivityTime">
          <custom-date-time
            ref="activityTimePicker"
            v-model="updateFormData"
            beginKey="ActivityStartTime"
            endKey="ActivityEndTime"
            type="datetime"
          ></custom-date-time>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogUpdateVisible = false">取 消</el-button>
        <el-button type="primary" @click="doUpdate">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getXingdongActivityPageList, updateXingdongActivityStatus } from "@/api/tianhuan-api";
import { mapGetters } from "vuex";
import moment from "moment";
import handleClipboard from "@/utils/clipboard";
import customDateTime from "@/components/customDateTimeV2";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        Name: "",
        TimeStart: moment(new Date()).subtract(3, "month").format("YYYY-MM-DD 00:00:00"),
        TimeEnd: moment(new Date()).add(1, "day").format("YYYY-MM-DD 00:00:00")
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      updateFormData: {
        Id: "",
        Name: "",
        ActivityStartTime: "",
        ActivityEndTime: ""
      },
      tableData: [],
      dialogUpdateVisible: false
    };
  },
  mounted() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    manageRights() {
      this.$router.push(`rightsCategoryList?mallid=${this.mallId}`);
    },
    clipboard(row, event) {
      handleClipboard(
        `https://m.mallcoo.cn/a/custom/${this.mallId}/xdActivity/list?id=${row.Id}`,
        event
      );
    },
    copyActivity(id) {
      this.$router.push(`activityCopy?mallid=${this.mallId}&id=${id}`);
    },
    edit(id) {
      this.$router.push(`activityEdit?mallid=${this.mallId}&id=${id}`);
    },
    updateStatus(id, status) {
      var message = status === 2 ? "冻结" : "解冻";

      this.$confirm(`此操作将会${message}该活动, 是否确认${message}?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateXingdongActivityStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: "操作成功!"
              });
              this.getList();
            } else {
              this.$message({
                type: "fail",
                message: response.e || response.d.msg
              });
            }
          });
        })
        .catch(() => {});
    },
    add() {
      this.$router.push(`activityEdit?mallid=${this.mallId}`);
    },
    doUpdate() {
      this.$refs.updateFormData.validate(async valid => {
        if (valid) {
          updateActivity({ ...this.updateFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.dialogUpdateVisible = false;
              } else {
                this.$message.error(res.d.msg);
              }
            } else {
              this.$message.error(res.m);
            }
          });
        }
      });
    },
    tabSort(v1) {
      let sorttype = null;
      if (v1.order == "descending") {
        sorttype = 1;
      } else if (v1.order == "ascending") {
        sorttype = 2;
      }
      this.searchData.Sort = sorttype;
      this.getList(1);
    },
    async getList(c) {
      if (c) {
        this.table.pageIndex = 1;
        this.searchData.pageIndex = 1;
      }
      this.table.listLoading = true;

      getXingdongActivityPageList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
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
