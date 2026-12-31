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
                <el-form-item label="标签名">
                  <el-input placeholder="标签名、标签id" v-model="searchData.Name" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="标签类型">
                  <el-select v-model="searchData.Type" clearable>
                    <el-option
                      v-for="item in typeData"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态">
                  <el-select v-model="searchData.Status" clearable>
                    <el-option
                      v-for="item in statusData"
                      :key="item.key"
                      :label="item.value"
                      :value="item.key"
                    ></el-option>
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
          <el-button plain size="small" @click="addLabel" type="primary">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="ID" label="标签id"></el-table-column>
            <el-table-column prop="Name" label="标签名"></el-table-column>
            <el-table-column prop="Type" label="标签类型">
              <template slot-scope="{ row }">
                {{ getTypeData(row.Type) }}
              </template>
            </el-table-column>
            <el-table-column prop="Status" label="标签状态">
              <template slot-scope="{ row }">
                <el-link :type="statusTypeData[row.Status]">
                  {{ getStatusName(row.Status) }}
                </el-link>
              </template>
            </el-table-column>
            <el-table-column prop="Validity" label="有效期">
              <template slot-scope="{ row }">
                <span style="color: rgba(2, 167, 240, 0.647058823529412)"
                  >{{ row.Validity }} 天</span
                >
              </template>
            </el-table-column>
            <el-table-column prop="CreateTime" label="创建时间">
              <template slot-scope="{ row }">
                {{ $moment(row.CreateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column prop="UpdateTime" label="更新时间/操作人" width="250">
              <template slot-scope="{ row }">
                {{ $moment(row.UpdateTime).format("YYYY-MM-DD HH:mm:ss") }}/{{ row.Updator }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="updateStatus(row.ID, 0)"
                  v-if="row.Status == 1"
                  >冻结</el-button
                >
                <el-button type="text" size="small" @click="updateStatus(row.ID, 1)" v-else
                  >解冻</el-button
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
      </div>
    </div>
    <el-dialog
      :title="dialogTitle"
      :visible.sync="isShowEditDialog"
      width="600px"
      v-if="isShowEditDialog"
    >
      <el-form :model="dialogFormData" label-width="180px" ref="dialogFormData">
        <el-form-item
          label="标签类型："
          prop="Type"
          :rules="[{ required: true, message: '请填写标签类型', trigger: 'blur' }]"
        >
          <el-select v-model="dialogFormData.Type" style="width: 220px">
            <el-option
              v-for="item in typeData"
              :key="item.key"
              :label="item.value"
              :value="item.key"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          label="标签名称："
          prop="Name"
          :rules="[{ required: true, message: '请填写标签名称', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Name" style="width: 220px"></el-input>
        </el-form-item>
        <el-form-item
          label="阅读者标签有效期："
          prop="Validity"
          :rules="[{ required: true, message: '请填写阅读者标签有效期', trigger: 'blur' }]"
        >
          <el-input v-model="dialogFormData.Validity" type="number" style="width: 220px"></el-input
          >&nbsp;&nbsp;天
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowEditDialog = false">取 消</el-button>
        <el-button type="primary" @click="saveLabel">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
  
  <script>
import Pagination from "@/components/Pagination";
import customUpload from "@/components/customUpload";
import { formatImgUrl } from "@/utils";
import { getCommunityLabelList, addCommunityLabel, updateLabelStatus } from "@/api/community-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customUpload },
  data() {
    return {
      searchData: {
        Name: "",
        Status: "",
        pageIndex: 1,
        pageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      isShowEditDialog: false,
      isShowEditRankDialog: false,
      dialogFormData: {
        Name: "",
        Validity: "",
        Type: "",
        Id: ""
      },
      dialogTitle: "",
      statusData: [
        { key: 0, value: "冻结" },
        { key: 1, value: "正常" }
      ],
      typeData: [
        { key: 1, value: "大标签" },
        { key: 2, value: "小标签" }
      ],
      statusTypeData: {
        0: "danger",
        1: "success"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    getTypeData(key) {
      var typeItem = this.typeData.find(x => x.key == key);
      if (typeItem != null) {
        return typeItem.value;
      }
      return "未知";
    },
    getStatusName(key) {
      var statusItem = this.statusData.find(x => x.key == key);
      if (statusItem != null) {
        return statusItem.value;
      }
      return "未知";
    },
    formatImgUrl(path, width, height) {
      return formatImgUrl(path, width, height);
    },
    reset() {
      this.searchData.pageIndex = 1;
      this.searchData.pageSize = 10;
    },
    async getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getCommunityLabelList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d.data.data;
          this.table.total = response.d.data.totalCount;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      debugger;
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
    },
    updateStatus(id, status) {
      if (status != 0 && status != 1) {
        this.$message({
          type: "success",
          message: "参数异常!"
        });
      }
      this.$confirm(`是否确认${status == 0 ? "冻结" : "解冻"}该标签?`, "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          updateLabelStatus({ id: id, status: status }).then(response => {
            if (response.m == 1 && response.d.bizCode == 1) {
              this.$message({
                type: "success",
                message: `${status == 0 ? "冻结" : "解冻"}成功!`
              });
              this.getList(1);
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
    addLabel() {
      this.dialogFormData = {
        Validity: "",
        Type: "",
        Name: "",
        ID: ""
      };
      this.isShowEditDialog = true;
      this.dialogTitle = "新增标签";
    },
    saveLabel() {
      this.$refs.dialogFormData.validate(async valid => {
        if (valid) {
          addCommunityLabel({ ...this.dialogFormData }).then(res => {
            if (res.m == 1) {
              if (res.d.bizCode == 1) {
                this.$message.success("保存成功");
                this.getList();
                this.isShowEditDialog = false;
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
    modifyRank(id) {
      GetLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = {
            Name: res.d.data.Name,
            Id: res.d.data.id,
            Rank: res.d.data.Rank,
            IsModifyRank: true
          };
          this.isShowEditDialog = true;
          this.dialogTitle = "修改权重";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
      });
    },
    edit(id) {
      getLabel({ id: id }).then(res => {
        if (res.m == 1 && res.d.bizCode == 1) {
          this.dialogFormData = _.cloneDeep(res.d.data);
          this.isShowEditDialog = true;
          this.dialogTitle = "编辑标签";
        } else {
          this.$message({
            type: "fail",
            message: res.e || res.d.msg
          });
        }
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
  