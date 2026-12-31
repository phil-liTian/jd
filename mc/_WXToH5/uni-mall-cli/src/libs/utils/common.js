import util from './util/util'
import imgUtil from './util/imgUtil'
import netUtil from './util/netUtil'
import format from './util/format'
import validate from './util/validate'
import storage from './util/storage'
import msgTemplate from './util/msgTemplate'
import locationUtil from './util/locationUtil'

import guid from './extra_library/guid'
import crypto from './extra_library/crypto'
import route from '@/libs/utils/route/route'
import slideUtil from './util/jsencrypt/slideUtil'

export default {
  ...util,
  ...imgUtil,
  ...netUtil,
  ...format,
  ...validate,
  ...storage,
  ...msgTemplate,
  ...locationUtil,
  ...route,
  ...guid,
  ...crypto,
  ...slideUtil,
}
