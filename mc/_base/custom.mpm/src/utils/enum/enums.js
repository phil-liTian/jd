import { Enum } from '@/utils/enum/Enum'

/**
 * 数据状态枚举
 */
export const sendingTimeTypeEnum = new Enum()
.add('EXE_FAIL', '执行失败', -1)
.add('UNENFORCED', '未执行', 0)
.add('EXECUTING', '执行中', 1)
.add('EXE_SUCCESS', '执行成功', 2)