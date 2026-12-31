<template>
  <div>
    <el-form v-if="showSearch" ref="form" size="large" label-width="130px" class="mg-b-20">
      <el-row>
          <el-col :span="12">
          <el-form-item label="变更时间">
            <el-date-picker
              v-model="createTime"
              type="daterange"
              value-format="yyyy-MM-dd HH:mm:ss"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              :default-time="['00:00:00', '23:59:59']"
              @change="createTimePickHandle"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="变更来源">
            <el-select
              v-model.number="searchData.modifySource"
              style="width: 100%"
              clearable
              placeholder="请选择"
            >
              <el-option :value="1" label="后台" />
              <el-option :value="2" label="移动端" />
              <el-option :value="3" label="接口" />
            </el-select>
          </el-form-item>
        </el-col>
      
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="searchHandle"
              >搜索</el-button
            >
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <el-table ref="multipleTable" v-loading="history.loading" :data="history.tableData" stripe>
      <el-table-column prop="createTime" label="变更时间" />
      <el-table-column prop="modifySourceDesc" label="变更来源" />
      <el-table-column prop="creater" label="操作人" />
      <el-table-column label="操作">
        <template slot-scope="{ row }">
          <el-button type="text" @click="showItemList(row)">变更明细</el-button>
        </template>
      </el-table-column>
    </el-table>
    <div v-if="history.total" class="pg-pagination-box">
      <el-pagination
        :current-page.sync="history.currentPage"
        :page-size="history.pageSize"
        layout="total, prev, pager, next"
        :total="history.total"
        @current-change="handleCurrentChange"
      />
    </div>

     <!-- 修改字段明细弹框 -->
    <el-dialog title="变更明细" :visible.sync="itemDialog.visible" width="900px">
      <!-- <el-form :model="itemSearchData" label-width="100px">
        <el-row>
          <el-col :span="12">
            <el-form-item label="关键字">
              <el-input
                v-model="itemSearchData.keyword"
                clearable
                placeholder="请输入会员卡号、手机号"
              />
            </el-form-item>
          </el-col>
        </el-row>
        <el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="removeOpListSearchHandle"
              >查询</el-button
            >
          </el-form-item>
        </el-row>
      </el-form> -->
      <el-table :data="itemHistory.tableData">
        <el-table-column label="变更信息" prop="fieldDesc" />
        <el-table-column label="变更前" prop="oldValueDesc" />
        <el-table-column label="变更后" prop="newValueDesc" />
      </el-table>
      <div v-if="itemHistory.total" class="pg-pagination-box">
        <el-pagination
          :current-page.sync="itemHistory.pageIndex"
          :page-size="itemHistory.pageSize"
          layout="total, prev, pager, next"
          :total="itemHistory.total"
          @current-change="handleItemListCurrentChange"
        />
      </div>
      
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { getUserInfoChangeHistory, getUserInfoChangeItems } from "@/api/user/index";
import { modifySource } from "@/utils/enum";
import QueryControll from "@/components/user/querycontroll";
import { validTime } from "@/utils/index";

let _this = null;

export default {
  name: "UserInfoChangeHistory",
  components: {
    QueryControll
  },
  props: {
    groupProjects: {
      type: Array,
      value: []
    },
    isGroup: {
      type: Boolean,
      value: false
    },
    showSearch: {
      type: Boolean,
      value: true,
      default:true
    }
  },
  data() {
    return {
      dialogVisible: false,
      message: [],
      searchData: {
        projectId: "",
        modifySource:"",
        createTimeStart: "",
        createTimeEnd: ""
      },
      itemSearchData: {
        pageIndex: 1,
        pageSize: 10,
        historyId:0
      },
      modifySource,
      createTime: [],
      history: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: []
      },
      itemHistory: {
        pageIndex: 1,
        pageSize: 10,
        loading: false,
        total: 0,
        currentPage: 1,
        prePageIndex: 1,
        tableData: []
      },
       itemDialog: {
        visible: false
      },
      // 允许查询最近X个月的数据
      queryMonth: "",
      pickerOptions: {
        disabledDate(time) {
          return validTime(time, _this.queryMonth);
        }
      }
    };
  },
  created() {
    _this = this;
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "userId", "memberId"])
  },
  mounted() {
    if (!this.isGroup) {
      this.searchData.projectId = this.projectId;
    }

    this.getUserInfoChangeHistory();
  },
  methods: {

    // 显示修改明细
    showItemList(row) {
      this.itemDialog.visible = false;
      this.itemSearchData.keyword = "";
      this.itemSearchData.pageIndex = 1;
      this.itemSearchData.historyId=row.id;
      this.getUserInfoChangeItems();
    },

    getUserInfoChangeItems() {
       let { userId, projectId } = this,
       { pageIndex, pageSize, prePageIndex } = this.itemHistory,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          projectId,
          ...this.itemSearchData
        };
      getUserInfoChangeItems(data)
        .then(res => {
           let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

          this.itemHistory.tableData = list;
          this.itemHistory.total = totalCount;
          this.itemHistory.loading = false;
          this.itemDialog.visible = true;

          if (bizCode != 1) {
            this.$message({
              message: msg,
              type: "warning"
            });
          }
        })
        .catch(err => {});
    },
    dialoghandleClose() {
      this.dialogVisible = false;
    },
    createTimePickHandle(res) {
      this.searchData.createTimeStart = (res && res[0]) || "";
      this.searchData.createTimeEnd = (res && res[1]) || "";
    },
    handleCurrentChange(currentpage) {
      this.history.pageIndex = currentpage;
      this.history.prePageIndex = currentpage;
      this.getUserInfoChangeHistory();
    },
    
    handleItemListCurrentChange(currentpage) {
      this.itemSearchData.pageIndex = currentpage;
      this.itemSearchData.prePageIndex = currentpage;
      this.getUserInfoChangeItems();
    },
    searchHandle() {
      this.history.total = 0;
      this.history.loading = true;
      this.history.tableData = [];
      this.history.prePageIndex = 1;
      this.history.pageIndex = 1;
      this.getUserInfoChangeHistory();
    },
    getUserInfoChangeHistory() {
      let { userId, projectId } = this,
        { pageIndex, pageSize, prePageIndex } = this.history,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          projectId,
          modifySource,
          ...this.searchData
        };

      getUserInfoChangeHistory(data).then(res => {
        let { bizCode, data, msg } = res || {},
          { list, totalCount } = data || {};

        this.history.tableData = list;
        this.history.total = totalCount;
        this.history.loading = false;

        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    }
  }
};
</script>
