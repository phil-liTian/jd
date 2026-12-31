<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="160px" size="large" :model="searchform">
            <el-row :gutter="24">
              <el-col :span="10">
                <el-form-item label="业务">
                  <el-select
                    style="width: 100%"
                    v-model="searchform.moduleId"
                    clearable
                    placeholder="请选择渠道"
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
              <el-button size="small" icon="el-icon-search" round @click="searchHandle">
                查询
              </el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button type="primary" @click="addNodeHandle" plain>新增订阅节点</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="loading" :data="tableData" stripe>
            <el-table-column prop="id" label="序号" width="80"></el-table-column>
            <el-table-column prop="nodeName" label="订阅节点名称" width="200"></el-table-column>
            <el-table-column prop="nodeLabel" label="订阅节点标记" width="200"></el-table-column>
            <el-table-column prop="moduleName" label="业务名称" width=""></el-table-column>
            <el-table-column prop="nodeType" label="节点类型" width="80">
              <template slot-scope="scope">
                {{ typelist[scope.row.nodeType] }}
              </template>
            </el-table-column>
            <el-table-column prop="isCustom" label="是否定制" width="80">
              <template slot-scope="scope">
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
      <el-form
        ref="form"
        label-width="130px"
        :model="form"
        size="large"
        :rules="rules"
        v-if="isShowDDialog"
      >
        <el-form-item label="节点名称" class="mg-b-0" prop="nodeInfo.nodeName">
          <el-input
            v-model="form.nodeInfo.nodeName"
            clearable
            maxlength="20"
            placeholder="请输入节点名称"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="节点标记" class="mg-b-0" prop="nodeInfo.nodeLabel">
          <el-input
            v-model="form.nodeInfo.nodeLabel"
            maxlength="32"
            clearable
            placeholder="请输入节点标记"
            class="wd-400"
          ></el-input>
        </el-form-item>
        <el-form-item label="节点类型" class="mg-b-0" prop="nodeInfo.nodeType">
          <el-select v-model="form.nodeInfo.nodeType" class="wd-400">
            <el-option :value="1" label="点击"></el-option>
            <el-option :value="2" label="页面"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="业务">
          <el-select
            class="wd-400"
            v-model="form.nodeInfo.moduleId"
            clearable
            placeholder="请选择业务"
            @change="changeHandle"
          >
            <el-option
              v-for="(item, index) in businessOptions"
              :key="index"
              :value="item.moduleId"
              :label="item.moduleName"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="是否定制">
          <el-switch
            v-model="form.nodeInfo.isCustom"
            :active-value="1"
            :inactive-value="0"
          ></el-switch>
        </el-form-item>
        <el-form-item label="定制商场" prop="nodeInfo.mallIds" v-if="form.nodeInfo.isCustom == 1">
          <el-select
            class="wd-400"
            v-model="form.nodeInfo.mallIdss"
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
        <el-form-item label="默认预置事件" prop="idss">
          <el-select
            class="wd-400"
            v-model="form.idss"
            clearable
            filterable
            multiple
            @change="eventHandle"
            @remove-tag="removeEventHandle"
            placeholder="请选择预置事件"
          >
            <el-option
              v-for="(item, index) in eventOptions"
              :key="index"
              :value="item.id"
              :label="item.eventName"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button @click="isShowDDialog = false" size="medium">取 消</el-button>
        <el-button type="primary" @click="addConfirmHandle" size="medium" v-if="isAdd"
          >确 定
        </el-button>
        <el-button type="primary" @click="updateConfirmHandle" size="medium" v-else
          >确 定</el-button
        >
      </div>
    </el-dialog>
    <el-dialog title="温馨提示" :visible.sync="isShowDeleteDialog" width="700px">
      <span>确定需要删除吗？</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="isShowDeleteDialog = false">取 消</el-button>
        <el-button type="primary" @click="confirmDelHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getModules,
  mpGetNode,
  getAllMallList,
  getEventsByModuleIdMp,
  saveNodeInfo,
  getNodeInfo,
  deleteNodeInfo
} from "@/api/message";
import { parseTime } from "@/utils/index";
const nodeInfo = {
  nodeName: "",
  nodeLabel: "",
  moduleId: "",
  moduleName: "",
  nodeType: "",
  mallIds: "",
  mallIdss: "",
  isCustom: 0
};
export default {
  components: { Pagination },
  data() {
    return {
      searchform: { moduleId: "" },
      businessOptions: [],
      page: {
        pageIndex: 1,
        pageSize: 10
      },
      total: 0,
      loading: true,
      tableData: [],
      customlist: { 0: "否", 1: "是" },
      typelist: { 1: "点击", 2: "页面" },
      businessOptions: [],
      mallOptions: [],
      eventOptions: [],
      form: {
        nodeInfo: _.cloneDeep(nodeInfo),
        defaultNodeConfigTemps: [],
        idss: ""
      },
      rules: {
        "nodeInfo.nodeName": [{ required: true, message: "请输入节点名称", trigger: "blur" }],
        "nodeInfo.nodeLabel": [{ required: true, message: "请输入节点标记", trigger: "blur" }],
        "nodeInfo.nodeType": [{ required: true, message: "请选择节点类型", trigger: "change" }],
        "nodeInfo.mallIds": [{ required: true, message: "请选择定制商场", trigger: "blur" }]
      },
      dTitle: "新增订阅节点",
      isShowDDialog: false,
      isShowDeleteDialog: false,
      isAdd: true
    };
  },
  mounted() {
    this.getModules();
    this.getAllMallList();
    this.getNode();
  },
  methods: {
    parseTime,
    searchHandle() {
      this.page.pageIndex = 1;
      this.getNode();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:38:28
     * @Desc: 获取业务下拉框数据
     */
    async getModules() {
      let { d } = await getModules({
        mallId: this.mallId
      });
      this.businessOptions = d || [];
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 15:57:15
     * @Desc: 获取商场列表
     */
    getAllMallList() {
      getAllMallList().then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.mallOptions = d || [];
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 17:55:57
     * @Desc: 获取业务下的事件列表
     */
    getEventsByModuleIdMp() {
      let moduleId = this.form.nodeInfo.moduleId;
      getEventsByModuleIdMp({ moduleId }).then(res => {
        let { m, d } = res;
        if (m == 1) {
          this.eventOptions = d || [];
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:26:35
     * @Desc:  获取节点列表
     */
    async getNode() {
      let data = { ...this.page, ...this.searchform };
      let res = await mpGetNode(data);
      let { m, d } = res;
      if (m == 1) {
        let { totalCount, list } = d;
        this.total = totalCount;
        this.tableData = list;
        this.loading = false;
      }
    },
    mallIdHandle(val) {
      this.form.nodeInfo.mallIds = val.join();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-27 10:25:35
     * @Desc: 预置事件监听
     * @val: 选择的值
     */
    eventHandle(val) {
      let { isAdd } = this;

      if (isAdd) {
        let arr = val.map(item => ({ eventId: item }));
        this.form.defaultNodeConfigTemps = arr;
      } else {
        let { defaultNodeConfigTemps } = this.form;

        let evtinitarr = defaultNodeConfigTemps.map(item => item.eventId);

        //addarr,removearr都是相对于选择的val值和form.defaultNodeConfigTemps对比
        let addarr = val.filter(item => !evtinitarr.includes(item));
        //removearr(可能包含接口里已存在的和不存在的)
        let removearr = evtinitarr.filter(item => !val.includes(item));

        //编辑接口已存在的数据（包括去掉已存在的数据再添加），直接删除未存在的数据
        defaultNodeConfigTemps.forEach((item, index, arr) => {
          if (removearr.includes(item.eventId)) {
            if (item.isDelete == 0) {
              item.isDelete = 1;
            } else if (item.isDelete == undefined) {
              arr.splice(index, 1);
            }
          } else {
            if (item.isDelete == 1) {
              item.isDelete = 0;
            }
          }
        });

        //添加接口不存在的数据
        addarr = addarr.map(item => ({ eventId: item }));

        this.form.defaultNodeConfigTemps = [...defaultNodeConfigTemps.concat(addarr)];
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-27 10:26:00
     * @Desc: 移除预置事件监听
     * @val: 移除事件的id
     */
    removeEventHandle(val) {
      let { defaultNodeConfigTemps } = this.form;
      defaultNodeConfigTemps.forEach((item, index, arr) => {
        if (item.eventId == val) {
          //接口已存在的标记删除
          if (item.isDelete == 0) {
            item.isDelete = 1;
          } else if (item.isDelete == undefined) {
            //交互添加的接口返回不存在的直接删除
            arr.splice(index, 1);
          }
        }
      });

      this.form.defaultNodeConfigTemps = [...defaultNodeConfigTemps];
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-25 14:27:59
     * @Desc:  新增订阅节点弹框业务下拉框切换
     * @val:业务moduleId
     */
    changeHandle(val) {
      let { businessOptions, form } = this;
      let opt = businessOptions.find(item => item.moduleId == val);
      this.form.nodeInfo = { ...form.nodeInfo, ...opt };
      this.form.idss = [];
      this.getEventsByModuleIdMp();
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:26:58
     * @Desc: 显示添加订阅节点弹框
     */
    addNodeHandle() {
      this.isAdd = true;
      this.isShowDDialog = true;
      this.dTitle = "新增订阅节点";
      this.form = {
        ...this.form,
        nodeInfo: _.cloneDeep(nodeInfo),
        defaultNodeConfigTemps: [],
        idss: []
      };
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:27:22
     * @Desc: 显示编辑订阅节点弹框
     * @row:列表每行对应列字段的数据
     */
    editHandle({ row }) {
      this.isAdd = false;
      this.isShowDDialog = true;
      this.dTitle = "编辑订阅节点";
      this.getNodeInfo(row.id);
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-27 10:28:00
     * @Desc:  获取节点详细信息
     * @nodeId:  nodeId
     */
    getNodeInfo(nodeId) {
      getNodeInfo({ nodeId }).then(async res => {
        let { m, d } = res;
        if (m == 1) {
          let { nodeInfo = {}, defaultNodeConfigTemps = [] } = d;
          let { mallIds, moduleId } = nodeInfo;
          let mallIdss = mallIds ? mallIds.split(",") : [];
          nodeInfo.mallIdss = mallIdss.map(item => {
            return Number(item);
          });
          let idss = defaultNodeConfigTemps.map(item => item.eventId);
          let result = await getEventsByModuleIdMp({ moduleId });
          this.eventOptions = result.d || [];
          this.form = { ...d, nodeInfo, idss };
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:27:39
     * @Desc: 删除订阅节点弹框
     * @row:列表每行对应列字段的数据
     */
    deleteHandle({ row }) {
      this.deleteNodeId = row.id;
      this.isShowDeleteDialog = true;
    },
    async confirmDelHandle() {
      let { deleteNodeId: nodeId } = this;
      let res = await deleteNodeInfo({ nodeId });
      let { m, d, e } = res;
      if (m == 1 && d) {
        this.$message({
          message: "删除成功",
          type: "success",
          offset: 70,
          duration: 2000,
          onClose: () => {
            this.getNode();
            this.isShowDeleteDialog = false;
          }
        });
      }
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:29:00
     * @Desc:  添加订阅节点
     */
    addConfirmHandle() {
      let { idss, defaultNodeConfigTemps } = this.form;
      let { mallId, mallIdss, ...nodeInfo } = this.form.nodeInfo;
      let data = { defaultNodeConfigTemps, nodeInfo };
      if(!data.nodeInfo.isCustom) data.nodeInfo.mallIds = ''

      this.$refs.form.validate(async (valid, error) => {
        if (!valid) {
          return;
        }
        let res = await saveNodeInfo(data);
        let { m, d } = res;
        if (m == 1 && d) {
          this.$message({
            message: "添加成功",
            type: "success",
            offset: 70,
            duration: 2000,
            onClose: () => {
              this.getNode();
              this.isShowDDialog = false;
            }
          });
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:29:00
     * @Desc:  编辑订阅节点
     */
    async updateConfirmHandle() {
      let { idss, defaultNodeConfigTemps } = this.form;
      let { mallId, mallIdss, ...nodeInfo } = this.form.nodeInfo;
      let data = { defaultNodeConfigTemps, nodeInfo };
      if(!data.nodeInfo.isCustom) data.nodeInfo.mallIds = ''

      this.$refs.form.validate(async (valid, error) => {
        if (!valid) {
          return;
        }
        let res = await saveNodeInfo(data);
        let { m, d } = res;
        if (m == 1 && d) {
          this.$message({
            message: "修改成功",
            type: "success",
            offset: 70,
            duration: 2000,
            onClose: () => {
              this.getNode();
              this.isShowDDialog = false;
            }
          });
        }
      });
    },
    /**
     * @Author: fdb
     * @Date: 2021-08-19 21:30:32
     * @Desc: 列表分页
     * @page: 切换当前的页数
     */
    paginationHandle({ page }) {
      this.page.pageIndex = page;
      this.getNode();
    }
  }
};
</script>