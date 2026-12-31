<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="130px" size="large" class="search-form">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="任务类型">
                  <el-select
                    v-model="searchData.exportType"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                    filterable
                  >
                    <el-option
                      v-for="item in exportTypeList"
                      :key="item.code"
                      :label="item.name"
                      :value="item.code"
                    />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="导出时间">
                  <el-date-picker
                    v-model="searchData.exportInTime"
                    type="daterange"
                    range-separator="至"
                    style="width: 100%"
                    value-format="yyyy-MM-dd"
                    :picker-options="pickerOptions"
                    align="right"
                  ></el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="导出状态">
                  <el-select
                    v-model="searchData.status"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="排队中"></el-option>
                    <el-option :value="2" label="导出中"></el-option>
                    <el-option :value="3" label="导出成功"></el-option>
                    <el-option :value="4" label="导出失败"></el-option>
                    <el-option :value="5" label="已失效"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                icon="el-icon-search"
                round
                @click="searchHandle"
                v-if="checkPermission('ExportExcelList')"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box"></div>

        <div class="mg-result-box">
          <transition name="fade">
            <el-table
              v-if="table.pageData.length"
              :data="table.pageData"
              ref="multipleTable"
              stripe
            >
              <el-table-column prop="id" label="ID" width="100"> </el-table-column>
              <el-table-column prop="exportType" label="导出任务类型" width="150">
                <template slot-scope="scope">{{ getExportType(scope.row.exportType) }}</template>
              </el-table-column>
              <el-table-column prop="depth" label="	导出状态" width="150">
                <template slot-scope="scope">
                  {{ statusEnum[scope.row.exportExcelStatus] }}
                </template>
              </el-table-column>
              <el-table-column prop="desc" label="描述" min-width="150" show-overflow-tooltip>
              </el-table-column>
              <el-table-column
                prop="exportInTime"
                label="导出时间"
                min-width="100"
              ></el-table-column>
              <el-table-column label="操作">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    size="small"
                    v-if="scope.row.exportExcelStatus == 3 && checkPermission('ExportExcelList')"
                    @click="downloadFile(scope.row.id)"
                    >下载</el-button
                  >
                </template>
              </el-table-column>
            </el-table>
          </transition>
        </div>
        <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      </div>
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
    </div>
  </div>
</template>

<script>
import { getExportFileList } from "@/api/exportFile";
import { getBasicListByCode } from "@/api/basic";
import { DownLoad } from "@/api/upload";
import { mapGetters } from "vuex";
import EmptyArea from "@/components/MP/empty";
import LoadingArea from "@/components/MP/loading";
import Pagination from "@/components/Pagination";
import config from "@/utils/config";
export default {
  components: {
    Pagination,
    EmptyArea,
    LoadingArea
  },
  data() {
    return {
      statusEnum: {
        1: "排队中",
        2: "导出中",
        3: "导出成功",
        4: "导出失败",
        5: "已失效"
      },
      searchData: {
        exportType: null,
        status: null,
        mallID: this.$store.getters.mallId,
        groupID: this.$store.getters.groupId
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      exportTypeList: [],
      pickerOptions: {
        shortcuts: [
          {
            text: "今天",
            onClick(picker) {
              const end = new Date();
              const start = new Date(new Date().toLocaleDateString());
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "昨天",
            onClick(picker) {
              const end = new Date(new Date().toLocaleDateString());
              const start = new Date();
              start.setTime(end.getTime() - 3600 * 1000 * 24 * 1);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近3天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 3);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近7天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近1个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近3个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      }
    };
  },
  created() {},
  mounted() {
    this.getExportTypeList();
    this.getExportFileList();
  },
  computed: {
    ...mapGetters(["mallId", "groupId"])
  },
  methods: {
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getExportFileList();
    },
    async getExportFileList() {
      let submitdata = { ...this.searchData, ...this.table };
      if (submitdata.exportInTime != null) {
        submitdata.exportInTimeStart = submitdata.exportInTime[0] + " 00:00:00";
        submitdata.exportInTimeEnd = submitdata.exportInTime[1] + " 23:59:59";
      }

      let res = await getExportFileList(submitdata);
      let result = res.d || {};
      let { bizCode, data, msg, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data || [];
      this.table.total = totalCount || 0;
    },
    async getExportTypeList() {
      let res = await getBasicListByCode({ code: 19 });
      let result = res.d || {};
      let { bizCode, data, msg } = result || {};
      this.exportTypeList = data;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getExportFileList();
    },
    downHandle({ downloadUrl }) {
      let temp = decodeURIComponent(downloadUrl);
      let index = temp.indexOf("alias=") + 6;
      let name = temp.substring(index);
      DownLoad({
        url: downloadUrl,
        params: { AuthType: 3 },
        responseType: "blob"
      }).then(res => {
        let url = window.URL.createObjectURL(new Blob([res.data]));
        let link = document.createElement("a");
        link.style.display = "none";
        link.href = url;
        link.download = name;
        document.body.appendChild(link);
        link.click();
      });
    },
    getExportType(exportType) {
      let item = this.exportTypeList.find(item => item.code == exportType) || {};
      return item.name;
    },
    downloadFile(id) {
      location.href = `${config.mpApi}export/download?id=${id}`;
    }
  }
};
</script>
<style>
.el-dropdown-link {
  cursor: pointer;
  color: #409eff;
}
.el-icon-arrow-down {
  font-size: 12px;
}
.demonstration {
  display: block;
  color: #8492a6;
  font-size: 14px;
  margin-bottom: 20px;
}
</style>