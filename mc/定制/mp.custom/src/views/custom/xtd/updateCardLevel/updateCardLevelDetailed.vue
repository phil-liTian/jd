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
                <el-form-item label="手机号">
                  <el-input v-model="searchData.mobile" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="创建时间">
                  <el-date-picker
                    v-model="searchData.datetime"
                    type="datetimerange"
                    range-separator="至"
                    style="width: 100%"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    @change="dateChangeHandle"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item
                  prop="TagId"
                  label="标签"
                >
                  <el-select v-model="searchData.tagId">
                    <el-option
                      v-for="item in memberTagConfig"
                      :key="item.ID"
                      :value="item.ID"
                      :label="item.TagName"
                    >
                    </el-option>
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
          <el-button size="small" type="primary" plain @click="addChangeCardLevel"
            >调整卡级</el-button
          >
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="Mobile" label="手机号" width="150"></el-table-column>
            <el-table-column prop="RecordId" label="记录ID" width="100">
              <template slot-scope="{ row }">
                {{ row.RecordId == 0 ? "单个调整" : row.RecordId }}
              </template>
            </el-table-column>
            <el-table-column prop="CardTypeBefore" label="调整前卡级">
            </el-table-column>
            <el-table-column prop="CardTypeAfter" label="调整后卡级"> </el-table-column>
            <el-table-column
              prop="IsUpdateCardLevel"
              label="调整卡级成功"
              width="120"
              align="center"
            >
              <template slot-scope="{ row }">
                {{ row.IsUpdateCardLevel == null ? "--" : row.IsUpdateCardLevel ? "是" : "否" }}
              </template>
            </el-table-column>
            <el-table-column prop="TagName" label="标签"> </el-table-column>
            <el-table-column prop="IsAddTag" label="打标签成功" width="120" align="center">
              <template slot-scope="{ row }">
                {{ row.IsAddTag == null ? "--" : row.IsAddTag ? "是" : "否" }}
              </template>
            </el-table-column>
            <el-table-column prop="creator" label="创建人" width="120"></el-table-column>
            <el-table-column prop="updateTime" label="执行时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="操作" width="100" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="showLogs(row.id)">操作记录</el-button>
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
    <el-dialog title="操作记录" :visible.sync="dialoglogVisible">
      <el-table :data="logsData">
        <el-table-column property="operatorTime" label="操作时间" width="200">
          <template slot-scope="{ row }">
            {{ $moment(row.operatorTime).format("YYYY-MM-DD HH:mm:ss") }}
          </template>
        </el-table-column>
        <el-table-column property="operatorName" label="操作人" width="200"></el-table-column>
        <el-table-column property="remarks" label="操作内容"></el-table-column>
      </el-table>
    </el-dialog>
    <el-dialog title="调整卡级" :visible.sync="dialogEditvisible" v-if="dialogEditvisible">
      <el-form :model="editFormData" ref="editFormData" label-width="120px">
        <el-form-item
          prop="Mobile"
          label="手机号"
          :rules="[{ required: true, message: '请输入手机号', trigger: 'blur' }]"
        >
          <el-input v-model="editFormData.Mobile" class="wd-200"></el-input>
        </el-form-item>
        <el-form-item
          prop="MemberCardConfigId"
          label="目标卡级"
          :rules="[{ required: true, message: '请选择要调整的目标卡级', trigger: 'blur' }]"
        >
          <el-select v-model="editFormData.MemberCardConfigId">
            <el-option
              v-for="item in memberCardConfig"
              :key="item.ID"
              :value="item.ID"
              :label="item.Title"
            >
            </el-option>
          </el-select>
        </el-form-item>
        <el-form-item
          prop="TagId"
          label="标签"
          :rules="[{ required: true, message: '请选择需要打的标签', trigger: 'blur' }]"
        >
          <el-select v-model="editFormData.TagId">
            <el-option
              v-for="item in memberTagConfig"
              :key="item.ID"
              :value="item.ID"
              :label="item.TagName"
            >
            </el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogEditvisible = false">取 消</el-button>
        <el-button type="primary" @click="doAddChangeCardLevel">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import {
  getUpdateCardLevelRecord,
  getUpdateCardLevelRecordLogs,
  getMemberCardConfig,
  getAllMemberTag,
  updateMemberCardLevel
} from "@/api/xtd-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        recordId: null,
        datetime: "",
        createTimeStart: "",
        createTimeEnd: "",
        mobile: "",
        tagId:"",
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      logsData: [],
      tableData: [],
      dialoglogVisible: false,
      memberCardConfig: [],
      memberTagConfig: [],
      dialogEditvisible: false,
      editFormData: {
        Mobile: "",
        MemberCardConfigID: "",
        TagId: ""
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    if (this.$route.query.recordId && this.$route.query.recordId > 0) {
      this.searchData.recordId = this.$route.query.recordId;
    }
    this.getList();
    this.getMemberCard();
    this.getMemberTag();
  },
  methods: {
    addChangeCardLevel() {
      this.editFormData = _.cloneDeep({
        Mobile: "",
        MemberCardConfigID: "",
        TagId: ""
      });
      this.dialogEditvisible = true;
    },
    doAddChangeCardLevel() {
      this.$refs["editFormData"].validate(valid => {
        if (valid) {
          updateMemberCardLevel(this.editFormData).then(response => {
            if (response.m == 1 && response.d) {
              if (response.d.bizCode == 1) {
                this.getList();
                this.dialogEditvisible = false;
              } else {
                this.$message.error(response.d.msg || "网络异常，请稍后重试");
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试");
            }
          });
        }
      });
    },
    getMemberCard() {
      getMemberCardConfig({ MallID: this.mallId }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.memberCardConfig = _.cloneDeep(response.d.data);
          }
        }
      });
    },
    getMemberTag() {
      getAllMemberTag({ MallID: this.mallId }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.memberTagConfig = _.cloneDeep(response.d.data);
          }
        }
      });
    },
    showLogs(id) {
      getUpdateCardLevelRecordLogs({ id }).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.logsData = response.d.data;
            this.dialoglogVisible = true;
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
      });
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.createTimeStart = val[0];
        this.searchData.createTimeEnd = val[1];
      } else {
        this.searchData.createTimeStart = "";
        this.searchData.createTimeEnd = "";
      }
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }
      getUpdateCardLevelRecord(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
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
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
