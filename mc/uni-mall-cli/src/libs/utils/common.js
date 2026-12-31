import util from './util/util'
import imgUtil from './util/imgUtil'
import netUtil from './util/netUtil'
import format from './util/format'
import validate from './util/validate'
import storage from './util/storage'
import msgTemplate from './util/msgTemplate'

import guid from './extra_library/guid'
import crypto from './extra_library/crypto'
import route from '@/libs/utils/route/route'
import codev2 from './util/codev2'
export default {
  ...util,
  ...imgUtil,
  ...netUtil,
  ...format,
  ...validate,
  ...storage,
  ...msgTemplate,
  ...route,
  ...guid,
  ...crypto,
  ...codev2,
}
