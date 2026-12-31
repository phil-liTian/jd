<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-operation2-box">
          <el-button type="primary" @click="addBusinessHandle" plain>新增业务</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="loading" :data="tableData" stripe>
            <el-table-column prop="id" label="序号" width=""></el-table-column>
            <el-table-column prop="moduleName" label="业务名称" width=""></el-table-column>
            <el-table-column prop="moduleLabel" label="业务标记" width=""></el-table-column>
            <el-table-column prop="isCustom" label="是否定制" width="80">
              <template slot-scope="scope" width="80">
                {{ customlist[scope.row.isCustom] }}
              </template>
            </el-table-column>
            <el-table-column prop="mallIds" label="定制商场列表" width=""></el-table-column>
            <el-table-column prop="updater" label="修改人" width=""></el-table-column>
            <el-table-column prop="updateTime" label="修改时间" width=""></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="editHandle(scope)">编辑</el-button>
                <el-button type="text" size="small" @click="deleteHandle(scope)">删除 </el-button>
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

    <el-dialog :title="dTitle" :visible.sync="isShowDDialog" width="700px">
      <el-form ref="form" label-width="130px" :model="form" size="large">
        <el-form-item label="业务名称" class="mg-b-0">
          <el-input
            v-model="form.moduleName"
            clearable
            maxlength="20"
            placeholder="请输入业务名称"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="业务标记" class="mg-b-0">
          <el-input
            v-model="form.moduleLabel"
            maxlength="32"
            clearable
            placeholder="请输入业务标记"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="是否定制" class="mg-b-0">
          <el-switch
            v-model="form.isCustom"
            :active-value="1"
            :inactive-value="0"
          ></el-switch>
        </el-form-item>
        <el-form-item
          class="mg-b-0"
          label="定制商场"
          v-if="form.isCustom == 1"
        >
          <el-select
            class="wd-400"
            v-model="mallIdss"
            clearable
            filterable
            multiple
            @change="mallIdHandle"
            placeholder="请选择商场"
          >
            <el-option
              v-for="(item, index) in mallOptions"
              :key="index"
              :value="item.mallId"
              :label="`${item.mallName}(${item.mallId})`"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDDialog = false" size="medium">取 消</el-button>
        <el-button type="primary" @click="addConfirmHandle" size="medium" v-if="isAdd"
          >确 定
        </el-button>
        <el-button type="primary" @click="updateBizModule" size="medium" v-else>确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="温馨提示" :visible.sync="isShowDeleteDialog" width="700px">
      <span>业务删除会有比较大的影响，请和相关研发确认之后再删除，确定需要删除吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="isShowDeleteDialog = false">取 消</el-button>
        <el-button type="primary" @click="confirmDelHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { getAllModules, addBizModule, updateBizModule, getAllMallList } from "@/api/message";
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
      form: { moduleName: "", moduleLabel: "", isCustom: false, mallIds: '' },
      dTitle: "新增业务",
      isShowDDialog: false,
      isShowDeleteDialog: false,
      isAdd: true,
      customlist: { 0: "否", 1: "是" },
      mallOptions: [],
      mallIdss: [],
    };
  },
  mounted() {
    this.getAllModules();
    this.getAllMallList();
  },
  methods: {
    getAllMallList() {
      getAllMallList().then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.mallOptions = d || [];
        }
      });
    },
    mallIdHandle(val) {
      this.form.mallIds = val.join();
    },
    parseTime,
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:26:35
     * @Desc:  获取业务列表
     */
    async getAllModules() {
      let data = this.page;
      let res = await getAllModules(data);
      let { m, d, e } = res;
      if (m == 1) {
        let { totalCount, list } = d;
        this.total = totalCount;
        this.tableData = list;
        this.loading = false;
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:26:58
     * @Desc: 显示添加业务弹框
     */
    addBusinessHandle() {
      this.isAdd = true;
      this.isShowDDialog = true;
      this.dTitle = "新增业务";
      this.form = {};
      this.mallIdss = []
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:27:22
     * @Desc: 显示编辑业务弹框
     * @moduleName:业务名称
     * @moduleName:业务标记
     */
    editHandle({ $index, row }) {
      this.isAdd = false;
      this.isShowDDialog = true;
      this.dTitle = "编辑业务";
      this.form = { ...row, $index };
      this.mallIdss = row.mallIds?row.mallIds.split(',').map(m => Number(m)):[]
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:27:39
     * @Desc: 删除业务弹框
     * @Params:
     */
    deleteHandle({ $index, row }) {
      this.form = { ...row, isDelete: 1, $index };
      this.isShowDeleteDialog = true;
    },
    async confirmDelHandle() {
      let { $index, ...data } = this.form;
      let res = await updateBizModule(data);
      let { m, d, e } = res;
      if (m == 1 && d) {
        this.$message({
          message: "删除成功",
          type: "success",
          offset: 70,
          duration: 2000,
          onClose: () => {
            this.getAllModules();
            this.tableData.splice($index, 1);
            this.isShowDeleteDialog = false;
          }
        });
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:29:00
     * @Desc:  添加业务
     */
    async addConfirmHandle() {
      let data = this.form;
      if(!data.isCustom) data.mallIds = ''
      let res = await addBizModule(data);
      let { m, d, e } = res;
      if (m == 1 && d) {
        this.$message({
          message: "添加成功",
          type: "success",
          offset: 70,
          duration: 2000,
          onClose: () => {
            this.getAllModules();
            this.isShowDDialog = false;
          }
        });
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:29:00
     * @Desc:  编辑业务
     */
    async updateBizModule() {
      let { $index, ...data } = this.form;
      if(!data.isCustom) data.mallIds = ''
      let res = await updateBizModule(data);
      let { m, d } = res;
      if (m == 1 && d) {
        this.$message({
          message: "修改成功",
          type: "success",
          offset: 70,
          duration: 2000,
          onClose: () => {
            this.getAllModules();
            data.updateTime = parseTime(new Date());
            this.tableData.splice($index, 1, data);
            this.isShowDDialog = false;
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
      this.getAllModules();
    }
  }
};
</script>