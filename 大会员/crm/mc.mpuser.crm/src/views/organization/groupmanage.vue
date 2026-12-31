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
              :key="treekey"
              v-if="groups.length > 0"
              ref="tree"
              :props="props"
              :load="loadNode"
              lazy
              highlight-current
              node-key="id"
              :default-expanded-keys="expandedkeys"
              @node-click="handleNodeClick"
            >
              <span class="el-tree-node__label" slot-scope="{ node,data }" :title="node.label">
                <span v-if="!data.leaf" class="mg-r-8">
                  <svg-icon icon-class="editnode"></svg-icon>
                </span>
                {{ node.label }}
                <span
                  v-if="node.data.childCount"
                  class="node-childcount"
                >{{node.data.childCount>99?'99+':node.data.childCount}}</span>
              </span>
            </el-tree>
          </div>
        </div>
      </el-col>
      <el-col :span="20" style="padding-left:0px;">
        <div
          class="pg-box right-box"
          ref="rightCon"
          :style="{height:table.pageData.length<10?treeHeightValue+'px':'auto'}"
        >
          <div class="pg-tit-bar">
            <h1>{{ rightTitleData }}商场列表</h1>
          </div>
          <div class="pg-con-box">
            <div class="pg-search-box">
              <el-form
                ref="form"
                class="search-form"
                size="large"
                :model="searchData"
                label-width="170px"
              >
                <el-row>
                  <el-col :span="7">
                    <el-form-item label="商场">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.mallId"
                        clearable
                        filterable
                        placeholder="请选择"
                      >
                        <el-option
                          :value="item.code"
                          :label="item.name"
                          v-for="(item, index) in mallOptions"
                          :key="index"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                  <el-col :span="7">
                    <el-form-item label="城市">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.cityId"
                        clearable
                        filterable
                        placeholder="请选择"
                      >
                        <el-option
                          :value="item.id"
                          :label="item.name"
                          v-for="(item, index) in cityOptions"
                          :key="index"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                  <el-col :span="6">
                    <el-form-item label="商场类型">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.mallType"
                        clearable
                        placeholder="请选择"
                      >
                        <el-option :value="1" label="购物中心"></el-option>
                        <el-option :value="2" label="写字楼"></el-option>
                        <el-option :value="3" label="住宅"></el-option>
                        <el-option :value="4" label="酒店"></el-option>
                        <el-option :value="5" label="其他"></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                </el-row>
                <el-form-item>
                  <el-button size="small" @click="searchFuc" icon="el-icon-search" round>搜索</el-button>
                  <!-- <el-button
                    size="small"
                    @click="clearSearchFuc"
                    type="text"
                    round
                    >清空</el-button
                  >-->
                </el-form-item>
              </el-form>
            </div>
            <div class="pg-result-box hasloading">
              <LoadingArea v-show="table.listLoading" />
              <transition name="fade">
                <el-table
                  v-loading="table.listLoading"
                  v-if="table.pageData && table.pageData.length"
                  :data="table.pageData"
                  ref="multipleTable"
                  stripe
                >
                  <el-table-column prop="id" label="商场编号"></el-table-column>
                  <el-table-column prop="pjName" label="商场名称"></el-table-column>
                  <el-table-column prop label="上级组织">
                    <template slot-scope="{ row }">
                      <span>{{ getGroupName(row.id) }}</span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="pjNameEn" label="英文名称"></el-table-column>
                  <el-table-column prop="city" label="城市"></el-table-column>
                  <el-table-column prop="address" label="地址"></el-table-column>
                  <el-table-column prop="projectType" label="商场类型">
                    <template slot-scope="{ row }">
                      <span>
                        {{
                        row.projectType ? typeOptions[row.projectType] : ""
                        }}
                      </span>
                    </template>
                  </el-table-column>
                  <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                      <el-button
                        type="text"
                        @click="
                        $router.push({
                          path: '/middle',
                          query: {
                            groupId: $route.query.groupId,
                            projectId: row.id,
                            appId: 11,
                          },
                        })
                      "
                      >访问</el-button>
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
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { Message } from "element-ui";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getAllProjectsByProjectId,
  getAllByProjectId,
  getProjectByGroupIds,
  insertProject,
  updateProject,
  deleteProject,
  getByKeyword,
  getGroups,
  getProjects,
} from "@/api/organization/organization";
import { getGroupManage } from "@/api/project";
import { getDepCity } from "@/api/project";
import storage from "@/utils/storage";

export default {
  components: { Pagination },
  data() {
    return {
      form: {},
      searchData: {
        mallId: "",
        cityId: "",
        mallType: "",
      },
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
      count: 1,

      treekey: 0,
      groups: [],
      expandedkeys: [],

      options: [],
      cityOptions: [],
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
      mallOptions: [],
      cachedata: {}, //缓存集团商场数据
      nodepath: "", //项目路径
      isGroup: false,
      rightTitleData: "",
      typeOptions: {
        1: "购物中心",
        2: "写字楼",
        3: "住宅",
        4: "酒店",
        5: "其他",
      },
      treeHeightValue: "",
      parentId: "",
    };
  },
  computed: {
    ...mapGetters(["projectInfo", "groupId"]),
    rightTitle: {
      get() {
        let { projectInfo, groupId } = this,
          groupName = "";
        if (groupId && projectInfo.hasOwnProperty(groupId)) {
          groupName = projectInfo[groupId].groupName;
        }
        return groupName;
      },
      set(val) {
        this.rightTitleData = val;
      },
    },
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
    if (this.groupId) {
      this.isGroup = true;
    }
    this.getCitys();

    let data = storage.get("groupsData") || [],
      groupsLength = storage.get("groupsLength") || 0,
      dataLength = data.length;

    if (dataLength && dataLength == groupsLength) {
      this.groups = data;
    } else {
      const res = await getGroups();
      let data = res.d || [];
      this.groups = data;
      storage.set("groupsLength", data.length);
    }

    this.$nextTick(() => {
      if (this.isGroup) {
        let arr = this.groups.filter((item) => item.code == this.groupId);
        arr = arr.length ? arr : [{ id: "" }];
        this.parentId = arr[0].id;
        this.expandedkeys = [this.parentId];
        this.rightTitleData = this.rightTitle;
        this.getPageList();
      }
      this.treeHeight = this.$refs.rightCon.offsetHeight;
    });
  },
  methods: {
    getGroupName(id) {
      let obj = this.mallOptions.find((f) => f.code == id);
      if (obj) return obj.parentName;
      return "";
    },
    getCitys() {
      getDepCity({ depth: 2 })
        .then((res) => {
          if (res && res.bizCode == 1) {
            this.cityOptions = [...res.data];
          }
        })
        .catch((err) => {});
    },
    expendGroup() {
      if (this.$refs.tree && this.$refs.tree.store._getAllNodes().length) {
        for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
          this.$refs.tree.store._getAllNodes()[i].expanded = true;
        }
      }
    },
    clearHandle() {
      for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
        this.$refs.tree.store._getAllNodes()[i].expanded = false;
      }
    },
    pick(id) {
      if (id === "") {
        return;
      }
      id = parseInt(id);
      const ids = this.getParentsId(id);
      for (let i = 0; i < this.$refs.tree.store._getAllNodes().length; i++) {
        this.$refs.tree.store._getAllNodes()[i].expanded = false;
      }
      this.expandedkeys = ids;
    },
    findItem(id) {
      return this.groups.find((item) => {
        return item.id === id;
      });
    },
    getParentsId(id) {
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
          getProjects(list.groupId).then((res) => {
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
                ? res.d.filter((f) => f.groupId == this.groupId)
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
      if (!data.leaf) {
        this.nodepath = "";
        this.parentId = data.id;

        let id = this.getRootCode(node),
          arr = this.groups.filter((item) => {
            return item.id == id;
          });

        if (arr.length) {
          this.clickgroupId = arr[0].code;
        }
        this.rightTitle = data.name;
        this.clearSearchFuc();
        this.getPageList();
        if (this.clickgroupId === data.code) {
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
          return item.parentId == null && item.code == this.groupId;
        }
        return item.parentId == null;
      });
    },
    getChild(id) {
      return this.groups.filter((item) => {
        return item.parentId === id;
      });
    },
    async loadNode(node, resolve) {
      if (node.level === 0) {
        return resolve(this.topLevel());
      }
      const nodecode = node.data.code;
      const nodeid = node.data.id;
      let childList = [];
      if (node.level === 1) {
        //看集团数据是否在缓存里面 若不在请求后存入缓存
        if (this.cachedata[nodecode]) {
          childList = this.initChild(this.cachedata[nodecode], nodeid) || [];
          resolve(childList);
        } else {
          // organization/project/list/" + id
          getProjects(nodecode)
            .then((childres) => {
              this.cachedata[nodecode] = childres.d;
              childList = childres.d ? this.initChild(childres.d, nodeid) : [];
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
    initChild(res, nodeid) {
      const list = this.filterChild(res, nodeid);
      if (list && list.length > 0) {
        list.forEach((item) => {
          const filterlist = this.initChild(res, item.id);
          item.children = filterlist;
        });
      }
      return list;
    },
    filterChild(res, nodeid) {
      let list = res.filter((x) => {
        return x.parentId == nodeid;
      });
      return list;
    },
    onSubmit() {},
    async getPageList() {
      if (!this.parentId) {
        return;
      }
      let requestData = {
        pageIndex: 1,
        pageSize: 10,
      };
      this.table.listLoading = true;
      this.table.pageData = [];
      try {
        //organization/project/childList/"+id
        let res = await getAllByProjectId(this.parentId);
        if (res.d && res.d && res.d.length) {
          this.mallOptions = res.d;

          // projects/getMallListByQuery
          let _res = await getGroupManage({
            cityId: this.searchData.cityId,
            mallId: this.searchData.mallId,
            mallType: this.searchData.mallType,
            mallIds: res.d.map((m) => m.code),
            pageIndex: this.table.pageIndex,
            pageSize: this.table.pageSize,
          });
          if (_res && _res.bizCode == 1 && _res.data) {
            this.table.pageData = _res.data.list;
            this.table.total = _res.data.totalCount;
          }
        } else {
          this.table.pageData = [];
          this.table.total = 0;
          this.mallOptions = [];
        }
        this.$nextTick(() => {
          this.treeHeight = this.$refs.rightCon.offsetHeight;
        });
      } catch (e) {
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
    clearSearchFuc() {
      //this.$refs.searchData.resetFields();
      this.searchData.mallId = "";
      this.searchData.cityId = "";
      this.searchData.mallType = "";
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getPageList();
    },
    async getProjectsByGroupId() {
      let requestform = { groupIds: [this.clickgroupId] };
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
  },
};
</script>
<style lang="scss" scoped>
.node-childcount {
  font-size: 10px;
  color: #fff;
  background: #f56c6c;
  border-radius: 8px;
  min-width: 23px;
  display: inline-block;
  text-align: center;
  padding: 0px 4px;
}
.gu-con {
  display: flex;
  .gu-left {
    min-width: 225px;
    max-width: 230px;
    width: 230px;
    background-color: #fff;
    margin-top: 10px;
    margin-bottom: 10px;
  }
  .gu-right {
    flex: 1;
  }
  .pg-box {
    overflow: hidden;
  }
}
.right-box {
  overflow: hidden;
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
    display: flex;
    align-items: center;
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }
}
</style>
