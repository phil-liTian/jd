<template>
  <div class="cardCombinedList">
    <div class="home-top dis_flex" :style="{ width: closeLeft ? '100%' : '100%' }">
      <h2>选择卡片组合模板</h2>
      <!-- <el-button round plain size="small" @click="backBtn">取消</el-button> -->
    </div>
    <div class="tempcardmain">
      <div class="templist">
        <ul>
          <li v-for="(item, index) in list" :key="index" @click="linktemp(item)" :style="{ background: item.img, backgroundSize: '100% 100%' }">
            <span>{{ item.name }}</span>
          </li>
        </ul>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import BI_config from '@/utils/config'
export default {
  data() {
    return {
      list: [],
    }
  },
  computed: {
    ...mapState({
      closeLeft: state => state.closeLeft,
    }),
  },
  methods: {
    savebtn() {
      this.visible = true
    },
  },
  created() {
    this.list = [
      { name: '自定义模板', img: `url(${require('@/assets/images/combined/0.png')})` },
      {
        name: '模板1',
        temp: 'temp1',
        img: `url(${require('@/assets/images/combined/1.png')})`,
      },
      {
        name: '模板2',
        temp: 'temp2',
        img: `url(${require('@/assets/images/combined/2.png')})`,
      },
      {
        name: '模板3',
        temp: 'temp3',
        img: `url(${require('@/assets/images/combined/3.png')})`,
      },
      {
        name: '模板4',
        temp: 'temp4',
        img: `url(${require('@/assets/images/combined/4.png')})`,
      },
      {
        name: '模板5',
        temp: 'temp5',
        img: `url(${require('@/assets/images/combined/5.png')})`,
      },
      {
        name: '模板6',
        temp: 'temp6',
        img: `url(${require('@/assets/images/combined/6.png')})`,
      },
      {
        name: '模板7',
        temp: 'temp7',
        img: `url(${require('@/assets/images/combined/7.png')})`,
      },
    ]
  },
  methods: {
    backBtn() {
      // this.$router.go(-1)
      // window.history.back()
      // location.href = `${BI_config.dashboardUrl}${BI_config.dashboardProxy}/index/${this.$route.query.projectID}?projectID=${this.$route.query.projectID}`
      if (_window.opener) {
        // 关闭当前窗口
        _window.close()
        if (!_window.opener.closed) {
          _window.opener.focus()
        }
      } else {
        // 如果是单独访问的
        if (_window.history.length > 1) {
          this.$router.go(-1)
        } else {
          _window.open('', '_self').close()
        }
      }
    },
    linktemp(item) {
      this.$router.push({
        path: `${BI_config.analysisProxy}/combination/${this.$route.params.projectID}`,
        query: {
          temp: item.temp,
        },
      })
    },
  },
}
</script>

<style lang="scss" scoped>
.cardCombinedList {
  .tempcardmain {
    padding: 66px 20px 10px 20px;

    .templist {
      background: #fff;
      border-radius: 10px;
      padding: 15px;
      ul {
        margin-left: -15px;
        margin-right: -15px;
        padding-top: 10px;
        overflow: hidden;
        li {
          height: 190px;
          float: left;
          background: #ccc;
          margin: 0 15px 45px;
          box-shadow: 0 0 10px 0 rgba(0, 0, 0, 0.12);
          cursor: pointer;
          position: relative;
          &:hover {
            border: 4px solid #3aa0ff;
          }
        }
        @media screen and (max-width: 750px) {
          li {
            width: calc(100% - 30px);
          }
        }
        @media screen and (min-width: 750px) and (max-width: 950px) {
          li {
            width: calc(50% - 30px);
          }
        }
        @media screen and (min-width: 950px) and (max-width: 1300px) {
          li {
            width: calc(33.33% - 30px);
          }
        }
        @media screen and (min-width: 1300px) and (max-width: 1600px) {
          li {
            width: calc(25% - 30px);
          }
        }
        @media screen and (min-width: 1600px) {
          li {
            width: calc(20% - 30px);
          }
        }
        span {
          display: block;
          width: 100%;
          text-align: center;
          position: absolute;
          bottom: -25px;
          pointer-events: none;
        }
      }
    }
  }
}
</style>
