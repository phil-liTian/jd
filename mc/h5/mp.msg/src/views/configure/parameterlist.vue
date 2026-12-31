<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="160px" size="large" :model="form">
            <el-row :gutter="24">
              <el-col :span="10">
                <el-form-item label="业务">
                  <el-select
                    style="width: 100%"
                    v-model="form.moduleId"
                    clearable
                    placeholder="请选择业务"
                  >
                    <el-option
                      v-for="(item, index) in businessOptions"
                      :key="index"
                      :value="item.moduleId"
                      :label="item.moduleName"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchHandle"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" @click="addEventHandle" plain>新增</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="loading" :data="tableData" stripe>
            <el-table-column prop="id" label="序号" width="80"></el-table-column>
            <el-table-column prop="eventName" label="事件名称" width="180"></el-table-column>
            <el-table-column prop="eventLabel" label="事件标记" width="200"></el-table-column>
            <el-table-column prop="moduleName" label="业务" width="200"></el-table-column>
            <el-table-column prop="isCustom" label="是否定制" width="80">
              <template slot-scope="scope" width="80">
                {{ customlist[scope.row.isCustom] }}
              </template>
            </el-table-column>
            <el-table-column prop="mallIds" label="定制商场列表" width="120"></el-table-column>
            <el-table-column prop="updater" label="修改人"></el-table-column>
            <el-table-column prop="updateTime" label="修改时间" width=""></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="editHandle(scope)">编辑事件</el-button>
                <el-button type="text" size="small" @click="deleteHandle(scope)"
                  >删除事件
                </el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="total > 0"
            :total="total"
            :page.sync="page.pageIndex"
            :limit.sync="page.pageSize"
            layout="total, prev, pager, next, jumper"
            @pagination="paginationHandle"
          />
        </div>
      </div>
    </div>

    <el-dialog title="温馨提示" :visible.sync="isShowDeleteDialog" width="700px">
      <span>删除事件影响较大，请先和消息中心相关开发人员确认之后再删除，确定需要删除吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="isShowDeleteDialog = false">取 消</el-button>
        <el-button type="primary" @click="confirmDelHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getModules, getEvents, saveEvent } from "@/api/message";
import { parseTime } from "@/utils/index";
export default {
  components: { Pagination },
  data() {
    return {
      page: {
        pageIndex: 1,
        pageSize: 10
      },
      total: 0,
      loading: true,
      tableData: [],
      form: { moduleName: "", moduleLabel: "" },
      businessOptions: [],
      customlist: { 0: "否", 1: "是" },
      isShowDeleteDialog: false
    };
  },
  mounted() {
    this.getModules();
    this.getEvents();
  },
  methods: {
    parseTime,
    searchHandle() {
      this.page.pageIndex = 1;
      this.getEvents();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:38:28
     * @Desc: 获取业务下拉框数据
     */
    async getModules() {
      let { d } = await getModules({});
      this.businessOptions = d || [];
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:38:06
     * @Desc: 获取事件参数管理列表
     */
    async getEvents() {
      const route = this.$route.query.route || ''
      let data = { ...this.page, ...this.form, route };
      let res = await getEvents(data);
      let { m, d, e } = res;
      if (m == 1) {
        let { totalCount, list } = d;
        this.total = totalCount;
        this.tableData = list || [];
        this.loading = false;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:39:04
     * @Desc: 新增事件参数
     */
    addEventHandle() {
      this.$router.push({
        name: "AddParameter"
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:40:38
     * @Desc:  编辑事件参数
     * @row:  表格一行对应的列字段数据
     */
    editHandle({ row }) {
      let { id: eventId } = row;
      this.$router.push({
        name: "AddParameter",
        query: { eventId }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:27:39
     * @Desc: 删除事件提示弹框
     * @$index:表格行号
     * @row:  表格一行对应的列字段数据
     */
    deleteHandle({ $index, row }) {
      this.form = { ...row, isDelete: 1, $index };
      this.isShowDeleteDialog = true;
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:42:50
     * @Desc: 删除事件提示弹框里的‘确认’按钮事件
     */
    async confirmDelHandle() {
      let { $index, ...data } = this.form;
      const route = this.$route.query.route || ''
      let res = await saveEvent({...data, ...{route}});
      let { m, d, e } = res;
      if (m == 1 && d) {
        this.$message({
          message: "删除成功",
          type: "success",
          offset: 70,
          duration: 2000,
          onClose: () => {
            this.tableData.splice($index, 1);
            this.isShowDeleteDialog = false;
          }
        });
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:30:32
     * @Desc: 列表分页
     * @page: 切换当前的页数
     */
    paginationHandle({ page }) {
      this.page.pageIndex = page;
      this.getEvents();
    }
  }
};
</script>