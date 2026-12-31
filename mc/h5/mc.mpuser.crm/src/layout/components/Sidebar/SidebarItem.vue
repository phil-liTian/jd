<template>
  <div>
    <template v-if="hasOneShowingChild(item.ChildMenuList, item)">
      <app-link v-if="onlyOneChild.Title" :to="resolvePath(onlyOneChild.Url)">
        <el-menu-item
          :index="link(onlyOneChild.Url)"
          :data-item="onlyOneChild.Url"
          :data-target="onlyOneChild.Target"
          :title="onlyOneChild.Title"
        >
          <item icon="el-submenu__icon-arrow" :title="onlyOneChild.Title" />
        </el-menu-item>
      </app-link>
    </template>

    <el-submenu v-else :index="index">
      <template slot="title">
        <span slot="title">{{ item.Title }}</span>
      </template>
      <el-menu-item
        v-for="(subitem, subIdx) in childMenu(item.ChildMenuList)"
        :key="subIdx"
        :index="link(subitem.Url)"
        :data-item="subitem.Url"
        :data-target="subitem.Target"
        :title="subitem.Title"
        >{{ subitem.Title }}</el-menu-item
      >
    </el-submenu>
  </div>
</template>

<script>
import path from "path";
import { isExternal } from "@/utils/validate";
import Item from "./Item";
import AppLink from "./Link";
import FixiOSBug from "./FixiOSBug";

export default {
  name: "SidebarItem",
  components: { Item, AppLink },
  mixins: [FixiOSBug],
  props: {
    // route object
    item: {
      type: Object,
      required: true
    },
    isNest: {
      type: Boolean,
      default: false
    },
    basePath: {
      type: String,
      default: ""
    },
    index: {
      type: String,
      default: ""
    }
  },
  data() {
    // To fix https://github.com/PanJiaChen/vue-admin-template/issues/237
    // TODO: refactor with render function
    this.onlyOneChild = null;
    return {};
  },
  methods: {
    hasOneShowingChild(children = [], parent) {
      // Show parent if there are no child router to display

      if (children.length === 1) {
        this.onlyOneChild = children[0];
        console.log(children, 1);
        return true;
      }

      return false;
    },
    resolvePath(routePath) {
      if (isExternal(routePath)) {
        return routePath;
      }
      if (isExternal(this.basePath)) {
        return this.basePath;
      }
      return path.resolve(this.basePath, routePath);
    },
    findRoute(url) {
      const list = this.$store.getters.routes_map;
      const item = list.find(i => {
        return url && url.includes(i.path);
      });
      console.log(item, "route");
      return item;
    },
    childMenu(list) {
      return list.filter(i => {
        if (i.Url.indexOf(window.MallcooApi.urlAgent) > -1) {
          const route = this.findRoute(i.Url) || {};
          if (!route.hidden) {
            return i;
          }
        } else {
          return i;
        }
      });
    },
    // link
    link(url) {
      if (!url) {
        return "";
      }
      if (url.startsWith("//")) {
        url = `${location.protocol}${url}`;
      }
      if (url.indexOf(window.MallcooApi.urlAgent) > -1) {
        const route = this.findRoute(url) || {};
        return route.name;
      } else {
        return url;
      }
    }
  }
};
</script>
