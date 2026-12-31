<template>
  <div class="inform-container right-menu-item hover-effect">
    <div class="avatar-wrapper align_center">
      <span class="tips_font">我的待办事项</span>
      <span class="tips_num">{{ total }}</span>
      <i class="el-icon-arrow-down tips_icon"></i>
    </div>
    <div class="things_propper" v-if="list.length">
      <div class="t_list">
        <div class="t_item" v-for="(item, index) in list" :key="index">
          <div class="t_body" :class="{'is_b_open': item.isOpen}" @click="triggerHandle(index)">
            <i class="el-icon-arrow-down tips_i"></i>
            <span class="tips_title">{{ item.name }}</span>
            <span class="tips_num">{{ item.totalCount }}</span>
          </div>
          <transition name="things">
            <div class="t_children" v-show="item.isOpen">
              <div class="t_item" v-for="(c, i) in item.children" :key="i">
                <div class="t_body" :class="{'is_b_open': c.isOpen}" @click="triggerHandle(i, index)">
                  <i class="el-icon-arrow-down tips_i"></i>
                  <span class="tips_title">{{ c.name }}</span>
                  <span class="tips_num">{{ c.totalCount }}</span>
                </div>
                <transition name="things">
                  <div class="t_children" v-show="c.isOpen">
                    <div class="t_c" v-for="(e, _i) in c.children" :key="_i" @click="openLink(e.url)">
                      <span class="t_p">{{ e.name }}</span>
                      <span class="t_link" v-show="e.url">去处理></span>
                    </div>
                  </div>
                </transition>
              </div>
            </div>
          </transition>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from 'vuex'
import request from '../../utils/request.js'
export default {
  props: ['propOptions', 'userInfo'],
  data() {
    return {
      list: [],
      total: 0,
    }
  },
  computed: {
    ...mapGetters(['customPrefixUrl'])
  },
  mounted() {
    this.getList()
  },
  methods: {
    async getList() {
      const res = await request({
        url: `${this.customPrefixUrl || '/api/pms'}/basic/getToDoList`,
        data: {
          id: this.userInfo.ID
        }
      })
      if(res.m === 1 && res.d) {
        this.list = (res.d.data?.children || []).map((item, index) => ({
          isOpen: false,
          ...item,
          children: item.children.map((c, i) => ({
            isOpen: false,
            ...c
          })),
        }))
        this.total = res.d.data?.totalCount
      }
    },
    openLink(url) {
      if(!url) return
      window.open(url)
    },
    triggerHandle(i, index) {
      if(index === undefined) {
        this.list[i].isOpen = !this.list[i].isOpen
      }else {
        this.list[index].children[i].isOpen = !this.list[index].children[i].isOpen
      }
    }
  },
}
</script>

<style lang="scss">
  .tips_font {
    font-size: 14px;
    color: #606266;
    margin-right: 5px;
  }
  .tips_num {
    height: 16px;
    line-height: 16px;
    font-size: 12px;
    color: #fff;
    background-color: #F56B6C;
    border-radius: 12px;
    padding: 0 5px;
    margin-right: 5px;
  }
  .align_center {
    align-items: center;
    display: flex;
  }
  .tips_icon {
    transform: rotate(180deg);
    transition: all 0.15s linear;
  }
  .hover-effect {
    .things_propper {
      position: absolute;
      z-index: 1;
      background-color: #fff;
      box-shadow: 0px 2px 4px 0px rgba(0,0,0,0.5);
      padding: 10px;
      top: 48px;
      right: 0;
      width: 300px;
      display: none;
      max-height: 80vh;
      overflow-y: scroll;
      .t_body {
        height: 33px;
        display: flex;
        align-items: center;
        color: #303133;
        .tips_i {
          transform: rotate(180deg);
          transition: all 0.15s linear;
        }
        .tips_title {
          font-size: 14px;
          font-weight: 600;
          margin: 0 10px;
          line-height: 1;
        }
        .tips_num {
          line-height: 14px;
          height: 14px;
        }
        &.is_b_open {
          .tips_i {
            transform: rotate(0);
          }
        }
      }
      .t_children {
        padding-left: 28px;
        overflow: hidden;
        .tips_title {
          font-size: 12px;
          line-height: 1;
        }
        .tips_num {
          line-height: 12px;
          height: 12px;
        }
        .t_c {
          height: 33px;
          line-height: 33px;
          font-size: 12px;
          display: flex;
          justify-content: space-between;
          align-items: center;
          color: #606266;
          .t_link {
            color: #3399FF;
          }
          .t_p {
            display: inline-block;
            width: 150px;
            flex: none;
            text-overflow: ellipsis;
            overflow: hidden;
            white-space: nowrap;
          }
        }
      }
    }
    &:hover {
      .tips_icon {
        transform: rotate(0deg);
      }
      .things_propper {
        display: block;
      }
    }
  }
  .things-enter-active,
  .things-leave-active {
    transition: 0.15s max-height ease-in-out;
  }

  .things-enter-from,
  .things-leave-to {
    max-height: 0px;
  }
</style>