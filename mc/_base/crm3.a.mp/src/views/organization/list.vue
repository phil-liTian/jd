<template>
  <div class="app-container">
    <!-- <div class="gu-con">
      <div class="gu-left mg-r-10"></div>
      <div class="gu-right"></div>
    </div>-->
    <el-row :gutter="24">
      <el-col :span="4">
        <div class="grid-content bg-purple mg-t-10" :style="{height:treeHeightValue+'px'}">
          <div class="pg-tit-bar">
            <H1>组织架构</H1>
          </div>
          <el-select
            v-model="value"
            filterable
            clearable
            remote
            reserve-keyword
            placeholder="请输入组织名称"
            :remote-method="remoteMethod"
            :loading="loading"
            @change="pick"
            @clear="clearHandle"
          >
            <el-option v-for="item in options" :key="item.id" :label="item.name" :value="item.id"></el-option>
          </el-select>
          <div class="el-treecon" :style="{height:treeHeightValue-129+'px'}">
            <el-tree
              class="left-tree"
              v-if="groups.length"
              :key="treekey"
              ref="tree"
              :props="props"
              :load="loadNode"
              lazy
              highlight-current
              node-key="id"
              :default-expanded-keys="expandedkeys"
              @node-click="handleNodeClick"
            >
              <span
                class="el-tree-node__label"
                slot-scope=" { node }"
                :title="node.label"
              >{{ node.label }}</span>
            </el-tree>
          </div>
        </div>
      </el-col>
      <el-col :span="20" style="padding-left:0px;">
        <div
          class="pg-box"
          ref="rightCon"
          :style="{height:table.pageData.length<10?treeHeightValue+'px':'auto'}"
        >
          <div class="pg-tit-bar">
            <h1>{{ this.$route.meta.title }}</h1>
          </div>
          <div class="pg-con-box">
            <div class="pg-search-box">
              <el-form
                ref="form"
                size="large"
                class="search-form"
                :model="searchData"
                label-width="170px"
              >
                <el-row :gutter="24">
                  <el-col :span="8">
                    <el-form-item label="项目名称">
                      <el-input v-model="searchData.projectName" placeholder="项目名称"></el-input>
                    </el-form-item>
                  </el-col>
                  <el-col :span="8">
                    <el-form-item label="项目类型">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.projectType"
                        clearable
                        placeholder="全部"
                      >
                        <el-option :value="2" label="项目组"></el-option>
                        <el-option :value="3" label="项目"></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-form-item>
                  <el-button @click="searchFuc" icon="el-icon-search" size="small" round>搜索</el-button>
                  <!-- <el-button @click="clearSearchFuc" type="text" round
                    >清空</el-button
                  >-->
                </el-form-item>
              </el-form>
            </div>
            <div class="pg-operation-box" v-show="isShowBtn">
              <el-button type="primary" @click="doAdd" plain>新增项目</el-button>
            </div>
            <div class="pg-result-box hasloading">
              <LoadingArea v-show="table.listLoading" />
              <transition name="fade">
                <el-table
                  v-if="table.pageData && table.pageData.length"
                  :data="table.pageData"
                  ref="multipleTable"
                  stripe
                >
                  <el-table-column prop="id" label="编号" min-width="5%"></el-table-column>
                  <el-table-column prop="name" label="项目名称" min-width="15%"></el-table-column>

                  <el-table-column prop="type" label="项目类型" min-width="8%">
                    <template slot-scope="scope">
                      {{
                      convertProjectType(scope.row.type)
                      }}
                    </template>
                  </el-table-column>
                  <el-table-column prop="code" label="项目编号" min-width="8%"></el-table-column>
                  <el-table-column prop="sortNum" label="排序" min-width="5%"></el-table-column>
                  <el-table-column prop="creator" label="创建人" min-width="15%"></el-table-column>
                  <el-table-column prop="createTime" label="创建时间" min-width="15%"></el-table-column>
                  <el-table-column prop="operation" label="操作" min-width="10%">
                    <template slot-scope="scope">
                      <el-button type="text" size="small" @click="editPoint(scope.row)">编辑</el-button>
                      <el-button type="text" @click="delPoint(scope.row)">删除</el-button>
                    </template>
                  </el-table-column>
                </el-table>
              </transition>
              <EmptyArea v-show="!table.listLoading && !table.pageData.length" />
            </div>
            <div class="pg-pagination-box">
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
      </el-col>
    </el-row>
    <el-dialog
      title="新增项目"
      :visible.sync="point.dialogVisible"
      width="600px"
      :before-close="handleClosePoint"
      :close-on-click-modal="false"
    >
      <el-form :model="point.form" ref="pointForm" label-width="150px" :rules="pointRules">
        <el-form-item prop="root" label="路径：">
          <label>{{ nodepath }}</label>
        </el-form-item>
        <el-form-item
          label="类型："
          prop="type"
          :rules="[{ required: true, message: '必填', trigger: 'blur' }]"
        >
          <el-radio-group v-model="point.form.type" :disabled="point.typeDisabled">
            <el-radio :label="2">项目组</el-radio>
            <el-radio :label="3">项目</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item prop="name" label="名称：" v-if="point.form.type === 2">
          <el-input
            v-model.trim="point.form.name"
            size="small"
            maxlength="20"
            placeholder="请输入"
            class="wd-300"
          ></el-input>
        </el-form-item>

        <el-form-item prop="mallId" label="商场：" v-if="point.form.type === 3">
          <el-select
            v-model="point.form.mallId"
            placeholder="请选择"
            size="small"
            style="width: 300px"
            filterable
            clearable
            @change="projectsChanged"
            :disabled="point.mallIdDisabled"
          >
            <el-option
              v-for="item in projects"
              :key="item.projectId"
              :label="item.pjName"
              :value="item.projectId"
            ></el-option>
          </el-select>
        </el-form-item>
        <el-form-item prop="sortNum" label="排序：">
          <el-input
            v-model="point.form.sortNum"
            class="wd-300"
            size="small"
            placeholder="请输入"
            type="number"
          ></el-input>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="point.dialogVisible = false" size="small">取 消</el-button>
        <el-button type="primary" @click="confirmAddPoint" size="small">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { Message } from "element-ui";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getAllProjectsByProjectId,
  getProjectByGroupIds,
  insertProject,
  updateProject,
  deleteProject,
  getByKeyword,
  getGroups,
  getProjects,
} from "@/api/organization/organization";
import storage from "@/utils/storage";

export default {
  components: { Pagination },
  data() {
    return {
      form: {},
      searchData: {},
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: false,
      },
      props: {
        label: "name",
        children: "",
        isLeaf: "leaf",
      },
      treekey: 0,
      groups: [],
      groupsCopy: [],
      expandedkeys: [],
      options: [],
      value: [],
      filterValue: "",
      list: [],
      loading: false,
      point: {
        form: {},
        dialogVisible: false,
      },
      pointRules: {
        name: [{ required: true, message: "必填", trigger: "blur" }],
        type: [{ required: true, message: "必填", trigger: "blur" }],
        mallId: [{ required: true, message: "必填", trigger: "blur" }],
      },
      projects: [],
      isShowBtn: true,
      cachedata: {}, //缓存集团商场数据
      nodepath: "", //项目路径
      isGroup: false,
      treeHeightValue: "",
    };
  },
  computed: {
    treeHeight: {
      get() {
        return this.$refs.rightCon.offsetHeight;
      },
      set(val) {
        this.treeHeightValue = val;
      },
    },
  },
  async created() {
    // 判断是否集团层
    if (this.$store.getters.groupId) {
      this.isGroup = true;
    }

    let data = storage.get("groupsData") || [],
      dataLength = data.length,
      groupsLength = storage.get("groupsLength") || 0;

    //dataLength && dataLength == groupsLength
    //fix: groupsData在不同浏览器存在缓存不一致问题
    if (false) {
      this.groups = data;
      this.groupsCopy = data;
    } else {
      const res = await getGroups();
      let data = res.d || [];
      this.groups = data;
      this.groupsCopy = data;
      storage.set("groupsData", data);
      storage.set("groupsLength", data.length);
    }

    this.$nextTick(() => {
      if (this.isGroup) {
        let arr = this.groups.filter(
          (item) => item.code == this.$store.getters.groupId
        );
        arr = arr.length ? arr : [{ id: "" }];
        this.parentId = arr[0].id;
        this.nodepath = arr[0].name;
        this.expandedkeys = [this.parentId];
        this.getPageList();
      }

      this.treeHeight = this.$refs.rightCon.offsetHeight;
    });
  },
  methods: {
    expendGroup() {
      if (this.$refs.tree && this.$refs.tree.store._getAllNodes().length) {
        for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
          this.$refs.tree.store._getAllNodes()[i].expanded = true;
        }
      }
    },
    clearHandle() {
      let arr = this.groupsCopy.filter((item) => {
        return !item.parentId;
      });
      this.groups = [...arr];
      this.options = [];

      this.expandedkeys = [];
      this.treekey--;
    },
    async pick(id) {
      if (id === "") {
        return;
      }
      id = parseInt(id);
      let ids = [];
      await this.getParentsId(id).then((res) => {
        ids = res;
      });

      for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
        this.$refs.tree.store._getAllNodes()[i].expanded = false;
      }
      this.expandedkeys = ids;

      let arr = this.groupsCopy.filter((item) => {
        return item.id == this.expandedkeys[0];
      });

      this.groups = [...arr];
      this.treekey++;
    },
    findItem(id) {
      return this.groups.find((item) => {
        return item.id === id;
      });
    },
    async getParentsId(id) {
      const ids = [id];
      //根据选中id 看是否是集团 不是请求集团数据 并在集团数据中 得到选中的商场高亮
      const list = this.options.find((x) => {
        return x.id === id;
      });
      if (list.id !== list.groupId) {
        //看缓存里是否有集团数据
        const cachelist = this.cachedata[list.groupId];
        if (cachelist) {
          let item = cachelist.find((x) => {
            return x.id === id;
          });
          while (item && item.parentId) {
            ids.unshift(item.parentId);
            item = cachelist.find((x) => {
              return x.id === item.parentId;
            });
          }
        } else {
          await getProjects(list.groupId).then((res) => {
            let item = res.d.find((x) => {
              return x.id === id;
            });
            while (item && item.parentId) {
              ids.unshift(item.parentId);
              item = res.d.find((x) => {
                return x.id === item.parentId;
              });
            }
          });
        }
      }
      return ids;
    },
    remoteMethod(query) {
      const param = {
        keyword: query,
      };

      if (query !== "") {
        this.loading = true;

        getByKeyword(param).then((res) => {
          this.loading = false;
          if (this.isGroup) {
            this.options =
              res.d && res.d.length
                ? res.d.filter((f) => f.groupId == this.$store.getters.groupId)
                : [];
          } else {
            this.options = res.d;
          }
        });
      } else {
        this.options = [];
      }
    },
    // 节点单击事件
    handleNodeClick(data, node) {
      this.isShowBtn = data.code > 0 ? true : false;

      if (!data.leaf) {
        this.nodepath = "";

        this.parentId = data.id;
        let id = this.getRootCode(node),
          arr = this.groups.filter((item) => {
            return item.id == id;
          });

        if (arr.length) {
          this.groupId = arr[0].code;
        }

        this.getPageList();
        if (this.groupId === data.code) {
          this.getProjectsByGroupId();
        }
      }
    },
    //找到点击节点的根节点id
    getRootCode(node) {
      if (this.nodepath !== "") {
        this.nodepath = node.label + "/" + this.nodepath;
      } else {
        this.nodepath = node.label;
      }
      if (node && node.parent.key) {
        let parentnode = node.parent;
        return this.getRootCode(parentnode);
      } else {
        return node.key;
      }
    },
    topLevel() {
      return this.groups.filter((item) => {
        if (this.isGroup) {
          return (
            item.parentId == null && item.code == this.$store.getters.groupId
          );
        }
        return item.parentId == null;
      });
    },
    getChild(id) {
      return this.groups.filter((item) => {
        return item.parentId === id;
      });
    },
    loadNode(node, resolve) {
      if (node.level === 0) {
        return resolve(this.topLevel());
      }
      const datacode = node.data.code;
      const dataid = node.data.id;

      let childList = [];
      if (node.level === 1) {
        //看集团数据是否在缓存里面 若不在请求后存入缓存
        if (this.cachedata[datacode]) {
          childList = this.initChild(this.cachedata[datacode], dataid) || [];
          resolve(childList);
        } else {
          getProjects(datacode)
            .then((childres) => {
              this.cachedata[datacode] = childres.d;
              childList = childres.d ? this.initChild(childres.d, dataid) : [];
              resolve(childList);
            })
            .catch((err) => {
              resolve([]);
            });
        }
      }
      if (node.level > 1) {
        return resolve(node.data.children);
      }
    },
    initChild(res, dataid) {
      const list = this.filterChild(res, dataid);
      if (list && list.length > 0) {
        list.forEach((item) => {
          const filterlist = this.initChild(res, item.id);
          item.children = filterlist;
        });
      }
      return list;
    },
    filterChild(res, dataid) {
      let list = res.filter((x) => {
        return x.parentId == dataid;
      });
      return list;
    },
    async getPageList() {
      if (!this.parentId) {
        // Message({
        //   message: "请选择集团或项目组！",
        //   type: "warning",
        //   duration: 2 * 1000,
        // });
        return;
      }
      let requestData = {
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize,
        projectName: this.searchData.projectName,
        projectType: this.searchData.projectType,
      };
      this.table.pageData = [];
      this.table.listLoading = true;
      try {
        let res = await getAllProjectsByProjectId(this.parentId, requestData);
        if (res.d) {
          this.table.pageData = res.d.data;
          this.table.total = res.d.totalCount;
        } else {
          this.table.pageData = [];
          this.table.total = 0;
        }
        this.$nextTick(() => {
          this.treeHeight = this.$refs.rightCon.offsetHeight;
        });
      } catch (e) {
        this.table.listLoading = false;
        this.table.pageData = [];
        this.table.total = 0;
      }
      this.table.listLoading = false;
    },
    async searchFuc() {
      this.table.pageIndex = 1;
      this.table.pageSize = 10;
      this.getPageList();
    },
    async clearSearchFuc() {
      //this.$refs.searchData.resetFields();
      this.searchData = {};
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getPageList();
    },
    doAdd() {
      if (!this.parentId) {
        Message({
          message: "请选择集团或项目组！",
          type: "warning",
          duration: 2 * 1000,
        });
        return;
      }
      this.point.form = {};
      this.point.typeDisabled = false;
      this.point.mallIdDisabled = false;
      this.point.dialogVisible = true;
      this.getProjectsByGroupId();
    },
    convertProjectType(satus) {
      switch (satus) {
        case 1:
          return "集团";
          break;
        case 2:
          return "项目组";
          break;
        case 3:
          return "项目";
          break;
        default:
          return "未知";
          break;
      }
    },
    handleClosePoint() {
      this.point.dialogVisible = false;
    },
    async confirmAddPoint() {
      this.$refs.pointForm.validate((val) => {
        if (val) {
          if (!this.point.form.id) {
            let requestform = {
              groupId: this.groupId,
              code: this.point.form.mallId,
              name: this.point.form.name,
              type: this.point.form.type,
              sortNum: this.point.form.sortNum,
              parentId: this.parentId,
            };
            this.addProject(requestform);
          } else {
            let requestform = {
              name: this.point.form.name,
              sortNum: this.point.form.sortNum,
            };
            this.updateProjectFunc(this.point.form.id, requestform);
          }
        }
      });
    },
    async addProject(data) {
      let res = await insertProject(data);
      if (res.m === 1) {
        Message({
          message: "添加成功",
          type: "success",
          duration: 2 * 1000,
        });
        this.point.dialogVisible = false;
        this.getPageList();
        this.point.form = {};
        this.getProjectsByGroupId();
        this.refreshGroup(this.groupId);
      }
    },
    async updateProjectFunc(id, data) {
      let res = await updateProject(id, data);
      if (res.m === 1) {
        Message({
          message: "修改成功",
          type: "success",
          duration: 2 * 1000,
        });
        this.getPageList();
        this.refreshGroup(this.groupId);
      } else {
        Message({
          message: "修改失败",
          type: "fail",
          duration: 2 * 1000,
        });
      }
      this.point.dialogVisible = false;
      this.point.form = {};
    },
    async refreshGroup(groupId) {
      this.cachedata[groupId] = null;
      if (this.treekey > 10) {
        this.treekey--;
      } else {
        this.treekey++;
      }
      this.expandedkeys = [groupId];
    },
    async getProjectsByGroupId() {
      let requestform = { groupIds: [this.groupId] };
      try {
        let res = await getProjectByGroupIds(requestform);
        if (res.d) {
          this.projects = res.d;
        } else {
          this.projects = [];
        }
      } catch (e) {
        this.projects = [];
      }
    },
    editPoint(row) {
      this.point.form = {
        name: row.name,
        desc: row.desc,
        id: row.id,
        type: row.type,
        mallId: row.code,
        sortNum: row.sortNum,
      };
      this.point.typeDisabled = true;
      this.point.dialogVisible = true;
      this.point.mallIdDisabled = true;
    },
    delPoint(row) {
      this.$confirm("此操作将永久删除该项目, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning",
      })
        .then(() => {
          this.delProject(row.id);
        })
        .catch(() => {
          this.$message({
            type: "info",
            message: "已取消删除",
          });
        });
    },
    async delProject(id) {
      let res = await deleteProject(id);
      if (res.m === 1 && res.d === true) {
        Message({
          message: "删除成功",
          type: "success",
          duration: 2 * 1000,
        });
        this.getProjectsByGroupId();
        this.getPageList();
        this.refreshGroup(this.groupId);
      } else {
        Message({
          message: "删除失败",
          type: "fail",
          duration: 2 * 1000,
        });
      }
    },
    projectsChanged(id) {
      let selectedProject = {};
      selectedProject = this.projects.find((item) => {
        return item.projectId === id;
      });
      this.point.form.name = selectedProject && selectedProject.pjName;
    },
  },
};
</script>
<style lang="scss" scoped>
.gu-con {
  display: flex;
  .gu-left {
    min-width: 225px;
    max-width: 230px;
    background-color: #fff;
    margin-top: 10px;
    margin-bottom: 10px;
  }
  .gu-right {
    width: 100%;
  }
  .pg-box {
    overflow: hidden;
  }
}
.el-treecon {
  overflow: auto;
}
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}
.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}
.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}
.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.grid-content {
  min-height: 100vh;
  background: #fff;
  overflow-x: auto;
  .el-select,
  .el-input {
    width: 100%;
    padding: 10px;
  }
}
.pg-box {
  margin-left: 0;
}
.left-tree {
  ::v-deep .el-tree-node__content {
    overflow: hidden;
  }
  ::v-deep .el-tree-node__label {
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }
}
</style>
