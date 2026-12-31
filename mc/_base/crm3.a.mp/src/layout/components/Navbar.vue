<template>
  <div class="navbar">
    <div v-if="appId == 9 || appId == 5" class="left-con">
      <span ref="mallName" class="mallname">
        {{ groupProjectInfo.groupName }}
        <span v-if="groupProjectInfo.projectName">-</span>
        {{ groupProjectInfo.projectName }}
      </span>
      <span v-if="isSHowChange" class="change-btn mg-l-10" @click="changeProject">
        <svg-icon icon-class="changebtn" />
        <span class="mg-l-5">切换</span>
      </span>
      <div v-show="isVisible" class="change-modal" @click="isVisible = false" />
      <div v-if="isVisible && userType != 8" class="change-box">
        <el-tabs v-model="activeName">
          <el-tab-pane label="集团" name="infoone">
            <el-select v-model="value" filterable clearable remote reserve-keyword placeholder="请输入组织名称、ID"
              :remote-method="remoteMethod" :loading="loading" class="mg-b-10 groupfilter-select" size="large"
              style="display: block" @change="pick" @clear="clearHandle">
              <i slot="prefix" class="el-icon-search self-icon-search" />
              <el-option v-for="item in options" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
            <el-tree v-if="groups.length" :key="Math.random()" ref="grouptree" class="topchangetree" :props="props"
              :load="loadNode" lazy highlight-current node-key="id" :default-expanded-keys="expandedkeys"
              @node-click="handleNodeClick">
              <span slot-scope="{ node, data }" class="custom-tree-node">
                <span :title="node.label" :class="node.level == 1
                  ? 'el-tree-node__label el-tree-node__label1'
                  : 'el-tree-node__label'
                  ">{{ node.label }}</span>
                <span v-if="node.level == 1" class="mg-l-8">
                  <svg-icon icon-class="goaway" @click.stop.self="() => append(node, data)" />
                </span>
              </span>
            </el-tree>
          </el-tab-pane>
          <el-tab-pane label="项目" name="infotwo">
            <el-input v-model="filterText" placeholder="输入项目名称" clearable class="mg-b-10" size="large"
              prefix-icon="el-icon-search" @clear="singleClearHandle" />
            <el-tree ref="projecttree" class="projecttree topchangetree" :data="singleProjects"
              :props="singleProjectProps" highlight-current node-key="id" :filter-node-method="filterSingleProjectNode"
              :default-expanded-keys="singleProjectExpandedkeys" @node-click="singleProjectNodeClick" />
          </el-tab-pane>
        </el-tabs>
      </div>
      <div v-if="isVisible && userType == 8" class="change-box">
        <el-tabs>
          <el-select v-model="value" filterable clearable remote reserve-keyword placeholder="请输入组织名称、ID"
            :remote-method="remoteMethod" :loading="loading" class="mg-b-10 groupfilter-select" size="large"
            style="display: block" @change="pick" @clear="clearHandle">
            <i slot="prefix" class="el-icon-search self-icon-search" />
            <el-option v-for="item in options" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
          <el-tree v-if="groups.length" :key="Math.random()" ref="grouptree" class="topchangetree" :props="props"
            :load="loadNode" lazy highlight-current node-key="id" :default-expanded-keys="expandedkeys"
            @node-click="handleNodeClick">
            <span slot-scope="{ node, data }" class="custom-tree-node">
              <span :title="node.label" :class="node.level == 1
                ? 'el-tree-node__label el-tree-node__label1'
                : 'el-tree-node__label'
                ">{{ node.label }}</span>
              <span v-if="node.level == 1" class="mg-l-8">
                <svg-icon icon-class="goaway" @click.stop.self="() => append(node, data)" />
              </span>
            </span>
          </el-tree>
        </el-tabs>
      </div>
    </div>
    <div class="right-menu">
      <!-- 咨询留言 -->
      <a v-if="appId === '5'" class="service-container right-menu-item hover-effect" title="咨询客服"
        :href="CustomerServiceUrl" target="_blank">
        <svg t="1591341495258" class="icon" style="
            width: 1em;
            height: 1em;
            vertical-align: middle;
            fill: currentColor;
            overflow: hidden;
          " viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg" p-id="6653"
          data-spm-anchor-id="a313x.7781069.0.i8">
          <path
            d="M512 127.9c51.9 0 102.2 10.1 149.5 30.2 45.7 19.3 86.8 47 122.1 82.3s63 76.4 82.3 122.1c20 47.3 30.2 97.6 30.2 149.5S886 614.2 865.9 661.5c-19.3 45.7-47 86.8-82.3 122.1s-76.4 63-122.1 82.3c-47.3 20-97.6 30.2-149.5 30.2S409.8 886 362.5 865.9c-45.7-19.3-86.8-47-122.1-82.3s-63-76.4-82.3-122.1c-20-47.3-30.2-97.6-30.2-149.5s10.1-102.2 30.2-149.5c19.3-45.7 47-86.8 82.3-122.1s76.4-63 122.1-82.3c47.3-20 97.6-30.2 149.5-30.2m0-64C264.5 63.9 63.9 264.5 63.9 512S264.5 960.1 512 960.1 960.1 759.5 960.1 512 759.5 63.9 512 63.9z"
            fill p-id="6654" />
          <path
            d="M480 736h64v64h-64zM476.9 686.3c-0.3-9.3-0.4-42.2-0.4-46.8 0-27.3 3.9-50.8 11.6-70.6 5.7-14.9 14.8-30 27.4-45.1 9.3-11.1 25.9-27.2 50-48.4 24-21.2 39.7-38.1 46.9-50.7s10.8-26.4 10.8-41.3c0-27-10.5-50.7-31.6-71.2-21.1-20.4-46.9-30.7-77.5-30.7-29.6 0-54.3 9.3-74.1 27.8-19.8 18.5-32.8 47.4-39 86.8l-71.4-8.5c6.4-52.7 25.5-93.1 57.3-121.1s73.7-42 125.9-42c55.3 0 99.4 15 132.3 45.1 32.9 30.1 49.4 66.5 49.4 109.2 0 24.7-5.8 47.4-17.4 68.3s-34.2 46.2-67.9 76c-22.6 20.1-37.4 34.8-44.4 44.4-6.9 9.5-12.1 20.4-15.4 32.8-3.3 12.3-5.3 58.4-5.8 86.2h-66.7v-0.2z"
            fill p-id="6655" />
        </svg>
        <span class="message-service">咨询</span>
      </a>

      <!-- 通知 -->
      <div v-if="appId === '5'" class="inform-container right-menu-item hover-effect">
        <svg t="1596453257726" class="icon" viewBox="0 0 1024 1024" version="1.1" xmlns="http://www.w3.org/2000/svg"
          p-id="6878" xmlns:xlink="http://www.w3.org/1999/xlink" style="
            width: 1em;
            height: 1em;
            vertical-align: middle;
            fill: currentColor;
            overflow: hidden;
          ">
          <path
            d="M124.8 940.8c-12.8 0-25.6-9.6-32-22.4s-3.2-28.8 6.4-38.4c22.4-22.4 44.8-57.6 60.8-86.4-83.2-80-131.2-179.2-131.2-288 3.2-230.4 217.6-422.4 483.2-422.4s480 188.8 480 422.4-214.4 422.4-480 422.4c-54.4 0-108.8-9.6-163.2-25.6-57.6 16-156.8 38.4-224 38.4zM512 153.6c-227.2 0-409.6 156.8-409.6 352 0 96 44.8 185.6 128 252.8 12.8 9.6 16 28.8 9.6 44.8-9.6 16-22.4 38.4-35.2 57.6 54.4-9.6 112-22.4 137.6-28.8 6.4-3.2 12.8 0 19.2 0 48 16 99.2 25.6 150.4 25.6 227.2 0 409.6-156.8 409.6-352s-182.4-352-409.6-352z"
            p-id="6879" />
          <path
            d="M288 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-22.4 57.6-57.6 57.6zM512 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6zM736 569.6c-32 0-57.6-25.6-57.6-57.6s25.6-57.6 57.6-57.6 57.6 25.6 57.6 57.6-25.6 57.6-57.6 57.6z"
            p-id="6880" />
        </svg>
        <span class="message-service">消息</span>
        <!-- <span class="point"></span> -->
        <span class="total-count">
          {{ todoLength > 99 ? "99+" : todoLength }}
        </span>
        <div class="pop">
          <header>待处理事项</header>
          <div class="list">
            <ul>
              <li v-for="(item, index) in mallToDoList" :key="index">
                <a :href="item.Url">
                  <label>{{ item.Name }}</label>
                  <em class="peading-tag">{{ item.Count }}</em>
                </a>
              </li>
            </ul>
          </div>
        </div>
      </div>

      <!-- 头像 -->
      <div class="avatar-container right-menu-item hover-effect">
        <div class="avatar-wrapper">
          <img v-if="formData.avatar" :src="formData.avatar" class="user-avatar" />
          <img v-else src="@/assets/avatar.png" class="user-avatar" />
          <span class="username">{{ formData.nickName || formData.name }}</span>

          <svg-icon icon-class="icon-jiantou" />
        </div>
        <div class="pop">
          <div class="item2">
            <ul>
              <li>
                <a :href="accountInfo">个人信息</a>
              </li>
              <li>
                <a :href="password">修改密码</a>
              </li>
            </ul>
          </div>
          <div class="sign-out">
            <a @click.prevent="outHandle">退出登录</a>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import {
  getGroups,
  getProjects,
  getProjectByCity,
  getByKeyword
} from "@/api/organization/organization";
import storage from "@/utils/storage";
import { removeToken } from "@/utils/auth";

export default {
  data () {
    return {
      activeName: "",
      cachedata: {},
      props: {
        label: "name",
        children: "",
        isLeaf: "leaf"
      },
      datakey: "",
      options: [],
      formData: {},
      value: "",
      loading: false,
      expandedkeys: [],
      groups: [],
      groupsCopy: [],
      cacheSingleProjectsData: [],
      filterText: "",
      singleProjects: [],
      singleProjectExpandedkeys: [],
      singleProjectProps: {
        children: "children",
        label: "name",
        isLeaf: "leaf"
      }
    };
  },
  watch: {
    filterText (val) {
      this.$refs.projecttree.filter(val);
    },
    isVisible (val) {
      if (val) {
        this.singleClearHandle();
        this.value = "";
        this.filterText = "";
        this.groups = this.groupsCopy;

        this.activeName = storage.get("tabActiveName") || "infoone";

        this.expandedkeys = storage.get("expandedkeys") || [];

        this.singleProjectExpandedkeys = storage.get("singleProjectExpandedkeys") || [];
      }
    }
  },
  created () {
    this.env = this.$store.state.settings.env;
    this.getUserInfo();
  },
  mounted () {
    const { appId } = this;
    // 集团层或者项目层
    if (appId == 9 || appId == 11) {
      this.getGroups();
      this.getProjectByCity();
    }
  },
  computed: {
    ...mapGetters([
      "userInfo",
      "projectInfo",
      "groupId",
      "projectId",
      "mallToDoList",
      "appId",
      "userType"
    ]),
    isSHowChange () {
      const { userType } = this;
      return userType == 1 || userType == 6 || userType == 8;
    },
    groupProjectInfo () {
      let { projectInfo, appId, groupId, projectId } = this,
        groupName = "",
        projectName = "";
      console.log(projectInfo);
      switch (appId) {
        case 8:
          if (groupId && projectInfo.hasOwnProperty(groupId)) {
            groupName = projectInfo[groupId].groupName;
          }
          break;
        case 5:
          if (projectId && projectInfo.hasOwnProperty(projectId)) {
            groupName = projectInfo[projectId].groupName;
            projectName = projectInfo[projectId].projectName;
          }
          break;
      }
      console.log(groupName, projectName);
      return { groupName, projectName };
    },
    todoLength () {
      return this.mallToDoList.reduce((prev, item) => prev + item.Count, 0);
    },
    CustomerServiceUrl () {
      return this.$store.state.user.CustomerServiceUrl;
    },
    accountInfo () {
      let url = window.MallcooApi.accountInfo;
      //url = url || `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/pmsn/account/info/`;
      url = url || `//${process.env.VUE_APP_COOKIE_DOMAIN}/a/pmsn/account/info/`;
      return url;
    },
    password () {
      let url = window.MallcooApi.accountEditpwd;
      //url = url || `//mp${this.env === "test" ? "-t" : ""}.mallcoo.cn/a/pmsn/account/editpwd/`;
      url = url || `//${process.env.VUE_APP_COOKIE_DOMAIN}/a/pmsn/account/editpwd/`;
      return url;
    },
    signout () {
      // return `//mp${
      //   this.env === "test" ? "-t" : ""
      // }.mallcoo.cn/api/passport/home/logout?callbackUrl=http://mp${
      //   this.env === "test" ? "-t" : ""
      // }.mallcoo.cn/a/pmsn`;
      return `//${process.env.VUE_APP_COOKIE_DOMAIN}/api/passport/home/logout?callbackUrl=http://${process.env.VUE_APP_COOKIE_DOMAIN}/a/pmsn`;
    },
    isVisible: {
      get () {
        return this.$store.state.app.isShowDialog;
      },
      set (val) {
        if (val) {
          this.$store.dispatch("app/onProject");
        } else {
          this.$store.dispatch("app/offProject");
        }
      }
    }
  },
  methods: {
    outHandle () {
      // removeToken();
      const { loginOut: url, version } = window.MallcooApi;

      storage.remove("groupsLength");
      storage.remove("groupsData");

      if (url) {
        location.href = url;
      } else {
        // 1:3.0版本、2：2.0云端、3：2.0本地
        switch (version) {
          case "1":
            // location.href = `//mp${
            //   this.env === "test" ? "-t" : ""
            // }.mallcoo.cn/api/passport/home/logout?callbackUrl=http://mp${
            //   this.env === "test" ? "-t" : ""
            // }.mallcoo.cn/a/pmsn`;
            location.href = `//${process.env.VUE_APP_COOKIE_DOMAIN}/api/passport/home/logout?callbackUrl=http://${process.env.VUE_APP_COOKIE_DOMAIN}/a/pmsn`;
            break;
          case "2":
            // location.href = `//passport.mp${
            //   this.env === "test" ? "-t" : ""
            // }.mallcoo.cn/LoginOut?callbackUrl=http://mp${
            //   this.env === "test" ? "-t" : ""
            // }.mallcoo.cn/`;
            location.href = `//passport.${process.env.VUE_APP_COOKIE_DOMAIN}/LoginOut?callbackUrl=http://${process.env.VUE_APP_COOKIE_DOMAIN}/`;
            break;
        }
      }
    },
    getUserInfo () {
      const { userInfo } = this;

      this.formData = {
        name: userInfo.Name,
        nickName: userInfo.NickName,
        avatar: userInfo.img
      };
    },
    clearHandle () {
      const arr = this.groupsCopy.filter(item => {
        return !item.parentId;
      });
      this.groups = [...arr];
      this.options = [];

      this.expandedkeys = storage.get("expandedkeys") || [];
    },
    async pick (id) {
      if (id === "") {
        return;
      }

      id = parseInt(id);
      let ids = [];
      await this.getParentsId(id).then(res => {
        ids = res;
      });

      for (let i = 0; i < this.$refs.grouptree.store._getAllNodes().length; i++) {
        this.$refs.grouptree.store._getAllNodes()[i].expanded = false;
      }

      this.expandedkeys = ids;

      const arr = this.groupsCopy.filter(item => {
        return item.id == this.expandedkeys[0];
      });

      this.groups = [...arr];
    },
    async getParentsId (id) {
      const ids = [id];
      // 根据选中id 看是否是集团 不是请求集团数据 并在集团数据中 得到选中的商场高亮
      const list = this.options.find(x => {
        return x.id === id;
      });
      if (list.id !== list.groupId) {
        // 看缓存里是否有集团数据
        const cachelist = this.cachedata[list.groupId];
        if (cachelist) {
          let item = cachelist.find(x => {
            return x.id === id;
          });
          while (item && item.parentId) {
            ids.unshift(item.parentId);
            item = cachelist.find(x => {
              return x.id === item.parentId;
            });
          }
        } else {
          if (!list.groupId) {
            return;
          }
          await getProjects(list.groupId).then(res => {
            const data = res.d || [];
            this.cachedata[list.groupId] = data; // 存储作缓存，不然loadNode里的getProjects会调用多遍
            let item = data.find(x => {
              return x.id === id;
            });
            while (item && item.parentId) {
              ids.unshift(item.parentId);
              item = data.find(x => {
                return x.id === item.parentId;
              });
            }
          });
        }
      }
      return ids;
    },
    remoteMethod (query) {
      const param = {
        keyword: query
      };

      if (query !== "") {
        this.loading = true;

        getByKeyword(param).then(res => {
          this.loading = false;
          this.options = res.d || [];
        });
      } else {
        this.options = [];
      }
    },
    append (node, data) {
      storage.set("tabActiveName", this.activeName);

      this.expandedkeys = [node.data.id];

      storage.set("expandedkeys", [node.data.id]);

      this.singleProjectExpandedkeys = [];
      storage.remove("singleProjectExpandedkeys");

      this.$store.dispatch("user/resetMall");
      this.$store.dispatch("app/offProject");

      this.$router.push({
        path: "/middle",
        query: { groupId: data.code, appId: 9 }
      });
    },
    topLevel () {
      return this.groups.filter(item => {
        return !item.parentId;
      });
    },
    initChild (res, dataid) {
      const list = this.filterChild(res, dataid);
      if (list && list.length > 0) {
        list.forEach(item => {
          const filterlist = this.initChild(res, item.id);
          item.children = filterlist;
        });
      }

      return list;
    },
    filterChild (res, dataid) {
      const list = res.filter(x => {
        return x.parentId == dataid;
      });
      return list;
    },
    getGroups () {
      const data = storage.get("groupsData") || [],
        dataLength = data.length,
        groupsLength = storage.get("groupsLength") || 0;

      if (dataLength && dataLength == groupsLength) {
        this.groups = data;
        this.groupsCopy = data;
        this.initGroup();
        this.initProject();
        return;
      }
      getGroups().then(res => {
        const data = res.d || [];
        this.groups = data;
        this.groupsCopy = data;
        storage.set("groupsLength", data.length);
        storage.set("groupsData", data);
        this.initGroup();
        this.initProject();
      });
    },
    // 从系统层点击到项目层切换里的内容高亮
    initProject (data) {
      let { appId, groupId, projectId, projectInfo = { projectId: "" } } = this,
        projectType = ["infotwo", "infoone"];
      if (appId != 11) {
        return;
      }
      if (!groupId) {
        return;
      }
      getProjects(groupId)
        .then(res => {
          const data = res.d || [];

          this.cachedata[groupId] = data; // 存储作缓存，不然loadNode里的getProjects会调用多遍

          let item =
            data.find(item => {
              return item.code == projectId && item.orgType == 3;
            }) || {};

          const ids = [item.id],
            type = projectInfo[projectId] ? projectInfo[projectId]["isMultiProject"] : "",
            activeName = projectType[type];

          while (item && item.parentId) {
            ids.unshift(item.parentId);
            item = res.d.find(x => {
              return x.id === item.parentId;
            });
          }
          this.activeName = activeName;

          // type=0单项目(按城市划分的项目)
          if (type == 0) {
            let proj = {};

            this.singleProjects.map(item => {
              item.children.map(pro => {
                if (pro.id == projectId) {
                  proj = item;
                }
              });
            });
            const keys = proj.id ? [proj.id] : [];
            this.singleProjectExpandedkeys = keys;
            storage.set("singleProjectExpandedkeys", keys);
            storage.remove("expandedkeys");
          } else if (type == 1) {
            this.expandedkeys = ids;
            storage.set("expandedkeys", ids);
            storage.remove("singleProjectExpandedkeys");
          }

          storage.set("tabActiveName", activeName);
        })
        .catch(res => { });
    },
    // 系统层列表点击到集团层切换里的内容高亮
    initGroup () {
      let { appId, groupId, projectId, projectInfo = { projectId: "" } } = this,
        projectType = ["infotwo", "infoone"];

      if (appId == 9) {
        let arr = this.groups.filter(item => item.code == this.groupId);
        arr = arr.length ? arr : [{ id: "" }];
        this.parentId = arr[0].id;
        this.activeName = "infoone";
        this.expandedkeys = [this.parentId];
        storage.set("expandedkeys", [this.parentId]);
        storage.remove("singleProjectExpandedkeys");
        storage.set("tabActiveName", "infoone");
      }
    },
    loadNode (node, resolve) {
      if (node.level === 0) {
        return resolve(this.topLevel());
      }
      const datacode = node.data.code;
      const dataid = node.data.id;

      let childList = [];
      // console.log(datacode, node.level, "loadNode");
      if (node.level === 1) {
        // 看集团数据是否在缓存里面 若不在请求后存入缓存
        const cdata = this.cachedata[datacode] || [];

        if (cdata.length) {
          childList = this.initChild(cdata, dataid) || [];
          resolve(childList);
        } else {
          getProjects(datacode)
            .then(res => {
              this.cachedata[datacode] = res.d;
              childList = res.d ? this.initChild(res.d, dataid) : [];
              resolve(childList);
            })
            .catch(err => {
              resolve([]);
            });
        }
      }
      if (node.level > 1) {
        const nodechildren = node.data.children || [];
        return resolve(nodechildren);
      }
    },
    // 节点单击事件
    handleNodeClick (data, node) {
      if (data.leaf) {
        let { code } = data,
          groupId = "";

        const id = this.getRootCode(node),
          arr = this.groups.filter(item => {
            return item.id == id;
          });
        if (arr.length) {
          groupId = arr[0].code;
        }
        this.expandedkeys = [];
        this.getAllCode(node);

        storage.set("expandedkeys", this.expandedkeys);

        this.singleProjectExpandedkeys = [];
        storage.remove("singleProjectExpandedkeys");

        storage.set("tabActiveName", this.activeName);

        this.$store.dispatch("user/resetMall");
        this.$store.dispatch("app/offProject");

        this.$router.push({
          path: "/middle",
          query: { groupId: groupId, projectId: data.code, appId: 11 }
        });

        // href = href.replace(/projectId=\d+/, "projectId=" + code);
        // location.href = href;
      }
    },
    // 找到点击节点的根节点code
    getAllCode (node) {
      if (this.nodepath !== "") {
        this.nodepath = node.label + "/" + this.nodepath;
      } else {
        this.nodepath = node.label;
      }

      this.expandedkeys.unshift(node.data.id);

      if (node && node.parent.key) {
        const parentnode = node.parent;
        this.getAllCode(parentnode);
      }
    },
    // 找到点击节点的根节点code
    getRootCode (node) {
      if (this.nodepath !== "") {
        this.nodepath = node.label + "/" + this.nodepath;
      } else {
        this.nodepath = node.label;
      }

      if (node && node.parent.key) {
        const parentnode = node.parent;
        return this.getRootCode(parentnode);
      } else {
        return node.key;
      }
    },
    async loadSingleProjectNode (node, resolve) {
      let { level } = node,
        { singleProjects } = this;

      if (level === 0) {
        return resolve(singleProjects);
      }
      const nodecode = node.data.id;

      if (level === 1) {
        // 看单项目数据是否在缓存里面 若不在请求后存入缓存
        if (this.cacheSingleProjectsData[nodecode]) {
          resolve(this.cacheSingleProjectsData[nodecode]);
        } else {
          let data = [];
          singleProjects.map(item => {
            if (item.id == nodecode) {
              data = item.children;
            }
          });
          this.cacheSingleProjectsData[nodecode] = data;
          resolve(data);
        }
      }
    },
    // 获取城市分组项目
    getProjectByCity () {
      getProjectByCity().then((res = []) => {
        let data = res.d || [];
        data = [...data];
        data.map(item => {
          item.leaf = item.level >= 1;
          item.children.map(child => {
            child.leaf = child.level >= 1;
          });
        });
        this.singleProjects = data;
      });
    },
    // 单项目节点单击事件
    singleProjectNodeClick (data, node) {
      if (data.leaf) {
        const { id, groupId } = data,
          parentId = this.getRootCode(node);

        this.singleProjectExpandedkeys = [parentId];

        storage.set("singleProjectExpandedkeys", [parentId]);

        this.expandedkeys = [];
        storage.remove("expandedkeys");

        storage.set("tabActiveName", this.activeName);

        this.$store.dispatch("user/resetMall");
        this.$store.dispatch("app/offProject");

        this.$router.push({
          path: "/middle",
          query: { groupId, projectId: id, appId: 11 }
        });

        // let href = location.href;
        // href = href.replace(/projectId=\d+/, "projectId=" + id);
        // location.href = href;
      }
    },
    singleClearHandle () {
      // for (
      //   let j = 0;
      //   j < this.$refs.grouptree.store._getAllNodes().length;
      //   j++
      // ) {
      //   this.$refs.grouptree.store._getAllNodes()[j].expanded = false;
      // }

      if (this.$refs.projecttree && this.$refs.projecttree.store._getAllNodes().length) {
        for (let i = 0; i < this.$refs.projecttree.store._getAllNodes().length; i++) {
          this.$refs.projecttree.store._getAllNodes()[i].expanded = false;
        }
      }
    },
    filterSingleProjectNode (value, data) {
      if (!value) return true;
      return data.name.indexOf(value) !== -1;
    },
    changeProject () {
      this.$store.dispatch("app/onProject");
    },
    toggleSideBar () {
      this.$store.dispatch("app/toggleSideBar");
    },
    async logout () {
      await this.$store.dispatch("user/logout");
      this.$router.push(`/mp/login?redirect=${this.$route.fullPath}`);
    }
  }
};
</script>

<style lang="scss" scoped>
@import "@/styles/mixin";

.change-modal {
  position: fixed;
  background: #fff;
  opacity: 0;
  left: 0;
  top: 0;

  bottom: 0;
  right: 0;
  z-index: 3000;
}

.topchangetree {
  ::v-deep .custom-tree-node {
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
  }

  ::v-deep .el-tree-node__content {
    overflow: hidden;

    .is-leaf+.custom-tree-node .el-tree-node__label {
      color: #909399;
    }
  }

  ::v-deep .el-tree-node__label {
    flex: 1;
    white-space: nowrap;
    text-overflow: ellipsis;
    overflow: hidden;
    font-size: 15px;
  }

  ::v-deep.el-tree-node__label1 {
    display: inline-block;
    width: 300px;
    color: #333;
  }
}

::v-deep.projecttree {
  .el-tree-node__content {
    overflow: hidden;

    .el-tree-node__label {
      color: #333;
    }

    .is-leaf+.el-tree-node__label {
      color: #909399;
    }
  }
}

::v-deep.groupfilter-select {
  .el-input__prefix {
    top: 10px;
  }

  .self-icon-search {
    width: 25px;
  }
}

::v-deep.change-box {
  position: absolute;
  right: -250px;
  top: 48px;
  width: 380px;
  height: 600px;
  line-height: 20px;
  overflow: hidden;
  border: 1px solid #ddd;
  background: #fff;
  z-index: 3001;

  .el-tabs__header {
    margin: 0 15px 15px;
  }

  .el-tabs__item {
    width: 153px;
    text-align: center;
  }

  .el-tabs__content {
    height: 550px;
    overflow-y: auto;
    padding: 0px 10px 10px;
  }

  .el-icon-s-promotion {
    font-size: 16px;
  }
}

.change-btn {
  color: #409eff;
  cursor: pointer;
}

.navbar {
  height: 60px;
  line-height: 60px;
  margin-left: 55px;
  position: relative;
  background: #fff;
  min-width: 1020px;

  .hamburger-container {
    line-height: 46px;
    height: 100%;
    float: left;
    cursor: pointer;
    transition: background 0.3s;
    -webkit-tap-highlight-color: transparent;

    &:hover {
      background: rgba(0, 0, 0, 0.025);
    }
  }

  .firstNav {
    float: left;
    line-height: 60px;
    font-size: 16px;
    margin-left: 30px;

    li {
      display: inline-block;

      a {
        display: block;

        @include w1920 {
          padding: 0 22px;
        }

        @include w1440 {
          padding: 0 14px;
        }

        @include w1280 {
          padding: 0 10px;
        }

        color: blue;

        span {
          position: relative;
          display: block;

          &::before {
            content: "";
            position: absolute;
            bottom: 6px;
            left: 50%;
            height: 2px;
            width: 0;
            background: #fff;
            transition: all 0.3s;
          }
        }

        &:hover {
          color: blue;

          span::before {
            width: 100%;
            left: 0%;
          }
        }
      }

      &.active {
        span::before {
          width: 100%;
          left: 0%;
        }
      }
    }
  }

  .left-con {
    position: relative;
    float: left;
    height: 100%;

    .mallname {
      font-size: 16px;
      color: #444;
    }
  }

  .right-menu {
    float: right;
    height: 100%;

    &:focus {
      outline: none;
    }

    .right-menu-item {
      display: inline-block;
      padding: 0 12px;
      height: 100%;
      font-size: 18px;
      color: #5a5e66;
      vertical-align: text-bottom;

      &.hover-effect {
        cursor: pointer;
        transition: background 0.3s;

        &:hover {
          background: rgba(0, 0, 0, 0.08);
        }
      }
    }

    // 客服
    .service-container {
      line-height: 60px;
      color: #606266;

      &:hover {
        color: #606266;
      }
    }

    .message-service {
      margin-left: 5px;
      font-size: 14px;
      color: #606266;
    }

    // 通知红点
    .inform-container {
      line-height: 60px;

      &:hover {
        color: #606266;
      }

      position: relative;
      color: #606266;

      .point {
        position: absolute;
        top: 22px;
        right: 10px;
        width: 4px;
        height: 4px;
        border-radius: 2px;
        background: rgb(255, 106, 0);
      }

      .total-count {
        background-color: #f56b6c;
        color: #fff;
        border-radius: 12px;
        font-size: 12px;
        padding: 1px 5px;
        margin-left: 5px;
      }

      // 用户信息
      .pop {
        cursor: default;
        width: 240px;
        transform: translate(0px, -10px);
        z-index: 10;
        top: 100%;
        right: 0px;
        display: block;
        position: absolute;
        visibility: hidden;
        opacity: 0;
        box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
        box-sizing: border-box;
        background-color: rgb(255, 255, 255);
        min-width: 120px;
        font-size: 14px;
        color: rgb(51, 51, 51);
        border-width: 1px;
        border-style: solid;
        border-color: rgba(0, 0, 0, 0.1);
        transition: all 360ms ease 0s;

        header {
          background: #f4f4f4;
          padding-left: 12px;
        }

        .list {
          a {
            display: block;
            padding-left: 12px;

            &:hover {
              background: #eee;
            }
          }

          .label {
            float: left;
          }

          .peading-tag {
            float: right;
            font-style: normal;
            height: 18px;
            line-height: 18px;
            margin: 20px 10px 0 0;
            text-align: center;
            border-radius: 12px;
            background: rgba(255, 98, 98, 0.1);
            color: #ff6262;
            font-size: 14px;
            padding: 0 7px;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
          }
        }
      }

      &:hover .pop {
        visibility: visible;
        opacity: 1;
      }
    }

    .avatar-container {
      line-height: 30px;
      margin-right: 10px;

      .avatar-wrapper {
        position: relative;
        line-height: 60px;

        .user-avatar {
          cursor: pointer;
          width: 30px;
          height: 30px;
          vertical-align: middle;
          border-radius: 15px;
        }

        .el-icon-caret-bottom {
          cursor: pointer;
          position: absolute;
          right: -20px;
          top: 20px;
          font-size: 12px;
        }

        .username {
          margin-left: 6px;
          margin-right: 6px;
        }
      }

      // 用户信息
      .pop {
        cursor: default;
        width: 240px;
        transform: translate(0px, -10px);
        z-index: 10;
        top: 100%;
        right: 0px;
        display: block;
        position: absolute;
        visibility: hidden;
        opacity: 0;
        box-shadow: rgba(0, 0, 0, 0.2) 0px 1px 3px;
        box-sizing: border-box;
        background-color: rgb(255, 255, 255);
        min-width: 120px;
        font-size: 14px;
        color: rgb(51, 51, 51);
        border-width: 1px;
        border-style: solid;
        border-color: rgba(0, 0, 0, 0.1);
        transition: all 360ms ease 0s;

        .item2 {
          padding: 15px 0;

          a {
            display: block;
            padding-left: 12px;

            &:hover {
              background: #f5f5f5;
            }
          }
        }

        .sign-out {
          box-sizing: border-box;
          cursor: pointer;
          text-align: center;
          color: #ff6a00;
          display: block;
          width: 100%;
          text-overflow: ellipsis;
          white-space: nowrap;
          height: 36px;
          line-height: 34px;
          outline: medium;
          text-decoration: none;
          transition: all 0.3s ease-out 0s;
          border-width: 1px;
          border-style: solid;
          border-color: transparent;
          background: #f5f5f5;
          padding: 0px 12px;
        }
      }

      &:hover {
        .pop {
          visibility: visible;
          opacity: 1;
        }

        .svg-icon {
          transform: rotate(-180deg);
        }
      }
    }
  }
}
</style>
