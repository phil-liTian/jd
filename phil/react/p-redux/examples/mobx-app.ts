/**
 * 最简版 MobX 使用示例
 * 运行方式: npx ts-node examples/mobx-app.ts
 * 或通过 vite: import 后在浏览器控制台查看输出
 */
import { observable, computed, autorun, reaction, action, runInAction } from '../src/mobx'

// ============ 1. observable + autorun 基本用法 ============
console.log('=== 1. observable + autorun ===')

const state = observable({
  firstName: '张',
  lastName: '三',
  age: 25,
})

// autorun 会在依赖变化时自动重新执行
const dispose1 = autorun(() => {
  console.log(`姓名: ${state.firstName}${state.lastName}, 年龄: ${state.age}`)
})
// 输出: 姓名: 张三, 年龄: 25

state.firstName = '李' // 输出: 姓名: 李三, 年龄: 25
state.age = 30         // 输出: 姓名: 李三, 年龄: 30

// ============ 2. computed 计算值 ============
console.log('\n=== 2. computed ===')

const store = observable({ price: 100, quantity: 3 })
const total = computed(() => store.price * store.quantity)

const dispose2 = autorun(() => {
  console.log(`总价: ${total.get()}`)
})
// 输出: 总价: 300

store.price = 200 // 输出: 总价: 600
store.quantity = 5 // 输出: 总价: 1000

// ============ 3. action 批量更新 ============
console.log('\n=== 3. action 批量更新 ===')

const counter = observable({ count: 0, label: 'Counter' })

const dispose3 = autorun(() => {
  console.log(`${counter.label}: ${counter.count}`)
})
// 输出: Counter: 0

// 不使用 action：每次修改都触发 autorun
counter.count = 1 // 输出: Counter: 1
counter.label = 'MyCounter' // 输出: MyCounter: 1

// 使用 action：批量修改只触发一次
const updateBoth = action((count: number, label: string) => {
  counter.count = count
  counter.label = label
})

updateBoth(99, 'Final') // 只输出一次: Final: 99

// ============ 4. runInAction ============
console.log('\n=== 4. runInAction ===')

runInAction(() => {
  counter.count = 200
  counter.label = 'RunInAction'
})
// 只输出一次: RunInAction: 200

// ============ 5. reaction ============
console.log('\n=== 5. reaction ===')

const user = observable({ name: 'Alice', score: 80 })

const dispose5 = reaction(
  () => user.score,
  (newScore, oldScore) => {
    console.log(`分数变化: ${oldScore} → ${newScore}`)
  }
)

user.name = 'Bob'  // 不触发（reaction 只关注 score）
user.score = 95    // 输出: 分数变化: 80 → 95
user.score = 100   // 输出: 分数变化: 95 → 100

// ============ 6. dispose 清理 ============
console.log('\n=== 6. dispose ===')

dispose1()
dispose2()
dispose3()
dispose5()

// 清理后不再触发
state.firstName = '王'   // 不输出
store.price = 999        // 不输出
counter.count = 999      // 不输出
user.score = 0           // 不输出

console.log('\n所有 reaction 已清理，状态变更不再触发副作用 ✓')