import doubleMemberReg from './doubleMemberReg'
export default function isGroup () {
  const {mallId} = getApp().globalData
  return !doubleMemberReg().test(mallId)
}
