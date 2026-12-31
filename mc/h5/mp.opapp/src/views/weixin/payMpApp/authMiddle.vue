<script lang="ts" setup>
import { useRoute, useRouter } from 'vue-router'
import { ElMessageBox } from 'element-plus'

import { auth } from '@/api/weixin/payMpApp'

const route = useRoute()
const router = useRouter()
const auth_code = route.query.auth_code

async function doAuth() {
  if (!auth_code) {
    ElMessageBox.alert('缺少auth_code参数', '', {
      confirmButtonText: '确定',
      callback: () => {
        router.push({
          name: 'weixinPayMpApp',
        })
      },
    })
    return
  }

  let result: any = await auth(auth_code)
  const msg = result.bizCode == 1 ? '授权成功' : '授权失败：' + result.msg
  ElMessageBox.alert(msg, '', {
    confirmButtonText: '确定',
    callback: () => {
      router.push({
        name: 'weixinPayMpApp',
      })
    },
  })
}

doAuth()
</script>
