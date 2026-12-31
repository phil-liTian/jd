<template>
  <div class="groupDilog group-popper">
    <div class="search">
      <el-input v-model="keywords" placeholder="请输入内容" @input="onFilter"></el-input>
    </div>
    <div class="tabmain" :key="listkey">
      <div class="tab-l">
        <div class="tab-l-box" v-for="(item, itemidx) in showgroup" :key="itemidx">
          <div class="tab-l-item" @click="checkTab(itemidx)" :class="{ active: activeIdx == itemidx }" v-show="item.groupName">
            {{ item.groupName }}
          </div>
        </div>
      </div>
      <div class="tab-r" ref="tabRightRef">
        <div class="tabitem" :key="unique">
          <div class="group" :ref="'tabitemref' + groupIndex" :id="'tabitem' + groupIndex" v-for="(group, groupIndex) in showgroup" :key="groupIndex">
            <div class="tit" v-if="group.groupName">{{ group.groupName }}</div>
            <ul>
              <li
                v-for="(property, propertyIndex) in group.properties"
                :key="propertyIndex"
                :class="{ disabled: property.disabled }"
                @click="onGroupSelected(property)"
              >
                {{ property.name }}
              </li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['groupOptions', 'groupProjectIDs'],
  data() {
    return {
      unique: 0,
      keywords: '',
      copiedOptions: [],
      showgroup: null,
      copygroup: null,
      listkey: 0,
      activeIdx: '0',
    }
  },
  created() {
    this.copygroup = JSON.parse(JSON.stringify(this.groupOptions))
    if (this.groupProjectIDs && this.groupProjectIDs.length > 0) {
      this.copygroup = this.copygroup.filter(x => {
        x.properties = x.properties.filter(p => {
          return !p.projectIDs || p.projectIDs.length == 0 || this.groupProjectIDs.every(y => p.projectIDs.includes(y))
        })
        return x && x.properties.length
      })
    }
    this.showgroup = JSON.parse(JSON.stringify(this.copygroup))
    setTimeout(() => {
      this.initTabs()
    }, 50)
  },
  methods: {
    initTabs() {
      const _this = this
      this.showgroup.forEach((x, idx) => {
        const itemref = _this.$refs['tabitemref' + idx]
        x.offsetTop = itemref[0].offsetTop - 50
      })
    },
    checkTab(itemidx) {
      this.activeIdx = itemidx
      const target = document.getElementById('tabitem' + itemidx)
      target.parentNode.parentNode.scrollTop = target.offsetTop - 70
    },
    onFilter() {
      let keywords = this.keywords.trim()
      if (!keywords) {
        this.showgroup = JSON.parse(JSON.stringify(this.copygroup))
      } else {
        this.showgroup = JSON.parse(JSON.stringify(this.copygroup))
          .map(x => {
            return {
              groupName: x.groupName,
              properties: x.properties.filter(p => this.$commonJs.matchSoftly(p.name, keywords)),
            }
          })
          .filter(x => x.properties.length > 0)
      }
    },
    onGroupSelected(property) {
      if (property.disabled) return
      this.$emit('onGroupSelected', property)
    },
    tabRightScroll(item) {
      const scrollTop = this.$refs['tabRightRef'].scrollTop
      this.showgroup.find((x, idx) => {
        if (x.offsetTop > scrollTop) {
          this.activeIdx = idx
        }
        return x.offsetTop > scrollTop
      })
    },
  },
  mounted() {
    this.$refs['tabRightRef'].addEventListener(
      'scroll',
      _.debounce(
        () => {
          this.tabRightScroll()
        },
        50,
        {
          trailing: true,
        }
      )
    )
  },
}
</script>

<style lang="scss">
@import '@/assets/style/component/group-popper.scss';
</style>
<style lang="scss" scoped>
.groupDilog {
  .tabitem {
    .group {
      ul {
        margin-top: 10px;
        li {
          &:hover {
            @include high_color1($highcolor-cheng);
          }
          &.disabled {
            color: #999;
            background: #f5f7fa;
            cursor: not-allowed;
          }
        }
      }
    }
  }
}
</style>
