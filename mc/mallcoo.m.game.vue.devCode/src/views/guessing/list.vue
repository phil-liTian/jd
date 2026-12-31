<template>
    <div class="main">
        <list :obj='item' v-for="item in list" :type='2' :key="item.LotteryID" />
        <div class="no-data" v-if="list.length == 0">暂无数据</div>
        <!-- 底部固底 -->
        <div class="fix-bottom">
            <div class="left active">
                <div><span class="iconfont font40">&#xe632;</span></div>
                <div>活动列表</div>
            </div>
            <div class="right unactive" @click="gotoPage"><span class="iconfont font40">&#xe605;</span>竞猜记录</div>
        </div>
    </div>
</template>

<script>
import scroll from '@/utils/scroll.js'
import list from '@/views/task/components/list'
import jsCookie from 'js-cookie'
const wx = require('weixin-js-sdk')

export default {
    data() {
        return {
            PageIndex: 1,
            list: []
        }
    },
    computed: {
      
    },
    components: {
        // mcRule,
        list
    },

    created() {
        this.routeObj = this.$route.query
        this.list = []
        this.getList()
    },
    mounted() {
        scroll.apply(this)
        this.getConfig()
    },
    destroyed() {
        window.onscroll = null
    },

    methods: {
        getList() {
            this.loading = this.$loading()
            let data = {
                MallID: this.routeObj.mallId,
                LotteryType: 20,
                PageIndex: this.PageIndex,
                PageSize: 10,
                UserId: this.getUid()
            }

            this.$http({
                url: '/api/fun/Lottery/V1/Guess/GetList',
                data
            }).then(res => {
                this.loadingClose()
                if(res.d) {
                    this.list = [...this.list, ...res.d]
                }
            }).catch(() => {
                this.loadingClose()
            })
        },
        getConfig() {
            let obj = this.$route.query
            let data = {
                MallID: obj.mallId,
                LotteryType: 20
            }
            
            this.$http({
                url: '/api/fun/Lottery/V1/Common/GetLotteryGlobalConfig',
                data
            }).then(res => {
                if(res && res.d) {
                    // this.ruleContent = res.d.Content
                    this.shareData = res.d
                    this.shareData.gameName = 'guessinglist'
                    document.title = res.d.Title
                    // this.swiperArr = res.d.Banners
                    // this.btnImg = res.d.RuleButtonPhoto
                    this.share()
                }
            })
        },
        onReachBottom() {
            this.PageIndex++
            this.getList()
        },
        loadingClose() {
            document.querySelector('.alert') && document.querySelector('.alert').remove()
        },
        //去抽奖页面
        gotoPage() {
            this.$router.replace({
                path: '/guessingprizelist',
                query: this.$route.query
            })
        }
    }
}
</script>

<style lang='scss' scoped>
@import '@/assets/scss/task';
@import '@/assets/scss/index';
.main{
    padding-bottom: calc(1.15rem + env(safe-area-inset-bottom));
    padding-bottom: calc(1.15em + constant(safe-area-inset-bottom));
}
</style>