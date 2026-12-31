<template>
  <div class="layer-groups">
    <div class="layer-list" ref="layerList">
      <div class="layer-item" :class="{ active: item.selected }" v-for="(item, index) in layerList" :key="index" @click="checkItem(item, index)">
        <el-tooltip class="item" effect="dark" :content="item.name" :disabled="item.name.length < 7" placement="top">
          <span> {{ item.name }}</span>
        </el-tooltip>
        <div class="set">
          <el-popover v-model="item.visible" placement="bottom-start" width="120" trigger="click">
            <ul class="layer-group-pop-set">
              <li @click="copy(item, index)"><i class="iconfont iconmobanguanli"></i>创建副本</li>
              <li v-show="layerList.length > 1" @click="del(item, index)"><i class="iconfont iconshanchu"></i>移除</li>
            </ul>
            <i slot="reference" class="iconfont iconsandian-down-copy"></i>
          </el-popover>
        </div>
      </div>
    </div>
    <div class="layer-r">
      <el-popover v-model="layerPopoverVisible" placement="bottom-end" width="300" trigger="click">
        <div class="layer-search-pop">
          <el-input placeholder="搜索" v-model="searchKeywords" size="small">
            <el-button slot="append" icon="el-icon-search" style="border: none;"></el-button>
          </el-input>
          <ul>
            <li :class="{ active: item.selected }" v-for="(item, index) in filteredLayerList" :key="index" @click="checkItem(item, index)">
              <span>{{ item.name }}</span>
            </li>
          </ul>
        </div>
        <el-button v-show="layerList.length > 5" slot="reference" size="mini">全部<i class="el-icon-caret-bottom"></i></el-button>
      </el-popover>
      <div class="add-btn">
        <i class="iconfont iconjia1" @click="add"></i>
      </div>
    </div>
  </div>
</template>

<script>
import _ from 'lodash'

export default {
  props: ['propdata', 'layerRulesList'],
  data() {
    return {
      layerList: [],
      layerPopoverVisible: false,
      searchKeywords: '',
    }
  },
  components: {},
  computed: {
    filteredLayerList() {
      if (!this.searchKeywords) {
        return this.layerList
      }
      return this.layerList.filter(item => item.name.toLowerCase().includes(this.searchKeywords.toLowerCase()))
    },
  },
  async created() {
    if (!(this.propdata && this.propdata.length)) {
      this.add()
      this.checkItem(this.layerList[0], 0)
    } else {
      this.layerList = this.propdata
      this.checkItem(this.layerList[0], 0)
    }
  },
  methods: {
    add() {
      const findEmptyName = this.layerList.find(x => !x.name || x.name.trim() === '')
      if (findEmptyName) {
        this.$message.error('分层名称不能为空')
        return
      }
      const newitem = { name: '分层名称' + this.layerList.length, selected: false, uniqueID: Date.now() + Math.random() * 1000 }
      this.layerList.push(newitem)
      this.$emit('add-layer', newitem)
    },
    del(item, idx) {
      this.layerList.splice(idx, 1)
      this.$emit('del-layer', item)
      if (idx > 0) {
        this.checkItem(this.layerList[idx - 1], idx - 1)
      } else {
        this.checkItem(this.layerList[0], 0)
      }
    },
    copy(item, idx) {
      const findEmptyName = this.layerList.find(x => !x.name || x.name.trim() === '')
      if (findEmptyName) {
        this.$message.error('分层名称不能为空')
        return
      }
      const copyItem = {
        name: item.name + '的副本',
        desc: item.desc,
        selected: false,
        uniqueID: Date.now() + Math.random() * 1000,
      }
      this.layerList.push(copyItem)
      this.$emit('copy-layer', copyItem)
      item.visible = false
    },
    checkItem(item, idx) {
      const findEmptyName = this.layerList.find(x => !x.name || x.name.trim() === '')
      if (findEmptyName) {
        this.$message.error('分层名称不能为空')
        return
      }
      if (item.selected) return
      this.layerPopoverVisible = false
      this.layerList.forEach(x => {
        x.selected = x === item
      })
      this.$emit('change-layer', item)
      this.$nextTick(() => {
        this.scrollToSelectedItem(item)
      })
    },

    scrollToSelectedItem(item) {
      this.$nextTick(() => {
        const layerList = this.$refs.layerList
        const selectedItem = Array.from(layerList.children).find(child => {
          const nameSpan = child.querySelector('span')
          return nameSpan && nameSpan.textContent.trim() === item.name
        })
        if (selectedItem) {
          const scrollLeft = selectedItem.offsetLeft - layerList.offsetWidth / 2 + selectedItem.offsetWidth / 2
          layerList.scrollTo({
            left: scrollLeft,
            behavior: 'smooth',
          })
        }
      })
    },

    updateLayerList(currentRule) {
      this.layerList.forEach((x, i) => {
        if (x.uniqueID == currentRule.uniqueID) {
          x.name = currentRule.name
        }
      })
    },
    exportParamBehavior() {},
  },
}
</script>

<style lang="scss" scoped>
.layer-groups {
  width: calc(100% - 20px);
  display: flex;
  position: relative;
  &::after {
    display: block;
    content: '';
    width: 100%;
    height: 1px;
    background: #dfe4ee;
    position: absolute;
    right: 0;
    bottom: 1px;
  }
}
.layer-list {
  display: flex;
  max-width: calc(100% - 110px);
  overflow-x: auto;
  overflow-y: hidden;
  padding-bottom: 2px;
  padding-left: 1px;
  position: relative;
  z-index: 22;
  scrollbar-width: none; /* Firefox */
  -ms-overflow-style: none; /* Internet Explorer 10+ */
  &::-webkit-scrollbar {
    /* WebKit */
    width: 0;
    height: 0;
  }
  .layer-item {
    flex-shrink: 0;
    min-width: 50px;
    max-width: 140px;
    padding: 0 15px 0 10px;
    text-align: center;
    position: relative;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    border-top: 1px solid #fff;
    // border-bottom: 1px solid #dfe4ee;
    margin-bottom: -1px;
    cursor: pointer;
    &.active {
      border: 1px solid #dfe4ee;
      border-radius: 4px 4px 0 0;
      border-bottom: 1px solid #fff;
      margin-left: -1px;
      margin-bottom: -1px;
      @include high_color1($highcolor-cheng);
      &::after {
        display: block;
        content: '';
        width: 100%;
        height: 1px;
        background: #fff;
        // @include high_bg1($highcolor-cheng);
        position: absolute;
        right: 0;
        bottom: 0px;
      }
    }
    &:hover {
      @include high_color1($highcolor-cheng);
      .set .iconsandian-down-copy {
        display: block;
      }
    }
    &::after {
      display: block;
      content: '';
      width: 1px;
      height: 14px;
      background: #dfe4ee;
      position: absolute;
      right: 0;
      bottom: 10px;
    }
    .set {
      position: absolute;
      right: 1px;
      top: 0;
      cursor: pointer;
      ul {
        i {
          font-size: 12px;
          color: #dfe4ee;
          margin-right: 5px;
        }
      }
      .iconsandian-down-copy {
        display: none;
        color: #666;
        &:hover {
          @include high_color1($highcolor-cheng);
        }
      }
    }
  }
}
.layer-r {
  display: flex;
  align-items: center;
  margin-left: 10px;
  .el-button {
    height: 24px;
    line-height: 24px;
    padding: 0 10px;
  }
  .add-btn {
    width: 40px;
    display: flex;
    justify-content: center;
    i {
      font-size: 14px;
      @include high_color1($highcolor-cheng);
      cursor: pointer;
    }
  }
}
</style>
<style lang="scss">
.layer-group-pop-set {
  li {
    cursor: pointer;
    line-height: 22px;
    &:hover {
      @include high_color1($highcolor-cheng);
    }
    i {
      font-size: 12px;
      margin-right: 5px;
      color: #7b829d;
    }
  }
}
.layer-search-pop {
  .el-input {
    margin-bottom: 10px;
  }
  ul {
    max-height: 200px;
    overflow: auto;
    padding-left: 10px;
    li {
      line-height: 26px;
      cursor: pointer;
      &.active,
      &:hover {
        span {
          @include high_color1($highcolor-cheng);
        }
      }
      span {
        display: block;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
      }
    }
  }
}
</style>
