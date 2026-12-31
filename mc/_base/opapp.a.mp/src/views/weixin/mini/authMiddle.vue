<script lang="ts" setup>
import { useRoute } from 'vue-router'
import { ElMessageBox } from 'element-plus'

import { auth } from '@/api/weixin/miniApp'

const route = useRoute()
const mallId = route.query.mallID
const auth_code = route.query.auth_code

async function doAuth() {
  let errorMsg = ''
  let url = location.origin + location.pathname.replace('/mini/authMiddle', '/mini') + '?mallID=' + mallId + '&groupID=4'
  if (!auth_code) {
    errorMsg = '缺少auth_code参数'
  }
  if (!mallId) {
    errorMsg = '缺少mallID参数'
  }
  if (errorMsg) {
    ElMessageBox.alert(errorMsg, '', {
      confirmButtonText: '确定',
      callback: () => {
        location.href = url
      },
    })
    return
  }

  let result: any = await auth(mallId, auth_code)
  const msg = result.bizCode == 1 ? '授权成功' : '授权失败：' + result.msg
  ElMessageBox.alert(msg, '', {
    confirmButtonText: '确定',
    callback: () => {
      location.href = url
    },
  })
}

doAuth()
</script>
